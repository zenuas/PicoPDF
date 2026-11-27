namespace Image;

public interface IAlphaColor : IColor
{
    public ISolidColor AlphaBlend();
    public ISolidColor AlphaBlend(ISolidColor background);
}
