// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The <c language="text">Api_Station_PlaylistApplyTo</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationPlaylistApplyTo
{
    /// <summary>
    /// The <c language="text">playlist</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationPlaylistApplyToPlaylist Playlist { get; init; }

    /// <summary>
    /// The <c language="text">directories</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationFileDirectory> Directories { get; init; }
}
