
namespace Image;

public interface IGrayscaleSolidColor : ISolidColor
{
    public IRgbSolidColor ToRgbColor();
}
