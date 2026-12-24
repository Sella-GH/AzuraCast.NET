// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Podcasts;

/// <summary>
/// The <c language="text">Api_PodcastEpisode</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastPodcastEpisode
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
    public string Id
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">title</c> property of the AzuraCast API.
    /// </summary>
    public string Title
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">link</c> property of the AzuraCast API.
    /// </summary>
    public string? Link { get; init; }

    /// <summary>
    /// The <c language="text">description</c> property of the AzuraCast API.
    /// </summary>
    public string Description
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">description_short</c> property of the AzuraCast API.
    /// </summary>
    public string DescriptionShort
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <see langword="explicit"/> property of the AzuraCast API.
    /// </summary>
    public bool Explicit { get; init; }

    /// <summary>
    /// The <c language="text">season_number</c> property of the AzuraCast API.
    /// </summary>
    public long? SeasonNumber { get; init; }

    /// <summary>
    /// The <c language="text">episode_number</c> property of the AzuraCast API.
    /// </summary>
    public long? EpisodeNumber { get; init; }

    /// <summary>
    /// The <c language="text">created_at</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The <c language="text">publish_at</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset PublishAt { get; init; }

    /// <summary>
    /// The <c language="text">is_published</c> property of the AzuraCast API.
    /// </summary>
    public bool IsPublished { get; init; }

    /// <summary>
    /// The <c language="text">has_media</c> property of the AzuraCast API.
    /// </summary>
    public bool HasMedia { get; init; }

    /// <summary>
    /// The <c language="text">playlist_media_id</c> property of the AzuraCast API.
    /// </summary>
    public string? PlaylistMediaId { get; init; }

    /// <summary>
    /// The <c language="text">playlist_media</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastSong? PlaylistMedia { get; init; }

    /// <summary>
    /// The <c language="text">media</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastPodcastMedia? Media { get; init; }

    /// <summary>
    /// The <c language="text">has_custom_art</c> property of the AzuraCast API.
    /// </summary>
    public bool HasCustomArt { get; init; }

    /// <summary>
    /// The <c language="text">art</c> property of the AzuraCast API.
    /// </summary>
    public string? Art { get; init; }

    /// <summary>
    /// The <c language="text">art_updated_at</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset ArtUpdatedAt { get; init; }
}
