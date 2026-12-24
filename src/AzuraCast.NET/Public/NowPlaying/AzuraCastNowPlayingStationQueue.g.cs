// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

#pragma warning disable CA1716 // Public is the name of the area in the API's own tags (2026-12-13).
namespace AzuraCast.Api.Public.NowPlaying;
#pragma warning restore CA1716

/// <summary>
/// The <c language="text">Api_NowPlaying_StationQueue</c> schema of the AzuraCast API.
/// </summary>
[SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "The name follows the schema in the AzuraCast API, and the type is a plain record, not a .NET Queue (2026-12-13).")]
public sealed record class AzuraCastNowPlayingStationQueue
{
    /// <summary>
    /// UNIX timestamp when the AutoDJ is expected to queue the song for playback.
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public required DateTimeOffset CuedAt { get; init; }

    /// <summary>
    /// UNIX timestamp when playback is expected to start.
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset? PlayedAt { get; init; }

    /// <summary>
    /// Duration of the song in seconds.
    /// </summary>
    /// <example>180</example>
    public required double Duration { get; init; }

    /// <summary>
    /// Indicates the playlist that the song was played from, if available, or empty string if not.
    /// </summary>
    /// <example>Top 100</example>
    public string? Playlist { get; init; }

    /// <summary>
    /// Names of the playlist group chain the song was picked through if played from a group.
    /// </summary>
    public IReadOnlyList<string>? PlaylistChain { get; init; }

    /// <summary>
    /// The source of the playlist that the song was played from, if available.
    /// </summary>
    public AzuraCastPlaylistSource? PlaylistSource { get; init; }

    /// <summary>
    /// Indicates whether the song is a listener request.
    /// </summary>
    public required bool IsRequest { get; init; }

    /// <summary>
    /// The <c language="text">song</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastSong Song { get; init; }
}
