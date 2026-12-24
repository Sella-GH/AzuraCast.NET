namespace AzuraCast.Api.Stations.Podcasts;

/// <summary>
/// The query of <see cref="IAzuraCastStationPodcastsApi.ListEpisodesAsync"/> and <see cref="IAzuraCastStationPodcastsApi.ListEpisodesPageAsync"/>: how to search and sort the episodes.
/// </summary>
public sealed record class AzuraCastStationPodcastsListEpisodesQuery
{
    /// <summary>
    /// Gets the text to search for in the title, or <see langword="null"/> for every episode.
    /// </summary>
    public string? SearchPhrase { get; init; }

    /// <summary>
    /// Gets the direction in which the list is sorted by the time of publication, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to descending.
    /// </remarks>
    public AzuraCastSortOrder? SortOrder { get; init; }
}
