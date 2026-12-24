// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// A part of a playlist that a clone copies.
/// </summary>
public enum AzuraCastPlaylistClonePart
{
    /// <summary>
    /// The scheduled playback times.
    /// </summary>
    [JsonStringEnumMemberName("schedule")]
    Schedule,

    /// <summary>
    /// The associated media and folders.
    /// </summary>
    [JsonStringEnumMemberName("media")]
    Media,

    /// <summary>
    /// The associated playlists of a playlist group.
    /// </summary>
    [JsonStringEnumMemberName("members")]
    Members
}
