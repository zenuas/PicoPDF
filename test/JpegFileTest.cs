using Image;
using Image.Jpeg;
using Pdf.XObject.Image;
using System.IO;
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
    public void Mono8x8()
    {
        var image = ImageLoader.FromFile("../../../../test-case/jpeg-test/mono8x8.jpg");
        var jpeg = Assert.IsType<JpegImage>(image);
        Assert.Equal(jpeg.Width, 8);
        Assert.Equal(jpeg.Height, 8);
        Assert.Equal(jpeg.Precision, 8);
    }

    [Fact]
    public void Mono8x8_SOIbeforeFF()
    {
        using var stream = new FileStream("../../../../test-case/jpeg-test/mono8x8_SOIbeforeFillByte.jpg", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        var image = JpegImage.FromStream(stream);
        var jpeg = Assert.IsType<JpegImage>(image);
        Assert.Equal(jpeg.Width, 8);
        Assert.Equal(jpeg.Height, 8);
        Assert.Equal(jpeg.Precision, 8);
    }
}
