// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The field by which the stations of the dashboard are sorted.
/// </summary>
public enum AzuraCastDashboardStationSortField
{
    /// <summary>
    /// The name of the station.
    /// </summary>
    [JsonStringEnumMemberName("name")]
    Name,

    /// <summary>
    /// The current number of listeners.
    /// </summary>
    [JsonStringEnumMemberName("listeners")]
    Listeners,

    /// <summary>
    /// Whether the station is on air.
    /// </summary>
    [JsonStringEnumMemberName("now_playing")]
    NowPlaying
}
