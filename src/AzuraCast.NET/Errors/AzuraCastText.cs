using System;
using System.Text;

namespace AzuraCast.Api.Errors;

/// <summary>
/// Shortens text for a message or an excerpt.
/// </summary>
internal static class AzuraCastText
{
    /// <summary>
    /// The most UTF-16 code units of a server's text that an exception message quotes.
    /// </summary>
    internal const int MaxMessageLength = 500;
    private const string Ellipsis = "...";

    /// <summary>
    /// Ends a sentence with a full stop unless it already ends with a full stop, an exclamation mark or a question mark.
    /// </summary>
    /// <param name="text">The sentence.</param>
    /// <returns>The sentence with its end mark.</returns>
    public static string EndSentence(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        return (text.Length is > 0 && text[^1] is '.' or '!' or '?') ? text : text + ".";
    }

    /// <summary>
    /// Replaces every run of whitespace with one space, trims the ends and cuts the text to a length.
    /// </summary>
    /// <param name="text">The text to shorten.</param>
    /// <param name="maxLength">The most UTF-16 code units the result keeps before its ellipsis, where a character is never split.</param>
    /// <returns>The shortened text, which is empty when the text holds only whitespace.</returns>
    public static string CollapseWhitespace(string text, int maxLength)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxLength);

        StringBuilder builder = new(Math.Min(text.Length, maxLength + Ellipsis.Length));
        bool pendingSpace = false;
        Span<char> buffer = stackalloc char[2];
        foreach (Rune rune in text.EnumerateRunes())
        {
            if (Rune.IsWhiteSpace(rune))
            {
                pendingSpace = builder.Length is > 0;
                continue;
            }

            int spaceLength = (pendingSpace) ? 1 : 0;

            int needed = rune.Utf16SequenceLength + spaceLength;
            if (builder.Length + needed > maxLength)
            {
                builder.Append(Ellipsis);
                break;
            }

            if (pendingSpace)
            {
                builder.Append(' ');
                pendingSpace = false;
            }

            int written = rune.EncodeToUtf16(buffer);
            builder.Append(buffer[..written]);
        }

        return builder.ToString();
    }
}
