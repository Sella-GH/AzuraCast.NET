namespace AzuraCast.Api.PublicApi.NowPlaying.Live;

/// <summary>
/// The last message of a stream that the server ends, such as the one of a server that shuts down.
/// </summary>
internal sealed record class AzuraCastLiveDisconnect
{
    /// <summary>
    /// Gets the code of the disconnect, such as 3001, or <see langword="null"/> when the server names none.
    /// </summary>
    public int? Code { get; init; }

    /// <summary>
    /// Gets the reason of the disconnect, such as <c language="text">shutdown</c>, or <see langword="null"/> when the server names none.
    /// </summary>
    public string? Reason { get; init; }
}
