namespace AzuraCast.Api.PublicApi.NowPlaying.Live;

/// <summary>
/// One message of the live feed, which Centrifugo sends as a JSON object: a connect message, a publication of a channel, a disconnect message, or an empty object that is a ping.
/// </summary>
internal sealed record class AzuraCastLiveMessage
{
    /// <summary>
    /// Gets the connect message that opens the stream, or <see langword="null"/> for any other message.
    /// </summary>
    public AzuraCastLiveConnect? Connect { get; init; }

    /// <summary>
    /// Gets the channel of a publication, or <see langword="null"/> for any other message.
    /// </summary>
    public string? Channel { get; init; }

    /// <summary>
    /// Gets the publication of a channel, or <see langword="null"/> for any other message.
    /// </summary>
    public AzuraCastLivePublication? Pub { get; init; }

    /// <summary>
    /// Gets the disconnect message that ends the stream, or <see langword="null"/> for any other message.
    /// </summary>
    public AzuraCastLiveDisconnect? Disconnect { get; init; }
}
