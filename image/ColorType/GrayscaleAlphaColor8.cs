using System.Drawing;

namespace Image.ColorType;

public readonly struct GrayscaleAlphaColor8 : IGrayscaleAlphaColor
{
    public byte Gray { get; init; }
    public byte Alpha { get; init; }

    public static GrayscaleAlphaColor8 FromAGray(byte alpha, byte gray) => new() { Alpha = alpha, Gray = gray };
    public static GrayscaleAlphaColor8 FromAGray(int alpha, int gray) => new() { Alpha = (byte)alpha, Gray = (byte)gray };
    public static GrayscaleAlphaColor8 FromColor(GrayscaleColor1 color) => FromAGray(255, color.Gray * 255);
    public static GrayscaleAlphaColor8 FromColor(GrayscaleColor2 color) => FromAGray(255, color.Gray * 85);
    public static GrayscaleAlphaColor8 FromColor(GrayscaleColor4 color) => FromAGray(255, color.Gray * 17);
    public static GrayscaleAlphaColor8 FromColor(GrayscaleColor8 color) => FromAGray((byte)255, color.Gray);
    public static GrayscaleAlphaColor8 FromColor(GrayscaleColor16 color) => FromAGray(255, color.Gray / 256);
    public static GrayscaleAlphaColor8 FromColor(GrayscaleAlphaColor16 color) => FromAGray(color.Alpha / 256, color.Gray / 256);
    public static GrayscaleAlphaColor8 FromColor(IRgbSolidColor color) => FromColor(color.ToGrayscaleColor());
    public static GrayscaleAlphaColor8 FromColor(IRgbAlphaColor color) => FromColor(color.ToGrayscaleColor());
    public static GrayscaleAlphaColor8 FromColor(Color color) => FromColor(color.ToGrayscaleColor());
    public static GrayscaleAlphaColor8 FromColor(IColor color) => color switch
    {
        GrayscaleColor1 c => FromColor(c),
        GrayscaleColor2 c => FromColor(c),
        GrayscaleColor4 c => FromColor(c),
        GrayscaleColor8 c => FromColor(c),
        GrayscaleColor16 c => FromColor(c),
        GrayscaleAlphaColor8 c => c,
        GrayscaleAlphaColor16 c => FromColor(c),
        IRgbSolidColor c => FromColor(c),
        IRgbAlphaColor c => FromColor(c),
        _ => throw new(),
    };

    public static readonly GrayscaleAlphaColor8 White = FromAGray(255, 255);

    public IGrayscaleSolidColor AlphaBlend() => AlphaBlend(GrayscaleColor8.White);

    public IGrayscaleSolidColor AlphaBlend(IGrayscaleSolidColor background)
    {
        var a = Alpha;
        if (a == 255) return GrayscaleColor8.FromGray(Gray);
        if (a == 0) return background;

        var bg = FromColor(background);
        var inverse = 255 - a;
        var gray = ((Gray * a) + (bg.Gray * inverse) + 127) / 255;
        return GrayscaleColor8.FromGray(gray);
    }

    public Color ToColor() => Color.FromArgb(Alpha, Gray, Gray, Gray);
    public ISolidColor ToSolidColor() => AlphaBlend();
    public IRgbAlphaColor ToRgbColor() => RgbaColor8.FromArgb(Alpha, Gray, Gray, Gray);

    public override string ToString() => $"GrayscaleAlphaColor8 [Alpha=0x{Alpha:X2}, Gray=0x{Gray:X2}]";
}
