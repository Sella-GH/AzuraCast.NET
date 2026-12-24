// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The tuning of the memory management of Liquidsoap, which trades CPU against memory.
/// </summary>
public enum AzuraCastStationBackendPerformanceMode
{
    /// <summary>
    /// No mode is stored, and the server applies no tuning.
    /// </summary>
    [JsonStringEnumMemberName("")]
    NotSet,

    /// <summary>
    /// Tuning that uses less memory and more CPU.
    /// </summary>
    [JsonStringEnumMemberName("less_memory")]
    LessMemory,

    /// <summary>
    /// Tuning that uses less CPU and more memory.
    /// </summary>
    [JsonStringEnumMemberName("less_cpu")]
    LessCpu,

    /// <summary>
    /// Tuning that balances CPU and memory use.
    /// </summary>
    [JsonStringEnumMemberName("balanced")]
    Balanced,

    /// <summary>
    /// No tuning, so Liquidsoap keeps the settings of its own memory management.
    /// </summary>
    [JsonStringEnumMemberName("disabled")]
    Disabled
}
