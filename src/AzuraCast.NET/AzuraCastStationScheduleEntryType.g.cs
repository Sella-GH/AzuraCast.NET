// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The type of this schedule entry.
/// </summary>
public enum AzuraCastStationScheduleEntryType
{
    /// <summary>
    /// A schedule entry that plays a playlist.
    /// </summary>
    [JsonStringEnumMemberName("playlist")]
    Playlist,

    /// <summary>
    /// A schedule entry that lets a streamer or DJ broadcast live.
    /// </summary>
    [JsonStringEnumMemberName("streamer")]
    Streamer
}
