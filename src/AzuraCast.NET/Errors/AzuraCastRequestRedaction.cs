using System;
using System.Net;
using System.Text;

namespace AzuraCast.Api.Errors;

/// <summary>
/// Removes the parts of the request that a server may echo into a text: the query, the host, the API key and the value of its cookie.
/// </summary>
/// <remarks>
/// The query goes as the request wrote it, with its question mark, and also percent-decoded or HTML-escaped, as a server may echo it.
/// Each of its parameters with a value goes where the text names it on its own, in the same forms.
/// The host, with or without its port, goes where a URL names it, after <c language="text">//</c> or <c language="text">@</c>, and, when it is a dotted name, an address or a host with a port, wherever it stands as a whole word.
/// A host of one label, such as <c language="text">web</c>, stays where it is an ordinary word of the text.
/// The API key and the value of the cookie go wherever they stand, also percent-encoded or HTML-escaped.
/// </remarks>
internal static class AzuraCastRequestRedaction
{
    /// <summary>
    /// Removes the request's query, host, API key and cookie value from a text that the server wrote.
    /// </summary>
    /// <param name="text">The text from the server.</param>
    /// <param name="requestUri">The URI of the request that the server answered.</param>
    /// <param name="apiKey">The key of the connection of the request, or <see langword="null"/> for none.</param>
    /// <param name="cookieValue">The value of the cookie of the request, or <see langword="null"/> for none.</param>
    /// <returns>The text without those parts, where a relative URI takes only the key and the cookie value out.</returns>
    public static string Redact(string text, Uri requestUri, string? apiKey = null, string? cookieValue = null)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(requestUri);

        string cleaned = (requestUri.IsAbsoluteUri) ? RemoveAddress(text, requestUri) : text;
        return ReplaceKey(ReplaceKey(cleaned, apiKey, string.Empty), cookieValue, string.Empty);
    }

    /// <summary>
    /// Replaces an API key wherever a text holds it, in any case, as it is, percent-encoded or HTML-escaped.
    /// </summary>
    /// <param name="text">The text to clean.</param>
    /// <param name="apiKey">The key, or <see langword="null"/> for none.</param>
    /// <param name="replacement">What stands in place of the key.</param>
    /// <returns>The text without the key.</returns>
    public static string ReplaceKey(string text, string? apiKey, string replacement)
    {
        ArgumentNullException.ThrowIfNull(text);

        return (string.IsNullOrEmpty(apiKey))
            ? text
            : ReplaceAll(text, replacement, apiKey, Uri.EscapeDataString(apiKey), WebUtility.HtmlEncode(apiKey));
    }

    private static string RemoveAddress(string text, Uri requestUri)
    {
        string cleaned = text;
        if (requestUri.Query.Length is > 1)
            cleaned = RemoveQuery(cleaned, requestUri.Query);

        cleaned = RemoveHost(cleaned, requestUri.Authority);
        cleaned = RemoveHost(cleaned, requestUri.IdnHost);
        return RemoveHost(cleaned, requestUri.Host);
    }

    private static string RemoveQuery(string text, string query)
    {
        string decoded = Uri.UnescapeDataString(query);
        string cleaned = RemoveAll(text, query, decoded, WebUtility.HtmlEncode(query), WebUtility.HtmlEncode(decoded));
        foreach (string pair in query[1..].Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            cleaned = RemovePair(cleaned, pair);
        }

        return cleaned;
    }

    private static string RemovePair(string text, string pair)
    {
        int separator = pair.IndexOf('=', StringComparison.Ordinal);
        if (separator is < 0)
            return text;

        string name = pair[..(separator + 1)];
        string raw = pair[(separator + 1)..];
        if (raw.Length is 0)
            return text;

        string value = Uri.UnescapeDataString(raw);
        return RemoveAll(text, name + raw, name + value, name + WebUtility.HtmlEncode(value));
    }

    private static string RemoveAll(string text, params ReadOnlySpan<string> forms)
        => ReplaceAll(text, string.Empty, forms);

    private static string ReplaceAll(string text, string replacement, params ReadOnlySpan<string> forms)
    {
        string cleaned = text;
        foreach (string form in forms)
        {
            cleaned = cleaned.Replace(form, replacement, StringComparison.OrdinalIgnoreCase);
        }

        return cleaned;
    }

    private static string RemoveHost(string text, string host)
    {
        if (host.Length is 0)
            return text;

        bool isWholeWord = host.AsSpan().IndexOfAny('.', ':') is >= 0;
        StringBuilder? builder = null;
        int copied = 0;
        int index = text.IndexOf(host, StringComparison.OrdinalIgnoreCase);
        while (index is >= 0)
        {
            int end = index + host.Length;
            if (EndsHost(text, end) && (IsAfterUrlMarker(text, index) || (isWholeWord && StartsHost(text, index))))
            {
                builder ??= new StringBuilder(text.Length);
                builder.Append(text, copied, index - copied);
                copied = end;
                index = text.IndexOf(host, end, StringComparison.OrdinalIgnoreCase);
            }
            else
            {
                index = text.IndexOf(host, index + 1, StringComparison.OrdinalIgnoreCase);
            }
        }

        return (builder is null) ? text : builder.Append(text, copied, text.Length - copied).ToString();
    }

    private static bool IsAfterUrlMarker(string text, int index)
        => text.AsSpan(0, index).EndsWith("//", StringComparison.Ordinal) || (index is > 0 && text[index - 1] is '@');

    private static bool StartsHost(string text, int index)
    {
        if (index is 0)
            return true;

        char previous = text[index - 1];
        return !IsHostCharacter(previous) && previous is not '.';
    }

    private static bool EndsHost(string text, int end)
    {
        if (end >= text.Length)
            return true;

        char next = text[end];
        int afterNext = end + 1;
        return !IsHostCharacter(next) && !(next is '.' && afterNext < text.Length && IsHostCharacter(text[afterNext]));
    }

    private static bool IsHostCharacter(char character)
        => char.IsAsciiLetterOrDigit(character) || character is '-' or '_';
}
