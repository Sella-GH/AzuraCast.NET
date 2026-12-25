using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Admin.Stations;

/// <inheritdoc cref="IAzuraCastAdminStationsApi"/>
/// <param name="context">What every area of the client holds.</param>
internal sealed class AzuraCastAdminStationsApi(AzuraCastClientContext context) : IAzuraCastAdminStationsApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("adminGetStations")]
    public async Task<IReadOnlyList<AzuraCastStation>> ListAsync(AzuraCastAdminStationsListQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStation>> builder = new(AdminStationsOperations.AdminGetStations);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithSortOrder(AzuraCastSortFields.Name, query?.SortOrder);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminGetStations", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastStation>> ListPageAsync(AzuraCastPageRequest page, AzuraCastAdminStationsListQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListPageCoreAsync(page, query, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastStation>> ListPageCoreAsync(AzuraCastPageRequest page, AzuraCastAdminStationsListQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastStation>> builder = new(AdminStationsOperations.AdminGetStationsPage);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithSortOrder(AzuraCastSortFields.Name, query?.SortOrder);
        builder.WithPage(page);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminGetStation")]
    public async Task<AzuraCastStation> GetAsync(long stationId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStation> builder = new(AdminStationsOperations.AdminGetStation);
        builder.With(AzuraCastParameterNames.Id, stationId);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminAddStation")]
    public Task<AzuraCastStation> CreateAsync(AzuraCastStationCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return CreateCoreAsync(request, cancellationToken);
    }

    private async Task<AzuraCastStation> CreateCoreAsync(AzuraCastStationCreateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStationCreateRequest, AzuraCastStation> builder = new(AdminStationsOperations.AdminAddStation);
        builder.WithBody(request);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminEditStation")]
    public Task UpdateAsync(long stationId, AzuraCastStationUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return UpdateCoreAsync(stationId, request, cancellationToken);
    }

    private async Task UpdateCoreAsync(long stationId, AzuraCastStationUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStationUpdateRequest, AzuraCastStatus> builder = new(AdminStationsOperations.AdminEditStation);
        builder.With(AzuraCastParameterNames.Id, stationId);
        builder.WithBody(request);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminDeleteStation")]
    public async Task DeleteAsync(long stationId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminStationsOperations.AdminDeleteStation);
        builder.With(AzuraCastParameterNames.Id, stationId);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getAdminStationStorageLocations")]
    public async Task<IReadOnlyDictionary<string, IReadOnlyList<AzuraCastFormOption>>> ListStorageLocationsAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyDictionary<string, IReadOnlyList<AzuraCastFormOption>>> builder = new(AdminStationsOperations.GetAdminStationStorageLocations);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postAdminStationsClone")]
    public Task CloneAsync(long stationId, AzuraCastStationCloneRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return CloneCoreAsync(stationId, request, cancellationToken);
    }

    private async Task CloneCoreAsync(long stationId, AzuraCastStationCloneRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStationCloneRequest, AzuraCastStatus> builder = new(AdminStationsOperations.PostAdminStationsClone);
        builder.With(AzuraCastParameterNames.Id, stationId);
        builder.WithBody(request);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }
}
