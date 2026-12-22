using Image;
using Image.Jpeg;
using Pdf.XObject.Image;
using Xunit;

namespace PicoPDF.Test;

public class JpegFileTest
{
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
    public void Mono8x8_8bpp()
    {
        var image = ImageLoader.FromFile("../../../../test-case/jpeg-test/mono8x8_8bpp.jpg");
        var jpeg = Assert.IsType<JpegImage>(image);
        Assert.Equal(jpeg.Width, 8);
        Assert.Equal(jpeg.Height, 8);
        Assert.Equal(jpeg.Precision, 8);
    }

    [Fact]
    public void Mono8x8_24bpp()
    {
        var image = ImageLoader.FromFile("../../../../test-case/jpeg-test/mono8x8_24bpp.jpg");
        var jpeg = Assert.IsType<JpegImage>(image);
        Assert.Equal(jpeg.Width, 8);
        Assert.Equal(jpeg.Height, 8);
        Assert.Equal(jpeg.Precision, 8);
    }

    [Fact]
    public void Mono8x8_24bpp_SOIbeforeFF()
    {
        var image = ImageLoader.FromFile("../../../../test-case/jpeg-test/mono8x8_24bpp_SOIbeforeFillByte.jpg");
        var jpeg = Assert.IsType<JpegImage>(image);
        Assert.Equal(jpeg.Width, 8);
        Assert.Equal(jpeg.Height, 8);
        Assert.Equal(jpeg.Precision, 8);
    }

    [Fact]
    public void Gray8x8_8bpp()
    {
        var image = ImageLoader.FromFile("../../../../test-case/jpeg-test/gray8x8_8bpp.jpg");
        var jpeg = Assert.IsType<JpegImage>(image);
        Assert.Equal(jpeg.Width, 8);
        Assert.Equal(jpeg.Height, 8);
        Assert.Equal(jpeg.Precision, 8);
    }
}
