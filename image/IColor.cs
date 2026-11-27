using System.Drawing;

namespace Image;

public interface IColor
{
    public IColor AlphaBlend();
    public IColor AlphaBlend(IColor opaque_background);
    public Color ToColor();
}
