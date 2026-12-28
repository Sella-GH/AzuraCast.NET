namespace AzuraCast.Api.PublicApi.Stations;

/// <summary>
/// The query of <see cref="IAzuraCastPublicStationsApi.ListOnDemandAsync"/> and <see cref="IAzuraCastPublicStationsApi.ListOnDemandPageAsync"/>: how to search and sort the tracks.
/// </summary>
public sealed record class AzuraCastPublicStationsListOnDemandQuery
{
    /// <summary>
    /// Gets the text to search for in the title, the artist and the album, or <see langword="null"/> for every track.
    /// </summary>
    public string? SearchPhrase { get; init; }

    /// <summary>
    /// Gets the field to sort by, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to the artist and then the title.
    /// </remarks>
    public AzuraCastSongSortField? SortBy { get; init; }

    /// <summary>
    /// Gets the direction of the sorting, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to ascending.
    /// The server reads the direction only together with <see cref="SortBy"/>.
    /// </remarks>
    public AzuraCastSortOrder? SortOrder { get; init; }
}
