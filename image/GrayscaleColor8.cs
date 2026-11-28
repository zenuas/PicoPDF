using System;
using System.Drawing;

namespace Image;

public readonly struct GrayscaleColor8 : ISolidColor
{
    public byte Gray { get; init; }

    public static GrayscaleColor8 From(byte gray) => new() { Gray = gray };
    public static GrayscaleColor8 From(int gray)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(gray);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(gray, 255);
        return new() { Gray = (byte)gray };
    }

    public static readonly GrayscaleColor8 White = From(255);

    public Color ToColor() => Color.FromArgb(255, Gray, Gray, Gray);

    public override string ToString() => $"GrayscaleColor8 [Gray=0x{Gray:X2}]";
}
