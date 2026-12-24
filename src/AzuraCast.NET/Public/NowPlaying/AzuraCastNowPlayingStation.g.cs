// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

#pragma warning disable CA1716 // Public is the name of the area in the API's own tags (2026-12-13).
namespace AzuraCast.Api.Public.NowPlaying;
#pragma warning restore CA1716

/// <summary>
/// The <c language="text">Api_NowPlaying_Station</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastNowPlayingStation
{
    /// <summary>
    /// Station ID.
    /// </summary>
    /// <example>1</example>
    public required long Id { get; init; }

    /// <summary>
    /// Station name.
    /// </summary>
    /// <example>AzuraTest Radio</example>
    public required string Name { get; init; }

    /// <summary>
    /// Station "short code", used for URL and folder paths.
    /// </summary>
    /// <example>azuratest_radio</example>
    public required string Shortcode { get; init; }

    /// <summary>
    /// Station description.
    /// </summary>
    /// <example>An AzuraCast station!</example>
    public required string Description { get; init; }

    /// <summary>
    /// Which broadcasting software (frontend) the station uses.
    /// </summary>
    /// <example>shoutcast2</example>
    public required string Frontend { get; init; }

    /// <summary>
    /// Which AutoDJ software (backend) the station uses.
    /// </summary>
    /// <example>liquidsoap</example>
    public required string Backend { get; init; }

    /// <summary>
    /// The station's IANA time zone.
    /// </summary>
    /// <example>America/Chicago</example>
    public required string Timezone { get; init; }

    /// <summary>
    /// The full URL to listen to the default mount of the station.
    /// </summary>
    /// <example>http://localhost:8000/radio.mp3</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? ListenUrl { get; init; }

    /// <summary>
    /// The public URL of the station.
    /// </summary>
    /// <example>https://example.com/</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? Url { get; init; }

    /// <summary>
    /// The public player URL for the station.
    /// </summary>
    /// <example>https://example.com/public/example_station</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string PublicPlayerUrl { get; init; }

    /// <summary>
    /// The playlist download URL in PLS format.
    /// </summary>
    /// <example>https://example.com/public/example_station/playlist.pls</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string PlaylistPlsUrl { get; init; }

    /// <summary>
    /// The playlist download URL in M3U format.
    /// </summary>
    /// <example>https://example.com/public/example_station/playlist.m3u</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string PlaylistM3uUrl { get; init; }

    /// <summary>
    /// If the station is public (i.e. should be shown in listings of all stations).
    /// </summary>
    /// <example>true</example>
    public required bool IsPublic { get; init; }

    /// <summary>
    /// If the station has song requests enabled.
    /// </summary>
    /// <example>true</example>
    public required bool RequestsEnabled { get; init; }

    /// <summary>
    /// The <c language="text">mounts</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastNowPlayingStationMount> Mounts { get; init; }

    /// <summary>
    /// The <c language="text">remotes</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastNowPlayingStationRemote> Remotes { get; init; }

    /// <summary>
    /// If the station has HLS streaming enabled.
    /// </summary>
    /// <example>true</example>
    public required bool HlsEnabled { get; init; }

    /// <summary>
    /// If the HLS stream should be the default one for the station.
    /// </summary>
    /// <example>true</example>
    public required bool HlsIsDefault { get; init; }

    /// <summary>
    /// The full URL to listen to the HLS stream for the station.
    /// </summary>
    /// <example>https://example.com/hls/azuratest_radio/live.m3u8</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? HlsUrl { get; init; }

    /// <summary>
    /// HLS Listeners.
    /// </summary>
    /// <example>1</example>
    public required long HlsListeners { get; init; }
}
