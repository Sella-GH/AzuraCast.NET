// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

#pragma warning disable CA1716 // Public is the name of the area in the API's own tags (2026-12-13).
namespace AzuraCast.Api.Public;
#pragma warning restore CA1716

/// <summary>
/// The <c language="text">Api_SystemStatus</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastSystemStatus
{
    /// <summary>
    /// Whether the service is online or not (should always be true).
    /// </summary>
    /// <example>true</example>
    public required bool Online { get; init; }

    /// <summary>
    /// The current UNIX timestamp.
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public required DateTimeOffset Timestamp { get; init; }
}
