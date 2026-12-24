// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_HourlyCharts</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportHourlyCharts
{
    /// <summary>
    /// The <c language="text">all</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationReportSeriesChart All { get; init; }

    /// <summary>
    /// The <c language="text">day0</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationReportSeriesChart Day0 { get; init; }

    /// <summary>
    /// The <c language="text">day1</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationReportSeriesChart Day1 { get; init; }

    /// <summary>
    /// The <c language="text">day2</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationReportSeriesChart Day2 { get; init; }

    /// <summary>
    /// The <c language="text">day3</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationReportSeriesChart Day3 { get; init; }

    /// <summary>
    /// The <c language="text">day4</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationReportSeriesChart Day4 { get; init; }

    /// <summary>
    /// The <c language="text">day5</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationReportSeriesChart Day5 { get; init; }

    /// <summary>
    /// The <c language="text">day6</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationReportSeriesChart Day6 { get; init; }
}
