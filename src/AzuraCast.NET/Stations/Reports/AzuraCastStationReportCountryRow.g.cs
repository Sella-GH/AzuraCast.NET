// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_CountryRow</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportCountryRow
{
    /// <summary>
    /// The <c language="text">country_code</c> property of the AzuraCast API.
    /// </summary>
    public required string CountryCode { get; init; }

    /// <summary>
    /// The name of the country, or null for a code that the server has no name for, such as XK.
    /// </summary>
    public string? Country { get; init; }

    /// <summary>
    /// The <c language="text">listeners</c> property of the AzuraCast API.
    /// </summary>
    public required long Listeners { get; init; }

    /// <summary>
    /// The connected time in seconds, as a numeric string.
    /// </summary>
    public required string ConnectedSeconds { get; init; }
}
