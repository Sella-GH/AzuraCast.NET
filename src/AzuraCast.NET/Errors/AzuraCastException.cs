using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net;
using System.Net.Http;
using System.Text.Json;

namespace AzuraCast.Api.Errors;

/// <summary>
/// The base of every exception the library throws for a failure the server or the network caused.
/// </summary>
/// <remarks>
/// Catch this type for "the call failed", and <see cref="System.OperationCanceledException"/> for a cancellation of your own token, which the library never wraps.
/// The message names the method, the path, the status and the server's message, never the host, the query or an API key.
/// </remarks>
/// <seealso href="https://azuracast-dotnet.github.sellara.dev/guides/handle-errors.html">Handle errors</seealso>
public class AzuraCastException : Exception
{
    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastException"/> class.
    /// </summary>
    public AzuraCastException()
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    public AzuraCastException(string message)
        : base(message)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastException"/> class with a message and the exception that caused it.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    /// <param name="innerException">The exception that caused the failure, or <see langword="null"/>.</param>
    public AzuraCastException(string message, Exception? innerException)
        : base(message, innerException)
    { }

    /// <summary>
    /// Gets the HTTP method of the failed request, or <see langword="null"/> when no request was built.
    /// </summary>
    public HttpMethod? Method { get; init; }

    /// <summary>
    /// Gets the path of the failed request without host and query, such as <c language="text">/api/station/1</c>, or <see langword="null"/> when no request was built.
    /// </summary>
    public string? RequestPath { get; init; }

    /// <summary>
    /// Gets the HTTP status of the answer, or <see langword="null"/> when the server did not answer and on an <see cref="AzuraCastTransportException"/> or an <see cref="AzuraCastLiveDisconnectedException"/>.
    /// </summary>
    public HttpStatusCode? StatusCode { get; init; }

    /// <summary>
    /// Gets AzuraCast's programmatic class of the error, such as <c language="text">NotFoundException</c>, or <see langword="null"/> when the answer named none.
    /// </summary>
    public string? ErrorType { get; init; }

    /// <summary>
    /// Gets AzuraCast's numeric code of the error, or <see langword="null"/> when the answer named none.
    /// </summary>
    public long? ErrorCode { get; init; }

    /// <summary>
    /// Gets AzuraCast's HTML-formatted description of the error, or <see langword="null"/> when the answer had none.
    /// </summary>
    /// <remarks>
    /// The HTML comes from the server, so it is untrusted input: sanitise or encode it before it is shown.
    /// </remarks>
    public string? FormattedMessage { get; init; }

    /// <summary>
    /// Gets AzuraCast's supplemental data of the error, such as the class, the file and, on a server that shows detailed errors, the stack trace.
    /// </summary>
    /// <remarks>
    /// The data never enters <see cref="System.Exception.Message"/> or <see cref="System.Exception.ToString()"/>.
    /// </remarks>
    public IReadOnlyDictionary<string, JsonElement> ExtraData { get; init; } = ReadOnlyDictionary<string, JsonElement>.Empty;

    /// <summary>
    /// Gets the content type of an answer whose media type was not the expected one, whose body cannot be decompressed or decoded or whose error body is not the error JSON of AzuraCast, or <see langword="null"/>.
    /// </summary>
    public string? ContentType { get; init; }

    /// <summary>
    /// Gets the start of the body of an answer whose media type is not JSON or whose error body is not the error JSON of AzuraCast, or the start of a webhook body that is not the now-playing object, or <see langword="null"/>.
    /// </summary>
    public string? ResponseExcerpt { get; init; }
}
