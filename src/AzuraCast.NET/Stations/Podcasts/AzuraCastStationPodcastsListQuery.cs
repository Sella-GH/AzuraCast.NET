namespace AzuraCast.Api.Stations.Podcasts;

/// <summary>
/// The query of <see cref="IAzuraCastStationPodcastsApi.ListAsync"/> and <see cref="IAzuraCastStationPodcastsApi.ListPageAsync"/>: how to search the podcasts.
/// </summary>
public sealed record class AzuraCastStationPodcastsListQuery
{
    /// <summary>
    /// Gets the text to search for in the title, or <see langword="null"/> for every podcast.
    /// </summary>
    public string? SearchPhrase { get; init; }
}
