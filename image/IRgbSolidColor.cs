
namespace Image;

public interface IRgbSolidColor : ISolidColor, IRgb
{
    public IGrayscaleSolidColor ToGrayscaleColor();
}
