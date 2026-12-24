using Mina.Extension;
using System.IO;

namespace Image.Jpeg;

public class BitReader
{
    public required Stream Stream { get; init; }
    public int ByteBuffer { get; protected set; } = -1;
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
        return ((ByteBuffer <<= 1) & 0x80) != 0 ? 1 : 0;
    }
}
