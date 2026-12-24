// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// What the charts of the listeners count.
/// </summary>
public enum AzuraCastStationReportChartType
{
    /// <summary>
    /// The unique listeners.
    /// </summary>
    [JsonStringEnumMemberName("unique")]
    Unique,

    /// <summary>
    /// The average number of listeners.
    /// </summary>
    [JsonStringEnumMemberName("average")]
    Average
}
