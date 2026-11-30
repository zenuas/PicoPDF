
namespace Image;

public interface IRgbSolidColor : ISolidColor
{
    public IGrayscaleSolidColor ToGrayscaleColor();
}
