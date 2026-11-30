using System;
using System.Drawing;

namespace Image.ColorType;

public readonly struct GrayscaleColor1 : IGrayscaleSolidColor
{
    public byte Gray { get; init; }

    public static GrayscaleColor1 FromGray(byte gray)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(gray, 1);
        return new() { Gray = gray };
    }

    public static GrayscaleColor1 FromGray(int gray)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(gray);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(gray, 1);
        return new() { Gray = (byte)gray };
    }

    public static GrayscaleColor1 FromColor(GrayscaleColor2 color) => FromGray((color.Gray + 1) / 3);
    public static GrayscaleColor1 FromColor(GrayscaleColor4 color) => FromGray((color.Gray + 7) / 15);
    public static GrayscaleColor1 FromColor(GrayscaleColor8 color) => FromGray((color.Gray + 127) / 255);
    public static GrayscaleColor1 FromColor(GrayscaleColor16 color) => FromGray((color.Gray + 32767) / 65535);
    public static GrayscaleColor1 FromColor(GrayscaleAlphaColor8 color) => FromGray((color.Gray + 127) / 255);
    public static GrayscaleColor1 FromColor(GrayscaleAlphaColor16 color) => FromGray((color.Gray + 32767) / 65535);
    public static GrayscaleColor1 FromColor(IRgbSolidColor color) => FromColor(color.ToGrayscaleColor());
    public static GrayscaleColor1 FromColor(IRgbAlphaColor color) => FromColor(color.ToGrayscaleColor());
    public static GrayscaleColor1 FromColor(IColor color) => color switch
    {
        GrayscaleColor1 c => c,
        GrayscaleColor2 c => FromColor(c),
        GrayscaleColor4 c => FromColor(c),
        GrayscaleColor8 c => FromColor(c),
        GrayscaleColor16 c => FromColor(c),
        GrayscaleAlphaColor8 c => FromColor(c),
        GrayscaleAlphaColor16 c => FromColor(c),
        IRgbSolidColor c => FromColor(c),
        IRgbAlphaColor c => FromColor(c),
        _ => throw new(),
    };

    public static readonly GrayscaleColor1 White = FromGray(1);

    public Color ToColor() => Color.FromArgb(255, Gray * 255, Gray * 255, Gray * 255);
    public ISolidColor ToSolidColor() => this;
    public IRgbSolidColor ToRgbColor() => RgbColor8.FromRgb(Gray * 255, Gray * 255, Gray * 255);

    public override string ToString() => $"GrayscaleColor1 [Gray={Gray}]";
}
