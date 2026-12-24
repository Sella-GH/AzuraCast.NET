namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The query of <see cref="IAzuraCastStationMediaApi.ListAsync"/> and <see cref="IAzuraCastStationMediaApi.ListPageAsync"/>: how to search and sort the media files.
/// </summary>
public sealed record class AzuraCastStationMediaListQuery
{
    /// <summary>
    /// Gets the text to search for in the title, the artist and the path, or <see langword="null"/> for every media file.
    /// </summary>
    public string? SearchPhrase { get; init; }

    /// <summary>
    /// Gets the field to sort by, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to the path.
    /// </remarks>
    public AzuraCastStationMediaSortField? SortBy { get; init; }

    /// <summary>
    /// Gets the direction of the sorting, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to ascending.
    /// The server reads the direction only together with <see cref="SortBy"/>.
    /// </remarks>
    public AzuraCastSortOrder? SortOrder { get; init; }
}
