namespace AzuraCast.Api.PublicApi.Stations;

/// <summary>
/// The query of <see cref="IAzuraCastPublicStationsApi.ListPodcastsAsync"/> and <see cref="IAzuraCastPublicStationsApi.ListPodcastsPageAsync"/>: how to search the podcasts.
/// </summary>
public sealed record class AzuraCastPublicStationsListPodcastsQuery
{
    /// <summary>
    /// Gets the text to search for in the title, or <see langword="null"/> for every podcast.
    /// </summary>
    public string? SearchPhrase { get; init; }
}
