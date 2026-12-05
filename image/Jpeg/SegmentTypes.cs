namespace Image.Jpeg;

public enum SegmentTypes : ushort
{
    // Start Of Frame markers, non-differential, Huffman coding
    SOF0 = 0xFFC0, // Baseline DCT
    SOF1 = 0xFFC1, // Extended sequential DCT
    SOF2 = 0xFFC2, // Progressive DCT
    SOF3 = 0xFFC3, // Lossless (sequential)

    // Start Of Frame markers, differential, Huffman coding
    SOF5 = 0xFFC5, // Differential sequential DCT
    SOF6 = 0xFFC6, // Differential progressive DCT
    SOF7 = 0xFFC7, // Differential lossless (sequential)

    // Start Of Frame markers, non-differential, arithmetic coding
    JPG = 0xFFC8, // Reserved for JPEG extensions
    SOF9 = 0xFFC9, // Extended sequential DCT
    SOF10 = 0xFFCA, // Progressive DCT
    SOF11 = 0xFFCB, // Lossless (sequential)

    // Start Of Frame markers, differential, arithmetic coding
    SOF13 = 0xFFCD, // Differential sequential DCT
    SOF14 = 0xFFCE, // Differential progressive DCT
    SOF15 = 0xFFCF, // Differential lossless (sequential)

    // Huffman table specification
    DHT = 0xFFC4, // Define Huffman table(s)

    // Arithmetic coding conditioning specification
    DAC = 0xFFCC, // Define arithmetic coding conditioning(s)

    // Restart interval termination
    RST0 = 0xFFD0, // Restart with modulo 8 count “m”
    RST1 = 0xFFD1,
    RST2 = 0xFFD2,
    RST3 = 0xFFD3,
    RST4 = 0xFFD4,
    RST5 = 0xFFD5,
    RST6 = 0xFFD6,
    RST7 = 0xFFD7,

    // Other markers
    SOI = 0xFFD8, // Start of image
    EOI = 0xFFD9, // End of image
    SOS = 0xFFDA, // Start of scan
    DQT = 0xFFDB, // Define quantization table(s)
    DNL = 0xFFDC, // Define number of lines
    DRI = 0xFFDD, // Define restart interval
    DHP = 0xFFDE, // Define hierarchical progression
    EXP = 0xFFDF, // Expand reference component(s)
    APP0 = 0xFFE0, // Reserved for application segments
    APP1 = 0xFFE1,
    APP2 = 0xFFE2,
    APP3 = 0xFFE3,
    APP4 = 0xFFE4,
    APP5 = 0xFFE5,
    APP6 = 0xFFE6,
    APP7 = 0xFFE7,
    APP8 = 0xFFE8,
    APP9 = 0xFFE9,
    APPA = 0xFFEA,
    APPB = 0xFFEB,
    APPC = 0xFFEC,
    APPD = 0xFFED,
    APPE = 0xFFEE,
    APPF = 0xFFEF,
    JPG0 = 0xFFF0, // Reserved for JPEG extensions
    JPG1 = 0xFFF1,
    JPG2 = 0xFFF2,
    JPG3 = 0xFFF3,
    JPG4 = 0xFFF4,
    JPG5 = 0xFFF5,
    JPG6 = 0xFFF6,
    JPG7 = 0xFFF7,
    JPG8 = 0xFFF8,
    JPG9 = 0xFFF9,
    JPGA = 0xFFFA,
    JPGB = 0xFFFB,
    JPGC = 0xFFFC,
    JPGD = 0xFFFD,
    COM = 0xFFFE, // Comment

    // Reserved markers
    TEM = 0xFF01, // For temporary private use in arithmetic coding
    RES = 0xFF02, // Reserved (X’FF02’ through X’FFBF’)
}
