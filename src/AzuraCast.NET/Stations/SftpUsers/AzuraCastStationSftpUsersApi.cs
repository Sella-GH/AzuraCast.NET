using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Stations.SftpUsers;

/// <inheritdoc cref="IAzuraCastStationSftpUsersApi"/>
/// <param name="context">What every area of the client holds.</param>
/// <param name="station">The station that the area calls.</param>
internal sealed class AzuraCastStationSftpUsersApi(AzuraCastClientContext context, AzuraCastStationRef station) : IAzuraCastStationSftpUsersApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getSftpUsers")]
    public async Task<IReadOnlyList<AzuraCastSftpUser>> ListAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastSftpUser>> builder = new(StationsSftpUsersOperations.GetSftpUsers);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getSftpUsers", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastSftpUser>> ListPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListPageCoreAsync(page, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastSftpUser>> ListPageCoreAsync(AzuraCastPageRequest page, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastSftpUser>> builder = new(StationsSftpUsersOperations.GetSftpUsersPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getSftpUser")]
    public async Task<AzuraCastSftpUser> GetAsync(long sftpUserId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSftpUser> builder = new(StationsSftpUsersOperations.GetSftpUser);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, sftpUserId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("addSftpUser")]
    public Task<AzuraCastSftpUser> CreateAsync(AzuraCastSftpUserCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return CreateCoreAsync(request, cancellationToken);
    }

    private async Task<AzuraCastSftpUser> CreateCoreAsync(AzuraCastSftpUserCreateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastSftpUserCreateRequest, AzuraCastSftpUser> builder = new(StationsSftpUsersOperations.AddSftpUser);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithBody(request);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("editSftpUser")]
    public Task UpdateAsync(long sftpUserId, AzuraCastSftpUserUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return UpdateCoreAsync(sftpUserId, request, cancellationToken);
    }

    private async Task UpdateCoreAsync(long sftpUserId, AzuraCastSftpUserUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastSftpUserUpdateRequest, AzuraCastStatus> builder = new(StationsSftpUsersOperations.EditSftpUser);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, sftpUserId);
        builder.WithBody(request);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteSftpUser")]
    public async Task DeleteAsync(long sftpUserId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsSftpUsersOperations.DeleteSftpUser);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, sftpUserId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }
}
