// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The song requests that the report lists.
/// </summary>
public enum AzuraCastStationReportSongRequestType
{
    /// <summary>
    /// The requests that are not played yet.
    /// </summary>
    [JsonStringEnumMemberName("recent")]
    Recent,

    /// <summary>
    /// The requests that were played.
    /// </summary>
    [JsonStringEnumMemberName("history")]
    History
}
