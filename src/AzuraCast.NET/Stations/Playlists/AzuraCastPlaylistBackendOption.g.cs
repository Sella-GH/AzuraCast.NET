// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// An option of the AzuraCast backend for a playlist.
/// </summary>
public enum AzuraCastPlaylistBackendOption
{
    /// <summary>
    /// Interrupt other songs to play at the scheduled time.
    /// </summary>
    [JsonStringEnumMemberName("interrupt")]
    Interrupt,

    /// <summary>
    /// Play only one track at the scheduled time.
    /// </summary>
    [JsonStringEnumMemberName("single_track")]
    SingleTrack,

    /// <summary>
    /// Merge the playlist to play as a single track.
    /// </summary>
    [JsonStringEnumMemberName("merge")]
    Merge,

    /// <summary>
    /// A retired option, which a server that was upgraded from an old version can still hold and which has no effect.
    /// </summary>
    [JsonStringEnumMemberName("loop_once")]
    LoopOnce
}
