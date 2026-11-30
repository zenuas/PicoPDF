using System;
using System.Drawing;

namespace Image.ColorType;

public readonly struct GrayscaleColor2 : IGrayscaleSolidColor
{
    public byte Gray { get; init; }

    public static GrayscaleColor2 FromGray(byte gray)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(gray, 3);
        return new() { Gray = gray };
    }

    public static GrayscaleColor2 FromGray(int gray)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(gray);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(gray, 3);
        return new() { Gray = (byte)gray };
    }

    public static GrayscaleColor2 FromColor(GrayscaleColor1 color) => FromGray(color.Gray * 3);
    public static GrayscaleColor2 FromColor(GrayscaleColor4 color) => FromGray((color.Gray + 2) / 5);
    public static GrayscaleColor2 FromColor(GrayscaleColor8 color) => FromGray((color.Gray + 42) / 85);
    public static GrayscaleColor2 FromColor(GrayscaleColor16 color) => FromGray((color.Gray + 10922) / 21845);
    public static GrayscaleColor2 FromColor(GrayscaleAlphaColor8 color) => FromGray((color.Gray + 42) / 85);
    public static GrayscaleColor2 FromColor(GrayscaleAlphaColor16 color) => FromGray((color.Gray + 10922) / 21845);
    public static GrayscaleColor2 FromColor(IRgbSolidColor color) => FromColor(color.ToGrayscaleColor());
    public static GrayscaleColor2 FromColor(IRgbAlphaColor color) => FromColor(color.ToGrayscaleColor());
    public static GrayscaleColor2 FromColor(IColor color) => color switch
    {
        GrayscaleColor1 c => FromColor(c),
        GrayscaleColor2 c => c,
        GrayscaleColor4 c => FromColor(c),
        GrayscaleColor8 c => FromColor(c),
        GrayscaleColor16 c => FromColor(c),
        GrayscaleAlphaColor8 c => FromColor(c),
        GrayscaleAlphaColor16 c => FromColor(c),
        IRgbSolidColor c => FromColor(c),
        IRgbAlphaColor c => FromColor(c),
        _ => throw new(),
    };

    public static readonly GrayscaleColor2 White = FromGray(3);

    public Color ToColor() => Color.FromArgb(255, Gray * 85, Gray * 85, Gray * 85);
    public ISolidColor ToSolidColor() => this;
    public IRgbSolidColor ToRgbColor() => RgbColor8.FromRgb(Gray * 85, Gray * 85, Gray * 85);

    public override string ToString() => $"GrayscaleColor2 [Gray={Gray}]";
}
