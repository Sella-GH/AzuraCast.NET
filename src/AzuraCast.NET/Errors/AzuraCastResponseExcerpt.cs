using System;
using System.Text;

namespace AzuraCast.Api.Errors;

/// <summary>
/// Cuts a short excerpt from the body of an answer that is not the expected JSON.
/// </summary>
internal static class AzuraCastResponseExcerpt
{
    /// <summary>
    /// The most characters an excerpt keeps before its ellipsis.
    /// </summary>
    internal const int MaxLength = 300;

    /// <summary>
    /// Creates the excerpt: the body as text with its whitespace collapsed and the request's query, host, API key and cookie value removed.
    /// </summary>
    /// <param name="body">The start of the body.</param>
    /// <param name="requestUri">The URI of the request that the server answered.</param>
    /// <param name="apiKey">The key of the connection of the request, or <see langword="null"/> for none.</param>
    /// <param name="cookieValue">The value of the cookie of the request, or <see langword="null"/> for none.</param>
    /// <returns>The excerpt, or <see langword="null"/> when the body holds no text.</returns>
    public static string? Create(ReadOnlySpan<byte> body, Uri requestUri, string? apiKey = null, string? cookieValue = null)
    {
        ArgumentNullException.ThrowIfNull(requestUri);

        if (body.IsEmpty)
            return null;

        string text = AzuraCastRequestRedaction.Redact(Encoding.UTF8.GetString(body), requestUri, apiKey, cookieValue);
        string excerpt = AzuraCastText.CollapseWhitespace(text, MaxLength);
        return (excerpt.Length is 0) ? null : excerpt;
    }
}
