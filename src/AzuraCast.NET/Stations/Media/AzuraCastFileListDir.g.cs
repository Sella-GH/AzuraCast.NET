// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The <c language="text">Api_FileListDir</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastFileListDir
{
    /// <summary>
    /// The <c language="text">playlists</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<AzuraCastStationMediaPlaylist> Playlists
    {
        get;
        init => field = value ?? [];
    } = [];
}
