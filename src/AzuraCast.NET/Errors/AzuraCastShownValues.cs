using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace AzuraCast.Api.Errors;

/// <summary>
/// The values of an exception that can hold text of the server, as <see cref="System.Exception.ToString()"/> shows them.
/// </summary>
/// <remarks>
/// The library removes the query, the host, the API key and the cookie value of the request from them while it builds the exception, because the request is known then.
/// So the exception keeps none of these for its text, and no dump of its members can show them.
/// An exception without this object, such as one that a consumer creates, shows its properties as they are.
/// </remarks>
internal sealed record class AzuraCastShownValues
{
    /// <summary>
    /// Gets the text of <see cref="AzuraCastException.ErrorType"/>, or <see langword="null"/>.
    /// </summary>
    public string? ErrorType { get; init; }

    /// <summary>
    /// Gets the text of <see cref="AzuraCastException.FormattedMessage"/>, or <see langword="null"/>.
    /// </summary>
    public string? FormattedMessage { get; init; }

    /// <summary>
    /// Gets the names and the texts of <see cref="AzuraCastException.ExtraData"/>.
    /// </summary>
    public IReadOnlyList<KeyValuePair<string, string>> ExtraData { get; init; } = [];

    /// <summary>
    /// Gets the text of <see cref="AzuraCastException.ContentType"/>, or <see langword="null"/>.
    /// </summary>
    public string? ContentType { get; init; }

    /// <summary>
    /// Gets the text of <see cref="AzuraCastValidationException.FieldMessages"/>.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> FieldMessages { get; init; } = ReadOnlyDictionary<string, IReadOnlyList<string>>.Empty;

    /// <summary>
    /// Gets the text of <see cref="AzuraCastLiveDisconnectedException.DisconnectReason"/>, or <see langword="null"/>.
    /// </summary>
    public string? DisconnectReason { get; init; }

    /// <summary>
    /// Creates the values of an exception for an answer with the error JSON of AzuraCast.
    /// </summary>
    /// <param name="errorBody">The error body as it came.</param>
    /// <param name="kind">The kind of exception, of which only a validation has field messages.</param>
    /// <param name="shownType">The error type without the secrets of the request, or <see langword="null"/> for none.</param>
    /// <param name="shownMessage">The server's message without the secrets of the request, which the field messages are read from, or <see langword="null"/> for none.</param>
    /// <param name="redact">Removes the secrets of the request from a text of the server.</param>
    /// <returns>The values.</returns>
    public static AzuraCastShownValues ForErrorBody(AzuraCastErrorBody errorBody, AzuraCastErrorKind kind, string? shownType, string? shownMessage, Func<string, string> redact)
    {
        ArgumentNullException.ThrowIfNull(errorBody);
        ArgumentNullException.ThrowIfNull(redact);

        return new()
        {
            ErrorType = shownType,
            FormattedMessage = (errorBody.FormattedMessage is { } formatted) ? redact(formatted) : null,
            ExtraData = AzuraCastExtraDataText.Read(errorBody.ExtraData, redact),
            FieldMessages = (kind is AzuraCastErrorKind.Validation && shownMessage is not null)
                ? AzuraCastValidationMessages.Parse(shownMessage)
                : ReadOnlyDictionary<string, IReadOnlyList<string>>.Empty
        };
    }

    /// <summary>
    /// Creates the values of an exception whose only text of the server is its content type.
    /// </summary>
    /// <param name="contentType">The media type of the answer, or <see langword="null"/> for none.</param>
    /// <param name="requestUri">The URI of the request that the server answered.</param>
    /// <param name="apiKey">The key of the connection of the request, or <see langword="null"/> for none.</param>
    /// <param name="cookieValue">The value of the cookie of the request, or <see langword="null"/> for none.</param>
    /// <returns>The values.</returns>
    public static AzuraCastShownValues ForContentType(string? contentType, Uri requestUri, string? apiKey = null, string? cookieValue = null)
    {
        ArgumentNullException.ThrowIfNull(requestUri);

        string? shown = (contentType is null)
            ? null
            : AzuraCastRequestRedaction.Redact(contentType, requestUri, apiKey, cookieValue);

        return new() { ContentType = shown };
    }
}
