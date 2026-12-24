// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// An entry of <c language="text">import_results</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationPlaylistImportResultImportResult
{
    /// <summary>
    /// The path as the playlist file wrote it.
    /// </summary>
    public required string Path { get; init; }

    /// <summary>
    /// The part of the path that found a media file, such as the file name alone, possibly without its extension, or null when none matched.
    /// </summary>
    public string? Match { get; init; }
}
