using System.Drawing;

namespace Image.ColorType;

public readonly struct GrayscaleColor8 : IGrayscaleSolidColor
{
    public byte Gray { get; init; }

    public static GrayscaleColor8 FromGray(byte gray) => new() { Gray = gray };
    public static GrayscaleColor8 FromGray(int gray) => new() { Gray = (byte)gray };
    public static GrayscaleColor8 FromColor(GrayscaleColor1 color) => FromGray(color.Gray * 255);
    public static GrayscaleColor8 FromColor(GrayscaleColor2 color) => FromGray(color.Gray * 85);
    public static GrayscaleColor8 FromColor(GrayscaleColor4 color) => FromGray(color.Gray * 17);
    public static GrayscaleColor8 FromColor(GrayscaleColor16 color) => FromGray(color.Gray / 256);
    public static GrayscaleColor8 FromColor(GrayscaleAlphaColor8 color) => FromGray(color.Gray);
    public static GrayscaleColor8 FromColor(GrayscaleAlphaColor16 color) => FromGray(color.Gray / 256);
    public static GrayscaleColor8 FromColor(IRgbSolidColor color) => FromColor(color.ToGrayscaleColor());
    public static GrayscaleColor8 FromColor(IRgbAlphaColor color) => FromColor(color.ToGrayscaleColor());
    public static GrayscaleColor8 FromColor(Color color) => FromColor(color.ToGrayscaleColor());
    public static GrayscaleColor8 FromColor(IColor color) => color switch
    {
        GrayscaleColor1 c => FromColor(c),
        GrayscaleColor2 c => FromColor(c),
        GrayscaleColor4 c => FromColor(c),
        GrayscaleColor8 c => c,
        GrayscaleColor16 c => FromColor(c),
        GrayscaleAlphaColor8 c => FromColor(c),
        GrayscaleAlphaColor16 c => FromColor(c),
        IRgbSolidColor c => FromColor(c),
        IRgbAlphaColor c => FromColor(c),
        _ => throw new(),
    };

    public static readonly GrayscaleColor8 White = FromGray(255);

    public Color ToColor() => Color.FromArgb(255, Gray, Gray, Gray);
    public ISolidColor ToSolidColor() => this;
    public IRgbSolidColor ToRgbColor() => RgbColor8.FromRgb(Gray, Gray, Gray);

    public override string ToString() => $"GrayscaleColor8 [Gray=0x{Gray:X2}]";
}
