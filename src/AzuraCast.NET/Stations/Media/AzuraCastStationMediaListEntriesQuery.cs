namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The query of <see cref="IAzuraCastStationMediaApi.ListEntriesAsync"/> and <see cref="IAzuraCastStationMediaApi.ListEntriesPageAsync"/>: the directory to list and how to search and sort it.
/// </summary>
public sealed record class AzuraCastStationMediaListEntriesQuery
{
    /// <summary>
    /// Gets the directory below the media root to list, or an empty string for the media root.
    /// </summary>
    public required string CurrentDirectory { get; init; }

    /// <summary>
    /// Gets the text to search for in the title, the artist and the path of the files below the directory, or <see langword="null"/> to list the directory itself.
    /// </summary>
    /// <remarks>
    /// The phrase may hold <c language="text">playlist:</c> with the ID or the short name of a playlist, and <c language="text">special:</c> with <c language="text">duplicates</c>, <c language="text">unassigned</c> or <c language="text">unprocessable</c>.
    /// The server drops a playlist or a special value that it does not know, so such a phrase alone lists every media file below the directory.
    /// </remarks>
    public string? SearchPhrase { get; init; }

    /// <summary>
    /// Gets the property path of an entry to sort by, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to the path of the entry.
    /// The path is written as the API spells it, such as <c language="text">size</c>, <c language="text">media.title</c> or, for a custom field, <c language="text">media.custom_fields[mood]</c>.
    /// The server answers the entries unsorted for a path that they do not have, and always lists the directories first.
    /// A search for <c language="text">special:duplicates</c> ignores the path and lists the copies of a song together.
    /// </remarks>
    public string? SortBy { get; init; }

    /// <summary>
    /// Gets the direction of the sorting, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to ascending.
    /// The server reads the direction only together with <see cref="SortBy"/>.
    /// </remarks>
    public AzuraCastSortOrder? SortOrder { get; init; }

    /// <summary>
    /// Gets a value indicating whether the server rebuilds its cached list of the directory, or <see langword="null"/> to leave it to the server.
    /// </summary>
    public bool? FlushCache { get; init; }
}
