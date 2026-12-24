// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The order in which the AutoDJ plays the songs of a playlist.
/// </summary>
public enum AzuraCastPlaylistOrder
{
    /// <summary>
    /// A random song each time the queue is filled.
    /// </summary>
    [JsonStringEnumMemberName("random")]
    Random,

    /// <summary>
    /// The whole playlist shuffled once and then played through in that order.
    /// </summary>
    [JsonStringEnumMemberName("shuffle")]
    Shuffle,

    /// <summary>
    /// The order of the playlist, as set by hand.
    /// </summary>
    [JsonStringEnumMemberName("sequential")]
    Sequential
}
