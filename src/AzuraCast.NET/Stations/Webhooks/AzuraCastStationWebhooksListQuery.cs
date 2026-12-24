namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The query of <see cref="IAzuraCastStationWebhooksApi.ListAsync"/> and <see cref="IAzuraCastStationWebhooksApi.ListPageAsync"/>: how to search and sort the webhooks.
/// </summary>
public sealed record class AzuraCastStationWebhooksListQuery
{
    /// <summary>
    /// Gets the text to search for in the name, or <see langword="null"/> for every webhook.
    /// </summary>
    public string? SearchPhrase { get; init; }

    /// <summary>
    /// Gets the direction in which the list is sorted by name, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to ascending.
    /// </remarks>
    public AzuraCastSortOrder? SortOrder { get; init; }
}
