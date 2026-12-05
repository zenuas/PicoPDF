using Mina.Extension;
using System;
using System.Buffers.Binary;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace Image.Jpeg;

public class JpegNoDecode : IImage
{
    public required int Width { get; init; }
    public required int Height { get; init; }
    public required int Precision { get; init; }

    public static JpegNoDecode FromStream(Stream stream)
    {
        var signature = stream.ReadExactly(2);
        Debug.Assert(JpegImage.MagicNumber.SequenceEqual(signature));

        while (true)
        {
            var marker = JpegImage.FindNextMarker(stream);
            if (marker == MarkerCodes.EOI) break;
            var length = BinaryPrimitives.ReadUInt16BigEndian(stream.ReadExactly(2).AsSpan()) - 2;
            if (marker is
                    MarkerCodes.SOF0 or
                    MarkerCodes.SOF1 or
                    MarkerCodes.SOF2 or
                    MarkerCodes.SOF3 or
                    MarkerCodes.SOF5 or
                    MarkerCodes.SOF6 or
                    MarkerCodes.SOF7 or
                    MarkerCodes.SOF9 or
                    MarkerCodes.SOF10 or
                    MarkerCodes.SOF11 or
                    MarkerCodes.SOF13 or
                    MarkerCodes.SOF14 or
                    MarkerCodes.SOF15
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
