// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// Where the songs of a playlist come from.
/// </summary>
public enum AzuraCastPlaylistSource
{
    /// <summary>
    /// A playlist of songs from the media of the station.
    /// </summary>
    [JsonStringEnumMemberName("songs")]
    Songs,

    /// <summary>
    /// A playlist group, which plays other playlists as its members.
    /// </summary>
    [JsonStringEnumMemberName("playlists")]
    Playlists,

    /// <summary>
    /// A playlist that plays audio from a remote URL.
    /// </summary>
    [JsonStringEnumMemberName("remote_url")]
    RemoteUrl,

    /// <summary>
    /// A playlist that plays the songs that listeners requested and that the AutoDJ skips while no request is pending.
    /// </summary>
    [JsonStringEnumMemberName("requests")]
    Requests
}
