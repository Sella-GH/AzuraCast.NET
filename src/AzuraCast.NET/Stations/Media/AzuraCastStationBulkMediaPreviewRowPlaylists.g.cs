// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// An entry of <c language="text">playlists</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationBulkMediaPreviewRowPlaylists
{
    /// <summary>
    /// The <c language="text">added</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<string> Added
    {
        get;
        init => field = value ?? [];
    } = [];

    /// <summary>
    /// The <c language="text">removed</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<string> Removed
    {
        get;
        init => field = value ?? [];
    } = [];
}
