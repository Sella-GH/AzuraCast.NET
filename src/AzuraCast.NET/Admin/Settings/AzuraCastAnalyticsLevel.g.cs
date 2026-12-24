// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Admin.Settings;

/// <summary>
/// The amount of listener analytics that AzuraCast collects.
/// </summary>
public enum AzuraCastAnalyticsLevel
{
    /// <summary>
    /// Collection of aggregate listener statistics and IP-based listener statistics.
    /// </summary>
    [JsonStringEnumMemberName("all")]
    All,

    /// <summary>
    /// Collection of aggregate listener statistics only, without IP-based statistics.
    /// </summary>
    [JsonStringEnumMemberName("no_ip")]
    NoIp,

    /// <summary>
    /// No collection of listener analytics.
    /// </summary>
    [JsonStringEnumMemberName("none")]
    None
}
