namespace AzuraCast.Api.Admin.Stations;

/// <summary>
/// The query of <see cref="IAzuraCastAdminStationsApi.ListAsync"/> and <see cref="IAzuraCastAdminStationsApi.ListPageAsync"/>: how to search and sort the stations.
/// </summary>
public sealed record class AzuraCastAdminStationsListQuery
{
    /// <summary>
    /// Gets the text to search for in the name and the short name, or <see langword="null"/> for every station.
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
