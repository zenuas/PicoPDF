
namespace Image;

public interface IGrayscaleSolidColor : ISolidColor, IGrayscale
{
    public IRgbSolidColor ToRgbColor();
}
