using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;

namespace AzuraCast.Api.Errors;

/// <summary>
/// What the mapper found out about an error answer: the properties that every exception of the tree shares, and the kind that selects its type.
/// </summary>
internal sealed record class AzuraCastErrorDetails
{
    /// <summary>
    /// Gets the subtype to create.
    /// </summary>
    public required AzuraCastErrorKind Kind { get; init; }

    /// <summary>
    /// Gets the message of the exception.
    /// </summary>
    public required string Message { get; init; }

    /// <summary>
    /// Gets the HTTP method of the request.
    /// </summary>
    public required HttpMethod Method { get; init; }

    /// <summary>
    /// Gets the path of the request.
    /// </summary>
    public required string RequestPath { get; init; }

    /// <summary>
    /// Gets the HTTP status of the answer.
    /// </summary>
    public required HttpStatusCode StatusCode { get; init; }

    /// <summary>
    /// Gets AzuraCast's error type, or <see langword="null"/> for none.
    /// </summary>
    public string? ErrorType { get; init; }

    /// <summary>
    /// Gets AzuraCast's error code, or <see langword="null"/> for none.
    /// </summary>
    public long? ErrorCode { get; init; }

    /// <summary>
    /// Gets AzuraCast's formatted message, or <see langword="null"/> for none.
    /// </summary>
    public string? FormattedMessage { get; init; }

    /// <summary>
    /// Gets AzuraCast's supplemental data.
    /// </summary>
    public required IReadOnlyDictionary<string, JsonElement> ExtraData { get; init; }

    /// <summary>
    /// Gets the content type of an answer without an error body, or <see langword="null"/>.
    /// </summary>
    public string? ContentType { get; init; }

    /// <summary>
    /// Gets the excerpt of an answer without an error body, or <see langword="null"/>.
    /// </summary>
    public string? ResponseExcerpt { get; init; }

    /// <summary>
    /// Gets the server's message as it came, which the field messages are read from, or <see langword="null"/> for none.
    /// </summary>
    public string? ServerMessage { get; init; }

    /// <summary>
    /// Gets the wait the server asked for, or <see langword="null"/> for none.
    /// </summary>
    public TimeSpan? RetryAfter { get; init; }

    /// <summary>
    /// Gets what the text of the exception shows for the server's text, without the secrets of the request, or <see langword="null"/> when the details hold no such text.
    /// </summary>
    public AzuraCastShownValues? Shown { get; init; }
}
