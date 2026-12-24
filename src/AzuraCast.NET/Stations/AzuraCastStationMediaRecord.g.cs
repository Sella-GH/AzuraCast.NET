// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations;

/// <summary>
/// The <c language="text">Api_Station_MediaRecord</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationMediaRecord
{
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
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">song_id</c> property of the AzuraCast API.
    /// </summary>
    public required string SongId { get; init; }

    /// <summary>
    /// The <c language="text">text</c> property of the AzuraCast API.
    /// </summary>
    public string? Text { get; init; }

    /// <summary>
    /// The <c language="text">artist</c> property of the AzuraCast API.
    /// </summary>
    public string? Artist { get; init; }

    /// <summary>
    /// The <c language="text">title</c> property of the AzuraCast API.
    /// </summary>
    public string? Title { get; init; }

    /// <summary>
    /// The <c language="text">album</c> property of the AzuraCast API.
    /// </summary>
    public string? Album { get; init; }

    /// <summary>
    /// The <c language="text">unique_id</c> property of the AzuraCast API.
    /// </summary>
    public required string UniqueId { get; init; }

    /// <summary>
    /// The <c language="text">genre</c> property of the AzuraCast API.
    /// </summary>
    public string? Genre { get; init; }

    /// <summary>
    /// The <c language="text">lyrics</c> property of the AzuraCast API.
    /// </summary>
    public string? Lyrics { get; init; }

    /// <summary>
    /// The <c language="text">isrc</c> property of the AzuraCast API.
    /// </summary>
    public string? Isrc { get; init; }

    /// <summary>
    /// The <c language="text">length</c> property of the AzuraCast API.
    /// </summary>
    public required double Length { get; init; }

    /// <summary>
    /// The <c language="text">size</c> property of the AzuraCast API.
    /// </summary>
    public required long Size { get; init; }

    /// <summary>
    /// The <c language="text">path</c> property of the AzuraCast API.
    /// </summary>
    public required string Path { get; init; }

    /// <summary>
    /// The <c language="text">mtime</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public required DateTimeOffset Mtime { get; init; }

    /// <summary>
    /// The <c language="text">uploaded_at</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public required DateTimeOffset UploadedAt { get; init; }

    /// <summary>
    /// The <c language="text">art_updated_at</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public required DateTimeOffset ArtUpdatedAt { get; init; }
}
