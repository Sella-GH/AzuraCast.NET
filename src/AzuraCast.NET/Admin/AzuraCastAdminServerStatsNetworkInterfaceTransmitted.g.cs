// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Admin;

/// <summary>
/// The <c language="text">Api_Admin_ServerStats_NetworkInterfaceTransmitted</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminServerStatsNetworkInterfaceTransmitted
{
    /// <summary>
    /// The <c language="text">speed_bytes</c> property of the AzuraCast API.
    /// </summary>
    public required string SpeedBytes { get; init; }

    /// <summary>
    /// The <c language="text">speed_readable</c> property of the AzuraCast API.
    /// </summary>
    public required string SpeedReadable { get; init; }

    /// <summary>
    /// The <c language="text">packets</c> property of the AzuraCast API.
    /// </summary>
    public required string Packets { get; init; }

    /// <summary>
    /// The <c language="text">errs</c> property of the AzuraCast API.
    /// </summary>
    public required string Errs { get; init; }

    /// <summary>
    /// The <c language="text">drop</c> property of the AzuraCast API.
    /// </summary>
    public required string Drop { get; init; }

    /// <summary>
    /// The <c language="text">fifo</c> property of the AzuraCast API.
    /// </summary>
    public required string Fifo { get; init; }

    /// <summary>
    /// The <c language="text">frame</c> property of the AzuraCast API.
    /// </summary>
    public required string Frame { get; init; }

    /// <summary>
    /// The <c language="text">carrier</c> property of the AzuraCast API.
    /// </summary>
    public required string Carrier { get; init; }

    /// <summary>
    /// The <c language="text">compressed</c> property of the AzuraCast API.
    /// </summary>
    public required string Compressed { get; init; }
}
