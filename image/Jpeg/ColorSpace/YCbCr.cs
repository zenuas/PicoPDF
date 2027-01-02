namespace Image.Jpeg.ColorSpace;

public class YCbCr : IColorSpace
{
    public required ImageComponent Y { get; init; }
    public required ImageComponent Cb { get; init; }
    public required ImageComponent Cr { get; init; }
}
