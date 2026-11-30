using System.Drawing;

namespace Image.ColorType;

public interface IColor
{
    public Color ToColor();
    public ISolidColor ToSolidColor();
}
