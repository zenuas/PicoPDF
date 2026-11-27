using System.Drawing;

namespace Image;

public readonly struct Color8 : IColor
{
    public byte R { get; init; }
    public byte G { get; init; }
    public byte B { get; init; }
    public byte A { get; init; }

    public static Color8 FromRgb(byte red, byte green, byte blue) => new() { R = red, G = green, B = blue, A = 255 };
    public static Color8 FromRgb(int red, int green, int blue) => new() { R = (byte)red, G = (byte)green, B = (byte)blue, A = 255 };
    public static Color8 FromArgb(byte alpha, byte red, byte green, byte blue) => new() { R = red, G = green, B = blue, A = alpha };
    public static Color8 FromArgb(int alpha, int red, int green, int blue) => new() { R = (byte)red, G = (byte)green, B = (byte)blue, A = (byte)alpha };
    public static Color8 FromColor(Color16 color) => FromArgb(color.R / 256, color.G / 256, color.B / 256, color.A / 256);
    public static Color8 FromColor(Color color) => FromArgb(color.R, color.G, color.B, color.A);
    public static Color8 FromColor(IColor color) => color switch
    {
        Color8 c => c,
        Color16 c => FromColor(c),
        _ => throw new(),
    };

    public static readonly Color8 White = FromRgb(255, 255, 255);

    public IColor AlphaBlend() => AlphaBlend(White);

    public IColor AlphaBlend(IColor opaque_background)
    {
        var a = A;
        if (a == 255) return this;
        if (a == 0) return opaque_background;

        var bg = FromColor(opaque_background);
        var inverse = 255 - a;
        var r = ((R * a) + (bg.R * inverse) + 127) / 255;
        var g = ((G * a) + (bg.G * inverse) + 127) / 255;
        var b = ((B * a) + (bg.B * inverse) + 127) / 255;
        return Color8.FromRgb(r, g, b);
    }

    public Color ToColor() => Color.FromArgb(A, R, G, B);

    public override string ToString() => $"Color8 [A=0x{A:X2}, R=0x{R:X2}, G=0x{G:X2}, B=0x{B:X2}]";
}
