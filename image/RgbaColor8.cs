using System.Drawing;

namespace Image;

public readonly struct RgbaColor8 : IAlphaColor
{
    public byte R { get; init; }
    public byte G { get; init; }
    public byte B { get; init; }
    public byte A { get; init; }

    public static RgbaColor8 FromRgb(byte red, byte green, byte blue) => new() { R = red, G = green, B = blue, A = 255 };
    public static RgbaColor8 FromRgb(int red, int green, int blue) => new() { R = (byte)red, G = (byte)green, B = (byte)blue, A = 255 };
    public static RgbaColor8 FromArgb(byte alpha, byte red, byte green, byte blue) => new() { R = red, G = green, B = blue, A = alpha };
    public static RgbaColor8 FromArgb(int alpha, int red, int green, int blue) => new() { R = (byte)red, G = (byte)green, B = (byte)blue, A = (byte)alpha };
    public static RgbaColor8 FromColor(RgbColor8 color) => FromRgb(color.R, color.G, color.B);
    public static RgbaColor8 FromColor(RgbColor16 color) => FromRgb(color.R / 256, color.G / 256, color.B / 256);
    public static RgbaColor8 FromColor(RgbaColor16 color) => FromArgb(color.R / 256, color.G / 256, color.B / 256, color.A / 256);
    public static RgbaColor8 FromColor(Color color) => FromArgb(color.R, color.G, color.B, color.A);
    public static RgbaColor8 FromColor(IColor color) => color switch
    {
        RgbColor8 c => FromColor(c),
        RgbaColor8 c => c,
        RgbColor16 c => FromColor(c),
        RgbaColor16 c => FromColor(c),
        _ => throw new(),
    };

    public static readonly RgbaColor8 White = FromRgb(255, 255, 255);

    public ISolidColor AlphaBlend() => AlphaBlend(RgbColor8.White);

    public ISolidColor AlphaBlend(ISolidColor background)
    {
        var a = A;
        if (a == 255) return RgbColor8.FromColor(this);
        if (a == 0) return background;

        var bg = FromColor(background);
        var inverse = 255 - a;
        var r = ((R * a) + (bg.R * inverse) + 127) / 255;
        var g = ((G * a) + (bg.G * inverse) + 127) / 255;
        var b = ((B * a) + (bg.B * inverse) + 127) / 255;
        return RgbColor8.FromRgb(r, g, b);
    }

    public Color ToColor() => Color.FromArgb(A, R, G, B);
    public ISolidColor ToSolidColor() => AlphaBlend();

    public override string ToString() => $"RgbaColor8 [A=0x{A:X2}, R=0x{R:X2}, G=0x{G:X2}, B=0x{B:X2}]";
}
