// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Admin;

/// <summary>
/// The <c language="text">Api_Admin_ServerStats_NetworkInterfaceStats</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminServerStatsNetworkInterfaceStats
{
    /// <summary>
    /// The <c language="text">interface_name</c> property of the AzuraCast API.
    /// </summary>
    public required string InterfaceName { get; init; }

    /// <summary>
    /// The <c language="text">received</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastAdminServerStatsNetworkInterfaceReceived Received { get; init; }

    /// <summary>
    /// The <c language="text">transmitted</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastAdminServerStatsNetworkInterfaceTransmitted Transmitted { get; init; }
}
