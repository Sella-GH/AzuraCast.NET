// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Podcasts;

/// <summary>
/// An entry of <c language="text">episodes</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastPodcastBatchResultEpisode
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The <c language="text">title</c> property of the AzuraCast API.
    /// </summary>
    public required string Title { get; init; }
}
