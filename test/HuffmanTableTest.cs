using Image.Jpeg;
using Xunit;

namespace PicoPDF.Test;

public class HuffmanTableTest
{
    [Fact]
    public void HuffmanTable_0_Test()
    {
        var huffman_codes_of_length = new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        var huffman_codes = new byte[] { };
        var result = HuffmanTable.Build(huffman_codes_of_length, huffman_codes);
        Assert.Equal(result.Length, 0);
    }

    [Fact]
    public void HuffmanTable_01_Test()
    {
        var huffman_codes_of_length = new byte[] { 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        var huffman_codes = new byte[] { 10 };
        var result = HuffmanTable.Build(huffman_codes_of_length, huffman_codes);
        Assert.Equal(result.Length, 1);

        Assert.Equal(result[0].Bit, 2);
        Assert.Equal(result[0].HuffCode, 0x00u);
        Assert.Equal(result[0].HuffVal, 10);
    }

    [Fact]
    public void HuffmanTable_02_Test()
    {
        var huffman_codes_of_length = new byte[] { 0, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        var huffman_codes = new byte[] { 10, 20 };
        var result = HuffmanTable.Build(huffman_codes_of_length, huffman_codes);
        Assert.Equal(result.Length, 2);

        Assert.Equal(result[0].Bit, 2);
        Assert.Equal(result[0].HuffCode, 0b0000_0000u);
        Assert.Equal(result[0].HuffVal, 10);

        Assert.Equal(result[1].Bit, 2);
        Assert.Equal(result[1].HuffCode, 0b0000_0001u);
        Assert.Equal(result[1].HuffVal, 20);
    }

    [Fact]
    public void HuffmanTable_03_Test()
    {
        var huffman_codes_of_length = new byte[] { 0, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        var huffman_codes = new byte[] { 10, 20, 30 };
        var result = HuffmanTable.Build(huffman_codes_of_length, huffman_codes);
        Assert.Equal(result.Length, 3);

        Assert.Equal(result[0].Bit, 2);
        Assert.Equal(result[0].HuffCode, 0b0000_0000u);
        Assert.Equal(result[0].HuffVal, 10);

        Assert.Equal(result[1].Bit, 2);
        Assert.Equal(result[1].HuffCode, 0b0000_0001u);
        Assert.Equal(result[1].HuffVal, 20);

        Assert.Equal(result[2].Bit, 2);
        Assert.Equal(result[2].HuffCode, 0b0000_0010u);
        Assert.Equal(result[2].HuffVal, 30);
    }

    [Fact]
    public void HuffmanTable_0301_Test()
    {
        var huffman_codes_of_length = new byte[] { 0, 3, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        var huffman_codes = new byte[] { 10, 20, 30, 40 };
        var result = HuffmanTable.Build(huffman_codes_of_length, huffman_codes);
        Assert.Equal(result.Length, 4);

        Assert.Equal(result[0].Bit, 2);
        Assert.Equal(result[0].HuffCode, 0b0000_0000u);
        Assert.Equal(result[0].HuffVal, 10);

        Assert.Equal(result[1].Bit, 2);
        Assert.Equal(result[1].HuffCode, 0b0000_0001u);
        Assert.Equal(result[1].HuffVal, 20);

        Assert.Equal(result[2].Bit, 2);
        Assert.Equal(result[2].HuffCode, 0b0000_0010u);
        Assert.Equal(result[2].HuffVal, 30);

        Assert.Equal(result[3].Bit, 4);
        Assert.Equal(result[3].HuffCode, 0b0000_1100u);
        Assert.Equal(result[3].HuffVal, 40);
    }

    [Fact]
    public void HuffmanTable_0231_Test()
    {
        var huffman_codes_of_length = new byte[] { 0, 2, 3, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        var huffman_codes = new byte[] { 10, 20, 30, 40, 50, 60 };
        var result = HuffmanTable.Build(huffman_codes_of_length, huffman_codes);
        Assert.Equal(result.Length, 6);

        Assert.Equal(result[0].Bit, 2);
        Assert.Equal(result[0].HuffCode, 0b0000_0000u);
        Assert.Equal(result[0].HuffVal, 10);

        Assert.Equal(result[1].Bit, 2);
        Assert.Equal(result[1].HuffCode, 0b0000_0001u);
        Assert.Equal(result[1].HuffVal, 20);

        Assert.Equal(result[2].Bit, 3);
        Assert.Equal(result[2].HuffCode, 0b0000_0100u);
        Assert.Equal(result[2].HuffVal, 30);

        Assert.Equal(result[3].Bit, 3);
        Assert.Equal(result[3].HuffCode, 0b0000_0101u);
        Assert.Equal(result[3].HuffVal, 40);

        Assert.Equal(result[4].Bit, 3);
        Assert.Equal(result[4].HuffCode, 0b0000_0110u);
        Assert.Equal(result[4].HuffVal, 50);

        Assert.Equal(result[5].Bit, 4);
        Assert.Equal(result[5].HuffCode, 0b0000_1110u);
        Assert.Equal(result[5].HuffVal, 60);
    }
}
