using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

using AzuraCast.NET.ModelGenerator.Model;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Turns text of the document into XML documentation.
/// </summary>
internal static partial class XmlDocText
{
    private static readonly FrozenSet<string> Keywords = FrozenSets.Ordinal("abstract as base bool break byte case catch char checked class const continue decimal default delegate do double else enum event explicit extern false finally fixed float for foreach goto if implicit in int interface internal is lock long namespace new null object operator out override params private protected public readonly ref return sbyte sealed short sizeof stackalloc static string struct switch this throw true try typeof uint ulong unchecked unsafe ushort using virtual void volatile while".Split(' '));

    /// <summary>
    /// The inline code of an XML documentation comment: <c language="text">&lt;see langword="..."/&gt;</c> for a C# keyword (MA0154) and <c language="text">&lt;c language="text"&gt;</c> otherwise (MA0219).
    /// </summary>
    /// <param name="text">The text, already escaped for XML.</param>
    public static string Code(string text)
        => (Keywords.Contains(text)) ? $"""<see langword="{text}"/>""" : $"""<c language="text">{text}</c>""";

    /// <summary>
    /// A reference to a type in an XML documentation comment: <c language="text">&lt;see cref&gt;</c> for a type, and inline code for a closed generic type, which a cref cannot name.
    /// </summary>
    /// <param name="typeName">The C# type name.</param>
    public static string SeeCref(string typeName)
        => (typeName.Contains('<', StringComparison.Ordinal))
            ? Code(typeName.Replace("<", "&lt;", StringComparison.Ordinal).Replace(">", "&gt;", StringComparison.Ordinal))
            : $"""<see cref="{typeName}"/>""";

    /// <summary>
    /// Escapes text for an XML documentation comment and puts it on one line.
    /// </summary>
    public static string ToXmlText(string text)
    {
        StringBuilder builder = new(text.Length);
        bool previousWhitespace = false;
        foreach (char character in text.Trim())
        {
            if (char.IsWhiteSpace(character))
            {
                if (!previousWhitespace)
                    builder.Append(' ');

                previousWhitespace = true;
                continue;
            }

            previousWhitespace = false;
            builder.Append(character switch
            {
                '&' => "&amp;",
                '<' => "&lt;",
                '>' => "&gt;",
                _ => character.ToString(CultureInfo.InvariantCulture)
            });
        }

        return MarkdownCode.Replace(builder.ToString(), static match => Code(match.Groups["code"].Value));
    }

    /// <summary>
    /// Splits XML text into the sentence of a summary and the sentences that go to the remarks.
    /// Each ends with a full stop.
    /// </summary>
    /// <param name="text">The text, already escaped for XML.</param>
    public static SplitText ToSentences(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        List<string> sentences = [.. SentenceBreak.Split(text.Trim()).Select(WithFullStop)];
        return new SplitText() { Summary = sentences[0], Remarks = sentences[1..] };
    }

    /// <summary>
    /// The text with a full stop at its end, unless it has one.
    /// </summary>
    public static string WithFullStop(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        return (text is [.., '.']) ? text : text + ".";
    }

    [GeneratedRegex("`(?<code>[^`]+)`", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MarkdownCode { get; }

    [GeneratedRegex(@"(?<!\b(?:i\.e|e\.g)\.)(?<=\.)\s+(?=[A-Z0-9])", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SentenceBreak { get; }
}
