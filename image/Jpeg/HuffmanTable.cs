using System;
using System.IO;

namespace Image.Jpeg;

public static class HuffmanTable
{
    public static (int Bit, uint HuffCode, byte HuffVal)[] Build(ReadOnlySpan<byte> huffman_codes_of_length, ReadOnlySpan<byte> huffman_vals)
    {
        var huffman_codes = new (int Bit, uint HuffCode, byte HuffVal)[huffman_vals.Length];
        Build(huffman_codes_of_length, huffman_vals, huffman_codes);
        return huffman_codes;
    }

    public static void Build(ReadOnlySpan<byte> huffman_codes_of_length, ReadOnlySpan<byte> huffman_vals, Span<(int Bit, uint HuffCode, byte HuffVal)> huffman_codes)
    {
        if (huffman_codes_of_length.Length != 16) throw new ArgumentException($"The {nameof(huffman_codes_of_length)}.Length must be 16.", nameof(huffman_codes_of_length));
        if (huffman_vals.Length != huffman_codes.Length) throw new ArgumentException($"The {nameof(huffman_vals)}.Length and {nameof(huffman_codes)}.Length do not match.");

        var huffman_codes_i = 0;
        uint code = 0;

        // The symbol values are placed in the list in order of increasing code length.
        // Code lengths greater than 16 bits are not allowed.
        for (var i = 0; i < huffman_codes_of_length.Length; i++)
        {
            code <<= 1;
            var max_code = (1u << (i + 1)) - 1;

            for (var j = 0; j < huffman_codes_of_length[i]; j++, huffman_codes_i++)
            {
                // The codes shall be generated such that the all-1-bits code word of any length is reserved as a prefix for longer code words.
                if (code == max_code) throw new InvalidDataException("The all-1 Huffman code is reserved.");
                huffman_codes[huffman_codes_i] = (i + 1, code++, huffman_vals[huffman_codes_i]);
            }
        }
        if (huffman_vals.Length != huffman_codes_i) throw new InvalidDataException($"The {nameof(huffman_vals)}.Length does not match the sum of the elements in {nameof(huffman_codes_of_length)}.");
    }
}
