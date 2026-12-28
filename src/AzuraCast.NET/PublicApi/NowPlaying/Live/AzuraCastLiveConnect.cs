using System.Collections.Generic;

namespace AzuraCast.Api.PublicApi.NowPlaying.Live;

/// <summary>
/// The first message of the live feed: the interval of the pings and, for each subscribed channel, what the server recovered.
/// </summary>
internal sealed record class AzuraCastLiveConnect
{
    /// <summary>
    /// Gets the interval in seconds in which the server sends a ping, or <see langword="null"/> when it names none.
    /// </summary>
    public int? Ping { get; init; }

    /// <summary>
    /// Gets the subscriptions by channel, or <see langword="null"/> when the server names none.
    /// </summary>
    public IReadOnlyDictionary<string, AzuraCastLiveSubscription>? Subs { get; init; }
}
