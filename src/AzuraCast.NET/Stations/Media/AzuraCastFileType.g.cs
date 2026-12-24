// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The kind of an entry in the media file list of a station.
/// </summary>
public enum AzuraCastFileType
{
    /// <summary>
    /// A directory of the media storage.
    /// </summary>
    [JsonStringEnumMemberName("directory")]
    Directory,

    /// <summary>
    /// A media file that AzuraCast has processed.
    /// </summary>
    [JsonStringEnumMemberName("media")]
    Media,

    /// <summary>
    /// An image file that serves as cover art.
    /// </summary>
    [JsonStringEnumMemberName("cover_art")]
    CoverArt,

    /// <summary>
    /// A file that AzuraCast could not process as media.
    /// </summary>
    [JsonStringEnumMemberName("unprocessable_file")]
    UnprocessableFile,

    /// <summary>
    /// Any other file, such as one that AzuraCast has not processed yet or one of a type that it never processes.
    /// </summary>
    [JsonStringEnumMemberName("other")]
    Other
}
