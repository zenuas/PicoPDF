using System.Drawing;

namespace Image;

public readonly struct GrayscaleColor16 : IGrayscaleSolidColor
{
    public ushort Gray { get; init; }

    public static GrayscaleColor16 From(ushort gray) => new() { Gray = gray };
    public static GrayscaleColor16 From(int gray) => new() { Gray = (ushort)gray };

    public static readonly GrayscaleColor16 White = From(65535);

    public Color ToColor() => Color.FromArgb(255, Gray / 256, Gray / 256, Gray / 256);
    public IRgbSolidColor ToSolidColor() => this;

    public override string ToString() => $"GrayscaleColor16 [Gray=0x{Gray:X4}]";
}
