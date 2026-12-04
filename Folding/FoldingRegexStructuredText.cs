using System.Text.RegularExpressions;

namespace OneWare.StructuredText.Folding;

public static class FoldingRegexStructuredText
{
    // OneWare's RegexFoldingStrategy matches each line separately and uses a
    // stack. Match block headers and terminators, not arbitrary keywords.
    private const string FoldingStartPattern =
        @"^[ \t]*(?:(?:PROGRAM|FUNCTION(?:_BLOCK)?|CONFIGURATION|RESOURCE|TYPE|CLASS|INTERFACE|METHOD|ACTION|VAR(?:_\w+)?|STRUCT|UNION|REPEAT|IF|CASE|FOR|WHILE)\b|[A-Za-z_]\w*[ \t]*:[ \t]*(?:STRUCT|UNION)\b|\(\*)";

    private const string FoldingEndPattern =
        @"^[ \t]*(?:END_(?:PROGRAM|FUNCTION(?:_BLOCK)?|CONFIGURATION|RESOURCE|TYPE|CLASS|INTERFACE|METHOD|ACTION|VAR|STRUCT|UNION|REPEAT|IF|CASE|FOR|WHILE)\b[ \t]*;?|\*\))|^[ \t]*\(\*.*?\*\)";

    public static readonly Regex FoldingStart = new(FoldingStartPattern,
        RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static readonly Regex FoldingEnd = new(FoldingEndPattern,
        RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
}
