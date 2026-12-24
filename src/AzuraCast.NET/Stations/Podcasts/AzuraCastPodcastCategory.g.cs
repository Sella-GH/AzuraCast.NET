// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Podcasts;

/// <summary>
/// The <c language="text">Api_PodcastCategory</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastPodcastCategory
{
    /// <summary>
    /// The <c language="text">category</c> property of the AzuraCast API.
    /// </summary>
    public string Category
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">text</c> property of the AzuraCast API.
    /// </summary>
    public string Text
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
    /// The <c language="text">subtitle</c> property of the AzuraCast API.
    /// </summary>
    public string? Subtitle { get; init; }
}
