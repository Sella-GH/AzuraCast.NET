using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Stations.Reports;

/// <inheritdoc cref="IAzuraCastStationReportsApi"/>
/// <param name="context">What every area of the client holds.</param>
/// <param name="station">The station that the area calls.</param>
internal sealed class AzuraCastStationReportsApi(AzuraCastClientContext context, AzuraCastStationRef station) : IAzuraCastStationReportsApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getStationHistory")]
    public Task<IReadOnlyList<AzuraCastDetailedSongHistory>> ListHistoryAsync(AzuraCastStationReportsListHistoryQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastDateRangeArgument.ThrowIfEndWithoutStart(query?.Start, query?.End, nameof(query));

        return ListHistoryCoreAsync(query, cancellationToken);
    }

    private async Task<IReadOnlyList<AzuraCastDetailedSongHistory>> ListHistoryCoreAsync(AzuraCastStationReportsListHistoryQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastDetailedSongHistory>> builder = new(StationsReportsOperations.GetStationHistory);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Start, query?.Start);
        builder.With(AzuraCastParameterNames.End, query?.End);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationHistory", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastDetailedSongHistory>> ListHistoryPageAsync(AzuraCastPageRequest page, AzuraCastStationReportsListHistoryQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);
        AzuraCastDateRangeArgument.ThrowIfEndWithoutStart(query?.Start, query?.End, nameof(query));

        return ListHistoryPageCoreAsync(page, query, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastDetailedSongHistory>> ListHistoryPageCoreAsync(AzuraCastPageRequest page, AzuraCastStationReportsListHistoryQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastDetailedSongHistory>> builder = new(StationsReportsOperations.GetStationHistoryPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Start, query?.Start);
        builder.With(AzuraCastParameterNames.End, query?.End);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationListeners")]
    public Task<IReadOnlyList<AzuraCastListener>> ListListenersAsync(AzuraCastStationReportsListListenersQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastDateRangeArgument.ThrowIfEndWithoutStart(query?.Start, query?.End, nameof(query));

        return ListListenersCoreAsync(query, cancellationToken);
    }

    private async Task<IReadOnlyList<AzuraCastListener>> ListListenersCoreAsync(AzuraCastStationReportsListListenersQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastListener>> builder = new(StationsReportsOperations.GetStationListeners);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Start, query?.Start);
        builder.With(AzuraCastParameterNames.End, query?.End);
        builder.With(AzuraCastParameterNames.Unique, query?.Unique);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationRequestsReport")]
    public async Task<IReadOnlyList<AzuraCastStationReportSongRequest>> ListRequestsAsync(AzuraCastStationReportsListRequestsQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationReportSongRequest>> builder = new(StationsReportsOperations.GetStationRequestsReport);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Type, query?.Type);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.With(AzuraCastParameterNames.Sort, query?.SortBy);
        builder.With(AzuraCastParameterNames.SortOrder, query?.SortOrder);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationRequestsReport", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastStationReportSongRequest>> ListRequestsPageAsync(AzuraCastPageRequest page, AzuraCastStationReportsListRequestsQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListRequestsPageCoreAsync(page, query, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastStationReportSongRequest>> ListRequestsPageCoreAsync(AzuraCastPageRequest page, AzuraCastStationReportsListRequestsQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastStationReportSongRequest>> builder = new(StationsReportsOperations.GetStationRequestsReportPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Type, query?.Type);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.With(AzuraCastParameterNames.Sort, query?.SortBy);
        builder.With(AzuraCastParameterNames.SortOrder, query?.SortOrder);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteStationRequest")]
    public async Task DeleteRequestAsync(long requestId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsReportsOperations.DeleteStationRequest);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.RequestId, requestId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postStationRequestsClear")]
    public async Task ClearRequestsAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsReportsOperations.PostStationRequestsClear);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationReportCharts")]
    public Task<AzuraCastStationReportCharts> GetChartsAsync(AzuraCastStationReportsOverviewQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastDateRangeArgument.ThrowIfEndWithoutStart(query?.Start, query?.End, nameof(query));

        return GetChartsCoreAsync(query, cancellationToken);
    }

    private async Task<AzuraCastStationReportCharts> GetChartsCoreAsync(AzuraCastStationReportsOverviewQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationReportCharts> builder = new(StationsReportsOperations.GetStationReportCharts);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Start, query?.Start);
        builder.With(AzuraCastParameterNames.End, query?.End);
        builder.With(AzuraCastParameterNames.Type, query?.Type);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationReportBestAndWorst")]
    public Task<AzuraCastStationReportBestAndWorst> GetBestAndWorstAsync(AzuraCastStationReportsOverviewQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastDateRangeArgument.ThrowIfEndWithoutStart(query?.Start, query?.End, nameof(query));

        return GetBestAndWorstCoreAsync(query, cancellationToken);
    }

    private async Task<AzuraCastStationReportBestAndWorst> GetBestAndWorstCoreAsync(AzuraCastStationReportsOverviewQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationReportBestAndWorst> builder = new(StationsReportsOperations.GetStationReportBestAndWorst);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Start, query?.Start);
        builder.With(AzuraCastParameterNames.End, query?.End);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationReportByBrowser")]
    public Task<AzuraCastStationReportByBrowser> GetByBrowserAsync(AzuraCastStationReportsOverviewQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastDateRangeArgument.ThrowIfEndWithoutStart(query?.Start, query?.End, nameof(query));

        return GetByBrowserCoreAsync(query, cancellationToken);
    }

    private async Task<AzuraCastStationReportByBrowser> GetByBrowserCoreAsync(AzuraCastStationReportsOverviewQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationReportByBrowser> builder = new(StationsReportsOperations.GetStationReportByBrowser);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Start, query?.Start);
        builder.With(AzuraCastParameterNames.End, query?.End);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationReportByClient")]
    public Task<AzuraCastStationReportByClient> GetByClientAsync(AzuraCastStationReportsOverviewQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastDateRangeArgument.ThrowIfEndWithoutStart(query?.Start, query?.End, nameof(query));

        return GetByClientCoreAsync(query, cancellationToken);
    }

    private async Task<AzuraCastStationReportByClient> GetByClientCoreAsync(AzuraCastStationReportsOverviewQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationReportByClient> builder = new(StationsReportsOperations.GetStationReportByClient);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Start, query?.Start);
        builder.With(AzuraCastParameterNames.End, query?.End);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationReportByCountry")]
    public Task<AzuraCastStationReportByCountry> GetByCountryAsync(AzuraCastStationReportsOverviewQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastDateRangeArgument.ThrowIfEndWithoutStart(query?.Start, query?.End, nameof(query));

        return GetByCountryCoreAsync(query, cancellationToken);
    }

    private async Task<AzuraCastStationReportByCountry> GetByCountryCoreAsync(AzuraCastStationReportsOverviewQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationReportByCountry> builder = new(StationsReportsOperations.GetStationReportByCountry);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Start, query?.Start);
        builder.With(AzuraCastParameterNames.End, query?.End);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationReportByListeningTime")]
    public Task<AzuraCastStationReportByListeningTime> GetByListeningTimeAsync(AzuraCastStationReportsOverviewQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastDateRangeArgument.ThrowIfEndWithoutStart(query?.Start, query?.End, nameof(query));

        return GetByListeningTimeCoreAsync(query, cancellationToken);
    }

    private async Task<AzuraCastStationReportByListeningTime> GetByListeningTimeCoreAsync(AzuraCastStationReportsOverviewQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationReportByListeningTime> builder = new(StationsReportsOperations.GetStationReportByListeningTime);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Start, query?.Start);
        builder.With(AzuraCastParameterNames.End, query?.End);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationReportByStream")]
    public Task<AzuraCastStationReportByStream> GetByStreamAsync(AzuraCastStationReportsOverviewQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastDateRangeArgument.ThrowIfEndWithoutStart(query?.Start, query?.End, nameof(query));

        return GetByStreamCoreAsync(query, cancellationToken);
    }

    private async Task<AzuraCastStationReportByStream> GetByStreamCoreAsync(AzuraCastStationReportsOverviewQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationReportByStream> builder = new(StationsReportsOperations.GetStationReportByStream);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Start, query?.Start);
        builder.With(AzuraCastParameterNames.End, query?.End);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationSoundExchangeReport")]
    public async Task<string> GetSoundExchangeAsync(AzuraCastStationReportsSoundExchangeQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, string> builder = new(StationsReportsOperations.GetStationSoundExchangeReport);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.StartDate, query?.StartDate);
        builder.With(AzuraCastParameterNames.EndDate, query?.EndDate);
        builder.With(AzuraCastParameterNames.FetchIsrc, query?.FetchIsrc);
        return await context.SendTextAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }
}
