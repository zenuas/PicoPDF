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
    [Fact]
    public void Load_gray17x17_8bpp()
    {
        var image = ImageLoader.FromFile($"{TestDirectory}/gray17x17_8bpp.jpg");
        var jpeg = Assert.IsType<JpegImage>(image);
        Assert.Equal(jpeg.Width, 17);
        Assert.Equal(jpeg.Height, 17);
        Assert.Equal(jpeg.Precision, 8);
        Assert.Equal(jpeg.Canvas.Length, 17);

        //                                          pos  | 0       | 1       | 2       | 3       | 4       | 5       | 6       | 7       | 8       | 9       | 10      | 11      | 12      | 13      | 14      | 15      | 16      |
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[0]), [0x010101, 0x080808, 0x111111, 0x191919, 0x1F1F1F, 0x272727, 0x313131, 0x383838, 0x404040, 0x474747, 0x515151, 0x595959, 0x5F5F5F, 0x676767, 0x717171, 0x787878, 0x808080]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[1]), [0x080808, 0x0F0F0F, 0x181818, 0x202020, 0x272727, 0x2E2E2E, 0x383838, 0x3F3F3F, 0x474747, 0x4F4F4F, 0x585858, 0x606060, 0x666666, 0x6E6E6E, 0x787878, 0x7F7F7F, 0x868686]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[2]), [0x111111, 0x181818, 0x222222, 0x2A2A2A, 0x303030, 0x383838, 0x414141, 0x484848, 0x515151, 0x585858, 0x626262, 0x696969, 0x707070, 0x787878, 0x818181, 0x888888, 0x8F8F8F]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[3]), [0x191919, 0x202020, 0x2A2A2A, 0x323232, 0x383838, 0x404040, 0x494949, 0x505050, 0x595959, 0x606060, 0x696969, 0x717171, 0x787878, 0x808080, 0x898989, 0x909090, 0x979797]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[4]), [0x202020, 0x272727, 0x303030, 0x383838, 0x3E3E3E, 0x464646, 0x505050, 0x575757, 0x5F5F5F, 0x666666, 0x707070, 0x787878, 0x7E7E7E, 0x868686, 0x909090, 0x979797, 0x9F9F9F]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[5]), [0x282828, 0x2F2F2F, 0x383838, 0x404040, 0x464646, 0x4E4E4E, 0x585858, 0x5F5F5F, 0x676767, 0x6E6E6E, 0x787878, 0x808080, 0x868686, 0x8E8E8E, 0x979797, 0x9E9E9E, 0xA7A7A7]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[6]), [0x313131, 0x383838, 0x424242, 0x494949, 0x505050, 0x585858, 0x616161, 0x686868, 0x717171, 0x787878, 0x818181, 0x898989, 0x909090, 0x979797, 0xA1A1A1, 0xA8A8A8, 0xB0B0B0]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[7]), [0x383838, 0x3F3F3F, 0x494949, 0x515151, 0x575757, 0x5F5F5F, 0x686868, 0x6F6F6F, 0x787878, 0x7F7F7F, 0x898989, 0x909090, 0x979797, 0x9F9F9F, 0xA8A8A8, 0xAFAFAF, 0xB6B6B6]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[8]), [0x404040, 0x474747, 0x515151, 0x595959, 0x5F5F5F, 0x676767, 0x717171, 0x787878, 0x7F7F7F, 0x868686, 0x909090, 0x989898, 0x9E9E9E, 0xA6A6A6, 0xB0B0B0, 0xB7B7B7, 0xBFBFBF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[9]), [0x474747, 0x4F4F4F, 0x585858, 0x606060, 0x666666, 0x6E6E6E, 0x787878, 0x7F7F7F, 0x868686, 0x8E8E8E, 0x979797, 0x9F9F9F, 0xA5A5A5, 0xADADAD, 0xB7B7B7, 0xBEBEBE, 0xC6C6C6]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[10]), [0x515151, 0x585858, 0x626262, 0x696969, 0x707070, 0x787878, 0x818181, 0x888888, 0x909090, 0x979797, 0xA1A1A1, 0xA8A8A8, 0xAFAFAF, 0xB7B7B7, 0xC0C0C0, 0xC7C7C7, 0xD0D0D0]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[11]), [0x595959, 0x606060, 0x696969, 0x717171, 0x787878, 0x808080, 0x898989, 0x909090, 0x989898, 0x9F9F9F, 0xA8A8A8, 0xB0B0B0, 0xB7B7B7, 0xBFBFBF, 0xC8C8C8, 0xCFCFCF, 0xD8D8D8]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[12]), [0x5F5F5F, 0x666666, 0x707070, 0x787878, 0x7E7E7E, 0x868686, 0x909090, 0x979797, 0x9E9E9E, 0xA5A5A5, 0xAFAFAF, 0xB7B7B7, 0xBDBDBD, 0xC5C5C5, 0xCFCFCF, 0xD6D6D6, 0xDEDEDE]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[13]), [0x676767, 0x6E6E6E, 0x787878, 0x808080, 0x868686, 0x8E8E8E, 0x979797, 0x9E9E9E, 0xA6A6A6, 0xADADAD, 0xB7B7B7, 0xBFBFBF, 0xC5C5C5, 0xCDCDCD, 0xD6D6D6, 0xDDDDDD, 0xE6E6E6]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[14]), [0x717171, 0x787878, 0x818181, 0x898989, 0x909090, 0x979797, 0xA1A1A1, 0xA8A8A8, 0xB0B0B0, 0xB7B7B7, 0xC0C0C0, 0xC8C8C8, 0xCFCFCF, 0xD6D6D6, 0xE0E0E0, 0xE7E7E7, 0xEFEFEF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[15]), [0x787878, 0x7F7F7F, 0x898989, 0x909090, 0x979797, 0x9F9F9F, 0xA8A8A8, 0xAFAFAF, 0xB7B7B7, 0xBEBEBE, 0xC8C8C8, 0xCFCFCF, 0xD6D6D6, 0xDEDEDE, 0xE7E7E7, 0xEEEEEE, 0xF7F7F7]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[16]), [0x808080, 0x868686, 0x8F8F8F, 0x979797, 0x9F9F9F, 0xA7A7A7, 0xB0B0B0, 0xB6B6B6, 0xBFBFBF, 0xC6C6C6, 0xD0D0D0, 0xD8D8D8, 0xDEDEDE, 0xE6E6E6, 0xEFEFEF, 0xF6F6F6, 0xFFFFFF]);
    }

    [Fact]
    public void Load_gray17x17_24bpp()
    {
        var image = ImageLoader.FromFile($"{TestDirectory}/gray17x17_24bpp.jpg");
        var jpeg = Assert.IsType<JpegImage>(image);
        Assert.Equal(jpeg.Width, 17);
        Assert.Equal(jpeg.Height, 17);
        Assert.Equal(jpeg.Precision, 8);
        Assert.Equal(jpeg.Canvas.Length, 17);

        //                                          pos  | 0       | 1       | 2       | 3       | 4       | 5       | 6       | 7       | 8       | 9       | 10      | 11      | 12      | 13      | 14      | 15      | 16      |
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[0]), [0x010101, 0x080808, 0x111111, 0x191919, 0x1F1F1F, 0x272727, 0x313131, 0x383838, 0x404040, 0x474747, 0x515151, 0x595959, 0x5F5F5F, 0x676767, 0x717171, 0x787878, 0x808080]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[1]), [0x080808, 0x0F0F0F, 0x181818, 0x202020, 0x272727, 0x2E2E2E, 0x383838, 0x3F3F3F, 0x474747, 0x4F4F4F, 0x585858, 0x606060, 0x666666, 0x6E6E6E, 0x787878, 0x7F7F7F, 0x868686]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[2]), [0x111111, 0x181818, 0x222222, 0x2A2A2A, 0x303030, 0x383838, 0x414141, 0x484848, 0x515151, 0x585858, 0x626262, 0x696969, 0x707070, 0x787878, 0x818181, 0x888888, 0x8F8F8F]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[3]), [0x191919, 0x202020, 0x2A2A2A, 0x323232, 0x383838, 0x404040, 0x494949, 0x505050, 0x595959, 0x606060, 0x696969, 0x717171, 0x787878, 0x808080, 0x898989, 0x909090, 0x979797]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[4]), [0x202020, 0x272727, 0x303030, 0x383838, 0x3E3E3E, 0x464646, 0x505050, 0x575757, 0x5F5F5F, 0x666666, 0x707070, 0x787878, 0x7E7E7E, 0x868686, 0x909090, 0x979797, 0x9F9F9F]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[5]), [0x282828, 0x2F2F2F, 0x383838, 0x404040, 0x464646, 0x4E4E4E, 0x585858, 0x5F5F5F, 0x676767, 0x6E6E6E, 0x787878, 0x808080, 0x868686, 0x8E8E8E, 0x979797, 0x9E9E9E, 0xA7A7A7]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[6]), [0x313131, 0x383838, 0x424242, 0x494949, 0x505050, 0x585858, 0x616161, 0x686868, 0x717171, 0x787878, 0x818181, 0x898989, 0x909090, 0x979797, 0xA1A1A1, 0xA8A8A8, 0xB0B0B0]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[7]), [0x383838, 0x3F3F3F, 0x494949, 0x515151, 0x575757, 0x5F5F5F, 0x686868, 0x6F6F6F, 0x787878, 0x7F7F7F, 0x898989, 0x909090, 0x979797, 0x9F9F9F, 0xA8A8A8, 0xAFAFAF, 0xB6B6B6]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[8]), [0x404040, 0x474747, 0x515151, 0x595959, 0x5F5F5F, 0x676767, 0x717171, 0x787878, 0x7F7F7F, 0x868686, 0x909090, 0x989898, 0x9E9E9E, 0xA6A6A6, 0xB0B0B0, 0xB7B7B7, 0xBFBFBF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[9]), [0x474747, 0x4F4F4F, 0x585858, 0x606060, 0x666666, 0x6E6E6E, 0x787878, 0x7F7F7F, 0x868686, 0x8E8E8E, 0x979797, 0x9F9F9F, 0xA5A5A5, 0xADADAD, 0xB7B7B7, 0xBEBEBE, 0xC6C6C6]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[10]), [0x515151, 0x585858, 0x626262, 0x696969, 0x707070, 0x787878, 0x818181, 0x888888, 0x909090, 0x979797, 0xA1A1A1, 0xA8A8A8, 0xAFAFAF, 0xB7B7B7, 0xC0C0C0, 0xC7C7C7, 0xD0D0D0]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[11]), [0x595959, 0x606060, 0x696969, 0x717171, 0x787878, 0x808080, 0x898989, 0x909090, 0x989898, 0x9F9F9F, 0xA8A8A8, 0xB0B0B0, 0xB7B7B7, 0xBFBFBF, 0xC8C8C8, 0xCFCFCF, 0xD8D8D8]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[12]), [0x5F5F5F, 0x666666, 0x707070, 0x787878, 0x7E7E7E, 0x868686, 0x909090, 0x979797, 0x9E9E9E, 0xA5A5A5, 0xAFAFAF, 0xB7B7B7, 0xBDBDBD, 0xC5C5C5, 0xCFCFCF, 0xD6D6D6, 0xDEDEDE]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[13]), [0x676767, 0x6E6E6E, 0x787878, 0x808080, 0x868686, 0x8E8E8E, 0x979797, 0x9E9E9E, 0xA6A6A6, 0xADADAD, 0xB7B7B7, 0xBFBFBF, 0xC5C5C5, 0xCDCDCD, 0xD6D6D6, 0xDDDDDD, 0xE6E6E6]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[14]), [0x717171, 0x787878, 0x818181, 0x898989, 0x909090, 0x979797, 0xA1A1A1, 0xA8A8A8, 0xB0B0B0, 0xB7B7B7, 0xC0C0C0, 0xC8C8C8, 0xCFCFCF, 0xD6D6D6, 0xE0E0E0, 0xE7E7E7, 0xEFEFEF]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[15]), [0x787878, 0x7F7F7F, 0x898989, 0x909090, 0x979797, 0x9F9F9F, 0xA8A8A8, 0xAFAFAF, 0xB7B7B7, 0xBEBEBE, 0xC8C8C8, 0xCFCFCF, 0xD6D6D6, 0xDEDEDE, 0xE7E7E7, 0xEEEEEE, 0xF7F7F7]);
        Assert.Equal<int[]>(ColorsToInts(jpeg.Canvas[16]), [0x808080, 0x868686, 0x8F8F8F, 0x979797, 0x9F9F9F, 0xA7A7A7, 0xB0B0B0, 0xB6B6B6, 0xBFBFBF, 0xC6C6C6, 0xD0D0D0, 0xD8D8D8, 0xDEDEDE, 0xE6E6E6, 0xEFEFEF, 0xF6F6F6, 0xFFFFFF]);
    }
}
