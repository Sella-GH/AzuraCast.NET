// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_ListenerLocation</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastListenerLocation
{
    /// <summary>
    /// A description of the location.
    /// </summary>
    /// <example>Austin, Texas, US</example>
    public string Description
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The approximate region/state of the listener.
    /// </summary>
    /// <example>Texas</example>
    public string? Region { get; init; }

    /// <summary>
    /// The approximate city of the listener.
    /// </summary>
    /// <example>Austin</example>
    public string? City { get; init; }

    /// <summary>
    /// The approximate country of the listener, as its ISO 3166-1 code of two letters.
    /// </summary>
    /// <example>US</example>
    public string? Country { get; init; }

    /// <summary>
    /// Latitude.
    /// </summary>
    /// <example>30.000000</example>
    public double? Lat { get; init; }

    /// <summary>
    /// Longitude.
    /// </summary>
    /// <example>-97.000000</example>
    public double? Lon { get; init; }
}
