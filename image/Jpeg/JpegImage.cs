using Image.ColorType;
using Mina.Extension;
using System;
using System.Buffers.Binary;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace Image.Jpeg;

public class JpegImage : IImageCanvas
{
    public static readonly byte[] MagicNumber = [0xFF, 0xD8];
    public required int Width { get; init; }
    public required int Height { get; init; }
    public required int Precision { get; init; }
    public required IColor[][] Canvas { get; init; }

    public static readonly int[] ZigZagOrder =
    [
         0,  1,  8, 16,  9,  2,  3, 10,
        17, 24, 32, 25, 18, 11,  4,  5,
        12, 19, 26, 33, 40, 48, 41, 34,
        27, 20, 13,  6,  7, 14, 21, 28,
        35, 42, 49, 56, 57, 50, 43, 36,
        29, 22, 15, 23, 30, 37, 44, 51,
        58, 59, 52, 45, 38, 31, 39, 46,
        53, 60, 61, 54, 47, 55, 62, 63,
    ];

    public static readonly double[,] CosineTable = CreateCosineTable();

    public static double[,] CreateCosineTable()
    {
        var table = new double[8, 8];

        for (var x = 0; x < 8; x++)
        {
            for (var u = 0; u < 8; u++)
            {
                table[x, u] = Math.Cos(((((2 * x) + 1) * u) * Math.PI) / 16.0);
            }
        }
        return table;
    }

