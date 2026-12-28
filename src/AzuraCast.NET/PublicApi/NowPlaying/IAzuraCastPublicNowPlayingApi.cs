using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;

namespace AzuraCast.Api.PublicApi.NowPlaying;

/// <summary>
/// What the public stations are playing now, which needs no key.
/// </summary>
/// <seealso href="https://azuracast-dotnet.github.sellara.dev/guides/watch-now-playing.html">Watch now playing</seealso>
public interface IAzuraCastPublicNowPlayingApi
{
    /// <summary>
    /// Lists what every public station is playing now.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>One entry for each public station.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastNowPlaying>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets what one station is playing now.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>What the station is playing.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station, or no now-playing data of it.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// </remarks>
    public Task<AzuraCastNowPlaying> GetAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default);

    /// <summary>
    /// Builds the address of the current art of a station.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The absolute address of the art.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastConnectionException">The connection resolver failed to supply a connection.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// The address is built without a request, so it does not show that the art exists.
    /// The server answers it with a redirect to the art of the song or to the default art.
    /// </remarks>
    public Task<Uri> GetArtUriAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads the current art of a station, following the redirect of the server to the art of the song or to the default art on the origin of the connection.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The image, which the caller disposes.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station.</exception>
    /// <exception cref="Errors.AzuraCastApiException">The server redirected to another address than the connection's, which is not followed.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// AzuraCast builds the address of a redirect from its site base URL, so a connection through another address, such as a Docker name, a LAN address, a port or plain HTTP behind a TLS proxy, gets the status 302 here.
    /// </remarks>
    public Task<AzuraCastDownload> DownloadArtAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default);

    /// <summary>
    /// Watches what stations are playing as the server pushes it, about every 10 to 15 seconds, so a consumer need not ask for it.
    /// </summary>
    /// <param name="stations">The stations to watch, by their IDs or their short names.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The updates of all stations, in the order the server sent them.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="stations"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="stations"/> is empty or holds <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station, or no now-playing data of it, which the enumeration throws when it reaches that station.</exception>
    /// <exception cref="Errors.AzuraCastLiveDisconnectedException">The server disconnected the client with a code outside 3000 to 3499 and 4000 to 4499, after which the watch does not reconnect.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// Each station is read once through the API before the stream opens, so a station that does not exist fails at once instead of staying silent.
    /// The updates come over the server-sent events of AzuraCast's live feed (<c language="text">/api/live/nowplaying/sse</c>), one connection for all stations, which asks for HTTP/2 and falls back to HTTP/1.1.
    /// The first update of a station is its current state.
    /// An update that repeats the last one of its station, as the replay after a reconnect does, is not passed on.
    /// A dropped connection, the end of the stream, a disconnect message of the server without a code or with one from 3000 to 3499 or from 4000 to 4499, and a silence of more than three ping intervals reconnect with a growing delay, and the failure of the last attempt ends the enumeration with its exception.
    /// Cancelling the token ends the enumeration with an <see cref="System.OperationCanceledException"/>, as every other method of the library and the streams of the framework do.
    /// A reverse proxy in front of AzuraCast must pass <c language="text">/api/live/</c> through unbuffered, or the feed stays silent: in nginx that means <c language="text">proxy_http_version 1.1</c>, <c language="text">proxy_buffering off</c>, <c language="text">proxy_cache off</c>, <c language="text">gzip off</c> and a long <c language="text">proxy_read_timeout</c> in a <c language="text">location /api/live/</c>.
    /// A server of AzuraCast 0.24.2 or older whose first station starts late may publish nothing for up to 10 minutes, until its now-playing worker restarts.
    /// A station that the list names more than once, such as by its ID and by its short name, is watched once and the later references are dropped.
    /// The result can be enumerated more than once, also at the same time, and each enumeration reads the stations and opens a feed of its own, while one enumerator serves one caller at a time.
    /// </remarks>
    /// <seealso href="https://azuracast-dotnet.github.sellara.dev/guides/watch-now-playing.html">Watch now playing</seealso>
    public IAsyncEnumerable<AzuraCastNowPlayingUpdate> WatchAsync(IReadOnlyCollection<AzuraCastStationRef> stations, CancellationToken cancellationToken = default);

    /// <summary>
    /// Watches what stations are playing as <see cref="WatchAsync(System.Collections.Generic.IReadOnlyCollection{AzuraCastStationRef}, System.Threading.CancellationToken)"/> does, with the connect timeout and the reconnect limits of the options.
    /// </summary>
    /// <param name="stations">The stations to watch, by their IDs or their short names.</param>
    /// <param name="options">The connect timeout and the reconnect limits, which are read when the method is called.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The updates of all stations, in the order the server sent them.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="stations"/> or <paramref name="options"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="stations"/> is empty or holds <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station, or no now-playing data of it, which the enumeration throws when it reaches that station.</exception>
    /// <exception cref="Errors.AzuraCastLiveDisconnectedException">The server disconnected the client with a code outside 3000 to 3499 and 4000 to 4499, after which the watch does not reconnect.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// </remarks>
    /// <seealso href="https://azuracast-dotnet.github.sellara.dev/guides/watch-now-playing.html">Watch now playing</seealso>
    public IAsyncEnumerable<AzuraCastNowPlayingUpdate> WatchAsync(IReadOnlyCollection<AzuraCastStationRef> stations, AzuraCastNowPlayingWatchOptions options, CancellationToken cancellationToken = default);
}
