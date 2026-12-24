// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Listener</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastListener
{
    /// <summary>
    /// The listener's IP address.
    /// </summary>
    /// <example>127.0.0.1</example>
    public string Ip
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The listener's HTTP User-Agent.
    /// </summary>
    /// <example>Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/59.0.3071.86 Safari/537.36</example>
    public string UserAgent
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// A unique identifier for this listener/user agent (used for unique calculations).
    /// </summary>
    public string Hash
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// Whether the user is connected to a local mount point or a remote one.
    /// </summary>
    /// <example>false</example>
    public bool MountIsLocal { get; init; }

    /// <summary>
    /// The display name of the mount point.
    /// </summary>
    /// <example>/radio.mp3</example>
    public string MountName
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// UNIX timestamp that the user first connected.
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset ConnectedOn { get; init; }

    /// <summary>
    /// UNIX timestamp that the user disconnected (or the latest timestamp if they are still connected).
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset ConnectedUntil { get; init; }

    /// <summary>
    /// Number of seconds that the user has been connected.
    /// </summary>
    /// <example>30</example>
    public long ConnectedTime { get; init; }

    /// <summary>
    /// The <c language="text">device</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastListenerDevice Device { get; init; }

    /// <summary>
    /// The <c language="text">location</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastListenerLocation Location { get; init; }
}
