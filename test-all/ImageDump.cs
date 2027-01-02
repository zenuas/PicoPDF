using Image;
using Mina.Command;
using Mina.Extension;
using System;
using System.Globalization;
using System.IO;

namespace PicoPDF.TestAll;

public class ImageDump : ICommand
{
    [CommandOption("type"), CommandOption('t')]
    public string ExtensionType { get; init; } = "png";

    [CommandOption("extension-name"), CommandOption('e')]
    public string ExtensionName { get; init; } = "png";

    public void Run(string[] args)
    {
        foreach (string arg in args)
        {
            var image = ImageLoader.FromFile(arg)!.Cast<IImageCanvas>();
            var filename = Path.GetFileNameWithoutExtension(arg);
            var varname = ExtensionType;
            var classname = $"{ExtensionType[0].ToString().ToUpper(CultureInfo.InvariantCulture)}{ExtensionType.Substring(1).ToLower(CultureInfo.InvariantCulture)}Image";
            var extension = ExtensionName.ToLower(CultureInfo.InvariantCulture);
            Console.WriteLine($"    [Fact]");
            Console.WriteLine($"    public void Load_{filename}()");
            Console.WriteLine($"    {{");
            Console.WriteLine($"        var image = ImageLoader.FromFile($\"{{TestDirectory}}/{filename}.{extension}\");");
            Console.WriteLine($"        var {varname} = Assert.IsType<{classname}>(image);");
            Console.WriteLine($"        Assert.Equal({varname}.Width, {image.Width});");
            Console.WriteLine($"        Assert.Equal({varname}.Height, {image.Height});");
            if (classname == "JpegImage")
            {
                Console.WriteLine($"        Assert.Equal({varname}.Precision, 8);");
            }
            Console.WriteLine($"        Assert.Equal({varname}.Canvas.Length, {image.Canvas.Length});");
            Console.WriteLine($"        ");
            Console.Write($"        //                                          pos  |");
            for (int x = 0; x < image.Width; x++) Console.Write($" {x,-7} |");
            Console.WriteLine($"");
            for (int y = 0; y < image.Height; y++)
            {
                var row = image.Canvas[y];
                Console.Write($"        Assert.Equal<int[]>(ColorsToInts({varname}.Canvas[{y}]), [");
                for (int x = 0; x < image.Width; x++)
                {
                    if (x > 0) Console.Write(", ");
                    var color = row[x].ToSolidColor().ToColor();
                    Console.Write($"0x{color.R:X2}{color.G:X2}{color.B:X2}");
                }
                Console.WriteLine("]);");
            }
            Console.WriteLine($"    }}");
            Console.WriteLine($"    ");
        }
    }
}
