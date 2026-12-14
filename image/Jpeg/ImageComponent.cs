namespace Image.Jpeg;

public class ImageComponent
{
    public required int ComponentID { get; init; }
    public required int HorizontalSamplingFactor { get; init; }
    public required int VerticalSamplingFactor { get; init; }
    public required int QuantizationTableDestinationSelector { get; init; }
}
