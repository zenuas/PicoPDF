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

    public static JpegImage FromStream(Stream stream)
    {
        var soi = FindNextMarker(stream);
        Debug.Assert(soi == MarkerCodes.SOI);

        int width = 0;
        int height = 0;
        int precision = 0;
        (int Bit, uint HuffCode, byte HuffVal)[][][] huffman_codes = [
                /* 0 = DC */ [[], [], []],
                /* 1 = AC */ [[], [], []],
            ];
        ImageComponent[] image_components = [];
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
                                var q = Lists.Repeat(stream.ReadUByte).Take(64).ToArray();
                            }
                            else
                            {
                                i += (64 * 2) + 1;
                                if (length < i) throw new InvalidDataException($"Invalid Quantization table element precision({quantization_table_precision})");
                                var q = Lists.Repeat(stream.ReadUShortByBigEndian).Take(64).ToArray();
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
                        image_components = Lists.Repeat(() =>
                            {
                                var component_id = stream.ReadUByte();
                                var sampling_factor_hv = stream.ReadUByte();
                                var quantization_table_destination_selector = stream.ReadUByte();
                                return new ImageComponent
                                {
                                    ComponentID = component_id,
                                    HorizontalSamplingFactor = sampling_factor_hv >> 4,
                                    VerticalSamplingFactor = sampling_factor_hv & 0x0F,
                                    QuantizationTableDestinationSelector = quantization_table_destination_selector,
                                };
                            })
                            .Take(number_of_components)
                            .ToArray();
                        break;
                    }

                case MarkerCodes.SOS:
                    {
                        var number_of_components = stream.ReadUByte();
                        if (length != 6 + (number_of_components * 2)) throw new InvalidDataException($"Invalid Number of image components in scan({number_of_components})");
                        var comps = Lists.Repeat(() => (ScanComponentSelector: stream.ReadUByte(), TableDestinationSelectorDCAC: stream.ReadUByte()))
                            .Take(number_of_components)
                            .ToArray();
                        var spectral_start = stream.ReadUByte();
                        var spectral_end = stream.ReadUByte();
                        var successive_approximation = stream.ReadUByte();
                        var successive_approximation_high = successive_approximation >> 4;
                        var successive_approximation_low = successive_approximation & 0x0F;
                        break;
                    }

                default:
                    stream.Position += length - 2;
                    break;
            }
        }
        return new() { Width = width, Height = height, Precision = precision, Canvas = [] };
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

    public static void HuffmanEntropyDecode((int Bit, uint Huffcode)[][] dc, (int Bit, uint Huffcode)[][] ac)
    {
    }
}
