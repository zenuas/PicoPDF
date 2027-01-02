namespace Image.Jpeg;

public class ImageComponent
{
    public required int ComponentID { get; init; }
    public required int HorizontalSamplingFactor { get; init; }
    public required int VerticalSamplingFactor { get; init; }
    public required int Width { get; init; }
    public required int Height { get; init; }
    public required int QuantizationTableDestinationSelector { get; init; }
    public (int Bit, uint HuffCode, byte HuffVal)[] DCEntropyCodingTable { get; set; } = [];
    public (int Bit, uint HuffCode, byte HuffVal)[] ACEntropyCodingTable { get; set; } = [];
    public int DcPredictor { get; set; } = 0;
    public required ushort[] Samples { get; init; } = [];
}
