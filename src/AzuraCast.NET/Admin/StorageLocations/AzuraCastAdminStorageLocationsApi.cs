using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Admin.StorageLocations;

/// <inheritdoc cref="IAzuraCastAdminStorageLocationsApi"/>
/// <param name="context">What every area of the client holds.</param>
internal sealed class AzuraCastAdminStorageLocationsApi(AzuraCastClientContext context) : IAzuraCastAdminStorageLocationsApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getStorageLocations")]
    public async Task<IReadOnlyList<AzuraCastStorageLocation>> ListAsync(AzuraCastAdminStorageLocationsListQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStorageLocation>> builder = new(AdminStorageLocationsOperations.GetStorageLocations);
        builder.With(AzuraCastParameterNames.Type, query?.Type);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStorageLocations", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastStorageLocation>> ListPageAsync(AzuraCastPageRequest page, AzuraCastAdminStorageLocationsListQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListPageCoreAsync(page, query, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastStorageLocation>> ListPageCoreAsync(AzuraCastPageRequest page, AzuraCastAdminStorageLocationsListQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastStorageLocation>> builder = new(AdminStorageLocationsOperations.GetStorageLocationsPage);
        builder.With(AzuraCastParameterNames.Type, query?.Type);
        builder.WithPage(page);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStorageLocation")]
    public async Task<AzuraCastStorageLocation> GetAsync(long storageLocationId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStorageLocation> builder = new(AdminStorageLocationsOperations.GetStorageLocation);
        builder.With(AzuraCastParameterNames.Id, storageLocationId);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("addStorageLocation")]
    public Task<AzuraCastStorageLocation> CreateAsync(AzuraCastStorageLocationCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return CreateCoreAsync(request, cancellationToken);
    }

    private async Task<AzuraCastStorageLocation> CreateCoreAsync(AzuraCastStorageLocationCreateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStorageLocationCreateRequest, AzuraCastStorageLocation> builder = new(AdminStorageLocationsOperations.AddStorageLocation);
        builder.WithBody(request);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("editStorageLocation")]
    public Task UpdateAsync(long storageLocationId, AzuraCastStorageLocationUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return UpdateCoreAsync(storageLocationId, request, cancellationToken);
    }

    private async Task UpdateCoreAsync(long storageLocationId, AzuraCastStorageLocationUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStorageLocationUpdateRequest, AzuraCastStatus> builder = new(AdminStorageLocationsOperations.EditStorageLocation);
        builder.With(AzuraCastParameterNames.Id, storageLocationId);
        builder.WithBody(request);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteStorageLocation")]
    public async Task DeleteAsync(long storageLocationId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminStorageLocationsOperations.DeleteStorageLocation);
        builder.With(AzuraCastParameterNames.Id, storageLocationId);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }
}