    public static JpegImage FromStream(Stream stream)
    {
        var soi = FindNextMarker(stream);
        Debug.Assert(soi == MarkerCodes.SOI);

        var width = 0;
        var height = 0;
        var precision = 0;
        (int Bit, uint HuffCode, byte HuffVal)[][][] huffman_codes = [
                /* 0 = DC */ [[], [], []],
                /* 1 = AC */ [[], [], []],
            ];
        var quantization_tables = new ushort[4][];
        ImageComponent[] image_components = [];
        var restart_interval = 0;
        Span<int> coefficients = stackalloc int[64];
        Span<ushort> samples = stackalloc ushort[64];
        while (true)
        {
            var marker = FindNextMarker(stream);
            if (marker == MarkerCodes.EOI) break;
            var length = BinaryPrimitives.ReadUInt16BigEndian(stream.ReadExactly(2).AsSpan());
            switch (marker)
            {
                case MarkerCodes.DQT:
                    {
                        for (var i = 2; i < length;)
                        {
                            var p_t = stream.ReadUByte();
                            var quantization_table_precision = p_t >> 4;
                            var quantization_table_identifier = p_t & 0x0F;
                            if (quantization_table_precision == 0)
                            {
                                i += (64 * 1) + 1;
                                if (length < i) throw new InvalidDataException($"Invalid Quantization table element precision({quantization_table_precision})");
                                quantization_tables[quantization_table_identifier] = Lists.Repeat(() => (ushort)stream.ReadUByte()).Take(64).ToArray();
                            }
                            else
                            {
                                i += (64 * 2) + 1;
                                if (length < i) throw new InvalidDataException($"Invalid Quantization table element precision({quantization_table_precision})");
                                quantization_tables[quantization_table_identifier] = Lists.Repeat(stream.ReadUShortByBigEndian).Take(64).ToArray();
                            }
                        }
                        break;
                    }

                case MarkerCodes.DHT:
                    {
                        for (var i = 2; i < length;)
                        {
                            i += 1 + (1 * 16);
                            if (length < i) throw new InvalidDataException("Invalid Huffman table length");

                            var tc_th = stream.ReadUByte();
                            var table_class = tc_th >> 4;
                            var table_identifier = tc_th & 0x0F;
                            var huffman_codes_of_length = stream.ReadExactly(16);
                            var huffman_size = huffman_codes_of_length.Sum(x => x);
                            i += huffman_size;
                            if (huffman_size > 256 || length < i) throw new InvalidDataException($"Invalid Huffman table size({huffman_size})");
                            huffman_codes[table_class][table_identifier] = HuffmanTable.Build(huffman_codes_of_length, stream.ReadExactly(huffman_size));
                        }
                        break;
                    }

                case MarkerCodes.SOF0:
                    {
                        var sof = stream.ReadExactly(6).AsSpan();
                        precision = sof[0];
                        height = BinaryPrimitives.ReadUInt16BigEndian(sof[1..3]);
                        width = BinaryPrimitives.ReadUInt16BigEndian(sof[3..5]);
                        var number_of_components = sof[5];
                        if (length != 8 + (number_of_components * 3)) throw new InvalidDataException($"Invalid Number of image components in frame({number_of_components})");
                        var components = Lists.Repeat(() =>
                            {
                                var component_id = stream.ReadUByte();
                                var sampling_factor_hv = stream.ReadUByte();
                                var quantization_table_destination_selector = stream.ReadUByte();
                                return (
                                    ComponentID: component_id,
                                    HorizontalSamplingFactor: sampling_factor_hv >> 4,
                                    VerticalSamplingFactor: sampling_factor_hv & 0x0F,
                                    QuantizationTableDestinationSelector: quantization_table_destination_selector
                                );
                            })
                            .Take(number_of_components)
                            .ToArray();
                        var max_h = components.Max(x => x.HorizontalSamplingFactor);
                        var max_v = components.Max(x => x.VerticalSamplingFactor);
                        image_components = components
                            .Select(x => new ImageComponent
                            {
                                ComponentID = x.ComponentID,
                                HorizontalSamplingFactor = x.HorizontalSamplingFactor,
                                VerticalSamplingFactor = x.VerticalSamplingFactor,
                                Width = (((width * x.HorizontalSamplingFactor) + max_h) - 1) / max_h,
                                Height = (((height * x.VerticalSamplingFactor) + max_v) - 1) / max_v,
                                QuantizationTableDestinationSelector = x.QuantizationTableDestinationSelector,
                            })
                            .ToArray();
                        break;
                    }

                case MarkerCodes.SOS:
                    {
                        var number_of_components = stream.ReadUByte();
                        if (length != 6 + (number_of_components * 2)) throw new InvalidDataException($"Invalid Number of image components in scan({number_of_components})");
                        var comps = new ImageComponent[number_of_components];
                        for (var i = 0; i < number_of_components; i++)
                        {
                            var scan_component_selector = stream.ReadUByte();
                            var table_destination_selector_dcac = stream.ReadUByte();

                            var comp = image_components.Where(x => x.ComponentID == scan_component_selector).First();
                            comp.DCEntropyCodingTable = huffman_codes[0][table_destination_selector_dcac >> 4];
                            comp.ACEntropyCodingTable = huffman_codes[1][table_destination_selector_dcac & 0x0F];
                            comps[i] = comp;
                        }
                        var spectral_start = stream.ReadUByte();
                        var spectral_end = stream.ReadUByte();
                        var successive_approximation = stream.ReadUByte();
                        var successive_approximation_high = successive_approximation >> 4;
                        var successive_approximation_low = successive_approximation & 0x0F;

                        // read ECS
                        var max_h = image_components.Max(x => x.HorizontalSamplingFactor);
                        var max_v = image_components.Max(x => x.VerticalSamplingFactor);
                        foreach (var comp in comps)
                        {
                            var w = (((width * comp.HorizontalSamplingFactor) + max_h) - 1) / max_h;
                            var h = (((height * comp.VerticalSamplingFactor) + max_v) - 1) / max_v;
                            comp.Samples = new ushort[w * h];
                        }
                        var mcu_x = (width + ((max_h * 8) - 1)) / (max_h * 8);
                        var mcu_y = (height + ((max_v * 8) - 1)) / (max_v * 8);
                        var max_mcu = mcu_x * mcu_y;
                        var mcu_count = 0;
                        var reader = new BitReader { Stream = stream };

                        for (var y = 0; y < mcu_y; y++)
                        {
                            for (var x = 0; x < mcu_x; x++)
                            {
                                foreach (var comp in comps)
                                {
                                    for (var v = 0; v < comp.VerticalSamplingFactor; v++)
                                    {
                                        for (var h = 0; h < comp.HorizontalSamplingFactor; h++)
                                        {
                                            var dc_category = DecodeHuffmanSymbol(reader, comp.DCEntropyCodingTable);
                                            if (dc_category is < 0 or > 11) throw new InvalidDataException("Invalid DC category.");
                                            comp.DcPredictor += Extend(reader.ReadBits(dc_category), dc_category);

                                            coefficients.Clear();
                                            coefficients[0] = comp.DcPredictor;
                                            for (var i = 1; i < 64; i++)
                                            {
                                                var ac_symbol = DecodeHuffmanSymbol(reader, comp.ACEntropyCodingTable);
                                                if (!BitReader.IsValidBits(ac_symbol)) throw new InvalidDataException("Invalid AC symbol.");
                                                if (ac_symbol == 0x00) break; // EOB
                                                if (ac_symbol == 0xF0) // ZRL
                                                {
                                                    i += 15;
                                                    continue;
                                                }

                                                var run = (ac_symbol >> 4) & 0x0F;
                                                var size = ac_symbol & 0x0F;
                                                if (size is < 1 or > 10) throw new InvalidDataException("Invalid AC size.");
                                                i += run;
                                                coefficients[i] = Extend(reader.ReadBits(size), size);
                                            }

                                            // Dequantization
                                            var q = quantization_tables[comp.QuantizationTableDestinationSelector];
                                            for (var i = 0; i < 64; i++)
                                            {
                                                coefficients[i] *= q[i];
                                            }

                                            // Inverse Discrete Cosine Transform
                                            InverseDiscreteCosineTransform(coefficients, samples, precision);

                                            var block_x = (mcu_x * comp.HorizontalSamplingFactor) + h;
                                            var block_y = (mcu_y * comp.VerticalSamplingFactor) + v;
                                            CopyBlock(samples, comp.Samples, comp.Width, block_x, block_y);
                                        }
                                    }
                                }

                                mcu_count++;
                                if (restart_interval > 0 && mcu_count % restart_interval == 0 && mcu_count < max_mcu)
                                {
                                    reader.ClearBuffer();
                                    var rst = reader.Read();
                                    if (rst is < (int)MarkerCodes.RST0 or > (int)MarkerCodes.RST7 ||
                                        rst - (int)MarkerCodes.RST0 != ((mcu_count - restart_interval) / restart_interval) % 8)
                                    {
                                        throw new InvalidDataException("Invalid restart marker.");
                                    }
                                    comps.Each(x => x.DcPredictor = 0);
                                }
                            }
                        }

                        if (comps.Length == 1)
                        {
                            var canvas = new IColor[height][];
                            var precision_max = (1 << precision) - 1;
                            var precision_half = (1 << (precision - 1)) - 1;

                            for (var y = 0; y < height; y++)
                            {
                                var row = new IColor[width];
                                for (var x = 0; x < width; x++)
                                {
                                    var value = comps[0].Samples[(y * width) + x];
                                    if (precision == 8)
                                    {
                                        row[x] = GrayscaleColor8.FromGray((byte)value);
                                    }
                                    else
                                    {
                                        var v = ((value * 65535) + precision_half) / precision_max;
                                        row[x] = GrayscaleColor16.FromGray(v);
                                    }
                                }
                                canvas[y] = row;
                            }
                            return new()
                            {
                                Width = width,
                                Height = height,
                                Precision = precision,
                                Canvas = canvas,
                            };
                        }
                        else if (comps.Length == 3)
                        {
                            var canvas = new IColor[height][];
                            var y_comp = comps.Where(x => x.ComponentID == 1).First();
                            var cb_comp = comps.Where(x => x.ComponentID == 2).First();
                            var cr_comp = comps.Where(x => x.ComponentID == 3).First();

                            for (var y = 0; y < height; y++)
                            {
                                var row = new IColor[width];
                                for (var x = 0; x < width; x++)
                                {
                                }
                                canvas[y] = row;
                            }
                        }
                        throw new NotSupportedException("Unsupported color space.");
                    }

                default:
                    stream.Position += length - 2;
                    break;
            }
        }
        throw new NotSupportedException("Missing SOS marker.");
    }

