using Image.ColorType;
using System.Drawing;
using System.Linq;

namespace Pdf.XObject.Image;

public class ImageXObject : PdfObject, IImageXObject
{
    public required string Name { get; init; }
    public required int Width { get; init; }
    public required int Height { get; init; }
    public required IColor[][] Canvas { get; init; }

    public static ImageXObject Load(string name, Color[][] canvas) => new()
    {
        Name = name,
        Width = canvas.FirstOrDefault()?.Length ?? 0,
        Height = canvas.Length,
        Canvas = [.. canvas.Select(row => row.Select(x => (IColor)RgbaColor8.FromArgb(x.A, x.R, x.G, x.B)).ToArray())],
    };

    public override void BeforeExport(PdfExportOption option)
    {
        _ = Elements.TryAdd("Type", "/XObject");
        _ = Elements.TryAdd("Subtype", "/Image");
        _ = Elements.TryAdd("Width", Width);
        _ = Elements.TryAdd("Height", Height);
        _ = Elements.TryAdd("ColorSpace", "/DeviceRGB");
        _ = Elements.TryAdd("BitsPerComponent", 8);

        var writer = GetWriteStream(option.ImageStreamDeflate);
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                var rgb = Canvas[y][x].ToSolidColor().ToColor();
                writer.WriteByte(rgb.R);
                writer.WriteByte(rgb.G);
                writer.WriteByte(rgb.B);
            }
        }
        writer.Flush();
    }
}
