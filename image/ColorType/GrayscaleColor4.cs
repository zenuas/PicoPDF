using System;
using System.Drawing;

namespace Image.ColorType;

public readonly struct GrayscaleColor4 : IGrayscaleSolidColor
{
    public byte Gray { get; init; }

    public static GrayscaleColor4 FromGray(byte gray)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(gray, 15);
        return new() { Gray = gray };
    }

    public static GrayscaleColor4 FromGray(int gray)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(gray);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(gray, 15);
        return new() { Gray = (byte)gray };
    }

    public static GrayscaleColor4 FromColor(GrayscaleColor1 color) => FromGray(color.Gray * 15);
    public static GrayscaleColor4 FromColor(GrayscaleColor2 color) => FromGray(color.Gray * 5);
    public static GrayscaleColor4 FromColor(GrayscaleColor8 color) => FromGray((color.Gray + 8) / 17);
    public static GrayscaleColor4 FromColor(GrayscaleColor16 color) => FromGray((color.Gray + 2184) / 4369);
    public static GrayscaleColor4 FromColor(GrayscaleAlphaColor8 color) => FromGray((color.Gray + 8) / 17);
    public static GrayscaleColor4 FromColor(GrayscaleAlphaColor16 color) => FromGray((color.Gray + 2184) / 4369);
    public static GrayscaleColor4 FromColor(IRgbSolidColor color) => FromColor(color.ToGrayscaleColor());
    public static GrayscaleColor4 FromColor(IRgbAlphaColor color) => FromColor(color.ToGrayscaleColor());
    public static GrayscaleColor4 FromColor(IColor color) => color switch
    {
        GrayscaleColor1 c => FromColor(c),
        GrayscaleColor2 c => FromColor(c),
        GrayscaleColor4 c => c,
        GrayscaleColor8 c => FromColor(c),
        GrayscaleColor16 c => FromColor(c),
        GrayscaleAlphaColor8 c => FromColor(c),
        GrayscaleAlphaColor16 c => FromColor(c),
        IRgbSolidColor c => FromColor(c),
        IRgbAlphaColor c => FromColor(c),
        _ => throw new(),
    };

    public static readonly GrayscaleColor4 White = FromGray(15);

    public Color ToColor() => Color.FromArgb(255, Gray * 17, Gray * 17, Gray * 17);
    public ISolidColor ToSolidColor() => this;
    public IRgbSolidColor ToRgbColor() => RgbColor8.FromRgb(Gray * 17, Gray * 17, Gray * 17);

    public override string ToString() => $"GrayscaleColor4 [Gray={Gray}]";
}
