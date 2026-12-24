// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_ClientRow</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportClientRow
{
    /// <summary>
    /// The kind of the client, which is bot, mobile, desktop or non_browser.
    /// </summary>
    public required string ClientRaw { get; init; }

    /// <summary>
    /// The <c language="text">client</c> property of the AzuraCast API.
    /// </summary>
    public required string Client { get; init; }

    /// <summary>
    /// The <c language="text">listeners</c> property of the AzuraCast API.
    /// </summary>
    public required long Listeners { get; init; }

    /// <summary>
    /// The connected time in seconds, as a numeric string.
    /// </summary>
    public required string ConnectedSeconds { get; init; }
}