    public static MarkerCodes FindNextMarker(Stream stream)
    {
        // All markers are assigned two-byte codes: an X’FF’ byte followed by a byte which is not equal to 0 or X’FF’.
        // Any marker may optionally be preceded by any number of fill bytes, which are bytes assigned code X’FF’.
        while (true)
        {
            var b1 = stream.ReadUByte();
            if (b1 != 0xFF) continue;

            var marker = FindNextMarker(stream, b1);
            if ((ushort)marker is 0xFF00 or 0xFFFF) continue;
            return marker;
        }
    }

    public static MarkerCodes FindNextMarker(Stream stream, byte b1)
    {
        var b2 = stream.ReadUByte();
        while (b2 == 0xFF)
        {
            b2 = stream.ReadUByte();
        }

        return (MarkerCodes)BinaryPrimitives.ReadUInt16BigEndian([b1, b2]);
    }

    public static MarkerCodes? FindJustNextMarker(Stream stream)
    {
        var b1 = stream.ReadUByte();
        if (b1 != 0xFF) return null;

        // All markers shall be assigned two-byte codes: a X’FF’ byte followed by a second byte which is not equal to 0 or X’FF’.
        var marker = FindNextMarker(stream, b1);
        if ((ushort)marker is 0xFF00 or 0xFFFF) return null;
        return marker;
    }

