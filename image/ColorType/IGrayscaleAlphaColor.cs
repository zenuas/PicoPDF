namespace Image.ColorType;

public interface IGrayscaleAlphaColor : IColor
{
    public IGrayscaleSolidColor AlphaBlend();
    public IGrayscaleSolidColor AlphaBlend(IGrayscaleSolidColor background);
    public IRgbAlphaColor ToRgbColor();
}
