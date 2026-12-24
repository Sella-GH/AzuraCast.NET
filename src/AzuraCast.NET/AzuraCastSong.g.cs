// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">Api_Song</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastSong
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
    /// The song's 32-character unique identifier hash.
    /// </summary>
    /// <example>9f33bbc912c19603e51be8e0987d076b</example>
    public string Id
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// URL to the album artwork (if available).
    /// </summary>
    /// <example>https://example.com/1200/1200</example>
    public string Art
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">custom_fields</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<string?>))]
    public IReadOnlyDictionary<string, string?> CustomFields
    {
        get;
        init => field = value ?? new Dictionary<string, string?>(StringComparer.Ordinal);
    } = new Dictionary<string, string?>(StringComparer.Ordinal);
}
