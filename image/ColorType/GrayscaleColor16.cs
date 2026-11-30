using System.Drawing;

namespace Image.ColorType;

public readonly struct GrayscaleColor16 : IGrayscaleSolidColor
{
    public ushort Gray { get; init; }

    public static GrayscaleColor16 FromGray(ushort gray) => new() { Gray = gray };
    public static GrayscaleColor16 FromGray(int gray) => new() { Gray = (ushort)gray };
    public static GrayscaleColor16 FromColor(GrayscaleColor1 color) => FromGray(color.Gray * 65535);
    public static GrayscaleColor16 FromColor(GrayscaleColor2 color) => FromGray(color.Gray * 21845);
    public static GrayscaleColor16 FromColor(GrayscaleColor4 color) => FromGray(color.Gray * 4369);
    public static GrayscaleColor16 FromColor(GrayscaleColor8 color) => FromGray(color.Gray * 257);
    public static GrayscaleColor16 FromColor(GrayscaleAlphaColor8 color) => FromGray(color.Gray * 257);
    public static GrayscaleColor16 FromColor(GrayscaleAlphaColor16 color) => FromGray(color.Gray);
    public static GrayscaleColor16 FromColor(IRgbSolidColor color) => FromColor(color.ToGrayscaleColor());
    public static GrayscaleColor16 FromColor(IRgbAlphaColor color) => FromColor(color.ToGrayscaleColor());
    public static GrayscaleColor16 FromColor(Color color) => FromColor(color.ToGrayscaleColor());
    public static GrayscaleColor16 FromColor(IColor color) => color switch
    {
        GrayscaleColor1 c => FromColor(c),
        GrayscaleColor2 c => FromColor(c),
        GrayscaleColor4 c => FromColor(c),
        GrayscaleColor8 c => FromColor(c),
        GrayscaleColor16 c => c,
        GrayscaleAlphaColor8 c => FromColor(c),
        GrayscaleAlphaColor16 c => FromColor(c),
        IRgbSolidColor c => FromColor(c),
        IRgbAlphaColor c => FromColor(c),
        _ => throw new(),
    };

    public static readonly GrayscaleColor16 White = FromGray(65535);

    public Color ToColor() => Color.FromArgb(255, Gray / 256, Gray / 256, Gray / 256);
    public ISolidColor ToSolidColor() => this;
    public IRgbSolidColor ToRgbColor() => RgbColor16.FromRgb(Gray, Gray, Gray);

    public override string ToString() => $"GrayscaleColor16 [Gray=0x{Gray:X4}]";
}
