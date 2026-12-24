// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Admin;

/// <summary>
/// The <c language="text">Api_Admin_UpdateDetails</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminUpdateDetails
{
    /// <summary>
    /// The stable-equivalent branch your installation currently appears to be on.
    /// </summary>
    /// <example>0.20.3</example>
    public string? CurrentRelease { get; init; }

    /// <summary>
    /// The current latest stable release of the software.
    /// </summary>
    /// <example>0.20.4</example>
    public string? LatestRelease { get; init; }

    /// <summary>
    /// If you are on the Rolling Release, whether your installation needs to be updated.
    /// </summary>
    public bool NeedsRollingUpdate { get; init; }

    /// <summary>
    /// Whether a newer stable release is available than the version you are currently using.
    /// </summary>
    public bool NeedsReleaseUpdate { get; init; }

    /// <summary>
    /// If you are on the Rolling Release, the number of updates released since your version.
    /// </summary>
    public long RollingUpdatesAvailable { get; init; }

    /// <summary>
    /// Whether you can seamlessly move from the Rolling Release channel to Stable without issues.
    /// </summary>
    public bool CanSwitchToStable { get; init; }
}
