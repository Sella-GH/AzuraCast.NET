// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations;

/// <summary>
/// The <c language="text">Api_StationServiceStatus</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationServiceStatus
{
    /// <summary>
    /// The <c language="text">backendRunning</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    [JsonPropertyName("backendRunning")]
    public required bool BackendRunning { get; init; }

    /// <summary>
    /// The <c language="text">frontendRunning</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    [JsonPropertyName("frontendRunning")]
    public required bool FrontendRunning { get; init; }

    /// <summary>
    /// Whether the station has been started since it was created or last disabled.
    /// </summary>
    /// <example>true</example>
    [JsonPropertyName("stationHasStarted")]
    public required bool StationHasStarted { get; init; }

    /// <summary>
    /// Whether the station has pending changes that require a restart.
    /// </summary>
    /// <example>false</example>
    [JsonPropertyName("stationNeedsRestart")]
    public required bool StationNeedsRestart { get; init; }
}
