namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The query of <see cref="IAzuraCastStationReportsApi.ListRequestsAsync"/> and <see cref="IAzuraCastStationReportsApi.ListRequestsPageAsync"/>: which requests to list and how to search and sort them.
/// </summary>
public sealed record class AzuraCastStationReportsListRequestsQuery
{
    /// <summary>
    /// Gets the requests to list, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to the ones that are not played yet.
    /// </remarks>
    public AzuraCastStationReportSongRequestType? Type { get; init; }

    /// <summary>
    /// Gets the text to search for in the title, the artist and the album of the song, or <see langword="null"/> for every request.
    /// </summary>
    public string? SearchPhrase { get; init; }

    /// <summary>
    /// Gets the field to sort by, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to the newest request first.
    /// </remarks>
    public AzuraCastSongSortField? SortBy { get; init; }

    /// <summary>
    /// Gets the direction of the sorting, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to descending.
    /// The server reads the direction only together with <see cref="SortBy"/>.
    /// </remarks>
    public AzuraCastSortOrder? SortOrder { get; init; }
}
