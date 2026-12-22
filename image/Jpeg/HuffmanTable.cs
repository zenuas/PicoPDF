using System;

namespace Image.Jpeg;

public static class HuffmanTable
{
    public static (int Bit, uint HuffCode, byte HuffVal)[] Build(byte[] huffman_codes_of_length, byte[] huffcodes)
    {
        var bit_huffcodes = new (int Bit, uint HuffCode, byte HuffVal)[huffcodes.Length];
        Build(huffman_codes_of_length, huffcodes, bit_huffcodes);
        return bit_huffcodes;
    }

    public static void Build(byte[] huffman_codes_of_length, byte[] huffman_codes, Span<(int Bit, uint HuffCode, byte HuffVal)> huffcodes)
    {
        var huffcodes_i = 0;
        uint code = 0;

        for (var i = 0; i < huffman_codes_of_length.Length; i++)
        {
            code <<= 1;

            for (var j = 0; j < huffman_codes_of_length[i]; j++, huffcodes_i++)
            {
                huffcodes[huffcodes_i] = (i + 1, code++, huffman_codes[huffcodes_i]);
            }
        }
    }
}
