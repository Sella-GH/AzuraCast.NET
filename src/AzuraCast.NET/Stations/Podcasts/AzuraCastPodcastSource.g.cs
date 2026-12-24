// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.Podcasts;

/// <summary>
/// Where the episodes of a podcast come from.
/// </summary>
public enum AzuraCastPodcastSource
{
    /// <summary>
    /// Episodes whose audio is uploaded to each episode.
    /// </summary>
    [JsonStringEnumMemberName("manual")]
    Manual,

    /// <summary>
    /// Episodes made from the media of a station playlist.
    /// </summary>
    [JsonStringEnumMemberName("playlist")]
    Playlist
}
