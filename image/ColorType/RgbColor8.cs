using System.Drawing;

namespace Image.ColorType;

public readonly struct RgbColor8 : IRgbSolidColor
{
    public byte R { get; init; }
    public byte G { get; init; }
    public byte B { get; init; }

    public static RgbColor8 FromRgb(byte red, byte green, byte blue) => new() { R = red, G = green, B = blue };
    public static RgbColor8 FromRgb(int red, int green, int blue) => new() { R = (byte)red, G = (byte)green, B = (byte)blue };
    public static RgbColor8 FromColor(GrayscaleColor1 color) => FromRgb(color.Gray * 255, color.Gray * 255, color.Gray * 255);
    public static RgbColor8 FromColor(GrayscaleColor2 color) => FromRgb(color.Gray * 85, color.Gray * 85, color.Gray * 85);
    public static RgbColor8 FromColor(GrayscaleColor4 color) => FromRgb(color.Gray * 17, color.Gray * 17, color.Gray * 17);
    public static RgbColor8 FromColor(GrayscaleColor8 color) => FromRgb(color.Gray, color.Gray, color.Gray);
    public static RgbColor8 FromColor(GrayscaleColor16 color) => FromRgb(color.Gray / 256, color.Gray / 256, color.Gray / 256);
    public static RgbColor8 FromColor(GrayscaleAlphaColor8 color) => FromRgb(color.Gray, color.Gray, color.Gray);
    public static RgbColor8 FromColor(GrayscaleAlphaColor16 color) => FromRgb(color.Gray / 256, color.Gray / 256, color.Gray / 256);
    public static RgbColor8 FromColor(RgbaColor8 color) => FromRgb(color.R, color.G, color.B);
    public static RgbColor8 FromColor(RgbColor16 color) => FromRgb(color.R / 256, color.G / 256, color.B / 256);
    public static RgbColor8 FromColor(RgbaColor16 color) => FromRgb(color.R / 256, color.G / 256, color.B / 256);
    public static RgbColor8 FromColor(Color color) => FromRgb(color.R, color.G, color.B);
    public static RgbColor8 FromColor(IColor color) => color switch
    {
        GrayscaleColor1 c => FromColor(c),
        GrayscaleColor2 c => FromColor(c),
        GrayscaleColor4 c => FromColor(c),
        GrayscaleColor8 c => FromColor(c),
        GrayscaleColor16 c => FromColor(c),
        GrayscaleAlphaColor8 c => FromColor(c),
        GrayscaleAlphaColor16 c => FromColor(c),
        RgbColor8 c => c,
        RgbaColor8 c => FromColor(c),
        RgbColor16 c => FromColor(c),
        RgbaColor16 c => FromColor(c),
        _ => throw new(),
    };

    public static readonly RgbColor8 White = FromRgb(255, 255, 255);

    public Color ToColor() => Color.FromArgb(255, R, G, B);
    public ISolidColor ToSolidColor() => this;
    public IGrayscaleSolidColor ToGrayscaleColor() => GrayscaleColor8.FromGray((byte)((R * 0.2126) + (G * 0.7152) + (B * 0.0722) + 0.5)); // Convert to grayscale using BT.709 coefficients, rounding to the nearest integer.

    public override string ToString() => $"RgbColor8 [R=0x{R:X2}, G=0x{G:X2}, B=0x{B:X2}]";
}
