using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;

namespace AzuraCast.Api.Logging;

/// <summary>
/// Writes the URL, the headers and the bodies of the <c language="text">Trace</c> events, raw or masked.
/// </summary>
/// <remarks>
/// With the switch off the URL is the path with every query item masked, the key of the connection and the value of the cookie of the request, also percent-encoded or HTML-escaped and in any case, are replaced in the URL and every header value, a header value goes through <see cref="AzuraCastRequestRedaction"/> and only the headers <c language="text">X-API-Key</c>, <c language="text">Authorization</c>, <c language="text">Proxy-Authorization</c>, <c language="text">Cookie</c> and <c language="text">Set-Cookie</c> show <c language="text">***</c>, and a body shows as its content type and length.
/// With the switch on, which is <see cref="AzuraCastClientOptions.LogSensitiveData"/> or, for a shared client, <see cref="AzuraCastSharedClientOptions.LogSensitiveData"/>, everything is written as it was sent or received.
/// The unredacted output belongs to the <c language="text">Trace</c> events alone.
/// </remarks>
internal static class AzuraCastTraceFormat
{
    private const string Mask = "***";
    private const string NoHeaders = "no headers";
    private const string NoBody = "no body";
    private const string UnknownLength = "length unknown";
    private const string LocationHeader = "Location";

