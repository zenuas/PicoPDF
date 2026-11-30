using System.Drawing;

namespace Image.ColorType;

public readonly struct RgbaColor16 : IRgbAlphaColor
{
    public ushort R { get; init; }
    public ushort G { get; init; }
    public ushort B { get; init; }
    public ushort A { get; init; }

    public static RgbaColor16 FromRgb(ushort red, ushort green, ushort blue) => new() { R = red, G = green, B = blue, A = 65535 };
    public static RgbaColor16 FromRgb(int red, int green, int blue) => new() { R = (ushort)red, G = (ushort)green, B = (ushort)blue, A = 65535 };
    public static RgbaColor16 FromArgb(ushort alpha, ushort red, ushort green, ushort blue) => new() { R = red, G = green, B = blue, A = alpha };
    public static RgbaColor16 FromArgb(int alpha, int red, int green, int blue) => new() { R = (ushort)red, G = (ushort)green, B = (ushort)blue, A = (ushort)alpha };
    public static RgbaColor16 FromColor(GrayscaleColor1 color) => FromRgb(color.Gray * 65535, color.Gray * 65535, color.Gray * 65535);
    public static RgbaColor16 FromColor(GrayscaleColor2 color) => FromRgb(color.Gray * 21845, color.Gray * 21845, color.Gray * 21845);
    public static RgbaColor16 FromColor(GrayscaleColor4 color) => FromRgb(color.Gray * 4369, color.Gray * 4369, color.Gray * 4369);
    public static RgbaColor16 FromColor(GrayscaleColor8 color) => FromRgb(color.Gray * 257, color.Gray * 257, color.Gray * 257);
    public static RgbaColor16 FromColor(GrayscaleColor16 color) => FromRgb(color.Gray, color.Gray, color.Gray);
    public static RgbaColor16 FromColor(GrayscaleAlphaColor8 color) => FromArgb(color.Alpha * 257, color.Gray * 257, color.Gray * 257, color.Gray * 257);
    public static RgbaColor16 FromColor(GrayscaleAlphaColor16 color) => FromArgb(color.Alpha, color.Gray, color.Gray, color.Gray);
    public static RgbaColor16 FromColor(RgbColor8 color) => FromRgb(color.R * 257, color.G * 257, color.B * 257);
    public static RgbaColor16 FromColor(RgbaColor8 color) => FromArgb(color.A * 257, color.R * 257, color.G * 257, color.B * 257);
    public static RgbaColor16 FromColor(RgbColor16 color) => FromRgb(color.R, color.G, color.B);
    public static RgbaColor16 FromColor(Color color) => FromArgb(color.A * 257, color.R * 257, color.G * 257, color.B * 257);
    public static RgbaColor16 FromColor(IColor color) => color switch
    {
        GrayscaleColor1 c => FromColor(c),
        GrayscaleColor2 c => FromColor(c),
        GrayscaleColor4 c => FromColor(c),
        GrayscaleColor8 c => FromColor(c),
        GrayscaleColor16 c => FromColor(c),
        GrayscaleAlphaColor8 c => FromColor(c),
        GrayscaleAlphaColor16 c => FromColor(c),
        RgbColor8 c => FromColor(c),
        RgbaColor8 c => FromColor(c),
        RgbColor16 c => FromColor(c),
        RgbaColor16 c => c,
        _ => throw new(),
    };

    public static readonly RgbaColor16 White = FromRgb(65535, 65535, 65535);

    public IRgbSolidColor AlphaBlend() => AlphaBlend(RgbColor16.White);

    public IRgbSolidColor AlphaBlend(IRgbSolidColor background)
    {
        var a = A;
        if (a == 65535) return RgbColor16.FromColor(this);
        if (a == 0) return background;

        var bg = FromColor(background);
        var inverse = 65535 - a;
        var r = ((R * a) + (bg.R * inverse) + 32767) / 65535;
        var g = ((G * a) + (bg.G * inverse) + 32767) / 65535;
        var b = ((B * a) + (bg.B * inverse) + 32767) / 65535;
        return RgbColor16.FromRgb(r, g, b);
    }

    public Color ToColor() => Color.FromArgb(A / 256, R / 256, G / 256, B / 256);
    public ISolidColor ToSolidColor() => AlphaBlend();
    public IGrayscaleAlphaColor ToGrayscaleColor() => GrayscaleAlphaColor16.FromAGray(A, (ushort)((R * 0.2126) + (G * 0.7152) + (B * 0.0722) + 0.5)); // Convert to grayscale using BT.709 coefficients, rounding to the nearest integer.

    public override string ToString() => $"RgbaColor16 [A=0x{A:X4}, R=0x{R:X4}, G=0x{G:X4}, B=0x{B:X4}]";
}
