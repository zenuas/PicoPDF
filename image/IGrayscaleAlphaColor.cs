namespace Image;

public interface IGrayscaleAlphaColor : IColor, IGrayscale
{
    public IGrayscaleSolidColor AlphaBlend();
    public IGrayscaleSolidColor AlphaBlend(IGrayscaleSolidColor background);
    public IRgbAlphaColor ToRgbColor();
}
