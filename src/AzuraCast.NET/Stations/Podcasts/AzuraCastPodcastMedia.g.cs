// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Podcasts;

/// <summary>
/// The <c language="text">Api_PodcastMedia</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastPodcastMedia
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public string? Id { get; init; }

    /// <summary>
    /// The <c language="text">original_name</c> property of the AzuraCast API.
    /// </summary>
    public string? OriginalName { get; init; }

    /// <summary>
    /// The <c language="text">length</c> property of the AzuraCast API.
    /// </summary>
    public double Length { get; init; }

    /// <summary>
    /// The <c language="text">length_text</c> property of the AzuraCast API.
    /// </summary>
    public string? LengthText { get; init; }

    /// <summary>
    /// The <c language="text">path</c> property of the AzuraCast API.
    /// </summary>
    public string? Path { get; init; }

    /// <summary>
    /// The file size (in bytes).
    /// </summary>
    /// <example>19693056</example>
    public long Size { get; init; }
}
