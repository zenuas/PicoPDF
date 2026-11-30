using System.Drawing;

namespace Image.ColorType;

public readonly struct RgbaColor8 : IRgbAlphaColor
{
    public byte R { get; init; }
    public byte G { get; init; }
    public byte B { get; init; }
    public byte A { get; init; }

    public static RgbaColor8 FromRgb(byte red, byte green, byte blue) => new() { R = red, G = green, B = blue, A = 255 };
    public static RgbaColor8 FromRgb(int red, int green, int blue) => new() { R = (byte)red, G = (byte)green, B = (byte)blue, A = 255 };
    public static RgbaColor8 FromArgb(byte alpha, byte red, byte green, byte blue) => new() { R = red, G = green, B = blue, A = alpha };
    public static RgbaColor8 FromArgb(int alpha, int red, int green, int blue) => new() { R = (byte)red, G = (byte)green, B = (byte)blue, A = (byte)alpha };
    public static RgbaColor8 FromColor(GrayscaleColor1 color) => FromRgb(color.Gray * 255, color.Gray * 255, color.Gray * 255);
    public static RgbaColor8 FromColor(GrayscaleColor2 color) => FromRgb(color.Gray * 85, color.Gray * 85, color.Gray * 85);
    public static RgbaColor8 FromColor(GrayscaleColor4 color) => FromRgb(color.Gray * 17, color.Gray * 17, color.Gray * 17);
    public static RgbaColor8 FromColor(GrayscaleColor8 color) => FromRgb(color.Gray, color.Gray, color.Gray);
    public static RgbaColor8 FromColor(GrayscaleColor16 color) => FromRgb(color.Gray / 256, color.Gray / 256, color.Gray / 256);
    public static RgbaColor8 FromColor(GrayscaleAlphaColor8 color) => FromArgb(color.Alpha, color.Gray, color.Gray, color.Gray);
    public static RgbaColor8 FromColor(GrayscaleAlphaColor16 color) => FromArgb(color.Alpha / 256, color.Gray / 256, color.Gray / 256, color.Gray / 256);
    public static RgbaColor8 FromColor(RgbColor8 color) => FromRgb(color.R, color.G, color.B);
    public static RgbaColor8 FromColor(RgbColor16 color) => FromRgb(color.R / 256, color.G / 256, color.B / 256);
    public static RgbaColor8 FromColor(RgbaColor16 color) => FromArgb(color.A / 256, color.R / 256, color.G / 256, color.B / 256);
    public static RgbaColor8 FromColor(Color color) => FromArgb(color.A, color.R, color.G, color.B);
    public static RgbaColor8 FromColor(IColor color) => color switch
    {
        GrayscaleColor1 c => FromColor(c),
        GrayscaleColor2 c => FromColor(c),
        GrayscaleColor4 c => FromColor(c),
        GrayscaleColor8 c => FromColor(c),
        GrayscaleColor16 c => FromColor(c),
        GrayscaleAlphaColor8 c => FromColor(c),
        GrayscaleAlphaColor16 c => FromColor(c),
        RgbColor8 c => FromColor(c),
        RgbaColor8 c => c,
        RgbColor16 c => FromColor(c),
        RgbaColor16 c => FromColor(c),
        _ => throw new(),
    };

    public static readonly RgbaColor8 White = FromRgb(255, 255, 255);

    public IRgbSolidColor AlphaBlend() => AlphaBlend(RgbColor8.White);

    public IRgbSolidColor AlphaBlend(IRgbSolidColor background)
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
    public IGrayscaleAlphaColor ToGrayscaleColor() => GrayscaleAlphaColor8.FromAGray(A, (byte)((R * 0.2126) + (G * 0.7152) + (B * 0.0722) + 0.5)); // Convert to grayscale using BT.709 coefficients, rounding to the nearest integer.

    public override string ToString() => $"RgbaColor8 [A=0x{A:X2}, R=0x{R:X2}, G=0x{G:X2}, B=0x{B:X2}]";
}
