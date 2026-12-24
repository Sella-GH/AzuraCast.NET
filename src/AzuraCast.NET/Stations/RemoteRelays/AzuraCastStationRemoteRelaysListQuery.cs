namespace AzuraCast.Api.Stations.RemoteRelays;

/// <summary>
/// The query of <see cref="IAzuraCastStationRemoteRelaysApi.ListAsync"/> and <see cref="IAzuraCastStationRemoteRelaysApi.ListPageAsync"/>: how to search and sort the remote relays.
/// </summary>
public sealed record class AzuraCastStationRemoteRelaysListQuery
{
    /// <summary>
    /// Gets the text to search for in the display name, or <see langword="null"/> for every remote relay.
    /// </summary>
    public string? SearchPhrase { get; init; }

    /// <summary>
    /// Gets the field to sort by, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to the display name.
    /// </remarks>
    public AzuraCastStationMountSortField? SortBy { get; init; }

    /// <summary>
    /// Gets the direction of the sorting, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to ascending.
    /// The server reads the direction only together with <see cref="SortBy"/>.
    /// </remarks>
    public AzuraCastSortOrder? SortOrder { get; init; }
}
