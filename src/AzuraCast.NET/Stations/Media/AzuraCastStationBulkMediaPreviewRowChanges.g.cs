// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// An entry of <c language="text">changes</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationBulkMediaPreviewRowChanges
{
    /// <summary>
    /// The <c language="text">metadata</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<AzuraCastStationBulkMediaChange> Metadata
    {
        get;
        init => field = value ?? [];
    } = [];

    /// <summary>
    /// The <c language="text">extra_metadata</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<AzuraCastStationBulkMediaChange> ExtraMetadata
    {
        get;
        init => field = value ?? [];
    } = [];

    /// <summary>
    /// The <c language="text">custom_fields</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<AzuraCastStationBulkMediaChange> CustomFields
    {
        get;
        init => field = value ?? [];
    } = [];

    /// <summary>
    /// The <c language="text">playlists</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastStationBulkMediaPreviewRowPlaylists? Playlists { get; init; }
}
