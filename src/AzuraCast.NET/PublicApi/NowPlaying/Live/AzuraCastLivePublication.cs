namespace AzuraCast.Api.PublicApi.NowPlaying.Live;

/// <summary>
/// One publication of a channel.
/// </summary>
internal sealed record class AzuraCastLivePublication
{
    /// <summary>
    /// Gets what AzuraCast published, or <see langword="null"/> when the publication holds nothing.
    /// </summary>
    public AzuraCastLivePublicationData? Data { get; init; }

    /// <summary>
    /// Gets the position of the publication in its channel, which counts up.
    /// </summary>
    public long? Offset { get; init; }
}
