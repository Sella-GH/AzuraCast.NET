// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// How often and when the AutoDJ plays a playlist.
/// </summary>
public enum AzuraCastPlaylistType
{
    /// <summary>
    /// General rotation, shuffled with the other standard playlists by weight.
    /// </summary>
    [JsonStringEnumMemberName("default")]
    Standard,

    /// <summary>
    /// Play once every set number of songs.
    /// </summary>
    [JsonStringEnumMemberName("once_per_x_songs")]
    OncePerXSongs,

    /// <summary>
    /// Play once every set number of minutes.
    /// </summary>
    [JsonStringEnumMemberName("once_per_x_minutes")]
    OncePerXMinutes,

    /// <summary>
    /// Play once per hour at a set minute.
    /// </summary>
    [JsonStringEnumMemberName("once_per_hour")]
    OncePerHour,

    /// <summary>
    /// A playlist whose use is defined by hand in the Liquidsoap configuration.
    /// </summary>
    [JsonStringEnumMemberName("custom")]
    Advanced
}
