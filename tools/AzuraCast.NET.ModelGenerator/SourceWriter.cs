using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

using AzuraCast.NET.ModelGenerator.Model;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Writes lines of C# with four-space indentation and CRLF line endings.
/// </summary>
internal sealed class SourceWriter
{
    private const string NewLine = "\r\n";
    private readonly StringBuilder _builder = new();
    private int _indent;

    /// <summary>
    /// The C# string literal of a text, with an escape for a quotation mark, a backslash, a control character and a line or paragraph separator.
    /// </summary>
    public static string Literal(string text)
    {
        StringBuilder literal = new(text.Length + 2);
        literal.Append('"');
        foreach (char character in text)
        {
            if (character is '"' or '\\')
            {
                literal.Append('\\').Append(character);
            }
            else if (char.IsControl(character) || character is '\u2028' or '\u2029')
            {
                literal.Append(CultureInfo.InvariantCulture, $"""\u{Convert.ToInt32(character):X4}""");
            }
            else
            {
                literal.Append(character);
            }
        }

        return literal.Append('"').ToString();
    }

    /// <summary>
    /// Writes a line at the current indentation, and an empty text writes an empty line.
    /// </summary>
    public void Line(string text = "")
    {
        if (text.Length is > 0)
            _builder.Append(' ', _indent * 4).Append(text);

        _builder.Append(NewLine);
    }

    /// <summary>
    /// Indents the following lines by one level.
    /// </summary>
    public void Indent()
        => _indent++;

    /// <summary>
    /// Unindents the following lines by one level.
    /// </summary>
    public void Unindent()
        => _indent--;

    /// <summary>
    /// Writes an opening brace and indents.
    /// </summary>
    public void Open()
    {
        Line("{");
        _indent++;
    }

    /// <summary>
    /// Unindents and writes a closing brace.
    /// </summary>
    public void Close()
    {
        _indent--;
        Line("}");
    }

    /// <summary>
    /// Writes a summary documentation comment of one sentence that ends with a full stop.
    /// Further sentences of the text and the given lines go into a remarks comment, one sentence per line.
    /// </summary>
    /// <param name="text">The text, already escaped for XML.</param>
    /// <param name="remarks">More lines for the remarks, already escaped for XML.</param>
    public void Summary(string text, IReadOnlyList<string>? remarks = null)
    {
        SplitText split = XmlDocText.ToSentences(text);
        Line("/// <summary>");
        Line("/// " + split.Summary);
        Line("/// </summary>");
        string[] lines = [.. split.Remarks, .. remarks ?? []];
        if (lines.Length is 0)
            return;

        Line("/// <remarks>");
        foreach (string line in lines)
        {
            Line("/// " + line);
        }

        Line("/// </remarks>");
    }

    public override string ToString()
        => _builder.ToString();
}
