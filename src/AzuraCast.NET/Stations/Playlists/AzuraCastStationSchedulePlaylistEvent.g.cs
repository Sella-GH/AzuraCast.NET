// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The <c language="text">Api_StationSchedulePlaylistEvent</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationSchedulePlaylistEvent
{
    /// <summary>
    /// The unique identifier of the playlist.
    /// </summary>
    /// <example>1</example>
    public required long Id { get; init; }

    /// <summary>
    /// The playlist name representing the event title.
    /// </summary>
    /// <example>Example Playlist</example>
    public required string Title { get; init; }

    /// <summary>
    /// The type of this schedule event.
    /// </summary>
    /// <example>playlist</example>
    public required string Type { get; init; }

    /// <summary>
    /// The start time of this schedule event, in ISO 8601 format.
    /// </summary>
    /// <example>2020-02-19T03:00:00-06:00</example>
    public required string Start { get; init; }

    /// <summary>
    /// The end time of this schedule event, in ISO 8601 format.
    /// </summary>
    /// <example>2020-02-19T05:00:00-06:00</example>
    public required string End { get; init; }

    /// <summary>
    /// The API URL used to edit the underlying playlist.
    /// </summary>
    /// <example>/api/station/1/playlist/1</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string EditUrl { get; init; }

    /// <summary>
    /// The <c language="text">source</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastPlaylistSource Source { get; init; }

    /// <summary>
    /// The <c language="text">order</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastPlaylistOrder Order { get; init; }

    /// <summary>
    /// The <c language="text">playlist_type</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastPlaylistType PlaylistType { get; init; }

    /// <summary>
    /// The <c language="text">play_per_songs</c> property of the AzuraCast API.
    /// </summary>
    /// <example>0</example>
    public required long PlayPerSongs { get; init; }

    /// <summary>
    /// The <c language="text">play_per_minutes</c> property of the AzuraCast API.
    /// </summary>
    /// <example>0</example>
    public required long PlayPerMinutes { get; init; }

    /// <summary>
    /// The <c language="text">play_per_hour_minute</c> property of the AzuraCast API.
    /// </summary>
    /// <example>0</example>
    public required long PlayPerHourMinute { get; init; }

    /// <summary>
    /// The <c language="text">weight</c> property of the AzuraCast API.
    /// </summary>
    /// <example>3</example>
    public required long Weight { get; init; }

    /// <summary>
    /// The <c language="text">is_jingle</c> property of the AzuraCast API.
    /// </summary>
    /// <example>false</example>
    public required bool IsJingle { get; init; }

    /// <summary>
    /// The <c language="text">include_in_on_demand</c> property of the AzuraCast API.
    /// </summary>
    /// <example>false</example>
    public required bool IncludeInOnDemand { get; init; }

    /// <summary>
    /// The <c language="text">avoid_duplicates</c> property of the AzuraCast API.
    /// </summary>
    /// <example>false</example>
    public required bool AvoidDuplicates { get; init; }

    /// <summary>
    /// True if this playlist is a group member and an ancestor group's schedule covers this entire event, so it plays via that group instead of on its own.
    /// </summary>
    /// <remarks>
    /// Partially covered events report false.
    /// </remarks>
    /// <example>false</example>
    public required bool PlaysViaGroupSchedule { get; init; }

    /// <summary>
    /// The <c language="text">members</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationScheduleGroupMember> Members { get; init; }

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
    /// The remote URL, if this is a remote URL playlist.
    /// </summary>
    /// <example>https://example.com/stream</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? RemoteUrl { get; init; }

    /// <summary>
    /// The <c language="text">remote_type</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastPlaylistRemoteType? RemoteType { get; init; }
}
