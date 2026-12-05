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
        var signature = stream.ReadExactly(2);
        Debug.Assert(MagicNumber.SequenceEqual(signature));

        while (true)
        {
            var header = stream.ReadExactly(4).AsSpan();
            var marker = (MarkerCodes)BinaryPrimitives.ReadUInt16BigEndian(header[0..2]);
            if (marker == MarkerCodes.EOI) break;
            var length = BinaryPrimitives.ReadUInt16BigEndian(header[2..4]) - 2;
            switch (marker)
            {
                case MarkerCodes.DQT:
                    {
                        for (var i = 0; i < length;)
                        {
                            var p_t = stream.ReadUByte();
                            var table_precision = p_t >> 4;
                            var table_identifier = p_t & 0x0F;
                            if (table_precision == 0)
                            {
                                i += (64 * 1) + 1;
                                if (length < i) throw new InvalidDataException($"Invalid Quantization table element precision({table_precision})");
                                var q = Lists.Repeat(stream.ReadUByte).Take(64).ToArray();
                            }
                            else
                            {
                                i += (64 * 2) + 1;
                                if (length < i) throw new InvalidDataException($"Invalid Quantization table element precision({table_precision})");
                                var q = Lists.Repeat(stream.ReadUShortByBigEndian).Take(64).ToArray();
                            }
                        }
                        break;
                    }

                case MarkerCodes.SOF0:
                    {
                        var sof = stream.ReadExactly(6).AsSpan();
                        var precision = sof[0];
                        var height = BinaryPrimitives.ReadUInt16BigEndian(sof[1..3]);
                        var width = BinaryPrimitives.ReadUInt16BigEndian(sof[3..5]);
                        var number_of_components = sof[5];
                        if (length != 6 + (number_of_components * 3)) throw new InvalidDataException($"Invalid Number of image components in frame({number_of_components})");
                        var comps = Lists.Repeat(() => (Id: stream.ReadByte(), HorizontalVertical: stream.ReadByte(), DestinationSelector: stream.ReadByte()))
                            .Take(number_of_components)
                            .ToArray();
                        return new() { Width = width, Height = height, Precision = precision, Canvas = [] };
                    }

                default:
                    stream.Position += length;
                    break;
            }
        }
        throw new();
    }
}
