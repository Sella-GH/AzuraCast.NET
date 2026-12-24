// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_ValueSeries</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportValueSeries
{
    /// <summary>
    /// The <c language="text">label</c> property of the AzuraCast API.
    /// </summary>
    public required string Label { get; init; }

    /// <summary>
    /// The <c language="text">data</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<double> Data { get; init; }
}
