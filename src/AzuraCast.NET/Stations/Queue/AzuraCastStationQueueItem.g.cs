// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Queue;

/// <summary>
/// The combination Api_NowPlaying_StationQueue and Api_StationQueueDetailed of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationQueueItem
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

    /// <summary>
    /// The <c language="text">links</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<string>))]
    public IReadOnlyDictionary<string, string> Links
    {
        get;
        init => field = value ?? new Dictionary<string, string>(StringComparer.Ordinal);
    } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>
    /// Indicates whether the song has been sent to the AutoDJ.
    /// </summary>
    public bool SentToAutodj { get; init; }

    /// <summary>
    /// Indicates whether the song has already been marked as played.
    /// </summary>
    public bool IsPlayed { get; init; }

    /// <summary>
    /// Custom AutoDJ playback URI, if it exists.
    /// </summary>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? AutodjCustomUri { get; init; }

    /// <summary>
    /// Log entries on how the specific queue item was picked by the AutoDJ.
    /// </summary>
    public IReadOnlyList<JsonElement>? Log { get; init; }
}
