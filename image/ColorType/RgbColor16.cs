using System.Drawing;

namespace Image.ColorType;

public readonly struct RgbColor16 : IRgbSolidColor
{
    public ushort R { get; init; }
    public ushort G { get; init; }
    public ushort B { get; init; }

    public static RgbColor16 FromRgb(ushort red, ushort green, ushort blue) => new() { R = red, G = green, B = blue };
    public static RgbColor16 FromRgb(int red, int green, int blue) => new() { R = (ushort)red, G = (ushort)green, B = (ushort)blue };
    public static RgbColor16 FromColor(GrayscaleColor1 color) => FromRgb(color.Gray * 65535, color.Gray * 65535, color.Gray * 65535);
    public static RgbColor16 FromColor(GrayscaleColor2 color) => FromRgb(color.Gray * 21845, color.Gray * 21845, color.Gray * 21845);
    public static RgbColor16 FromColor(GrayscaleColor4 color) => FromRgb(color.Gray * 4369, color.Gray * 4369, color.Gray * 4369);
    public static RgbColor16 FromColor(GrayscaleColor8 color) => FromRgb(color.Gray * 257, color.Gray * 257, color.Gray * 257);
    public static RgbColor16 FromColor(GrayscaleColor16 color) => FromRgb(color.Gray, color.Gray, color.Gray);
    public static RgbColor16 FromColor(GrayscaleAlphaColor8 color) => FromRgb(color.Gray * 257, color.Gray * 257, color.Gray * 257);
    public static RgbColor16 FromColor(GrayscaleAlphaColor16 color) => FromRgb(color.Gray, color.Gray, color.Gray);
    public static RgbColor16 FromColor(RgbColor8 color) => FromRgb(color.R * 257, color.G * 257, color.B * 257);
    public static RgbColor16 FromColor(RgbaColor8 color) => FromRgb(color.R * 257, color.G * 257, color.B * 257);
    public static RgbColor16 FromColor(RgbaColor16 color) => FromRgb(color.R, color.G, color.B);
    public static RgbColor16 FromColor(Color color) => FromRgb(color.R * 257, color.G * 257, color.B * 257);
    public static RgbColor16 FromColor(IColor color) => color switch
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
        RgbColor16 c => c,
        RgbaColor16 c => FromColor(c),
        _ => throw new(),
    };

    public static readonly RgbColor16 White = FromRgb(65535, 65535, 65535);

    public Color ToColor() => Color.FromArgb(255, R / 256, G / 256, B / 256);
    public ISolidColor ToSolidColor() => this;
    public IGrayscaleSolidColor ToGrayscaleColor() => GrayscaleColor16.FromGray((ushort)((R * 0.2126) + (G * 0.7152) + (B * 0.0722) + 0.5)); // Convert to grayscale using BT.709 coefficients, rounding to the nearest integer.

    public override string ToString() => $"RgbColor16 [R=0x{R:X4}, G=0x{G:X4}, B=0x{B:X4}]";
}
