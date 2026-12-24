// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The <c language="text">Api_Station_PlaylistApplyToPlaylist</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationPlaylistApplyToPlaylist
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    public required string Name { get; init; }
}
