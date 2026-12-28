using System;
using System.Collections.Generic;

using AzuraCast.Api.Errors;

namespace AzuraCast.Api.PublicApi.NowPlaying.Live;

/// <summary>
/// The state of one subscription to the live feed, which outlives a reconnect.
/// </summary>
/// <param name="channels">The stations by the name of their channel.</param>
/// <param name="connectRequest">The text that opens the subscriptions.</param>
internal sealed class AzuraCastLiveSession(Dictionary<string, AzuraCastStationRef> channels, string connectRequest)
{
    private readonly Dictionary<string, AzuraCastLastPublication> _last = [with(StringComparer.Ordinal)];

    public IReadOnlyDictionary<string, AzuraCastStationRef> Channels { get; } = channels;
    public string ConnectRequest { get; } = connectRequest;
    public AzuraCastException? Failure { get; set; }
    public bool IsHealthy { get; set; }
    public AzuraCastLiveEnding Ending { get; set; }
    public int? DisconnectCode { get; set; }

    public bool IsRepeated(string channel, string text, IReadOnlyList<string> triggers)
        => _last.TryGetValue(channel, out AzuraCastLastPublication? previous) && previous.Matches(text, triggers);

    public void Remember(string channel, string text, IReadOnlyList<string> triggers)
        => _last[channel] = new AzuraCastLastPublication(text, triggers);
}
