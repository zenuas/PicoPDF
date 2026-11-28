using System.Drawing;

namespace Image;

public interface IColor
{
    public Color ToColor();
    public IRgbSolidColor ToSolidColor();
}
