namespace AzuraCast.Api.Account;

/// <summary>
/// The query of <see cref="IAzuraCastAccountApi.ListDashboardStationsAsync"/> and <see cref="IAzuraCastAccountApi.ListDashboardStationsPageAsync"/>: how to search and sort the stations.
/// </summary>
public sealed record class AzuraCastAccountListDashboardStationsQuery
{
    /// <summary>
    /// Gets the text to search for in the name, or <see langword="null"/> for every station.
    /// </summary>
    public string? SearchPhrase { get; init; }

    /// <summary>
    /// Gets the field to sort by, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to the name.
    /// </remarks>
    public AzuraCastDashboardStationSortField? SortBy { get; init; }

    /// <summary>
    /// Gets the direction of the sorting, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to ascending.
    /// The server reads the direction only together with <see cref="SortBy"/>.
    /// </remarks>
    public AzuraCastSortOrder? SortOrder { get; init; }
}
