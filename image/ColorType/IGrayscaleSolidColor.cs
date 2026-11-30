namespace Image.ColorType;

public interface IGrayscaleSolidColor : ISolidColor
{
    public IRgbSolidColor ToRgbColor();
}
