// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations.Broadcasting;

/// <summary>
/// The <c language="text">Api_Station_LiquidsoapConfig</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationLiquidsoapConfig
{
    /// <summary>
    /// The <c language="text">config</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationLiquidsoapConfigArea> Config { get; init; }

    /// <summary>
    /// The <c language="text">sections</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<string> Sections { get; init; }

    /// <summary>
    /// The custom sections of the Liquidsoap configuration of a station.
    /// </summary>
    public required AzuraCastStationLiquidsoapConfigContents Contents { get; init; }
}
