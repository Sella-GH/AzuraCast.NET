using System.Collections.Generic;

namespace AzuraCast.Api.PublicApi.NowPlaying.Live;

/// <summary>
/// The connect request that the query of the live feed carries: the channels to subscribe to.
/// </summary>
internal sealed record class AzuraCastLiveConnectRequest
{
    /// <summary>
    /// Gets the subscriptions by channel.
    /// </summary>
    public required IReadOnlyDictionary<string, AzuraCastLiveSubscribe> Subs { get; init; }
}
