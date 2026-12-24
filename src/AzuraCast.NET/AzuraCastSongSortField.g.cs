// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The field by which a list of songs is sorted.
/// </summary>
public enum AzuraCastSongSortField
{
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
    Genre
}
