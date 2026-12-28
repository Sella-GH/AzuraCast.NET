namespace AzuraCast.Api.PublicApi.Stations;

/// <summary>
/// The query of <see cref="IAzuraCastPublicStationsApi.ListPodcastEpisodesAsync"/> and <see cref="IAzuraCastPublicStationsApi.ListPodcastEpisodesPageAsync"/>: how to search the episodes.
/// </summary>
public sealed record class AzuraCastPublicStationsListPodcastEpisodesQuery
{
    /// <summary>
    /// Gets the text to search for in the title, or <see langword="null"/> for every episode.
    /// </summary>
    public string? SearchPhrase { get; init; }
}
