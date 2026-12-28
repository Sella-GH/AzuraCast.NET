using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.Stations.Podcasts;

namespace AzuraCast.Api.PublicApi.Stations;

/// <summary>
/// The public data of the stations of an installation: their details, schedules, podcasts, on-demand tracks, song requests and art.
/// </summary>
public interface IAzuraCastPublicStationsApi
{
    /// <summary>
    /// Lists the public stations of the installation.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The stations.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastNowPlayingStation>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the public details of one station.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The station.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// </remarks>
    public Task<AzuraCastNowPlayingStation> GetAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the schedule entries of a station, those that come next or those of a range of dates.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="query">The range of dates, or the date and time to compare the entries to and their number, or <see langword="null"/> for the entries that come next.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The schedule entries.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="query"/> has an end but no start, or a start together with Now or Rows.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// Without a range, the entries are those that run at the date and time or start before the end of the day after it, in the order of their start.
    /// A range is set by <see cref="AzuraCastPublicStationsListScheduleQuery.Start"/>, which says what the answer to it holds.
    /// The list leaves out disabled playlists, jingle playlists, items that play only through a group and streamers who are not active.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStationScheduleEntry>> ListScheduleAsync(AzuraCastStationRef station, AzuraCastPublicStationsListScheduleQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the songs that listeners can request from a station.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The songs, each with the ID to request it by.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station does not accept song requests.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStationRequest>> ListRequestableSongsAsync(AzuraCastStationRef station, AzuraCastPublicStationsListRequestableSongsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the songs that listeners can request from a station.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="page">The page to read.</param>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> or <paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station does not accept song requests.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// The call sends no key, so the server gives at most 25 rows per page.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastStationRequest>> ListRequestableSongsPageAsync(AzuraCastStationRef station, AzuraCastPageRequest page, AzuraCastPublicStationsListRequestableSongsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Requests a song from a station.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="requestId">The request ID of the song, as <see cref="AzuraCastStationRequest.RequestId"/> gives it.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has accepted the request.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="requestId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station or song.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The server refused the request, for example because the song was requested too recently, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station does not accept song requests.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// </remarks>
    public Task SubmitSongRequestAsync(AzuraCastStationRef station, string requestId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the tracks that a station offers on demand.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The tracks.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station does not offer on-demand media.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStationOnDemand>> ListOnDemandAsync(AzuraCastStationRef station, AzuraCastPublicStationsListOnDemandQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the tracks that a station offers on demand.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="page">The page to read.</param>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> or <paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station does not offer on-demand media.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// The call sends no key, so the server gives at most 25 rows per page.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastStationOnDemand>> ListOnDemandPageAsync(AzuraCastStationRef station, AzuraCastPageRequest page, AzuraCastPublicStationsListOnDemandQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads an on-demand track of a station.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="mediaId">The unique ID of the media file.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The file, which the caller disposes.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station or track.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station does not offer on-demand media.</exception>
    /// <exception cref="Errors.AzuraCastApiException">The server redirected to another address than the connection's, which is not followed.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// AzuraCast builds the address of a redirect from its site base URL, so a connection through another address, such as a Docker name, a LAN address, a port or plain HTTP behind a TLS proxy, gets the status 302 here.
    /// </remarks>
    public Task<AzuraCastDownload> DownloadOnDemandAsync(AzuraCastStationRef station, string mediaId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the public podcasts of a station.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="query">How to search the list, or <see langword="null"/> for the whole list.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The podcasts.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastPodcast>> ListPodcastsAsync(AzuraCastStationRef station, AzuraCastPublicStationsListPodcastsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the public podcasts of a station.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="page">The page to read.</param>
    /// <param name="query">How to search the list, or <see langword="null"/> for the whole list.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> or <paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// The call sends no key, so the server gives at most 25 rows per page.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastPodcast>> ListPodcastsPageAsync(AzuraCastStationRef station, AzuraCastPageRequest page, AzuraCastPublicStationsListPodcastsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the public details of one podcast of a station.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The podcast.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station or podcast.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// </remarks>
    public Task<AzuraCastPodcast> GetPodcastAsync(AzuraCastStationRef station, string podcastId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the published episodes of a public podcast.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="query">How to search the list, or <see langword="null"/> for the whole list.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The episodes.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station or podcast.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastPodcastEpisode>> ListPodcastEpisodesAsync(AzuraCastStationRef station, string podcastId, AzuraCastPublicStationsListPodcastEpisodesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the published episodes of a public podcast.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="page">The page to read.</param>
    /// <param name="query">How to search the list, or <see langword="null"/> for the whole list.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> or <paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station or podcast.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// The call sends no key, so the server gives at most 25 rows per page.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastPodcastEpisode>> ListPodcastEpisodesPageAsync(AzuraCastStationRef station, string podcastId, AzuraCastPageRequest page, AzuraCastPublicStationsListPodcastEpisodesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one published episode of a public podcast.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="episodeId">The ID of the episode.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The episode.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> or <paramref name="episodeId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station, podcast or episode.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// </remarks>
    public Task<AzuraCastPodcastEpisode> GetPodcastEpisodeAsync(AzuraCastStationRef station, string podcastId, string episodeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Builds the address of the art of a media file of a station.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="mediaId">The unique ID of the media file.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The absolute address of the art.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastConnectionException">The connection resolver failed to supply a connection.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// The address is built without a request, so it does not show that the art exists.
    /// The server answers it with a redirect to the art or to the default art.
    /// AzuraCast reads a value that is the unique ID of no file as a numeric ID, so one that starts with digits, such as that of a deleted file, can give the art of the file with that number.
    /// </remarks>
    public Task<Uri> GetMediaArtUriAsync(AzuraCastStationRef station, string mediaId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads the art of a media file of a station, following the redirect of the server to the art or to the default art on the origin of the connection.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="mediaId">The unique ID of the media file.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The image, which the caller disposes.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station.</exception>
    /// <exception cref="Errors.AzuraCastApiException">The server redirected to another address than the connection's, which is not followed.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// AzuraCast builds the address of a redirect from its site base URL, so a connection through another address, such as a Docker name, a LAN address, a port or plain HTTP behind a TLS proxy, gets the status 302 here.
    /// AzuraCast reads a value that is the unique ID of no file as a numeric ID, so one that starts with digits, such as that of a deleted file, can give the art of the file with that number.
    /// </remarks>
    public Task<AzuraCastDownload> DownloadMediaArtAsync(AzuraCastStationRef station, string mediaId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Builds the address of the art of a streamer of a station.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="streamerId">The ID of the streamer.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The absolute address of the art.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="streamerId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastConnectionException">The connection resolver failed to supply a connection.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// The address is built without a request, so it does not show that the art exists.
    /// The server answers it with a redirect to the art or to the default art.
    /// </remarks>
    public Task<Uri> GetStreamerArtUriAsync(AzuraCastStationRef station, long streamerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads the art of a streamer of a station, following the redirect of the server to the art or to the default art on the origin of the connection.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="streamerId">The ID of the streamer.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The image, which the caller disposes.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="streamerId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station.</exception>
    /// <exception cref="Errors.AzuraCastApiException">The server redirected to another address than the connection's, which is not followed.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// AzuraCast builds the address of a redirect from its site base URL, so a connection through another address, such as a Docker name, a LAN address, a port or plain HTTP behind a TLS proxy, gets the status 302 here.
    /// </remarks>
    public Task<AzuraCastDownload> DownloadStreamerArtAsync(AzuraCastStationRef station, long streamerId, CancellationToken cancellationToken = default);
}
