using Image;
using Xunit;

namespace PicoPDF.Test;

public class ColorTest
{
    [Fact]
    public void GrayscaleColor1Test()
    {
        var c = GrayscaleColor1.White;

        Assert.Equal(GrayscaleColor1.FromColor(c).Gray, 1);
        Assert.Equal(GrayscaleColor2.FromColor(c).Gray, 3);
        Assert.Equal(GrayscaleColor4.FromColor(c).Gray, 15);
        Assert.Equal(GrayscaleColor8.FromColor(c).Gray, 255);
        Assert.Equal(GrayscaleColor16.FromColor(c).Gray, 65535);

        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Gray, 255);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Alpha, 255);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Gray, 65535);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Alpha, 65535);

        Assert.Equal(RgbColor8.FromColor(c).R, 255);
        Assert.Equal(RgbColor8.FromColor(c).G, 255);
        Assert.Equal(RgbColor8.FromColor(c).B, 255);
        Assert.Equal(RgbaColor8.FromColor(c).R, 255);
        Assert.Equal(RgbaColor8.FromColor(c).G, 255);
        Assert.Equal(RgbaColor8.FromColor(c).B, 255);
        Assert.Equal(RgbaColor8.FromColor(c).A, 255);

        Assert.Equal(RgbColor16.FromColor(c).R, 65535);
        Assert.Equal(RgbColor16.FromColor(c).G, 65535);
        Assert.Equal(RgbColor16.FromColor(c).B, 65535);
        Assert.Equal(RgbaColor16.FromColor(c).R, 65535);
        Assert.Equal(RgbaColor16.FromColor(c).G, 65535);
        Assert.Equal(RgbaColor16.FromColor(c).B, 65535);
        Assert.Equal(RgbaColor16.FromColor(c).A, 65535);
    }

    [Fact]
    public void GrayscaleColor2Test()
    {
        var c = GrayscaleColor2.FromGray(2);

        Assert.Equal(GrayscaleColor1.FromColor(c).Gray, 1);
        Assert.Equal(GrayscaleColor2.FromColor(c).Gray, 2);
        Assert.Equal(GrayscaleColor4.FromColor(c).Gray, 10);
        Assert.Equal(GrayscaleColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleColor16.FromColor(c).Gray, 43690);

        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Alpha, 255);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Gray, 43690);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Alpha, 65535);

        Assert.Equal(RgbColor8.FromColor(c).R, 170);
        Assert.Equal(RgbColor8.FromColor(c).G, 170);
        Assert.Equal(RgbColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).R, 170);
        Assert.Equal(RgbaColor8.FromColor(c).G, 170);
        Assert.Equal(RgbaColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).A, 255);

        Assert.Equal(RgbColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).A, 65535);
    }

    [Fact]
    public void GrayscaleColor4Test()
    {
        var c = GrayscaleColor4.FromGray(10);

        Assert.Equal(GrayscaleColor1.FromColor(c).Gray, 1);
        Assert.Equal(GrayscaleColor2.FromColor(c).Gray, 2);
        Assert.Equal(GrayscaleColor4.FromColor(c).Gray, 10);
        Assert.Equal(GrayscaleColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleColor16.FromColor(c).Gray, 43690);

        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Alpha, 255);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Gray, 43690);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Alpha, 65535);

        Assert.Equal(RgbColor8.FromColor(c).R, 170);
        Assert.Equal(RgbColor8.FromColor(c).G, 170);
        Assert.Equal(RgbColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).R, 170);
        Assert.Equal(RgbaColor8.FromColor(c).G, 170);
        Assert.Equal(RgbaColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).A, 255);

        Assert.Equal(RgbColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).A, 65535);
    }

    [Fact]
    public void GrayscaleColor8Test()
    {
        var c = GrayscaleColor8.FromGray(170);

        Assert.Equal(GrayscaleColor1.FromColor(c).Gray, 1);
        Assert.Equal(GrayscaleColor2.FromColor(c).Gray, 2);
        Assert.Equal(GrayscaleColor4.FromColor(c).Gray, 10);
        Assert.Equal(GrayscaleColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleColor16.FromColor(c).Gray, 43690);

        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Alpha, 255);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Gray, 43690);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Alpha, 65535);

        Assert.Equal(RgbColor8.FromColor(c).R, 170);
        Assert.Equal(RgbColor8.FromColor(c).G, 170);
        Assert.Equal(RgbColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).R, 170);
        Assert.Equal(RgbaColor8.FromColor(c).G, 170);
        Assert.Equal(RgbaColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).A, 255);

        Assert.Equal(RgbColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).A, 65535);
    }

    [Fact]
    public void GrayscaleColor16Test()
    {
        var c = GrayscaleColor16.FromGray(43690);

        Assert.Equal(GrayscaleColor1.FromColor(c).Gray, 1);
        Assert.Equal(GrayscaleColor2.FromColor(c).Gray, 2);
        Assert.Equal(GrayscaleColor4.FromColor(c).Gray, 10);
        Assert.Equal(GrayscaleColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleColor16.FromColor(c).Gray, 43690);

        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Alpha, 255);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Gray, 43690);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Alpha, 65535);

        Assert.Equal(RgbColor8.FromColor(c).R, 170);
        Assert.Equal(RgbColor8.FromColor(c).G, 170);
        Assert.Equal(RgbColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).R, 170);
        Assert.Equal(RgbaColor8.FromColor(c).G, 170);
        Assert.Equal(RgbaColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).A, 255);

        Assert.Equal(RgbColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).A, 65535);
    }

    [Fact]
    public void GrayscaleAlphaColor8Test()
    {
        var c = GrayscaleAlphaColor8.FromAGray(170, 170);

        Assert.Equal(GrayscaleColor1.FromColor(c).Gray, 1);
        Assert.Equal(GrayscaleColor2.FromColor(c).Gray, 2);
        Assert.Equal(GrayscaleColor4.FromColor(c).Gray, 10);
        Assert.Equal(GrayscaleColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleColor16.FromColor(c).Gray, 43690);

        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Alpha, 170);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Gray, 43690);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Alpha, 43690);

        Assert.Equal(RgbColor8.FromColor(c).R, 170);
        Assert.Equal(RgbColor8.FromColor(c).G, 170);
        Assert.Equal(RgbColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).R, 170);
        Assert.Equal(RgbaColor8.FromColor(c).G, 170);
        Assert.Equal(RgbaColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).A, 170);

        Assert.Equal(RgbColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).A, 43690);
    }

    [Fact]
    public void GrayscaleAlphaColor16Test()
    {
        var c = GrayscaleAlphaColor16.FromAGray(43690, 43690);

        Assert.Equal(GrayscaleColor1.FromColor(c).Gray, 1);
        Assert.Equal(GrayscaleColor2.FromColor(c).Gray, 2);
        Assert.Equal(GrayscaleColor4.FromColor(c).Gray, 10);
        Assert.Equal(GrayscaleColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleColor16.FromColor(c).Gray, 43690);

        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Alpha, 170);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Gray, 43690);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Alpha, 43690);

        Assert.Equal(RgbColor8.FromColor(c).R, 170);
        Assert.Equal(RgbColor8.FromColor(c).G, 170);
        Assert.Equal(RgbColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).R, 170);
        Assert.Equal(RgbaColor8.FromColor(c).G, 170);
        Assert.Equal(RgbaColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).A, 170);

        Assert.Equal(RgbColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).A, 43690);
    }

    [Fact]
    public void RgbColor8Test()
    {
        var c = RgbColor8.FromRgb(170, 170, 170);

        Assert.Equal(GrayscaleColor1.FromColor(c).Gray, 1);
        Assert.Equal(GrayscaleColor2.FromColor(c).Gray, 2);
        Assert.Equal(GrayscaleColor4.FromColor(c).Gray, 10);
        Assert.Equal(GrayscaleColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleColor16.FromColor(c).Gray, 43690);

        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Alpha, 255);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Gray, 43690);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Alpha, 65535);

        Assert.Equal(RgbColor8.FromColor(c).R, 170);
        Assert.Equal(RgbColor8.FromColor(c).G, 170);
        Assert.Equal(RgbColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).R, 170);
        Assert.Equal(RgbaColor8.FromColor(c).G, 170);
        Assert.Equal(RgbaColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).A, 255);

        Assert.Equal(RgbColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).A, 65535);
    }

    [Fact]
    public void RgbaColor8Test()
    {
        var c = RgbaColor8.FromArgb(170, 170, 170, 170);

        Assert.Equal(GrayscaleColor1.FromColor(c).Gray, 1);
        Assert.Equal(GrayscaleColor2.FromColor(c).Gray, 2);
        Assert.Equal(GrayscaleColor4.FromColor(c).Gray, 10);
        Assert.Equal(GrayscaleColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleColor16.FromColor(c).Gray, 43690);

        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Alpha, 170);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Gray, 43690);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Alpha, 43690);

        Assert.Equal(RgbColor8.FromColor(c).R, 170);
        Assert.Equal(RgbColor8.FromColor(c).G, 170);
        Assert.Equal(RgbColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).R, 170);
        Assert.Equal(RgbaColor8.FromColor(c).G, 170);
        Assert.Equal(RgbaColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).A, 170);

        Assert.Equal(RgbColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).A, 43690);
    }

    [Fact]
    public void RgbColor16Test()
    {
        var c = RgbColor16.FromRgb(43690, 43690, 43690);

        Assert.Equal(GrayscaleColor1.FromColor(c).Gray, 1);
        Assert.Equal(GrayscaleColor2.FromColor(c).Gray, 2);
        Assert.Equal(GrayscaleColor4.FromColor(c).Gray, 10);
        Assert.Equal(GrayscaleColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleColor16.FromColor(c).Gray, 43690);

        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Alpha, 255);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Gray, 43690);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Alpha, 65535);

        Assert.Equal(RgbColor8.FromColor(c).R, 170);
        Assert.Equal(RgbColor8.FromColor(c).G, 170);
        Assert.Equal(RgbColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).R, 170);
        Assert.Equal(RgbaColor8.FromColor(c).G, 170);
        Assert.Equal(RgbaColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).A, 255);

        Assert.Equal(RgbColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).A, 65535);
    }

    [Fact]
    public void RgbaColor16Test()
    {
        var c = RgbaColor16.FromArgb(43690, 43690, 43690, 43690);

        Assert.Equal(GrayscaleColor1.FromColor(c).Gray, 1);
        Assert.Equal(GrayscaleColor2.FromColor(c).Gray, 2);
        Assert.Equal(GrayscaleColor4.FromColor(c).Gray, 10);
        Assert.Equal(GrayscaleColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleColor16.FromColor(c).Gray, 43690);

        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Gray, 170);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(c).Alpha, 170);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Gray, 43690);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(c).Alpha, 43690);

        Assert.Equal(RgbColor8.FromColor(c).R, 170);
        Assert.Equal(RgbColor8.FromColor(c).G, 170);
        Assert.Equal(RgbColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).R, 170);
        Assert.Equal(RgbaColor8.FromColor(c).G, 170);
        Assert.Equal(RgbaColor8.FromColor(c).B, 170);
        Assert.Equal(RgbaColor8.FromColor(c).A, 170);

        Assert.Equal(RgbColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).R, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).G, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).B, 43690);
        Assert.Equal(RgbaColor16.FromColor(c).A, 43690);
    }
}
