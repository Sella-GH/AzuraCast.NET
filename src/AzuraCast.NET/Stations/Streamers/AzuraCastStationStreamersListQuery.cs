namespace AzuraCast.Api.Stations.Streamers;

/// <summary>
/// The query of <see cref="IAzuraCastStationStreamersApi.ListAsync"/> and <see cref="IAzuraCastStationStreamersApi.ListPageAsync"/>: how to search and sort the streamers.
/// </summary>
public sealed record class AzuraCastStationStreamersListQuery
{
    /// <summary>
    /// Gets the text to search for in the user name and the display name, or <see langword="null"/> for every streamer.
    /// </summary>
    public string? SearchPhrase { get; init; }

    /// <summary>
    /// Gets the field to sort by, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to the user name.
    /// </remarks>
    public AzuraCastStationStreamerSortField? SortBy { get; init; }

    /// <summary>
    /// Gets the direction of the sorting, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to ascending.
    /// The server reads the direction only together with <see cref="SortBy"/>.
    /// </remarks>
    public AzuraCastSortOrder? SortOrder { get; init; }
}
