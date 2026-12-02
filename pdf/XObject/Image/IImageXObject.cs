using Image;
using Image.Bmp;
using Image.Jpeg;
using Image.Png;
using System.IO;

namespace Pdf.XObject.Image;

public interface IImageXObject : IXObject
{
    public int Width { get; init; }
    public int Height { get; init; }

    public static IImageXObject Load(string name, string path) => FromFile(path) switch
    {
        JpegNoDecode x => new JpegXObject() { Name = name, Width = x.Width, Height = x.Height, Path = path },
        IImageCanvas x => new ImageXObject()
        {
            Name = name,
            Width = x.Width,
            Height = x.Height,
            Canvas = x.Canvas,
        },
        _ => throw new(),
    };

    public static IImage? FromFile(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        var position = stream.Position;
        var type = ImageLoader.TypeCheck(stream);
        stream.Position = position;
        return FromStream(stream, type);
    }

    public static IImage? FromStream(Stream stream, ImageTypes type) => type switch
    {
        ImageTypes.Jpeg => JpegNoDecode.FromStream(stream),
        ImageTypes.Png => PngImage.FromStream(stream),
        ImageTypes.Bmp => BmpImage.FromStream(stream),
        _ => null,
    };
}
