namespace Image.ColorType;

public interface IRgbSolidColor : ISolidColor
{
    public IGrayscaleSolidColor ToGrayscaleColor();
}
