namespace Image.ColorType;

public interface IRgbAlphaColor : IColor
{
    public IRgbSolidColor AlphaBlend();
    public IRgbSolidColor AlphaBlend(IRgbSolidColor background);
    public IGrayscaleAlphaColor ToGrayscaleColor();
}
