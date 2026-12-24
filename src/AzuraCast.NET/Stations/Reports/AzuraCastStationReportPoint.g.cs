// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_Point</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportPoint
{
    /// <summary>
    /// The time as milliseconds since 1970.
    /// </summary>
    public required long X { get; init; }

    /// <summary>
    /// The <c language="text">y</c> property of the AzuraCast API.
    /// </summary>
    public required double Y { get; init; }
}
