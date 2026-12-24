namespace AzuraCast.Api.Admin.Users;

/// <summary>
/// The query of <see cref="IAzuraCastAdminUsersApi.ListAsync"/> and <see cref="IAzuraCastAdminUsersApi.ListPageAsync"/>: how to search and sort the users.
/// </summary>
public sealed record class AzuraCastAdminUsersListQuery
{
    /// <summary>
    /// Gets the text to search for in the name and the e-mail address, or <see langword="null"/> for every user.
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
