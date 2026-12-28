namespace AzuraCast.Api.PublicApi.NowPlaying.Live;

/// <summary>
/// How a connection of the live feed ended.
/// </summary>
internal enum AzuraCastLiveEnding
{
    Failure,
    StreamEnded,
    Disconnect
}
