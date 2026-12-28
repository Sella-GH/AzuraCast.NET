// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api.PublicApi.Stations;

/// <summary>
/// The <c language="text">Api_StationOnDemand</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationOnDemand
{
    /// <summary>
    /// Track ID unique identifier.
    /// </summary>
    /// <example>1</example>
    public string TrackId
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// URL to download/play track.
    /// </summary>
    /// <example>/api/station/1/ondemand/download/1</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string DownloadUrl
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">media</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastSong Media { get; init; }

    /// <summary>
    /// The <c language="text">playlist</c> property of the AzuraCast API.
    /// </summary>
    public string Playlist
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;
}
