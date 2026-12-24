// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_ByStream</c> schema of the AzuraCast API.
/// </summary>
[SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "The name follows the schema in the AzuraCast API, and the type is a plain record, not a .NET Stream (2026-12-13).")]
public sealed record class AzuraCastStationReportByStream
{
    /// <summary>
    /// The <c language="text">all</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationReportStreamRow> All { get; init; }

    /// <summary>
    /// The <c language="text">top_listeners</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationReportChart TopListeners { get; init; }

    /// <summary>
    /// The <c language="text">top_connected_time</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationReportChart TopConnectedTime { get; init; }
}
