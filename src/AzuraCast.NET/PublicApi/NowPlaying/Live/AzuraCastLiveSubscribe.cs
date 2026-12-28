namespace AzuraCast.Api.PublicApi.NowPlaying.Live;

/// <summary>
/// What the connect request asks for one channel.
/// </summary>
internal sealed record class AzuraCastLiveSubscribe
{
    /// <summary>
    /// Gets a value that tells whether the server sends the last publication of the channel at once, so the consumer has the current state without waiting.
    /// </summary>
    public bool Recover { get; init; }
}
