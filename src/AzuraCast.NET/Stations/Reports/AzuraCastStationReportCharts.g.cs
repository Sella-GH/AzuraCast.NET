// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_Charts</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportCharts
{
    /// <summary>
    /// The <c language="text">daily</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationReportDailyChart Daily { get; init; }

    /// <summary>
    /// The <c language="text">day_of_week</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationReportSeriesChart DayOfWeek { get; init; }

    /// <summary>
    /// The <c language="text">hourly</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationReportHourlyCharts Hourly { get; init; }
}
