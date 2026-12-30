using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The reports of one station: the song history, the listeners, the song requests, the overview of the audience and the SoundExchange report.
/// </summary>
public interface IAzuraCastStationReportsApi
{
    /// <summary>
    /// Lists the songs that the station played.
    /// </summary>
    /// <param name="query">The range of dates and how to search the songs, or <see langword="null"/> for the last two weeks.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The songs as the server lists them.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="query"/> has an end but no start.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">view station reports</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastDetailedSongHistory>> ListHistoryAsync(AzuraCastStationReportsListHistoryQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the songs that the station played.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="query">The range of dates and how to search the songs, or <see langword="null"/> for the last two weeks.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="query"/> has an end but no start.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">view station reports</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastDetailedSongHistory>> ListHistoryPageAsync(AzuraCastPageRequest page, AzuraCastStationReportsListHistoryQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the listeners that are connected to the station now, or the visits of a range of dates.
    /// </summary>
    /// <param name="query">The range of dates and how to list the visits, or <see langword="null"/> for the listeners that are connected now.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The listeners.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="query"/> has an end but no start.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">view station reports</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastListener>> ListListenersAsync(AzuraCastStationReportsListListenersQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the song requests that listeners made.
    /// </summary>
    /// <param name="query">Which requests to list and how to search and sort them, or <see langword="null"/> for the ones that are not played yet.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The requests.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permissions <c language="text">view station reports</c> and <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStationReportSongRequest>> ListRequestsAsync(AzuraCastStationReportsListRequestsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the song requests that listeners made.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="query">Which requests to list and how to search and sort them, or <see langword="null"/> for the ones that are not played yet.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permissions <c language="text">view station reports</c> and <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastStationReportSongRequest>> ListRequestsPageAsync(AzuraCastPageRequest page, AzuraCastStationReportsListRequestsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asks the server to remove one song request.
    /// </summary>
    /// <param name="requestId">The ID of the request.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has answered, which is no proof that the request is gone.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="requestId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permissions <c language="text">view station reports</c> and <c language="text">manage station broadcasting</c>.
    /// AzuraCast 0.24.4 looks only for requests with a played time of zero, which no pending request has, so the call succeeds and removes nothing.
    /// <see cref="ClearRequestsAsync"/> removes every pending request.
    /// </remarks>
    public Task DeleteRequestAsync(long requestId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes every pending song request.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has removed the requests.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permissions <c language="text">view station reports</c> and <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task ClearRequestsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the charts of the listeners by day, by day of the week and by hour.
    /// </summary>
    /// <param name="query">The range of dates and what the charts count, or <see langword="null"/> for the unique listeners of the last two weeks.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The charts.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="query"/> has an end but no start.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The analytics of the server are switched off.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">view station reports</c>.
    /// The server reads the local time of the station as if it were UTC when it picks the days and the hours, so on a station in another time zone the charts are shifted by its offset.
    /// The server keeps the numbers by hour for 14 days, so the charts by hour are zero for an older range.
    /// </remarks>
    public Task<AzuraCastStationReportCharts> GetChartsAsync(AzuraCastStationReportsOverviewQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the songs with the most and the fewest listeners.
    /// </summary>
    /// <param name="query">The range of dates, or <see langword="null"/> for the last two weeks.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The best and the worst songs.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="query"/> has an end but no start.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The analytics of the server are switched off.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">view station reports</c>.
    /// </remarks>
    public Task<AzuraCastStationReportBestAndWorst> GetBestAndWorstAsync(AzuraCastStationReportsOverviewQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the listeners of the station by browser.
    /// </summary>
    /// <param name="query">The range of dates, or <see langword="null"/> for the last two weeks.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The listeners by browser.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="query"/> has an end but no start.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server does not collect all analytics.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">view station reports</c>.
    /// </remarks>
    public Task<AzuraCastStationReportByBrowser> GetByBrowserAsync(AzuraCastStationReportsOverviewQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the listeners of the station by client.
    /// </summary>
    /// <param name="query">The range of dates, or <see langword="null"/> for the last two weeks.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The listeners by client.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="query"/> has an end but no start.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server does not collect all analytics.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">view station reports</c>.
    /// </remarks>
    public Task<AzuraCastStationReportByClient> GetByClientAsync(AzuraCastStationReportsOverviewQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the listeners of the station by country.
    /// </summary>
    /// <param name="query">The range of dates, or <see langword="null"/> for the last two weeks.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The listeners by country.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="query"/> has an end but no start.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server does not collect all analytics.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">view station reports</c>.
    /// </remarks>
    public Task<AzuraCastStationReportByCountry> GetByCountryAsync(AzuraCastStationReportsOverviewQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the listeners of the station by the time they listened.
    /// </summary>
    /// <param name="query">The range of dates, or <see langword="null"/> for the last two weeks.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The listeners by listening time.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="query"/> has an end but no start.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The analytics of the server are switched off.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">view station reports</c>.
    /// </remarks>
    public Task<AzuraCastStationReportByListeningTime> GetByListeningTimeAsync(AzuraCastStationReportsOverviewQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the listeners of the station by stream.
    /// </summary>
    /// <param name="query">The range of dates, or <see langword="null"/> for the last two weeks.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The listeners by stream.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="query"/> has an end but no start.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The analytics of the server are switched off.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">view station reports</c>.
    /// AzuraCast loses the name of a stream that is a whole number, such as 128, so the charts name such streams 0, 1 and so on in their order.
    /// </remarks>
    public Task<AzuraCastStationReportByStream> GetByStreamAsync(AzuraCastStationReportsOverviewQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the SoundExchange royalty report of the station as text.
    /// </summary>
    /// <param name="query">The range of dates and whether to look up missing ISRCs, or <see langword="null"/> for the range that the server chooses and no lookup.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The text of the report, with one row per line, <c language="text">|</c> between the fields and <c language="text">^</c> around each text.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">view station reports</c>.
    /// The ISRC of a song is empty in the report when the song has no media file or that file has none.
    /// <see cref="AzuraCastStationReportsSoundExchangeQuery.FetchIsrc"/> lets the server look up the second kind, which takes long.
    /// </remarks>
    public Task<string> GetSoundExchangeAsync(AzuraCastStationReportsSoundExchangeQuery? query = null, CancellationToken cancellationToken = default);
}
