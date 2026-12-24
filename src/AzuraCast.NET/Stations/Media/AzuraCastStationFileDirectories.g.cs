// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The <c language="text">Api_Station_FileDirectories</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationFileDirectories
{
    /// <summary>
    /// The <c language="text">rows</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationFileDirectory> Rows { get; init; }
}
