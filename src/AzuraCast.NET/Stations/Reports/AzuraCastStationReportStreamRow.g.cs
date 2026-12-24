// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_StreamRow</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportStreamRow
{
    /// <summary>
    /// The <c language="text">stream_id</c> property of the AzuraCast API.
    /// </summary>
    public required string StreamId { get; init; }

    /// <summary>
    /// The <c language="text">stream</c> property of the AzuraCast API.
    /// </summary>
    public required string Stream { get; init; }

    /// <summary>
    /// The <c language="text">listeners</c> property of the AzuraCast API.
    /// </summary>
    public required long Listeners { get; init; }

    /// <summary>
    /// The connected time in seconds, as a numeric string.
    /// </summary>
    public required string ConnectedSeconds { get; init; }
}
