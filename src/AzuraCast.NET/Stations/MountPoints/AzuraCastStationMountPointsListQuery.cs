namespace AzuraCast.Api.Stations.MountPoints;

/// <summary>
/// The query of <see cref="IAzuraCastStationMountPointsApi.ListAsync"/> and <see cref="IAzuraCastStationMountPointsApi.ListPageAsync"/>: how to search and sort the mount points.
/// </summary>
public sealed record class AzuraCastStationMountPointsListQuery
{
    /// <summary>
    /// Gets the text to search for in the name and the display name, or <see langword="null"/> for every mount point.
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
