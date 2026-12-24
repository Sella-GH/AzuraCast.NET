// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_Chart</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportChart
{
    /// <summary>
    /// The <c language="text">labels</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringListConverter))]
    public required IReadOnlyList<string> Labels { get; init; }

    /// <summary>
    /// The <c language="text">datasets</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationReportChartDataset> Datasets { get; init; }

    /// <summary>
    /// The <c language="text">alt</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationReportAltSeries> Alt { get; init; }
}
