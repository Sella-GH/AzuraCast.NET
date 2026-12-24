// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">Api_Station_Report_AltSeries</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportAltSeries
{
    /// <summary>
    /// The <c language="text">label</c> property of the AzuraCast API.
    /// </summary>
    public required string Label { get; init; }

    /// <summary>
    /// The <c language="text">values</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationReportAltValue> Values { get; init; }
}
