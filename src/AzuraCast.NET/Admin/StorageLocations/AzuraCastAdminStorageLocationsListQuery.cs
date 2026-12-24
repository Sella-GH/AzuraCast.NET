namespace AzuraCast.Api.Admin.StorageLocations;

/// <summary>
/// The query of <see cref="IAzuraCastAdminStorageLocationsApi.ListAsync"/> and <see cref="IAzuraCastAdminStorageLocationsApi.ListPageAsync"/>: which storage locations to list.
/// </summary>
public sealed record class AzuraCastAdminStorageLocationsListQuery
{
    /// <summary>
    /// Gets the type to filter by, or <see langword="null"/> for every type.
    /// </summary>
    public AzuraCastStorageLocationType? Type { get; init; }
}
