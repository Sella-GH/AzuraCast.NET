// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The <c language="text">Api_StationPlaylistQueue</c> schema of the AzuraCast API.
/// </summary>
[SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "The name follows the schema in the AzuraCast API, and the type is a plain record, not a .NET Queue (2026-12-13).")]
public sealed record class AzuraCastStationPlaylistQueue
{
    /// <summary>
    /// ID of the StationPlaylistMedia record associating this track with the playlist.
    /// </summary>
    /// <example>1</example>
    public long SpmId { get; init; }

    /// <summary>
    /// ID of the StationMedia record associating this track with the media.
    /// </summary>
    /// <example>1</example>
    public long MediaId { get; init; }

    /// <summary>
    /// The song's 32-character unique identifier hash.
    /// </summary>
    /// <example>9f33bbc912c19603e51be8e0987d076b</example>
    public string SongId
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The song artist.
    /// </summary>
    /// <example>Chet Porter</example>
    public string Artist
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The song title.
    /// </summary>
    /// <example>Aluko River</example>
    public string Title
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The UNIX timestamp when this specific track was last played.
    /// </summary>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset? LastPlayed { get; init; }
}
