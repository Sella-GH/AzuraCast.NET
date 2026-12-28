using System.Collections.Generic;

namespace AzuraCast.Api.PublicApi.NowPlaying.Live;

/// <summary>
/// One subscription of the connect message.
/// </summary>
internal sealed record class AzuraCastLiveSubscription
{
    /// <summary>
    /// Gets the last publications of the channel that the server recovered, or <see langword="null"/> when there are none.
    /// </summary>
    public IReadOnlyList<AzuraCastLivePublication>? Publications { get; init; }
}
