using System;
using System.Drawing;

namespace Image;

public readonly struct GrayscaleColor4 : IGrayscaleSolidColor
{
    public byte Gray { get; init; }

    public static GrayscaleColor4 From(byte gray)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(gray, 15);
        return new() { Gray = gray };
    }

    public static GrayscaleColor4 From(int gray)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(gray);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(gray, 15);
        return new() { Gray = (byte)gray };
    }

    public static readonly GrayscaleColor4 White = From(15);

    public Color ToColor() => Color.FromArgb(255, Gray * 17, Gray * 17, Gray * 17);
    public IRgbSolidColor ToSolidColor() => this;

    public override string ToString() => $"GrayscaleColor4 [Gray={Gray}]";
}
