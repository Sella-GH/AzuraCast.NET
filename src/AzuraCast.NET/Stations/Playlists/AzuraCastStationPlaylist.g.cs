// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The combination StationPlaylist and HasLinks and Api_StationPlaylistComputedFields of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationPlaylist
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    /// <example>Test Playlist</example>
    public string Name
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">description</c> property of the AzuraCast API.
    /// </summary>
    /// <example>A playlist containing my favorite songs</example>
    public string? Description { get; init; }

    /// <summary>
    /// The <c language="text">type</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastPlaylistType Type { get; init; }

    /// <summary>
    /// The <c language="text">source</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastPlaylistSource Source { get; init; }

    /// <summary>
    /// The <c language="text">order</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastPlaylistOrder Order { get; init; }

    /// <summary>
    /// The <c language="text">remote_url</c> property of the AzuraCast API.
    /// </summary>
    /// <example>https://remote-url.example.com/stream.mp3</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? RemoteUrl { get; init; }

    /// <summary>
    /// The <c language="text">remote_type</c> property of the AzuraCast API.
    /// </summary>
    /// <example>stream</example>
    public AzuraCastPlaylistRemoteType? RemoteType { get; init; }

    /// <summary>
    /// The total time (in seconds) that Liquidsoap should buffer remote URL streams.
    /// </summary>
    /// <example>0</example>
    public long RemoteBuffer { get; init; }

    /// <summary>
    /// The <c language="text">is_enabled</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    public bool IsEnabled { get; init; }

    /// <summary>
    /// If yes, do not send jingle metadata to AutoDJ or trigger web hooks.
    /// </summary>
    /// <example>false</example>
    public bool IsJingle { get; init; }

    /// <summary>
    /// The <c language="text">play_per_songs</c> property of the AzuraCast API.
    /// </summary>
    /// <example>5</example>
    public long PlayPerSongs { get; init; }

    /// <summary>
    /// The <c language="text">play_per_minutes</c> property of the AzuraCast API.
    /// </summary>
    /// <example>120</example>
    public long PlayPerMinutes { get; init; }

    /// <summary>
    /// The <c language="text">play_per_hour_minute</c> property of the AzuraCast API.
    /// </summary>
    /// <example>15</example>
    public long PlayPerHourMinute { get; init; }

    /// <summary>
    /// The relative weight of the playlist.
    /// </summary>
    /// <remarks>
    /// Larger numbers play more often than playlists with lower number weights.
    /// </remarks>
    /// <example>3</example>
    public long Weight { get; init; }

    /// <summary>
    /// The <c language="text">include_in_requests</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    public bool IncludeInRequests { get; init; }

    /// <summary>
    /// Whether this playlist's media is included in 'on demand' download/streaming if enabled.
    /// </summary>
    /// <example>true</example>
    public bool IncludeInOnDemand { get; init; }

    /// <summary>
    /// The options of the AzuraCast backend for the playlist.
    /// </summary>
    /// <remarks>
    /// The library skips an entry that it does not know, the empty text of a playlist without options included, because the server stores the list without a check.
    /// </remarks>
    [JsonConverter(typeof(AzuraCastLenientEnumListConverter<AzuraCastPlaylistBackendOption>))]
    public IReadOnlyList<AzuraCastPlaylistBackendOption> BackendOptions
    {
        get;
        init => field = value ?? [];
    } = [];

    /// <summary>
    /// The <c language="text">avoid_duplicates</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    public bool AvoidDuplicates { get; init; }

    /// <summary>
    /// Don't reset this playlist's queue when the station is restarted or its configuration is rewritten.
    /// </summary>
    /// <example>false</example>
    public bool PreserveQueueOnRestart { get; init; }

    /// <summary>
    /// The time windows of the schedule of the playlist.
    /// </summary>
    /// <remarks>
    /// A request that sends the list replaces the schedule, so the server deletes every window that the list does not name by its ID, and a request without the list or with null keeps the schedule.
    /// </remarks>
    public IReadOnlyList<AzuraCastStationSchedule> ScheduleItems
    {
        get;
        init => field = value ?? [];
    } = [];

    /// <summary>
    /// The <c language="text">podcasts</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<JsonElement> Podcasts
    {
        get;
        init => field = value ?? [];
    } = [];

    /// <summary>
    /// The <c language="text">playlists</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<JsonElement> Playlists
    {
        get;
        init => field = value ?? [];
    } = [];

    /// <summary>
    /// The <c language="text">queue_reset_at</c> property of the AzuraCast API.
    /// </summary>
    public DateTimeOffset? QueueResetAt { get; init; }

    /// <summary>
    /// The <c language="text">links</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<JsonElement>))]
    public IReadOnlyDictionary<string, JsonElement> Links
    {
        get;
        init => field = value ?? new Dictionary<string, JsonElement>(StringComparer.Ordinal);
    } = new Dictionary<string, JsonElement>(StringComparer.Ordinal);

    /// <summary>
    /// A URL-safe version of the playlist name.
    /// </summary>
    public string ShortName
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The number of songs in the playlist, if it is a song-based playlist.
    /// </summary>
    /// <example>25</example>
    public long? NumSongs { get; init; }

    /// <summary>
    /// The total length of the playlist in seconds, if it is a song-based playlist.
    /// </summary>
    /// <example>3600</example>
    public double? TotalLength { get; init; }

    /// <summary>
    /// The parent groups that this playlist is a member of.
    /// </summary>
    public IReadOnlyList<AzuraCastStationPlaylistParentGroup> PlaylistGroups
    {
        get;
        init => field = value ?? [];
    } = [];
}
