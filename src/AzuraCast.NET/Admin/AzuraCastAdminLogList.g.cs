// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The <c language="text">Api_Admin_LogList</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminLogList
{
    /// <summary>
    /// The <c language="text">globalLogs</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("globalLogs")]
    public required IReadOnlyList<AzuraCastLogType> GlobalLogs { get; init; }

    /// <summary>
    /// The <c language="text">stationLogs</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("stationLogs")]
    public required IReadOnlyList<AzuraCastAdminStationLogList> StationLogs { get; init; }
}
