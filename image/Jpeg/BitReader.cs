using Mina.Extension;
using System.IO;

namespace Image.Jpeg;

public class BitReader
{
    public required Stream Stream { get; init; }
    public byte ByteBuffer { get; protected set; }
    public int RemainingBits { get; protected set; } = 0;

    public int Read()
    {
        if (RemainingBits == 0)
        {
            ByteBuffer = Stream.ReadUByte();

            // If a X’00’ byte is detected after a X’FF’ byte, the decoder must discard it.
            // If the byte is not zero, a marker has been detected, and shall be interpreted to the extent needed to complete the decoding of the scan.
            if (ByteBuffer == 0xFF)
            {
                var next_byte = Stream.ReadUByte();
                if (next_byte is >= 0xD0 and <= 0xD7)
                {
                    return 0xFF00 | next_byte; // RST0 - RST7
                }
                else if (next_byte != 0x00)
                {
                    Stream.Position -= 2;
                    return -1;
                }
            }
            RemainingBits = 8;
        }
        RemainingBits--;
        var b = (ByteBuffer & 0x80) != 0 ? 1 : 0;
        ByteBuffer <<= 1;
        return b;
    }

    public int ReadBits(int count)
    {
        var bits = 0;
        for (var i = 0; i < count; i++)
        {
            var b = Read();
            if (b is not (0 or 1)) throw new InvalidDataException("Unexpected marker while reading bits.");
            bits = (bits << 1) | b;
        }
        return bits;
    }

    public void ClearBuffer() => RemainingBits = 0;

    public static bool IsValidBits(int bits) => bits is >= 0 and <= 0xFF;
}
