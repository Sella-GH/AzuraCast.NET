// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

#pragma warning disable CA1716 // Public is the name of the area in the API's own tags (2026-12-13).
namespace AzuraCast.Api.Public.NowPlaying;
#pragma warning restore CA1716

/// <summary>
/// The <c language="text">Api_NowPlaying_Listeners</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastNowPlayingListeners
{
    /// <summary>
    /// Total non-unique current listeners.
    /// </summary>
    /// <example>20</example>
    public required long Total { get; init; }

    /// <summary>
    /// Total unique current listeners.
    /// </summary>
    /// <example>15</example>
    public required long Unique { get; init; }

    /// <summary>
    /// Total non-unique current listeners (Legacy field, may be retired in the future.).
    /// </summary>
    /// <example>20</example>
    public required long Current { get; init; }
}
