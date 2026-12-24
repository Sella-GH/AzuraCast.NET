// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The <c language="text">Api_StationMedia</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationMedia
{
    /// <summary>
    /// The song title, usually "Artist - Title".
    /// </summary>
    /// <example>Chet Porter - Aluko River</example>
    public string Text
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The song artist.
    /// </summary>
    /// <example>Chet Porter</example>
    public string? Artist { get; init; }

    /// <summary>
    /// The song title.
    /// </summary>
    /// <example>Aluko River</example>
    public string? Title { get; init; }

    /// <summary>
    /// The song album.
    /// </summary>
    /// <example>Moving Castle</example>
    public string? Album { get; init; }

    /// <summary>
    /// The song genre.
    /// </summary>
    /// <example>Rock</example>
    public string? Genre { get; init; }

    /// <summary>
    /// The International Standard Recording Code (ISRC) of the file.
    /// </summary>
    /// <example>US28E1600021</example>
    public string? Isrc { get; init; }

    /// <summary>
    /// Lyrics to the song.
    /// </summary>
    public string? Lyrics { get; init; }

    /// <summary>
    /// The <c language="text">links</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<string>))]
    public IReadOnlyDictionary<string, string> Links
    {
        get;
        init => field = value ?? new Dictionary<string, string>(StringComparer.Ordinal);
    } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>
    /// The media's identifier.
    /// </summary>
    /// <example>1</example>
    public long Id { get; init; }

    /// <summary>
    /// A unique identifier for this specific media item in the station's library.
    /// </summary>
    /// <remarks>
    /// Each entry in the media table has a unique ID, even if it refers to a song that exists elsewhere.
    /// </remarks>
    /// <example>69b536afc7ebbf16457b8645</example>
    public string UniqueId
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The media file's 32-character unique song identifier hash.
    /// </summary>
    /// <remarks>
    /// This hash is based on track metadata, so the same song uploaded multiple times will have the same <c language="text">song_id</c>.
    /// </remarks>
    /// <example>9f33bbc912c19603e51be8e0987d076b</example>
    public string SongId
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// URL to the album art.
    /// </summary>
    /// <example>https://example.com/1200/1200</example>
    public string Art
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The relative path of the media file.
    /// </summary>
    /// <example>test.mp3</example>
    public string Path
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The size of the media file in bytes.
    /// </summary>
    /// <example>4194304</example>
    public long Size { get; init; }

    /// <summary>
    /// The UNIX timestamp when the database was last modified.
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset Mtime { get; init; }

    /// <summary>
    /// The UNIX timestamp when the item was first imported into the database.
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset UploadedAt { get; init; }

    /// <summary>
    /// The latest time (UNIX timestamp) when album art was updated.
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset ArtUpdatedAt { get; init; }

    /// <summary>
    /// The song duration in seconds.
    /// </summary>
    /// <example>240</example>
    public double Length { get; init; }

    /// <summary>
    /// The formatted song duration (in mm:ss format).
    /// </summary>
    /// <example>4:00</example>
    public string LengthText
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// A hash-map array represented as an object.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<JsonElement>))]
    public IReadOnlyDictionary<string, JsonElement> CustomFields
    {
        get;
        init => field = value ?? new Dictionary<string, JsonElement>(StringComparer.Ordinal);
    } = new Dictionary<string, JsonElement>(StringComparer.Ordinal);

    /// <summary>
    /// A hash-map array represented as an object.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<JsonElement>))]
    public IReadOnlyDictionary<string, JsonElement> ExtraMetadata
    {
        get;
        init => field = value ?? new Dictionary<string, JsonElement>(StringComparer.Ordinal);
    } = new Dictionary<string, JsonElement>(StringComparer.Ordinal);

    /// <summary>
    /// The <c language="text">playlists</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<AzuraCastStationMediaPlaylistOrInt64> Playlists
    {
        get;
        init => field = value ?? [];
    } = [];
}
