using Mina.Command;
using Mina.Extension;
using OpenType;
using OpenType.Tables.Subtable;
using Pdf.Documents;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace PicoPDF.TestAll;

public class GSubHtml : SvgOutput
{
    [CommandOption("font-char-em"), CommandOption('e')]
    public float FontCharEm { get; init; } = 3.0F;

    public override void Run(string[] args)
    {
        var fontreg = CreateFontRegister();
        var font = fontreg.LoadFont(Font);

        if (font.GlyphSubstitution is null) throw new("GSUB not found");

        OutputHtml(font);
    }

    public void OutputHtml(IOpenTypeFont font)
    {
        var name = font.Name.NameRecords.FindFirstOrNullValue(x => x.NameRecord.NameID == NameIDs.FontFamilyName)?.Name ?? font.PostScriptName;

        var gid_to_char = new Dictionary<uint, int>();
        for (var i = 0; i <= 0xFF_FFFF; i++)
        {
            var gid = font.CharToGID(i);
            if (gid == 0) continue;
            gid_to_char[gid] = i;
        }

        Output.WriteLine($"""
<!doctype html>
<html>
<head>
    <meta charset="utf-8">
    <title>GSub Html | {name}</title>
    <style>
    body
    {@$"{{
        font-family: ""{name}"";
    }}"}
    .char
    {@$"{{
        font-size: {FontCharEm}em;
    }}"}
    </style>
</head>

<body>
<table border="1">
<thead>
    <tr>
        <th>FeatureTag</th>
        <th>GSUB subtable</th>
        <th>before GID</th>
        <th>before Char</th>
        <th>after GID</th>
        <th>after Char</th>
        <th>before Outline</th>
        <th>after Outline</th>
    </tr>
</thead>
<tbody>
""");
        var gsub = font.GlyphSubstitution!;
        for (var fi = 0; fi < gsub.FeatureList!.FeatureRecords.Length; fi++)
        {
            var feature = gsub.FeatureList!.FeatureRecords[fi];
            foreach (var index in feature.FeatureTable.LookupListIndices)
            {
                foreach (var subtable in gsub.LookupList!.Lookups[index].Subtables)
                {
                    var before_gid = "";
                    var before_char = "";
                    var after_gid = "";
                    var after_char = "";
                    var before_outline = "";
                    var after_outline = "";

                    switch (subtable)
                    {
                        case SingleSubstFormat1 x:
                            {
                                var old_gid = CoverageToGID(x.Coverage);
                                var new_gid = x.Convert(old_gid)!.Value;

                                before_gid = old_gid.ToString(CultureInfo.InvariantCulture);
                                before_char = GIDToString(gid_to_char, [old_gid]);
                                after_gid = new_gid.ToString(CultureInfo.InvariantCulture);
                                after_char = GIDToString(gid_to_char, [new_gid]);

                                before_outline = GIDToSvg(font, gid_to_char, [old_gid]);
                                after_outline = GIDToSvg(font, gid_to_char, [new_gid]);
                                break;
                            }

                        case SingleSubstFormat2 x:
                            {
                                var old_gid = CoverageToGID(x.Coverage);
                                var new_gid = x.Convert(old_gid)!.Value;

                                before_gid = old_gid.ToString(CultureInfo.InvariantCulture);
                                before_char = GIDToString(gid_to_char, [old_gid]);
                                after_gid = new_gid.ToString(CultureInfo.InvariantCulture);
                                after_char = GIDToString(gid_to_char, [new_gid]);

                                before_outline = GIDToSvg(font, gid_to_char, [old_gid]);
                                after_outline = GIDToSvg(font, gid_to_char, [new_gid]);
                                break;
                            }

                        case MultipleSubstFormat1 x:
                            {
                                var old_gid = CoverageToGID(x.Coverage);
                                var new_gids = x.Sequences.Select(x => (uint)x.SubstituteGlyphIDs.First()).ToArray();

                                before_gid = old_gid.ToString(CultureInfo.InvariantCulture);
                                before_char = GIDToString(gid_to_char, [old_gid]);
                                after_gid = new_gids.Select(x => x.ToString(CultureInfo.InvariantCulture)).Join(" ");
                                after_char = GIDToString(gid_to_char, new_gids);

                                before_outline = GIDToSvg(font, gid_to_char, [old_gid]);
                                after_outline = GIDToSvg(font, gid_to_char, new_gids);
                                break;
                            }

                        case AlternateSubstFormat1 x:
                            {
                                var old_gid = CoverageToGID(x.Coverage);
                                var new_gid = x.AlternateSets[0].AlternateGlyphIDs[0];

                                before_gid = old_gid.ToString(CultureInfo.InvariantCulture);
                                before_char = GIDToString(gid_to_char, [old_gid]);
                                after_gid = new_gid.ToString(CultureInfo.InvariantCulture);
                                after_char = GIDToString(gid_to_char, [new_gid]);

                                before_outline = GIDToSvg(font, gid_to_char, [old_gid]);
                                after_outline = GIDToSvg(font, gid_to_char, [new_gid]);
                                break;
                            }

                        case LigatureSubstFormat1 x:
                            break;

                        case SequenceContextFormat1 x:
                            break;

                        case SequenceContextFormat2 x:
                            break;

                        case SequenceContextFormat3 x:
                            break;

                        case ChainedSequenceContextFormat1 x:
                            break;

                        case ChainedSequenceContextFormat2 x:
                            break;

                        case ChainedSequenceContextFormat3 x:
                            break;

                        case SubstExtensionFormat1 x:
                            break;

                        case ReverseChainSingleSubstFormat1 x:
                            break;
                    }

                    Output.WriteLine($"""
    <tr>
        <td>[{fi}]{feature.FeatureTag}</td>
        <td>[{index}]{subtable.GetType().Name}</td>
        <td>{before_gid}</td>
        <td>{before_char}</td>
        <td>{after_gid}</td>
        <td>{after_char}</td>
        <td>{before_outline}</td>
        <td>{after_outline}</td>
    </tr>
""");
                }
            }
        }
        Output.WriteLine("""
</tbody>
</table>
</body>
</html>
""");
        Output.Flush();
    }

    public static uint CoverageToGID(ICoverageFormat coverage) => coverage switch
    {
        CoverageFormat1 x => x.GlyphArray.Length == 0 ? 0U : x.GlyphArray[0],
        CoverageFormat2 x => x.RangeRecords.Length == 0 ? 0U : x.RangeRecords[0].StartGlyphID,
        _ => 0U,
    };

    public static string GIDToString(IReadOnlyDictionary<uint, int> gid_to_char, uint[] gids) => gids.Select(x => GIDToChar(gid_to_char, x)).Join(" ");

    public static string GIDToChar(IReadOnlyDictionary<uint, int> gid_to_char, uint gid)
    {
        var found = gid_to_char.TryGetValue(gid, out var c);
        if (!found) return $"GID({gid})";

        var s = char.ConvertFromUtf32(c);
        return XmpMetadata.Escape(s);
    }

    public string GIDToSvg(IOpenTypeFont font, IReadOnlyDictionary<uint, int> gid_to_char, uint[] gids)
    {
        using var mem = new MemoryStream();
        using var buffer = new StreamWriter(mem);

        OutputSvg(
                font,
                buffer,
                [[.. gids.Select(x => (gid_to_char.TryGetValue(x, out var c) ? c : 0, x))]],
                "c",
                Stroke,
                Fill,
                Point,
                JointPoint,
                Debug,
                PointFormat
            );
        buffer.Flush();
        return Encoding.UTF8.GetString(mem.ToArray());
    }
}
