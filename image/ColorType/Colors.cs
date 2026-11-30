using System.Drawing;

namespace Image.ColorType;

public static class Colors
{
    public static Color ToColor(this Color self) => self;
    public static ISolidColor ToSolidColor(this Color self) => RgbColor8.FromColor(self);
    public static IGrayscaleAlphaColor ToGrayscaleColor(this Color self) => GrayscaleAlphaColor8.FromAGray(self.A, (ushort)((self.R * 0.2126) + (self.G * 0.7152) + (self.B * 0.0722) + 0.5)); // Convert to grayscale using BT.709 coefficients, rounding to the nearest integer.
}
