// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.Streamers;

/// <summary>
/// The <c language="text">Api_StationStreamerBroadcastRecording</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationStreamerBroadcastRecording
{
    /// <summary>
    /// The <c language="text">path</c> property of the AzuraCast API.
    /// </summary>
    public required string Path { get; init; }

    /// <summary>
    /// The <c language="text">size</c> property of the AzuraCast API.
    /// </summary>
    public required long Size { get; init; }

    /// <summary>
    /// The <c language="text">downloadUrl</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("downloadUrl")]
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string DownloadUrl { get; init; }
}
