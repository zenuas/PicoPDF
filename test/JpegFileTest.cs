using Image;
using Image.Bmp;
using Image.ColorType;
using Image.Jpeg;
using Image.Png;
using Pdf.XObject.Image;
using System.IO;
using System.Linq;
using Xunit;

namespace PicoPDF.Test;

public class JpegFileTest
{
    public static readonly string TestDirectory = "../../../../test-case/jpeg-test/";

    public static void WriteBitmap(PngImage png, string path)
    {
        var bmp = new BmpImage
        {
            Width = png.Width,
            Height = png.Height,
            Canvas = png.Canvas,
        };
        using var file = File.Create(path);
        bmp.Write(file);
    }

    public static int[] ColorsToInts(IColor[] colors)
    {
        return [.. colors.Select(color =>
        {
            var c = color.ToSolidColor().ToColor();
            return (c.R << 16) | (c.G << 8) | c.B;
        })];
    }

    [Fact]
    public void GetSize1()
    {
        var image = IImageXObject.FromFile("../../../../test-case/300x150.jpg");
        var jpeg = Assert.IsType<JpegNoDecode>(image);
        Assert.Equal(jpeg.Width, 300);
        Assert.Equal(jpeg.Height, 150);
        Assert.Equal(jpeg.Precision, 8);
    }

    [Fact]
    public void Load_mono8x8_8bpp()
    {
        var image = ImageLoader.FromFile($"{TestDirectory}/mono8x8_8bpp.jpg");
        var jpeg = Assert.IsType<JpegImage>(image);
        Assert.Equal(jpeg.Width, 8);
        Assert.Equal(jpeg.Height, 8);
        Assert.Equal(jpeg.Precision, 8);
        Assert.Equal(jpeg.Canvas.Length, 8);

        //                                          pos  | 0       | 1       | 2       | 3       | 4       | 5       | 6       | 7       |
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[0]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[1]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[2]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[3]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[4]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[5]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[6]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[7]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
    }

    [Fact]
    public void Load_mono8x8_24bpp()
    {
        var image = ImageLoader.FromFile($"{TestDirectory}/mono8x8_24bpp.jpg");
        var jpeg = Assert.IsType<JpegImage>(image);
        Assert.Equal(jpeg.Width, 8);
        Assert.Equal(jpeg.Height, 8);
        Assert.Equal(jpeg.Precision, 8);
        Assert.Equal(jpeg.Canvas.Length, 8);

        //                                          pos  | 0       | 1       | 2       | 3       | 4       | 5       | 6       | 7       |
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[0]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[1]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[2]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[3]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[4]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[5]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[6]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[7]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
    }

    [Fact]
    public void Load_mono8x8_24bpp_SOIbeforeFillByte()
    {
        var image = ImageLoader.FromFile($"{TestDirectory}/mono8x8_24bpp_SOIbeforeFillByte.jpg");
        var jpeg = Assert.IsType<JpegImage>(image);
        Assert.Equal(jpeg.Width, 8);
        Assert.Equal(jpeg.Height, 8);
        Assert.Equal(jpeg.Precision, 8);
        Assert.Equal(jpeg.Canvas.Length, 8);

        //                                          pos  | 0       | 1       | 2       | 3       | 4       | 5       | 6       | 7       |
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[0]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[1]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[2]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[3]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[4]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[5]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[6]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[7]), [0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF]);
    }

    [Fact]
    public void Load_gray8x8_8bpp()
    {
        var image = ImageLoader.FromFile($"{TestDirectory}/gray8x8_8bpp.jpg");
        var jpeg = Assert.IsType<JpegImage>(image);
        Assert.Equal(jpeg.Width, 8);
        Assert.Equal(jpeg.Height, 8);
        Assert.Equal(jpeg.Precision, 8);
        Assert.Equal(jpeg.Canvas.Length, 8);

        //                                          pos  | 0       | 1       | 2       | 3       | 4       | 5       | 6       | 7       |
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[0]), [0x000000, 0x121212, 0x222222, 0x323232, 0x464646, 0x555555, 0x656565, 0x777777]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[1]), [0x111111, 0x232323, 0x333333, 0x424242, 0x565656, 0x666666, 0x767676, 0x888888]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[2]), [0x222222, 0x343434, 0x444444, 0x535353, 0x676767, 0x777777, 0x878787, 0x999999]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[3]), [0x323232, 0x444444, 0x545454, 0x646464, 0x787878, 0x878787, 0x979797, 0xA9A9A9]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[4]), [0x454545, 0x575757, 0x676767, 0x767676, 0x8A8A8A, 0x9A9A9A, 0xAAAAAA, 0xBCBCBC]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[5]), [0x555555, 0x676767, 0x777777, 0x878787, 0x9B9B9B, 0xAAAAAA, 0xBABABA, 0xCCCCCC]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[6]), [0x666666, 0x787878, 0x888888, 0x989898, 0xACACAC, 0xBBBBBB, 0xCBCBCB, 0xDDDDDD]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[7]), [0x777777, 0x898989, 0x999999, 0xA8A8A8, 0xBCBCBC, 0xCCCCCC, 0xDCDCDC, 0xEEEEEE]);
    }
}
