// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

#pragma warning disable CA1716 // Public is the name of the area in the API's own tags (2026-12-13).
namespace AzuraCast.Api.Public.NowPlaying;
#pragma warning restore CA1716

/// <summary>
/// The <c language="text">Api_NowPlaying_CurrentSong</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastNowPlayingCurrentSong
{
    /// <summary>
    /// Song history unique identifier.
    /// </summary>
    public required long ShId { get; init; }

    /// <summary>
    /// UNIX timestamp when playback started.
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public required DateTimeOffset PlayedAt { get; init; }

    /// <summary>
    /// Duration of the song in seconds.
    /// </summary>
    /// <example>180</example>
    public required long Duration { get; init; }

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
    /// Indicates the current streamer that was connected, if available, or empty string if not.
    /// </summary>
    /// <example>Test DJ</example>
    public string? Streamer { get; init; }

    /// <summary>
    /// Indicates whether the song is a listener request.
    /// </summary>
    public required bool IsRequest { get; init; }

    /// <summary>
    /// The <c language="text">song</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastSong Song { get; init; }

    /// <summary>
    /// Elapsed time of the song's playback since it started.
    /// </summary>
    /// <example>25</example>
    public required long Elapsed { get; init; }

    /// <summary>
    /// Remaining time in the song, in seconds.
    /// </summary>
    /// <example>155</example>
    public required long Remaining { get; init; }
}
