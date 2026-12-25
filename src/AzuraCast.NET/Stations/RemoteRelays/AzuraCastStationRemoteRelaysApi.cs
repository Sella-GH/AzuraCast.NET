using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Stations.RemoteRelays;

/// <inheritdoc cref="IAzuraCastStationRemoteRelaysApi"/>
/// <param name="context">What every area of the client holds.</param>
/// <param name="station">The station that the area calls.</param>
internal sealed class AzuraCastStationRemoteRelaysApi(AzuraCastClientContext context, AzuraCastStationRef station) : IAzuraCastStationRemoteRelaysApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getRelays")]
    public async Task<IReadOnlyList<AzuraCastStationRemote>> ListAsync(AzuraCastStationRemoteRelaysListQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationRemote>> builder = new(StationsRemoteRelaysOperations.GetRelays);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.With(AzuraCastParameterNames.Sort, query?.SortBy);
        builder.With(AzuraCastParameterNames.SortOrder, query?.SortOrder);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getRelays", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastStationRemote>> ListPageAsync(AzuraCastPageRequest page, AzuraCastStationRemoteRelaysListQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListPageCoreAsync(page, query, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastStationRemote>> ListPageCoreAsync(AzuraCastPageRequest page, AzuraCastStationRemoteRelaysListQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastStationRemote>> builder = new(StationsRemoteRelaysOperations.GetRelaysPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.With(AzuraCastParameterNames.Sort, query?.SortBy);
        builder.With(AzuraCastParameterNames.SortOrder, query?.SortOrder);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getRelay")]
    public async Task<AzuraCastStationRemote> GetAsync(long relayId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationRemote> builder = new(StationsRemoteRelaysOperations.GetRelay);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, relayId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("addRelay")]
    public Task<AzuraCastStationRemote> CreateAsync(AzuraCastStationRemoteCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return CreateCoreAsync(request, cancellationToken);
    }

    private async Task<AzuraCastStationRemote> CreateCoreAsync(AzuraCastStationRemoteCreateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStationRemoteCreateRequest, AzuraCastStationRemote> builder = new(StationsRemoteRelaysOperations.AddRelay);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithBody(request);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("editRelay")]
    public Task UpdateAsync(long relayId, AzuraCastStationRemoteUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return UpdateCoreAsync(relayId, request, cancellationToken);
    }

    private async Task UpdateCoreAsync(long relayId, AzuraCastStationRemoteUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStationRemoteUpdateRequest, AzuraCastStatus> builder = new(StationsRemoteRelaysOperations.EditRelay);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, relayId);
        builder.WithBody(request);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteRelay")]
    public async Task DeleteAsync(long relayId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsRemoteRelaysOperations.DeleteRelay);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, relayId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }
}
