// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">Api_Error</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastError
{
    /// <summary>
    /// The numeric code of the error.
    /// </summary>
    /// <example>500</example>
    public required long Code { get; init; }

    /// <summary>
    /// The programmatic class of error.
    /// </summary>
    /// <example>NotLoggedInException</example>
    public required string Type { get; init; }

    /// <summary>
    /// The text description of the error.
    /// </summary>
    /// <example>Error description.</example>
    public required string Message { get; init; }

    /// <summary>
    /// The HTML-formatted text description of the error.
    /// </summary>
    /// <example>&lt;b&gt;Error description.&lt;/b&gt;&lt;br&gt;Detailed error text.</example>
    public string? FormattedMessage { get; init; }

    /// <summary>
    /// Stack traces and other supplemental data.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<JsonElement>))]
    public required IReadOnlyDictionary<string, JsonElement> ExtraData { get; init; }

    /// <summary>
    /// Used for API calls that expect an \Entity\Api\Status type response.
    /// </summary>
    /// <example>false</example>
    public required bool Success { get; init; }
}
