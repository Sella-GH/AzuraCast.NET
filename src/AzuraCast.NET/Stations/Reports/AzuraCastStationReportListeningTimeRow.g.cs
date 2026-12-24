// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_ListeningTimeRow</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportListeningTimeRow
{
    /// <summary>
    /// The <c language="text">label</c> property of the AzuraCast API.
    /// </summary>
    public required string Label { get; init; }

    /// <summary>
    /// The <c language="text">value</c> property of the AzuraCast API.
    /// </summary>
    public required long Value { get; init; }
}
