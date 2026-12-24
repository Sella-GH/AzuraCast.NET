// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The way in which Liquidsoap overlaps one song with the next.
/// </summary>
public enum AzuraCastCrossfadeMode
{
    /// <summary>
    /// No kind is stored, and the server crossfades as with the normal kind.
    /// </summary>
    [JsonStringEnumMemberName("")]
    NotSet,

    /// <summary>
    /// A crossfade that overlaps the songs for one and a half times the set crossfade duration.
    /// </summary>
    [JsonStringEnumMemberName("normal")]
    Normal,

    /// <summary>
    /// A crossfade that considers the volume of the two songs for a smoother effect, at the cost of more CPU.
    /// </summary>
    [JsonStringEnumMemberName("smart")]
    Smart,

    /// <summary>
    /// No crossfade, so songs follow each other without overlapping.
    /// </summary>
    [JsonStringEnumMemberName("none")]
    Disabled
}
