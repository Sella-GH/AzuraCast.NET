// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_ListenerDevice</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastListenerDevice
{
    /// <summary>
    /// Summary of the listener client.
    /// </summary>
    /// <example>Firefox 121.0, Windows</example>
    public string? Client { get; init; }

    /// <summary>
    /// If the listener device is likely a browser.
    /// </summary>
    /// <example>true</example>
    public bool IsBrowser { get; init; }

    /// <summary>
    /// If the listener device is likely a mobile device.
    /// </summary>
    /// <example>true</example>
    public bool IsMobile { get; init; }

    /// <summary>
    /// If the listener device is likely a crawler.
    /// </summary>
    /// <example>true</example>
    public bool IsBot { get; init; }

    /// <summary>
    /// Summary of the listener browser family.
    /// </summary>
    /// <example>Firefox</example>
    public string? BrowserFamily { get; init; }

    /// <summary>
    /// Summary of the listener OS family.
    /// </summary>
    /// <example>Windows</example>
    public string? OsFamily { get; init; }
}
