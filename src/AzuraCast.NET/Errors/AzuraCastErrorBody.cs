using System.Collections.Generic;
using System.Text.Json;

namespace AzuraCast.Api.Errors;

/// <summary>
/// What an error answer's JSON body says, whether it came as <c language="text">Api_Error</c> or as <c language="text">Api_Status</c>.
/// </summary>
internal sealed record class AzuraCastErrorBody
{
    /// <summary>
    /// Gets AzuraCast's programmatic class of the error, or <see langword="null"/> for the <c language="text">Api_Status</c> shape.
    /// </summary>
    public string? Type { get; init; }

    /// <summary>
    /// Gets AzuraCast's numeric code of the error, or <see langword="null"/> for the <c language="text">Api_Status</c> shape.
    /// </summary>
    public long? Code { get; init; }

    /// <summary>
    /// Gets the server's message.
    /// </summary>
    public required string Message { get; init; }

    /// <summary>
    /// Gets the server's HTML-formatted message, or <see langword="null"/> when it sent none.
    /// </summary>
    public string? FormattedMessage { get; init; }

    /// <summary>
    /// Gets the server's supplemental data, empty when it sent none.
    /// </summary>
    public required IReadOnlyDictionary<string, JsonElement> ExtraData { get; init; }
}
