using System.Drawing;

namespace Image.ColorType;

public readonly struct GrayscaleAlphaColor16 : IGrayscaleAlphaColor
{
    public ushort Gray { get; init; }
    public ushort Alpha { get; init; }

    public static GrayscaleAlphaColor16 FromAGray(ushort alpha, ushort gray) => new() { Alpha = alpha, Gray = gray };
    public static GrayscaleAlphaColor16 FromAGray(int alpha, int gray) => new() { Alpha = (ushort)alpha, Gray = (ushort)gray };
    public static GrayscaleAlphaColor16 FromColor(GrayscaleColor1 color) => FromAGray(65535, color.Gray * 65535);
    public static GrayscaleAlphaColor16 FromColor(GrayscaleColor2 color) => FromAGray(65535, color.Gray * 21845);
    public static GrayscaleAlphaColor16 FromColor(GrayscaleColor4 color) => FromAGray(65535, color.Gray * 4369);
    public static GrayscaleAlphaColor16 FromColor(GrayscaleColor8 color) => FromAGray(65535, color.Gray * 257);
    public static GrayscaleAlphaColor16 FromColor(GrayscaleColor16 color) => FromAGray((ushort)65535, color.Gray);
    public static GrayscaleAlphaColor16 FromColor(GrayscaleAlphaColor8 color) => FromAGray(color.Alpha * 257, color.Gray * 257);
    public static GrayscaleAlphaColor16 FromColor(IRgbSolidColor color) => FromColor(color.ToGrayscaleColor());
    public static GrayscaleAlphaColor16 FromColor(IRgbAlphaColor color) => FromColor(color.ToGrayscaleColor());
    public static GrayscaleAlphaColor16 FromColor(Color color) => FromColor(color.ToGrayscaleColor());
    public static GrayscaleAlphaColor16 FromColor(IColor color) => color switch
    {
        GrayscaleColor1 c => FromColor(c),
        GrayscaleColor2 c => FromColor(c),
        GrayscaleColor4 c => FromColor(c),
        GrayscaleColor8 c => FromColor(c),
        GrayscaleColor16 c => FromColor(c),
        GrayscaleAlphaColor8 c => FromColor(c),
        GrayscaleAlphaColor16 c => c,
        IRgbSolidColor c => FromColor(c),
        IRgbAlphaColor c => FromColor(c),
        _ => throw new(),
    };

    public static readonly GrayscaleAlphaColor16 White = FromAGray(65535, 65535);

    public IGrayscaleSolidColor AlphaBlend() => AlphaBlend(GrayscaleColor16.White);

    public IGrayscaleSolidColor AlphaBlend(IGrayscaleSolidColor background)
    {
        var a = Alpha;
        if (a == 65535) return GrayscaleColor16.FromGray(Gray);
        if (a == 0) return background;

        var bg = FromColor(background);
        var inverse = 65535 - a;
        var gray = ((Gray * a) + (long)(bg.Gray * inverse) + 32767) / 65535;
        return GrayscaleColor16.FromGray((int)gray);
    }

    public Color ToColor() => Color.FromArgb(Alpha / 256, Gray / 256, Gray / 256, Gray / 256);
    public ISolidColor ToSolidColor() => AlphaBlend();
    public IRgbAlphaColor ToRgbColor() => RgbaColor16.FromArgb(Alpha, Gray, Gray, Gray);

    public override string ToString() => $"GrayscaleAlphaColor16 [Alpha=0x{Alpha:X4}, Gray=0x{Gray:X4}]";
}
