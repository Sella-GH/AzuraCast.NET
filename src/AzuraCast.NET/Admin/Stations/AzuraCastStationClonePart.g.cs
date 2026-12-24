// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Admin.Stations;

/// <summary>
/// A part of the original station that the new station takes over when a station is cloned.
/// </summary>
public enum AzuraCastStationClonePart
{
    /// <summary>
    /// The media storage location, which the new station shares with the original instead of getting its own.
    /// </summary>
    [JsonStringEnumMemberName("media_storage")]
    MediaStorage,

    /// <summary>
    /// The recordings storage location, which the new station shares with the original instead of getting its own.
    /// </summary>
    [JsonStringEnumMemberName("recordings_storage")]
    RecordingsStorage,

    /// <summary>
    /// The podcasts storage location, which the new station shares with the original instead of getting its own.
    /// </summary>
    [JsonStringEnumMemberName("podcasts_storage")]
    PodcastsStorage,

    /// <summary>
    /// Copies of the playlists with their schedules, and with their media and folders when the media storage is shared too.
    /// </summary>
    [JsonStringEnumMemberName("playlists")]
    Playlists,

    /// <summary>
    /// Copies of the mount points, instead of the default mount points of a new station.
    /// </summary>
    [JsonStringEnumMemberName("mounts")]
    Mounts,

    /// <summary>
    /// Copies of the remote relays.
    /// </summary>
    [JsonStringEnumMemberName("remotes")]
    Remotes,

    /// <summary>
    /// Copies of the streamers with their schedules.
    /// </summary>
    [JsonStringEnumMemberName("streamers")]
    Streamers,

    /// <summary>
    /// Copies of the permissions that roles hold for the station.
    /// </summary>
    [JsonStringEnumMemberName("permissions")]
    Permissions,

    /// <summary>
    /// Copies of the webhooks.
    /// </summary>
    [JsonStringEnumMemberName("webhooks")]
    Webhooks
}
