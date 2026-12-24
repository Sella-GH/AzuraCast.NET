// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">Api_UploadedRecordStatus</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastUploadedRecordStatus
{
    /// <summary>
    /// The <c language="text">hasRecord</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("hasRecord")]
    public required bool HasRecord { get; init; }

    /// <summary>
    /// The <c language="text">url</c> property of the AzuraCast API.
    /// </summary>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? Url { get; init; }
}
