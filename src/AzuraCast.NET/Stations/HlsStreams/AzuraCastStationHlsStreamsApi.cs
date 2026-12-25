using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Stations.HlsStreams;

/// <inheritdoc cref="IAzuraCastStationHlsStreamsApi"/>
/// <param name="context">What every area of the client holds.</param>
/// <param name="station">The station that the area calls.</param>
internal sealed class AzuraCastStationHlsStreamsApi(AzuraCastClientContext context, AzuraCastStationRef station) : IAzuraCastStationHlsStreamsApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getHlsStreams")]
    public async Task<IReadOnlyList<AzuraCastStationHlsStream>> ListAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationHlsStream>> builder = new(StationsHlsStreamsOperations.GetHlsStreams);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getHlsStreams", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastStationHlsStream>> ListPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListPageCoreAsync(page, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastStationHlsStream>> ListPageCoreAsync(AzuraCastPageRequest page, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastStationHlsStream>> builder = new(StationsHlsStreamsOperations.GetHlsStreamsPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getHlsStream")]
    public async Task<AzuraCastStationHlsStream> GetAsync(long hlsStreamId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationHlsStream> builder = new(StationsHlsStreamsOperations.GetHlsStream);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, hlsStreamId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("addHlsStream")]
    public Task<AzuraCastStationHlsStream> CreateAsync(AzuraCastStationHlsStreamCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return CreateCoreAsync(request, cancellationToken);
    }

    private async Task<AzuraCastStationHlsStream> CreateCoreAsync(AzuraCastStationHlsStreamCreateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStationHlsStreamCreateRequest, AzuraCastStationHlsStream> builder = new(StationsHlsStreamsOperations.AddHlsStream);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithBody(request);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("editHlsStream")]
    public Task UpdateAsync(long hlsStreamId, AzuraCastStationHlsStreamUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return UpdateCoreAsync(hlsStreamId, request, cancellationToken);
    }

    private async Task UpdateCoreAsync(long hlsStreamId, AzuraCastStationHlsStreamUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStationHlsStreamUpdateRequest, AzuraCastStatus> builder = new(StationsHlsStreamsOperations.EditHlsStream);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, hlsStreamId);
        builder.WithBody(request);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteHlsStream")]
    public async Task DeleteAsync(long hlsStreamId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsHlsStreamsOperations.DeleteHlsStream);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, hlsStreamId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }
}
