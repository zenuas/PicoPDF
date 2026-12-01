using Mina.Extension;
using System;
using System.Buffers.Binary;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace Image.Jpeg;

public class JpegImage : IImage
{
    public static readonly byte[] MagicNumber = [0xFF, 0xD8];
    public required int Width { get; init; }
    public required int Height { get; init; }
    public required int Precision { get; init; }

    public static JpegImage FromStream(Stream stream)
    {
        var signature = stream.ReadExactly(2);
        Debug.Assert(MagicNumber.SequenceEqual(signature));

        while (true)
        {
            var header = stream.ReadExactly(4).AsSpan();
            var marker = (SegmentTypes)BinaryPrimitives.ReadUInt16BigEndian(header[0..2]);
            var length = BinaryPrimitives.ReadUInt16BigEndian(header[2..4]) - 2;
            if (marker is
                    SegmentTypes.SOF0 or
                    SegmentTypes.SOF1 or
                    SegmentTypes.SOF2 or
                    SegmentTypes.SOF3 or
                    SegmentTypes.SOF5 or
                    SegmentTypes.SOF6 or
                    SegmentTypes.SOF7 or
                    SegmentTypes.SOF8 or
                    SegmentTypes.SOF9 or
                    SegmentTypes.SOF10 or
                    SegmentTypes.SOF11 or
                    SegmentTypes.SOF13 or
                    SegmentTypes.SOF14 or
                    SegmentTypes.SOF15
                )
            {
                var sof = stream.ReadExactly(5).AsSpan();
                var precision = sof[0];
                var height = BinaryPrimitives.ReadUInt16BigEndian(sof[1..3]);
                var width = BinaryPrimitives.ReadUInt16BigEndian(sof[3..5]);
                return new() { Width = width, Height = height, Precision = precision };
            }
            stream.Position += length;
        }
        throw new();
    }
}
