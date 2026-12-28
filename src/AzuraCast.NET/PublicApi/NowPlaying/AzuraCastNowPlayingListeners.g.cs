// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.PublicApi.NowPlaying;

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
