using Image.ColorType;
using System.Drawing;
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

        Assert.Equal(GrayscaleColor1.FromGray(1).Gray, 1);
        Assert.Equal(GrayscaleColor1.FromGray(2).Gray, 0);
        Assert.Equal(GrayscaleColor1.FromGray(3).Gray, 1);
        Assert.Equal(GrayscaleColor1.FromGray(4).Gray, 0);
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

        Assert.Equal(GrayscaleColor2.FromGray(2).Gray, 2);
        Assert.Equal(GrayscaleColor2.FromGray(3).Gray, 3);
        Assert.Equal(GrayscaleColor2.FromGray(4).Gray, 0);
        Assert.Equal(GrayscaleColor2.FromGray(5).Gray, 1);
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

        Assert.Equal(GrayscaleColor4.FromGray(14).Gray, 14);
        Assert.Equal(GrayscaleColor4.FromGray(15).Gray, 15);
        Assert.Equal(GrayscaleColor4.FromGray(16).Gray, 0);
        Assert.Equal(GrayscaleColor4.FromGray(17).Gray, 1);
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

        Assert.Equal(GrayscaleColor8.FromGray(254).Gray, 254);
        Assert.Equal(GrayscaleColor8.FromGray(255).Gray, 255);
        Assert.Equal(GrayscaleColor8.FromGray(256).Gray, 0);
        Assert.Equal(GrayscaleColor8.FromGray(257).Gray, 1);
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

        Assert.Equal(GrayscaleColor16.FromGray(65534).Gray, 65534);
        Assert.Equal(GrayscaleColor16.FromGray(65535).Gray, 65535);
        Assert.Equal(GrayscaleColor16.FromGray(65536).Gray, 0);
        Assert.Equal(GrayscaleColor16.FromGray(65537).Gray, 1);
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

        Assert.Equal(GrayscaleAlphaColor8.FromAGray(0, 254).Gray, 254);
        Assert.Equal(GrayscaleAlphaColor8.FromAGray(0, 255).Gray, 255);
        Assert.Equal(GrayscaleAlphaColor8.FromAGray(0, 256).Gray, 0);
        Assert.Equal(GrayscaleAlphaColor8.FromAGray(0, 257).Gray, 1);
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

        Assert.Equal(GrayscaleAlphaColor16.FromAGray(0, 65534).Gray, 65534);
        Assert.Equal(GrayscaleAlphaColor16.FromAGray(0, 65535).Gray, 65535);
        Assert.Equal(GrayscaleAlphaColor16.FromAGray(0, 65536).Gray, 0);
        Assert.Equal(GrayscaleAlphaColor16.FromAGray(0, 65537).Gray, 1);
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

        Assert.Equal(RgbColor8.FromRgb(0, 0, 254).B, 254);
        Assert.Equal(RgbColor8.FromRgb(0, 0, 255).B, 255);
        Assert.Equal(RgbColor8.FromRgb(0, 0, 256).B, 0);
        Assert.Equal(RgbColor8.FromRgb(0, 0, 257).B, 1);

        var r = RgbColor8.FromRgb(128, 0, 0);
        Assert.Equal(GrayscaleColor8.FromColor(r).Gray, 27);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(r).Gray, 27);
        Assert.Equal(GrayscaleColor16.FromColor(r).Gray, 6939);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(r).Gray, 6939);

        var g = RgbColor8.FromRgb(0, 128, 0);
        Assert.Equal(GrayscaleColor8.FromColor(g).Gray, 92);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(g).Gray, 92);
        Assert.Equal(GrayscaleColor16.FromColor(g).Gray, 23644);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(g).Gray, 23644);

        var b = RgbColor8.FromRgb(0, 0, 128);
        Assert.Equal(GrayscaleColor8.FromColor(b).Gray, 9);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(b).Gray, 9);
        Assert.Equal(GrayscaleColor16.FromColor(b).Gray, 2313);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(b).Gray, 2313);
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

        Assert.Equal(RgbaColor8.FromArgb(254, 0, 0, 0).A, 254);
        Assert.Equal(RgbaColor8.FromArgb(255, 0, 0, 0).A, 255);
        Assert.Equal(RgbaColor8.FromArgb(256, 0, 0, 0).A, 0);
        Assert.Equal(RgbaColor8.FromArgb(257, 0, 0, 0).A, 1);

        var r = RgbaColor8.FromRgb(128, 0, 0);
        Assert.Equal(GrayscaleColor8.FromColor(r).Gray, 27);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(r).Gray, 27);
        Assert.Equal(GrayscaleColor16.FromColor(r).Gray, 6939);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(r).Gray, 6939);

        var g = RgbaColor8.FromRgb(0, 128, 0);
        Assert.Equal(GrayscaleColor8.FromColor(g).Gray, 92);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(g).Gray, 92);
        Assert.Equal(GrayscaleColor16.FromColor(g).Gray, 23644);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(g).Gray, 23644);

        var b = RgbaColor8.FromRgb(0, 0, 128);
        Assert.Equal(GrayscaleColor8.FromColor(b).Gray, 9);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(b).Gray, 9);
        Assert.Equal(GrayscaleColor16.FromColor(b).Gray, 2313);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(b).Gray, 2313);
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

        Assert.Equal(RgbColor16.FromRgb(0, 0, 65534).B, 65534);
        Assert.Equal(RgbColor16.FromRgb(0, 0, 65535).B, 65535);
        Assert.Equal(RgbColor16.FromRgb(0, 0, 65536).B, 0);
        Assert.Equal(RgbColor16.FromRgb(0, 0, 65537).B, 1);

        var r = RgbColor16.FromRgb(32768, 0, 0);
        Assert.Equal(GrayscaleColor8.FromColor(r).Gray, 27);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(r).Gray, 27);
        Assert.Equal(GrayscaleColor16.FromColor(r).Gray, 6966);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(r).Gray, 6966);

        var g = RgbColor16.FromRgb(0, 32768, 0);
        Assert.Equal(GrayscaleColor8.FromColor(g).Gray, 91);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(g).Gray, 91);
        Assert.Equal(GrayscaleColor16.FromColor(g).Gray, 23436);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(g).Gray, 23436);

        var b = RgbColor16.FromRgb(0, 0, 32768);
        Assert.Equal(GrayscaleColor8.FromColor(b).Gray, 9);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(b).Gray, 9);
        Assert.Equal(GrayscaleColor16.FromColor(b).Gray, 2366);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(b).Gray, 2366);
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

        Assert.Equal(RgbaColor16.FromArgb(65534, 0, 0, 0).A, 65534);
        Assert.Equal(RgbaColor16.FromArgb(65535, 0, 0, 0).A, 65535);
        Assert.Equal(RgbaColor16.FromArgb(65536, 0, 0, 0).A, 0);
        Assert.Equal(RgbaColor16.FromArgb(65537, 0, 0, 0).A, 1);

        var r = RgbaColor16.FromArgb(32768, 32768, 0, 0);
        Assert.Equal(GrayscaleColor8.FromColor(r).Gray, 27);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(r).Gray, 27);
        Assert.Equal(GrayscaleColor16.FromColor(r).Gray, 6966);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(r).Gray, 6966);

        var g = RgbaColor16.FromArgb(32768, 0, 32768, 0);
        Assert.Equal(GrayscaleColor8.FromColor(g).Gray, 91);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(g).Gray, 91);
        Assert.Equal(GrayscaleColor16.FromColor(g).Gray, 23436);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(g).Gray, 23436);

        var b = RgbaColor16.FromArgb(32768, 0, 0, 32768);
        Assert.Equal(GrayscaleColor8.FromColor(b).Gray, 9);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(b).Gray, 9);
        Assert.Equal(GrayscaleColor16.FromColor(b).Gray, 2366);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(b).Gray, 2366);
    }

    [Fact]
    public void SystemDrawingColorTest()
    {
        var c = Color.FromArgb(170, 170, 170, 170);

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

        Assert.Equal(RgbaColor8.FromArgb(254, 0, 0, 0).A, 254);
        Assert.Equal(RgbaColor8.FromArgb(255, 0, 0, 0).A, 255);
        Assert.Equal(RgbaColor8.FromArgb(256, 0, 0, 0).A, 0);
        Assert.Equal(RgbaColor8.FromArgb(257, 0, 0, 0).A, 1);

        var r = Color.FromArgb(128, 128, 0, 0);
        Assert.Equal(GrayscaleColor8.FromColor(r).Gray, 27);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(r).Gray, 27);
        Assert.Equal(GrayscaleColor16.FromColor(r).Gray, 6939);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(r).Gray, 6939);

        var g = Color.FromArgb(128, 0, 128, 0);
        Assert.Equal(GrayscaleColor8.FromColor(g).Gray, 92);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(g).Gray, 92);
        Assert.Equal(GrayscaleColor16.FromColor(g).Gray, 23644);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(g).Gray, 23644);

        var b = Color.FromArgb(128, 0, 0, 128);
        Assert.Equal(GrayscaleColor8.FromColor(b).Gray, 9);
        Assert.Equal(GrayscaleAlphaColor8.FromColor(b).Gray, 9);
        Assert.Equal(GrayscaleColor16.FromColor(b).Gray, 2313);
        Assert.Equal(GrayscaleAlphaColor16.FromColor(b).Gray, 2313);
    }
}
