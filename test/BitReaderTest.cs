using Image.Jpeg;
using System.IO;
using Xunit;

namespace PicoPDF.Test;

public class BitReaderTest
{
    [Fact]
    public void None()
    {
        var reader = new BitReader() { Stream = new MemoryStream() };
        _ = Assert.Throws<EndOfStreamException>(() => reader.Read());
    }

    [Fact]
    public void Read1()
    {
        using var stream = new MemoryStream([0b_1010_1100]);
        var reader = new BitReader() { Stream = stream };
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 0);
        _ = Assert.Throws<EndOfStreamException>(() => reader.Read());
    }

    [Fact]
    public void Read2()
    {
        using var stream = new MemoryStream([0b_1010_1100, 0b_0101_0011]);
        var reader = new BitReader() { Stream = stream };
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 0);

        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 1);
        _ = Assert.Throws<EndOfStreamException>(() => reader.Read());
    }

    [Fact]
    public void Read1FF00()
    {
        using var stream = new MemoryStream([0b_1010_1100, 0xFF, 0x00]);
        var reader = new BitReader() { Stream = stream };
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 0);

        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 1);
        _ = Assert.Throws<EndOfStreamException>(() => reader.Read());
    }

    [Fact]
    public void Read1RST0()
    {
        using var stream = new MemoryStream([0b_1010_1100, 0xFF, 0xD0]);
        var reader = new BitReader() { Stream = stream };
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 0);

        Assert.Equal(reader.Read(), 0xFFD0);
        _ = Assert.Throws<EndOfStreamException>(() => reader.Read());
    }

    [Fact]
    public void Read1EOI()
    {
        using var stream = new MemoryStream([0b_1010_1100, 0xFF, 0xD9]);
        var reader = new BitReader() { Stream = stream };
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 1);
        Assert.Equal(reader.Read(), 0);
        Assert.Equal(reader.Read(), 0);

        Assert.Equal(reader.Read(), -1);
        Assert.Equal(reader.Read(), -1);
    }

    [Fact]
    public void ReadBits1()
    {
        using var stream = new MemoryStream([0b_1010_1100]);
        var reader = new BitReader() { Stream = stream };
        Assert.Equal(reader.ReadBits(1), 0b_1);
        Assert.Equal(reader.ReadBits(2), 0b_01);
        Assert.Equal(reader.ReadBits(4), 0b_0110);
        Assert.Equal(reader.ReadBits(1), 0b_0);

        _ = Assert.Throws<EndOfStreamException>(() => reader.ReadBits(1));
        _ = Assert.Throws<EndOfStreamException>(() => reader.Read());
    }

    [Fact]
    public void ReadBits2()
    {
        using var stream = new MemoryStream([0b_1010_1100, 0b_0101_0011]);
        var reader = new BitReader() { Stream = stream };
        Assert.Equal(reader.ReadBits(1), 0b_1);
        Assert.Equal(reader.ReadBits(2), 0b_01);
        Assert.Equal(reader.ReadBits(4), 0b_0110);
        Assert.Equal(reader.ReadBits(5), 0b_0_0101);
        Assert.Equal(reader.ReadBits(4), 0b_0011);

        _ = Assert.Throws<EndOfStreamException>(() => reader.ReadBits(1));
        _ = Assert.Throws<EndOfStreamException>(() => reader.Read());
    }

    [Fact]
    public void ReadBits2Over()
    {
        using var stream = new MemoryStream([0b_1010_1100, 0b_0101_0011]);
        var reader = new BitReader() { Stream = stream };
        Assert.Equal(reader.ReadBits(1), 0b_1);
        Assert.Equal(reader.ReadBits(2), 0b_01);
        Assert.Equal(reader.ReadBits(4), 0b_0110);
        Assert.Equal(reader.ReadBits(5), 0b_0_0101);

        _ = Assert.Throws<EndOfStreamException>(() => reader.ReadBits(6));
        _ = Assert.Throws<EndOfStreamException>(() => reader.Read());
    }
}
