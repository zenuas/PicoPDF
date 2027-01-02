using Image.ColorType;
using Image.Jpeg.ColorSpace;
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

    public static readonly int[] InverseZigZagOrder =
    [
         0,  1,  5,  6, 14, 15, 27, 28,
         2,  4,  7, 13, 16, 26, 29, 42,
         3,  8, 12, 17, 25, 30, 41, 43,
         9, 11, 18, 24, 31, 40, 44, 53,
        10, 19, 23, 32, 39, 45, 52, 54,
        20, 22, 33, 38, 46, 51, 55, 60,
        21, 34, 37, 47, 50, 56, 59, 61,
        35, 36, 48, 49, 57, 58, 62, 63,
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
        var max_h = 0;
        var max_v = 0;
        (int Bit, uint HuffCode, byte HuffVal)[][][] huffman_codes = [
                /* 0 = DC */ [[], [], [], []],
                /* 1 = AC */ [[], [], [], []],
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
                    ReadDefineQuantizationTables(stream, length, quantization_tables);
                    break;

                case MarkerCodes.DHT:
                    ReadDefineHuffmanTables(stream, length, huffman_codes);
                    break;

                case MarkerCodes.DRI:
                    restart_interval = ReadDefineRestartInterval(stream, length);
                    break;

                case MarkerCodes.SOF0:
                    (width, height, precision, max_h, max_v, image_components) = ReadBaselineDCTFrame(stream, length);
                    break;

                case MarkerCodes.SOS:
                    {
                        var (comps, _, _, _, _) = ReadStartOfScan(stream, length, huffman_codes, image_components);
                        var mcu_x = comps.Length == 1 ? (comps[0].Width + 7) / 8 : (width + ((max_h * 8) - 1)) / (max_h * 8);
                        var mcu_y = comps.Length == 1 ? (comps[0].Height + 7) / 8 : (height + ((max_v * 8) - 1)) / (max_v * 8);
                        ReadEntropyCodedSegment(stream, mcu_x, mcu_y, precision, huffman_codes, comps, quantization_tables, restart_interval);
                        break;
                    }

                default:
                    stream.Position += length - 2;
                    break;
            }
        }

        return new()
        {
            Width = width,
            Height = height,
            Precision = precision,
            Canvas = DetermineColorSpace(image_components) switch
            {
                Grayscale g => ConvertGrayscaleToColor(width, height, precision, g),
                YCbCr ycbcr => ConvertYCbCrToColor(width, height, precision, ycbcr, max_h, max_v),
                _ => throw new NotSupportedException("Unsupported color space."),
            }
        };
    }

    public static void ReadDefineQuantizationTables(Stream stream, int length, ushort[][] quantization_tables)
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
    }

    public static void ReadDefineHuffmanTables(Stream stream, int length, (int Bit, uint HuffCode, byte HuffVal)[][][] huffman_codes)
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
    }

    public static int ReadDefineRestartInterval(Stream stream, int length)
    {
        if (length != 4) throw new InvalidDataException("Invalid Restart Interval length");
        return BinaryPrimitives.ReadUInt16BigEndian(stream.ReadExactly(2).AsSpan());
    }

    public static (int Width, int Height, int Precision, int MaxH, int MaxV, ImageComponent[]) ReadBaselineDCTFrame(Stream stream, int length)
    {
        var sof = stream.ReadExactly(6).AsSpan();
        var precision = sof[0];
        var height = BinaryPrimitives.ReadUInt16BigEndian(sof[1..3]);
        var width = BinaryPrimitives.ReadUInt16BigEndian(sof[3..5]);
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
        return (width, height, precision, max_h, max_v, components
            .Select(x =>
            {
                var comp_width = (((width * x.HorizontalSamplingFactor) + max_h) - 1) / max_h;
                var comp_height = (((height * x.VerticalSamplingFactor) + max_v) - 1) / max_v;
                return new ImageComponent
                {
                    ComponentID = x.ComponentID,
                    HorizontalSamplingFactor = x.HorizontalSamplingFactor,
                    VerticalSamplingFactor = x.VerticalSamplingFactor,
                    Width = comp_width,
                    Height = comp_height,
                    QuantizationTableDestinationSelector = x.QuantizationTableDestinationSelector,
                    Samples = new ushort[comp_width * comp_height],
                };
            })
            .ToArray());
    }

    public static (ImageComponent[] Components, int SpectralStart, int SpectralEnd, int SuccessiveApproximationHigh, int SuccessiveApproximationLow)
        ReadStartOfScan(Stream stream, int length, (int Bit, uint HuffCode, byte HuffVal)[][][] huffman_codes, ImageComponent[] image_components)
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
        return (comps, spectral_start, spectral_end, successive_approximation_high, successive_approximation_low);
    }

    public static void ReadEntropyCodedSegment(
            Stream stream,
            int mcu_x,
            int mcu_y,
            int precision,
            (int Bit, uint HuffCode, byte HuffVal)[][][] huffman_codes,
            ImageComponent[] comps,
            ushort[][] quantization_tables,
            int restart_interval
        )
    {
        var max_mcu = mcu_x * mcu_y;
        var mcu_count = 0;
        var reader = new BitReader { Stream = stream };

        Span<int> coefficients = stackalloc int[64];
        Span<ushort> samples = stackalloc ushort[64];

        for (var y = 0; y < mcu_y; y++)
        {
            for (var x = 0; x < mcu_x; x++)
            {
                foreach (var comp in comps)
                {
                    var max_v = comps.Length == 1 ? 1 : comp.VerticalSamplingFactor;
                    var max_h = comps.Length == 1 ? 1 : comp.HorizontalSamplingFactor;

                    for (var v = 0; v < max_v; v++)
                    {
                        for (var h = 0; h < max_h; h++)
                        {
                            DecodeDCTCoefficients(reader, comp, coefficients);
                            Dequantization(coefficients, quantization_tables[comp.QuantizationTableDestinationSelector]);
                            InverseDiscreteCosineTransform(coefficients, samples, precision);
                            CopyBlock(samples, comp.Samples, comp.Width, comp.Height, (x * max_h) + h, (y * max_v) + v);
                        }
                    }
                }
                _ = ProcessRestartMarker(reader, restart_interval, ++mcu_count, max_mcu, comps);
            }
        }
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

    public static void DecodeDCTCoefficients(BitReader reader, ImageComponent comp, Span<int> coefficients)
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
    }

    public static void Dequantization(Span<int> coefficients, ReadOnlySpan<ushort> quantization_table)
    {
        for (var i = 0; i < 64; i++)
        {
            coefficients[i] *= quantization_table[i];
        }
    }

    public static int Extend(int v, int nbits) => v - ((((v << 1) >> nbits) - 1) & ((1 << nbits) - 1));

    public static readonly double InverseSqrt2 = 1.0 / Math.Sqrt(2.0);

    public static void InverseDiscreteCosineTransform(ReadOnlySpan<int> zigzag_coefficients, Span<ushort> samples, int precision)
    {
        var level_shift = 1 << (precision - 1);
        var max_sample = (1 << precision) - 1;

        for (var y = 0; y < 8; y++)
        {
            for (var x = 0; x < 8; x++)
            {
                var sum = 0.0;
                for (var u = 0; u < 8; u++)
                {
                    var cu = u == 0 ? InverseSqrt2 : 1.0;

                    for (var v = 0; v < 8; v++)
                    {
                        var cv = v == 0 ? InverseSqrt2 : 1.0;
                        sum += cu * cv * zigzag_coefficients[InverseZigZagOrder[(v * 8) + u]] * CosineTable[x, u] * CosineTable[y, v];
                    }
                }
                samples[(y * 8) + x] = (ushort)Math.Clamp(Math.Round((sum / 4.0) + level_shift, MidpointRounding.AwayFromZero), 0, max_sample);
            }
        }
    }

    public static void CopyBlock(ReadOnlySpan<ushort> block8x8, Span<ushort> samples, int samples_width, int samples_height, int block_x, int block_y)
    {
        var block_8x = block_x * 8;
        var block_8y = block_y * 8;

        var copy_width = Math.Min(8, samples_width - block_8x);
        var copy_height = Math.Min(8, samples_height - block_8y);
        if (copy_width <= 0 || copy_height <= 0) return;

        for (var y = 0; y < copy_height; y++)
        {
            var source_offset = y * 8;
            var destination_offset = ((block_8y + y) * samples_width) + block_8x;

            block8x8
                .Slice(source_offset, copy_width)
                .CopyTo(samples.Slice(destination_offset, copy_width));
        }
    }

    public static bool ProcessRestartMarker(BitReader reader, int restart_interval, int mcu_count, int max_mcu, ImageComponent[] comps)
    {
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
            return true;
        }
        return false;
    }

    public static IColorSpace DetermineColorSpace(ImageComponent[] image_components)
    {
        if (image_components.Length == 1)
        {
            return new Grayscale { Gray = image_components[0] };
        }
        else if (image_components.Length == 3)
        {
            // TODO: Three-component images are assumed to use JFIF YCbCr component identifiers.
            return new YCbCr
            {
                Y = image_components.Where(x => x.ComponentID == 1).First(),
                Cb = image_components.Where(x => x.ComponentID == 2).First(),
                Cr = image_components.Where(x => x.ComponentID == 3).First(),
            };
        }

        throw new NotSupportedException("Unsupported color space.");
    }

    public static IColor[][] ConvertGrayscaleToColor(int width, int height, int precision, Grayscale grayscale)
    {
        var canvas = new IColor[height][];
        var precision_max = (1 << precision) - 1;
        var precision_half = (1 << (precision - 1)) - 1;

        for (var y = 0; y < height; y++)
        {
            var row = new IColor[width];
            for (var x = 0; x < width; x++)
            {
                var value = grayscale.Gray.Samples[(y * grayscale.Gray.Width) + x];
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
        return canvas;
    }

    public static IColor[][] ConvertYCbCrToColor(int width, int height, int precision, YCbCr ycbcr, int max_h, int max_v)
    {
        var canvas = new IColor[height][];
        var precision_max = (1 << precision) - 1;
        var precision_half = (1 << (precision - 1)) - 1;
        var precision_center = (double)(1 << (precision - 1));

        var y_comp = ycbcr.Y;
        var cb_comp = ycbcr.Cb;
        var cr_comp = ycbcr.Cr;

        for (var y = 0; y < height; y++)
        {
            var row = new IColor[width];
            for (var x = 0; x < width; x++)
            {
                var y_x = (x * y_comp.HorizontalSamplingFactor) / max_h;
                var y_y = (y * y_comp.VerticalSamplingFactor) / max_v;
                var y_value = y_comp.Samples[(y_y * y_comp.Width) + y_x];

                var cb_x = (x * cb_comp.HorizontalSamplingFactor) / max_h;
                var cb_y = (y * cb_comp.VerticalSamplingFactor) / max_v;
                var cb_value = cb_comp.Samples[(cb_y * cb_comp.Width) + cb_x];

                var cr_x = (x * cr_comp.HorizontalSamplingFactor) / max_h;
                var cr_y = (y * cr_comp.VerticalSamplingFactor) / max_v;
                var cr_value = cr_comp.Samples[(cr_y * cr_comp.Width) + cr_x];

                var cb = cb_value - precision_center;
                var cr = cr_value - precision_center;

                var r = Math.Clamp(y_value + (1.402 * cr), 0, precision_max);
                var g = Math.Clamp(y_value - (0.344136 * cb) - (0.714136 * cr), 0, precision_max);
                var b = Math.Clamp(y_value + (1.772 * cb), 0, precision_max);

                if (precision == 8)
                {
                    row[x] = RgbaColor8.FromRgb(
                            (int)Math.Round(r, MidpointRounding.AwayFromZero),
                            (int)Math.Round(g, MidpointRounding.AwayFromZero),
                            (int)Math.Round(b, MidpointRounding.AwayFromZero)
                        );
                }
                else
                {
                    row[x] = RgbaColor16.FromRgb(
                            (int)Math.Round(((r * 65535) + precision_half) / precision_max, MidpointRounding.AwayFromZero),
                            (int)Math.Round(((g * 65535) + precision_half) / precision_max, MidpointRounding.AwayFromZero),
                            (int)Math.Round(((b * 65535) + precision_half) / precision_max, MidpointRounding.AwayFromZero)
                        );
                }
            }
            canvas[y] = row;
        }
        return canvas;
    }
}