    public static int DecodeHuffmanSymbol(BitReader reader, ReadOnlySpan<(int Bit, uint HuffCode, byte HuffVal)> huffman_codes)
    {
        var first_bit = reader.Read();
        if (first_bit is not (0 or 1)) return first_bit; // EOF or RST0 - RST7

        var code = (uint)first_bit;
        var index = 0;
        for (var bit = 1; bit <= 16; bit++)
        {
            while (index < huffman_codes.Length && huffman_codes[index].Bit == bit)
            {
                var huffman_code = huffman_codes[index++];
                if (huffman_code.HuffCode == code) return huffman_code.HuffVal;
            }
            if (index >= huffman_codes.Length) break;

            var b = reader.Read();
            if (b is not (0 or 1)) throw new InvalidDataException("Unexpected marker in Huffman code.");
            code = (code << 1) | (uint)b;
        }
        throw new InvalidDataException("Invalid Huffman code.");
    }

    public static int Extend(int v, int nbits) => v - ((((v << 1) >> nbits) - 1) & ((1 << nbits) - 1));

    public static readonly double InverseSqrt2 = 1.0 / Math.Sqrt(2.0);

    public static void InverseDiscreteCosineTransform(ReadOnlySpan<int> zigzag_coefficients, Span<ushort> samples, int precision)
    {
        var level_shift = 1 << (precision - 1);
        var max_sample = (1 << precision) - 1;

        for (var x = 0; x < 8; x++)
        {
            for (var y = 0; y < 8; y++)
            {
                var sum = 0.0;
                for (var u = 0; u < 8; u++)
                {
                    var cu = u == 0 ? InverseSqrt2 : 1.0;

                    for (var v = 0; v < 8; v++)
                    {
                        var cv = v == 0 ? InverseSqrt2 : 1.0;
                        sum += cu * cv * zigzag_coefficients[ZigZagOrder[(v * 8) + u]] * CosineTable[x, u] * CosineTable[y, v];
                    }
                }
                samples[(y * 8) + x] = (ushort)Math.Clamp(Math.Round((sum / 4.0) + level_shift), 0, max_sample);
            }
        }
    }

    public static void CopyBlock(ReadOnlySpan<ushort> block8x8, Span<ushort> samples, int samples_width, int block_x, int block_y)
    {
        var block_8x = block_x * 8;
        var block_8y = block_y * 8;
        for (var y = 0; y < 8; y++)
        {
            var source_offset = y * 8;
            var destination_offset = ((block_8y + y) * samples_width) + block_8x;

            block8x8
                .Slice(source_offset, 8)
                .CopyTo(samples.Slice(destination_offset, 8));
        }
    }
}
