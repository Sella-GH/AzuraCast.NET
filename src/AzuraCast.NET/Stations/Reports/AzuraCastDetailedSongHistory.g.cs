// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_DetailedSongHistory</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastDetailedSongHistory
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
    /// Number of listeners when the song playback started.
    /// </summary>
    /// <example>94</example>
    public long ListenersStart { get; init; }

    /// <summary>
    /// Number of listeners when song playback ended.
    /// </summary>
    /// <example>105</example>
    public long ListenersEnd { get; init; }

    /// <summary>
    /// The sum total change of listeners between the song's start and ending.
    /// </summary>
    /// <example>11</example>
    public long DeltaTotal { get; init; }

    /// <summary>
    /// Whether the entry is visible on public playlists.
    /// </summary>
    /// <example>true</example>
    public bool IsVisible { get; init; }
}