    private static readonly FrozenSet<string> SecretHeaders = FrozenSet.ToFrozenSet([AzuraCastApiKeyHandler.HeaderName, "Authorization", "Proxy-Authorization", AzuraCastCookieHandler.HeaderName, AzuraCastAnswerCookie.HeaderName], StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Writes the address of a request.
    /// </summary>
    /// <param name="requestUri">The URI of the request.</param>
    /// <param name="logSensitiveData"><see langword="true"/> for the absolute URL as sent, <see langword="false"/> for the path with masked query items.</param>
    /// <param name="apiKey">The key of the connection, which the text never carries while the switch is off, or <see langword="null"/> for none.</param>
    /// <param name="cookieValue">The value of the cookie of the request, which the text never carries while the switch is off, or <see langword="null"/> for none.</param>
    /// <returns>The text for the log.</returns>
    public static string Url(Uri requestUri, bool logSensitiveData, string? apiKey = null, string? cookieValue = null)
    {
        ArgumentNullException.ThrowIfNull(requestUri);

        return (logSensitiveData)
            ? GetAsSent(requestUri)
            : HideSecrets(MaskPathAndQuery(GetPathAndQuery(requestUri)), apiKey, cookieValue);
    }

    /// <summary>
    /// Writes the headers of a message and of its content, one <c language="text">Name: value</c> for each line.
    /// </summary>
    /// <param name="headers">The headers of the request or the answer.</param>
    /// <param name="contentHeaders">The headers of the content, or <see langword="null"/> for none.</param>
    /// <param name="requestUri">The URI of the request, whose host and query a header value must not repeat while the switch is off.</param>
    /// <param name="logSensitiveData"><see langword="true"/> for every value as it is, <see langword="false"/> for the masked values.</param>
    /// <param name="apiKey">The key of the connection, which no value carries while the switch is off, or <see langword="null"/> for none.</param>
    /// <param name="cookieValue">The value of the cookie of the request, which no value carries while the switch is off, or <see langword="null"/> for none.</param>
    /// <returns>The text for the log.</returns>
    public static string Headers(HttpHeaders headers, HttpHeaders? contentHeaders, Uri requestUri, bool logSensitiveData, string? apiKey = null, string? cookieValue = null)
    {
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(requestUri);

        StringBuilder builder = new();
        Append(builder, headers, requestUri, logSensitiveData, apiKey, cookieValue);
        if (contentHeaders is not null)
            Append(builder, contentHeaders, requestUri, logSensitiveData, apiKey, cookieValue);

        return (builder.Length is 0) ? NoHeaders : builder.ToString();
    }

    /// <summary>
    /// Writes the body of a request: its text when the switch is on and the content can be read again, otherwise its content type and length.
    /// </summary>
    /// <param name="content">The content of the request, or <see langword="null"/> for none.</param>
    /// <param name="logSensitiveData"><see langword="true"/> to write the text of a readable content.</param>
    /// <param name="cancellationToken">The token that stops the read.</param>
    /// <returns>The text for the log.</returns>
    /// <remarks>
    /// Only <see cref="System.Net.Http.Json.JsonContent"/> and <see cref="System.Net.Http.ByteArrayContent"/> with its subclasses are read, because they hold the data in memory.
    /// A stream or a multipart content belongs to the caller and may be read once, so it is never read here.
    /// </remarks>
    public static async Task<string> RequestBodyAsync(HttpContent? content, bool logSensitiveData, CancellationToken cancellationToken)
        => (logSensitiveData && content is JsonContent or ByteArrayContent)
            ? await ReadTextAsync(content, cancellationToken).ConfigureAwait(false)
            : DescribeBody(content);

    /// <summary>
    /// Writes the body of an answer that is already buffered: its text when the switch is on, otherwise its content type and length.
    /// </summary>
    /// <param name="content">The buffered content of the answer.</param>
    /// <param name="logSensitiveData"><see langword="true"/> to write the text.</param>
    /// <param name="cancellationToken">The token that stops the read.</param>
    /// <returns>The text for the log.</returns>
    public static Task<string> ResponseBodyAsync(HttpContent content, bool logSensitiveData, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(content);

        return ResponseBodyCoreAsync(content, logSensitiveData, cancellationToken);
    }

    private static async Task<string> ResponseBodyCoreAsync(HttpContent content, bool logSensitiveData, CancellationToken cancellationToken)
    {
        return (logSensitiveData)
            ? await ReadTextAsync(content, cancellationToken).ConfigureAwait(false)
            : DescribeBody(content);
    }

    /// <summary>
    /// Describes a body by its content type and length, never by its data.
    /// </summary>
    /// <param name="content">The content, or <see langword="null"/> for none.</param>
    /// <returns>The text for the log, such as <c language="text">application/json; charset=utf-8, 42 bytes</c>.</returns>
    public static string DescribeBody(HttpContent? content)
    {
        if (content is null)
            return NoBody;

        long? length = content.Headers.ContentLength;
        string? contentType = content.Headers.ContentType?.ToString();
        if (contentType is null && length is 0)
            return NoBody;

        string size = (length is null)
            ? UnknownLength
            : string.Create(CultureInfo.InvariantCulture, $"{length.Value} bytes");

        return $"{contentType ?? AzuraCastMediaType.NoContentType}, {size}";
    }

    private static async Task<string> ReadTextAsync(HttpContent content, CancellationToken cancellationToken)
    {
        byte[] bytes = await content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
        string text = GetEncoding(content.Headers.ContentType?.CharSet).GetString(bytes);
        return (text.Length is 0) ? NoBody : text;
    }

    private static Encoding GetEncoding(string? charset)
    {
        if (string.IsNullOrWhiteSpace(charset))
            return Encoding.UTF8;

        try
        {
            return Encoding.GetEncoding(charset.Trim('"'));
        }
        catch (ArgumentException)
        {
            return Encoding.UTF8;
        }
    }

    private static string GetAsSent(Uri requestUri)
        => (requestUri.IsAbsoluteUri) ? requestUri.AbsoluteUri : requestUri.OriginalString;

    private static string GetPathAndQuery(Uri requestUri)
        => (requestUri.IsAbsoluteUri) ? requestUri.PathAndQuery : requestUri.OriginalString;

    private static void Append(StringBuilder builder, HttpHeaders headers, Uri requestUri, bool logSensitiveData, string? apiKey, string? cookieValue)
    {
        foreach (KeyValuePair<string, HeaderStringValues> header in headers.NonValidated)
        {
            if (builder.Length is > 0)
                builder.Append('\n');

            string value = header.Value.ToString();
            string shown = (logSensitiveData)
                ? value
                : MaskValue(header.Key, HideSecrets(value, apiKey, cookieValue), requestUri);

            builder.Append(header.Key).Append(": ").Append(shown);
        }
    }

    private static string HideSecrets(string text, string? apiKey, string? cookieValue)
        => AzuraCastRequestRedaction.ReplaceKey(AzuraCastRequestRedaction.ReplaceKey(text, apiKey, Mask), cookieValue, Mask);

    private static string MaskValue(string name, string value, Uri requestUri)
        => (SecretHeaders.Contains(name)) ? Mask : MaskPlainValue(name, value, requestUri);

    private static string MaskPlainValue(string name, string value, Uri requestUri)
        => (string.Equals(name, LocationHeader, StringComparison.OrdinalIgnoreCase))
            ? MaskLocation(value, requestUri)
            : AzuraCastRequestRedaction.Redact(value, requestUri);

    private static string MaskLocation(string value, Uri requestUri)
    {
        string target = (Uri.TryCreate(requestUri, value, out Uri? resolved)) ? resolved.PathAndQuery : value;

        return MaskPathAndQuery(AzuraCastRequestRedaction.Redact(target, requestUri));
    }

    private static string MaskPathAndQuery(string pathAndQuery)
    {
        ReadOnlySpan<char> text = pathAndQuery;
        int fragment = text.IndexOf('#');
        if (fragment is >= 0)
            text = text[..fragment];

        int queryStart = text.IndexOf('?');
        if (queryStart is < 0)
            return text.ToString();

        if (queryStart == text.Length - 1)
            return text[..queryStart].ToString();

        StringBuilder builder = new(text.Length);
        builder.Append(text[..(queryStart + 1)]);
        ReadOnlySpan<char> query = text[(queryStart + 1)..];
        bool first = true;
        foreach (Range part in query.Split('&'))
        {
            if (!first)
                builder.Append('&');

            first = false;
            ReadOnlySpan<char> pair = query[part];
            int separator = pair.IndexOf('=');
            if (separator is < 0)
            {
                if (!pair.IsEmpty)
                    builder.Append(Mask);
            }
            else
            {
                builder.Append(pair[..separator]).Append('=').Append(Mask);
            }
        }

        return builder.ToString();
    }
}
