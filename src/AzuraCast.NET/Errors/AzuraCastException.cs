using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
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
/// <see cref="ToString"/> adds every property that has a value, the text of the server included, which is untrusted, so log <see cref="System.Exception.Message"/> where only the short form belongs.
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
    /// The data never enters <see cref="System.Exception.Message"/>, and <see cref="ToString"/> shows it.
    /// It comes from the server, so it is untrusted input, and the property keeps it as it came.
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

    /// <summary>
    /// Gets what <see cref="ToString"/> shows for the values that hold text of the server, or <see langword="null"/> to show the properties as they are.
    /// </summary>
    internal AzuraCastShownValues? Shown { get; init; }

    /// <summary>
    /// Creates the text of the exception: what <see cref="System.Exception.ToString()"/> gives, followed by a line for each property that has a value.
    /// </summary>
    /// <returns>The text, which holds text of the server and is therefore untrusted.</returns>
    /// <remarks>
    /// Each line has the form <c language="text">name: value</c>, with numbers and times for the invariant culture, and an entry of a collection has its key in brackets after the name.
    /// A value is one line, in which every run of whitespace and control characters is one space, and it is cut to 500 characters, followed by <c language="text">...</c>.
    /// For an exception that the library created for an answer, the query, the host, the API key and the cookie value of the request are removed from the text of the server, while the properties keep it as it came.
    /// </remarks>
    public override string ToString()
    {
        AzuraCastShownValues shown = Shown ?? ShowAsSet();

        string text = AzuraCastExceptionText.Append
        (
            base.ToString(),
            (nameof(Method), Method?.Method),
            (nameof(RequestPath), RequestPath),
            (nameof(StatusCode), StatusCode?.ToString("D")),
            (nameof(ErrorType), shown.ErrorType),
            (nameof(ErrorCode), ErrorCode?.ToString(CultureInfo.InvariantCulture)),
            (nameof(FormattedMessage), shown.FormattedMessage),
            (nameof(ContentType), shown.ContentType),
            (nameof(ResponseExcerpt), ResponseExcerpt)
        );

        return AzuraCastExceptionText.AppendEntries(text, nameof(ExtraData), shown.ExtraData);
    }

    /// <summary>
    /// Takes the values from the properties, for an exception without a request and so without a secret of one to remove.
    /// </summary>
    /// <returns>The values.</returns>
    private AzuraCastShownValues ShowAsSet()
        => new()
        {
            ErrorType = ErrorType,
            FormattedMessage = FormattedMessage,
            ExtraData = AzuraCastExtraDataText.Read(ExtraData, static text => text),
            ContentType = ContentType
        };
}
