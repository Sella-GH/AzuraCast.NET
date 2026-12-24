// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The kind of remote URL that a remote playlist plays from.
/// </summary>
public enum AzuraCastPlaylistRemoteType
{
    /// <summary>
    /// An Icecast or Shoutcast stream URL.
    /// </summary>
    [JsonStringEnumMemberName("stream")]
    Stream,

    /// <summary>
    /// The URL of an M3U or PLS playlist.
    /// </summary>
    [JsonStringEnumMemberName("playlist")]
    Playlist,

    /// <summary>
    /// Any other remote URL, such as a file or an HLS stream.
    /// </summary>
    [JsonStringEnumMemberName("other")]
    Other
}
