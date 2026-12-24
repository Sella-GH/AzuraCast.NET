namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The query of <see cref="IAzuraCastStationPlaylistsApi.ListAsync"/> and <see cref="IAzuraCastStationPlaylistsApi.ListPageAsync"/>: which playlists to list and how to search and sort them.
/// </summary>
/// <remarks>
/// The server also takes several values for one filter, which the library does not offer.
/// </remarks>
public sealed record class AzuraCastStationPlaylistsListQuery
{
    /// <summary>
    /// Gets the source to filter by, or <see langword="null"/> for every source.
    /// </summary>
    public AzuraCastPlaylistSource? Source { get; init; }

    /// <summary>
    /// Gets the playlist type to filter by, or <see langword="null"/> for every type.
    /// </summary>
    public AzuraCastPlaylistType? Type { get; init; }

    /// <summary>
    /// Gets the playback order to filter by, or <see langword="null"/> for every order.
    /// </summary>
    public AzuraCastPlaylistOrder? Order { get; init; }

    /// <summary>
    /// Gets the text to search for in the name and the description, or <see langword="null"/> for every playlist.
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
