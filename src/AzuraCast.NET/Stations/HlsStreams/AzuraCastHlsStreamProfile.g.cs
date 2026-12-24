// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.HlsStreams;

/// <summary>
/// The AAC encoding profile of an HLS stream.
/// </summary>
public enum AzuraCastHlsStreamProfile
{
    /// <summary>
    /// AAC Low Complexity, the default profile.
    /// </summary>
    [JsonStringEnumMemberName("aac")]
    AacLowComplexity,

    /// <summary>
    /// High-Efficiency AAC (HE-AAC), for low bitrates.
    /// </summary>
    [JsonStringEnumMemberName("aac_he")]
    AacHighEfficiencyV1,

    /// <summary>
    /// High-Efficiency AAC version 2 (HE-AAC v2), for very low bitrates.
    /// </summary>
    [JsonStringEnumMemberName("aac_he_v2")]
    AacHighEfficiencyV2
}
