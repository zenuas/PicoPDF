namespace Image;

public interface IRgbAlphaColor : IColor, IRgb
{
    public IRgbSolidColor AlphaBlend();
    public IRgbSolidColor AlphaBlend(IRgbSolidColor background);
    public IGrayscaleAlphaColor ToGrayscaleColor();
}
