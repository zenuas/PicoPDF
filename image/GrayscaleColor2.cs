using System;
using System.Drawing;

namespace Image;

public readonly struct GrayscaleColor2 : IGrayscaleSolidColor
{
    public byte Gray { get; init; }

    public static GrayscaleColor2 From(byte gray)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(gray, 3);
        return new() { Gray = gray };
    }

    public static GrayscaleColor2 From(int gray)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(gray);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(gray, 3);
        return new() { Gray = (byte)gray };
    }

    public static readonly GrayscaleColor2 White = From(3);

    public Color ToColor() => Color.FromArgb(255, Gray * 85, Gray * 85, Gray * 85);
    public IRgbSolidColor ToSolidColor() => this;

    public override string ToString() => $"GrayscaleColor2 [Gray={Gray}]";
}
