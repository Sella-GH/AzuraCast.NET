// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Admin.Debugging;

/// <summary>
/// The <c language="text">Api_Admin_Debug_Station</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminDebugStation
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The <c language="text">clearQueueUrl</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("clearQueueUrl")]
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string ClearQueueUrl { get; init; }

    /// <summary>
    /// The <c language="text">getNextSongUrl</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("getNextSongUrl")]
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string GetNextSongUrl { get; init; }

    /// <summary>
    /// The <c language="text">getNowPlayingUrl</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("getNowPlayingUrl")]
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string GetNowPlayingUrl { get; init; }

    /// <summary>
    /// The <c language="text">clearComputedAutoCueUrl</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("clearComputedAutoCueUrl")]
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string ClearComputedAutoCueUrl { get; init; }

    /// <summary>
    /// The <c language="text">syncMediaAllowEmptyStorageUrl</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("syncMediaAllowEmptyStorageUrl")]
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string SyncMediaAllowEmptyStorageUrl { get; init; }
}
