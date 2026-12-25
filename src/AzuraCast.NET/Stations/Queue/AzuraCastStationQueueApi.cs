using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Stations.Queue;

/// <inheritdoc cref="IAzuraCastStationQueueApi"/>
/// <param name="context">What every area of the client holds.</param>
/// <param name="station">The station that the area calls.</param>
internal sealed class AzuraCastStationQueueApi(AzuraCastClientContext context, AzuraCastStationRef station) : IAzuraCastStationQueueApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getQueue")]
    public async Task<IReadOnlyList<AzuraCastStationQueueItem>> ListAsync(AzuraCastStationQueueListQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationQueueItem>> builder = new(StationsQueueOperations.GetQueue);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getQueue", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastStationQueueItem>> ListPageAsync(AzuraCastPageRequest page, AzuraCastStationQueueListQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListPageCoreAsync(page, query, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastStationQueueItem>> ListPageCoreAsync(AzuraCastPageRequest page, AzuraCastStationQueueListQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastStationQueueItem>> builder = new(StationsQueueOperations.GetQueuePage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteQueueItem")]
    public async Task DeleteAsync(long queueItemId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsQueueOperations.DeleteQueueItem);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, queueItemId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }
}
