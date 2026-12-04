using System.Text.RegularExpressions;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.Indentation;
using OneWare.Essentials.EditorExtensions;
using OneWare.Essentials.LanguageService;
using OneWare.StructuredText.Folding;
using OneWare.Essentials.ViewModels;

namespace OneWare.StructuredText;

internal sealed class TypeAssistanceStructuredText : TypeAssistanceLanguageService
{
    public TypeAssistanceStructuredText(IEditor editor, LanguageServiceStructuredText service) : base(editor, service)
    {
        CodeBox.TextArea.IndentationStrategy = IndentationStrategy = new StructuredTextIndentation(CodeBox.Options);
        FoldingStrategy = new RegexFoldingStrategy(
            FoldingRegexStructuredText.FoldingStart, FoldingRegexStructuredText.FoldingEnd);
        LineCommentSequence = "//";
    }

    private sealed class StructuredTextIndentation(TextEditorOptions options) : DefaultIndentationStrategy
    {
        private static readonly Regex Trivia = new(
            """'(?:\$[^\r\n]|''|[^'$])*'|"(?:\$[^\r\n]|[^"$])*"|\(\*.*?(?:\*\)|$)|//.*$""");
        private static readonly Regex OpensBlock = new(
            @"^(?:(?:PROGRAM|FUNCTION(?:_BLOCK)?|CONFIGURATION|RESOURCE|TYPE|STRUCT|VAR(?:_\w+)?|REPEAT|ELSE)\b|(?:IF|ELSIF)\b.*\bTHEN$|(?:FOR|WHILE)\b.*\bDO$|CASE\b.*\bOF$)",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex ClosesBlock = new(
            @"^(?:END_(?:PROGRAM|FUNCTION(?:_BLOCK)?|CONFIGURATION|RESOURCE|TYPE|STRUCT|VAR|IF|CASE|FOR|WHILE|REPEAT)|ELSE|ELSIF|UNTIL)\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public override void IndentLine(TextDocument document, DocumentLine line)
        {
            if (line.PreviousLine is not { } previousLine) return;
            var previous = document.GetText(previousLine);
            var current = document.GetText(line);
            var indentation = previous[..(previous.Length - previous.TrimStart().Length)];
            var previousCode = Trivia.Replace(previous, match => match.Value[0] is '\'' or '"' ? "_" : "").Trim();
            if (OpensBlock.IsMatch(previousCode) && !previousCode.EndsWith(';')) indentation += options.IndentationString;
            if (ClosesBlock.IsMatch(current.TrimStart()) && indentation.Length > 0)
                indentation = indentation[..(indentation.EndsWith('\t') ? indentation.Length - 1 :
                    Math.Max(0, indentation.Length - options.IndentationSize))];
            document.Replace(line.Offset, current.Length - current.TrimStart().Length, indentation);
        }

        public override void IndentLines(TextDocument document, int beginLine, int endLine)
        {
            for (var line = beginLine; line <= endLine; line++) IndentLine(document, document.GetLineByNumber(line));
        }
    }
}
