using Image;
using Image.Jpeg;

namespace Pdf.XObject.Image;

public interface IImageXObject : IXObject
{
    public int Width { get; init; }
    public int Height { get; init; }

    public static IImageXObject Load(string name, string path) => ImageLoader.FromFile(path) switch
    {
        JpegImage x => new JpegXObject() { Name = name, Width = x.Width, Height = x.Height, Path = path },
        IImageCanvas x => new ImageXObject()
        {
            Name = name,
            Width = x.Width,
            Height = x.Height,
            Canvas = x.Canvas,
        },
        _ => throw new(),
    };
}
