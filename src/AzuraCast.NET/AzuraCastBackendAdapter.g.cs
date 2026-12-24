// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The AutoDJ software that a station uses to play its music.
/// </summary>
public enum AzuraCastBackendAdapter
{
    /// <summary>
    /// Liquidsoap as the AutoDJ.
    /// </summary>
    [JsonStringEnumMemberName("liquidsoap")]
    Liquidsoap,

    /// <summary>
    /// No AutoDJ, so the station runs without Liquidsoap.
    /// </summary>
    [JsonStringEnumMemberName("none")]
    None
}
