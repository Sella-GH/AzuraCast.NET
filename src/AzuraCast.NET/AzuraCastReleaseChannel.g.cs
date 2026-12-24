// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The release channel from which AzuraCast takes its updates.
/// </summary>
public enum AzuraCastReleaseChannel
{
    /// <summary>
    /// The rolling release, which follows every change of the development branch.
    /// </summary>
    [JsonStringEnumMemberName("latest")]
    RollingRelease,

    /// <summary>
    /// The stable channel, which follows only the tagged releases.
    /// </summary>
    [JsonStringEnumMemberName("stable")]
    Stable
}
