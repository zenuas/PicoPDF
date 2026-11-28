using System;
using System.Drawing;

namespace Image;

public readonly struct GrayscaleColor1 : IGrayscaleSolidColor
{
    public byte Gray { get; init; }

    public static GrayscaleColor1 From(byte gray)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(gray, 1);
        return new() { Gray = gray };
    }

    public static GrayscaleColor1 From(int gray)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(gray);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(gray, 1);
        return new() { Gray = (byte)gray };
    }

    public static readonly GrayscaleColor1 White = From(1);

    public Color ToColor() => Color.FromArgb(255, Gray * 255, Gray * 255, Gray * 255);
    public IRgbSolidColor ToSolidColor() => this;

    public override string ToString() => $"GrayscaleColor1 [Gray={Gray}]";
}
