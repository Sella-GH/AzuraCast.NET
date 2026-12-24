// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Podcasts;

/// <summary>
/// The <c language="text">Api_Podcast</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastPodcast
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
    /// The <c language="text">storage_location_id</c> property of the AzuraCast API.
    /// </summary>
    public long StorageLocationId { get; init; }

    /// <summary>
    /// The <c language="text">source</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastPodcastSource Source { get; init; }

    /// <summary>
    /// The <c language="text">playlist_id</c> property of the AzuraCast API.
    /// </summary>
    public long? PlaylistId { get; init; }

    /// <summary>
    /// The <c language="text">playlist_auto_publish</c> property of the AzuraCast API.
    /// </summary>
    public bool PlaylistAutoPublish { get; init; }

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
    /// The <c language="text">is_enabled</c> property of the AzuraCast API.
    /// </summary>
    public bool IsEnabled { get; init; }

    /// <summary>
    /// The <c language="text">branding_config</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastPodcastBrandingConfiguration BrandingConfig { get; init; }

    /// <summary>
    /// The <c language="text">language</c> property of the AzuraCast API.
    /// </summary>
    public string Language
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">language_name</c> property of the AzuraCast API.
    /// </summary>
    public string LanguageName
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">author</c> property of the AzuraCast API.
    /// </summary>
    public string Author
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">email</c> property of the AzuraCast API.
    /// </summary>
    public string Email
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">has_custom_art</c> property of the AzuraCast API.
    /// </summary>
    public bool HasCustomArt { get; init; }

    /// <summary>
    /// The <c language="text">art</c> property of the AzuraCast API.
    /// </summary>
    public string Art
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">art_updated_at</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset ArtUpdatedAt { get; init; }

    /// <summary>
    /// The UUIDv5 global unique identifier for this podcast, based on its RSS feed URL.
    /// </summary>
    [SuppressMessage("Naming", "CA1720:Identifiers should not contain type names", Justification = "The AzuraCast API names the property guid (2026-12-13).")]
    public string Guid
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">is_published</c> property of the AzuraCast API.
    /// </summary>
    public bool IsPublished { get; init; }

    /// <summary>
    /// The <c language="text">episodes</c> property of the AzuraCast API.
    /// </summary>
    public long Episodes { get; init; }

    /// <summary>
    /// The <c language="text">categories</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<AzuraCastPodcastCategory> Categories
    {
        get;
        init => field = value ?? [];
    } = [];
}
