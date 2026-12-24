// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">Api_Notification</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastNotification
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The <c language="text">title</c> property of the AzuraCast API.
    /// </summary>
    public required string Title { get; init; }

    /// <summary>
    /// The <c language="text">body</c> property of the AzuraCast API.
    /// </summary>
    public required string Body { get; init; }

    /// <summary>
    /// The <c language="text">type</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastFlashLevel Type { get; init; }

    /// <summary>
    /// The <c language="text">actionLabel</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("actionLabel")]
    public string? ActionLabel { get; init; }

    /// <summary>
    /// The <c language="text">actionUrl</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("actionUrl")]
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? ActionUrl { get; init; }
}
