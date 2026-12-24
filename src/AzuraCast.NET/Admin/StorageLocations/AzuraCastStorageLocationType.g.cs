// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Admin.StorageLocations;

/// <summary>
/// The purpose for which a storage location is used.
/// </summary>
public enum AzuraCastStorageLocationType
{
    /// <summary>
    /// A location that stores backups.
    /// </summary>
    [JsonStringEnumMemberName("backup")]
    Backup,

    /// <summary>
    /// A location that stores the media files of a station.
    /// </summary>
    [JsonStringEnumMemberName("station_media")]
    StationMedia,

    /// <summary>
    /// A location that stores the recordings of a station.
    /// </summary>
    [JsonStringEnumMemberName("station_recordings")]
    StationRecordings,

    /// <summary>
    /// A location that stores the podcasts of a station.
    /// </summary>
    [JsonStringEnumMemberName("station_podcasts")]
    StationPodcasts
}
