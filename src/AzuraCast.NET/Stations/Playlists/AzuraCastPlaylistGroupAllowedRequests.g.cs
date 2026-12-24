// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// Which requests a member of a playlist group accepts.
/// </summary>
public enum AzuraCastPlaylistGroupAllowedRequests
{
    /// <summary>
    /// Requests for any song are accepted.
    /// </summary>
    [JsonStringEnumMemberName("any")]
    Any,

    /// <summary>
    /// Only requests for songs of the member playlist, or of its own members when it is a group, are accepted.
    /// </summary>
    [JsonStringEnumMemberName("playlist")]
    Playlist,

    /// <summary>
    /// No requests are accepted.
    /// </summary>
    [JsonStringEnumMemberName("none")]
    None
}
