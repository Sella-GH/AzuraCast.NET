namespace AzuraCast.Api.Stations.Queue;

/// <summary>
/// The query of <see cref="IAzuraCastStationQueueApi.ListAsync"/> and <see cref="IAzuraCastStationQueueApi.ListPageAsync"/>: how to search the items.
/// </summary>
public sealed record class AzuraCastStationQueueListQuery
{
    /// <summary>
    /// Gets the text to search for in the title, the artist and the text of the media file, or <see langword="null"/> for every item.
    /// </summary>
    public string? SearchPhrase { get; init; }
}
