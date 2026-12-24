namespace AzuraCast.Api.Admin.Roles;

/// <summary>
/// The query of <see cref="IAzuraCastAdminRolesApi.ListAsync"/> and <see cref="IAzuraCastAdminRolesApi.ListPageAsync"/>: how to search and sort the roles.
/// </summary>
public sealed record class AzuraCastAdminRolesListQuery
{
    /// <summary>
    /// Gets the text to search for in the name, or <see langword="null"/> for every role.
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
