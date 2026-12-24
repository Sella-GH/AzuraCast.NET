// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_LineSeries</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportLineSeries
{
    /// <summary>
    /// The <c language="text">label</c> property of the AzuraCast API.
    /// </summary>
    public required string Label { get; init; }

    /// <summary>
    /// The kind of the series, which is always line.
    /// </summary>
    public required string Type { get; init; }

    /// <summary>
    /// The <c language="text">fill</c> property of the AzuraCast API.
    /// </summary>
    public required bool Fill { get; init; }

    /// <summary>
    /// The <c language="text">data</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationReportPoint> Data { get; init; }
}
