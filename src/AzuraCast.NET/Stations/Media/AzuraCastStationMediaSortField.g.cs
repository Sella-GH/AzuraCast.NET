// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The field by which the media files of a station are sorted.
/// </summary>
public enum AzuraCastStationMediaSortField
{
    /// <summary>
    /// The path of the file below the media root.
    /// </summary>
    [JsonStringEnumMemberName("path")]
    Path,

    /// <summary>
    /// The title of the song.
    /// </summary>
    [JsonStringEnumMemberName("title")]
    Title,

    /// <summary>
    /// The artist of the song.
    /// </summary>
    [JsonStringEnumMemberName("artist")]
    Artist,

    /// <summary>
    /// The album of the song.
    /// </summary>
    [JsonStringEnumMemberName("album")]
    Album,

    /// <summary>
    /// The genre of the song.
    /// </summary>
    [JsonStringEnumMemberName("genre")]
    Genre,

    /// <summary>
    /// The length of the song.
    /// </summary>
    [JsonStringEnumMemberName("length")]
    Length,

    /// <summary>
    /// The time at which the file was last modified.
    /// </summary>
    [JsonStringEnumMemberName("mtime")]
    Mtime
}
