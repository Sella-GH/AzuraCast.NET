using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Admin.Debugging;

/// <inheritdoc cref="IAzuraCastAdminDebuggingApi"/>
/// <param name="context">What every area of the client holds.</param>
internal sealed class AzuraCastAdminDebuggingApi(AzuraCastClientContext context) : IAzuraCastAdminDebuggingApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getAdminDebugQueues")]
    public async Task<IReadOnlyList<AzuraCastAdminDebugQueue>> ListQueuesAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastAdminDebugQueue>> builder = new(AdminDebuggingOperations.GetAdminDebugQueues);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminDebugClearCache")]
    public async Task ClearCacheAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminDebuggingOperations.AdminDebugClearCache);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminDebugClearQueue")]
    public Task ClearQueueAsync(string queue, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(queue);

        return ClearQueueCoreAsync(queue, cancellationToken);
    }

    private async Task ClearQueueCoreAsync(string queue, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminDebuggingOperations.AdminDebugClearQueue);
        builder.With(AzuraCastParameterNames.Queue, queue);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getAdminDebugSyncTasks")]
    public async Task<IReadOnlyList<AzuraCastAdminDebugSyncTask>> ListSyncTasksAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastAdminDebugSyncTask>> builder = new(AdminDebuggingOperations.GetAdminDebugSyncTasks);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminDebugRunSyncTask")]
    public Task<AzuraCastAdminDebugLogResult> RunSyncTaskAsync(string task, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(task);

        return RunSyncTaskCoreAsync(task, cancellationToken);
    }

    private async Task<AzuraCastAdminDebugLogResult> RunSyncTaskCoreAsync(string task, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminDebugLogResult> builder = new(AdminDebuggingOperations.AdminDebugRunSyncTask);
        builder.With(AzuraCastParameterNames.Task, task);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getAdminDebugStations")]
    public async Task<IReadOnlyList<AzuraCastAdminDebugStation>> ListStationsAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastAdminDebugStation>> builder = new(AdminDebuggingOperations.GetAdminDebugStations);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminDebugStationNowPlaying")]
    public Task<AzuraCastAdminDebugLogResult> RunStationNowPlayingAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        return RunStationNowPlayingCoreAsync(station, cancellationToken);
    }

    private async Task<AzuraCastAdminDebugLogResult> RunStationNowPlayingCoreAsync(AzuraCastStationRef station, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminDebugLogResult> builder = new(AdminDebuggingOperations.AdminDebugStationNowPlaying);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminDebugStationNextSong")]
    public Task<AzuraCastAdminDebugLogResult> RunStationNextSongAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        return RunStationNextSongCoreAsync(station, cancellationToken);
    }

    private async Task<AzuraCastAdminDebugLogResult> RunStationNextSongCoreAsync(AzuraCastStationRef station, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminDebugLogResult> builder = new(AdminDebuggingOperations.AdminDebugStationNextSong);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminDebugClearStationQueue")]
    public Task<AzuraCastAdminDebugLogResult> ClearStationQueueAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        return ClearStationQueueCoreAsync(station, cancellationToken);
    }

    private async Task<AzuraCastAdminDebugLogResult> ClearStationQueueCoreAsync(AzuraCastStationRef station, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminDebugLogResult> builder = new(AdminDebuggingOperations.AdminDebugClearStationQueue);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminDebugClearStationComputedAutoCue")]
    public Task ClearStationComputedAutoCueAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        return ClearStationComputedAutoCueCoreAsync(station, cancellationToken);
    }

    private async Task ClearStationComputedAutoCueCoreAsync(AzuraCastStationRef station, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminDebuggingOperations.AdminDebugClearStationComputedAutoCue);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminDebugSyncStationMediaAllowEmptyStorage")]
    public Task<AzuraCastAdminDebugLogResult> RunStationMediaSyncAllowingEmptyStorageAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        return RunStationMediaSyncAllowingEmptyStorageCoreAsync(station, cancellationToken);
    }

    private async Task<AzuraCastAdminDebugLogResult> RunStationMediaSyncAllowingEmptyStorageCoreAsync(AzuraCastStationRef station, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminDebugLogResult> builder = new(AdminDebuggingOperations.AdminDebugSyncStationMediaAllowEmptyStorage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("putAdminDebugTelnetCommand")]
    public Task<AzuraCastAdminDebugLogResult> SendStationTelnetCommandAsync(AzuraCastStationRef station, AzuraCastAdminDebugTelnetUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);
        ArgumentNullException.ThrowIfNull(request);

#pragma warning disable S5332 // The word names the command that the server runs, and the call goes to the API of the connection like every other (2026-12-25).
        return SendStationTelnetCommandCoreAsync(station, request, cancellationToken);
#pragma warning restore S5332
    }

    private async Task<AzuraCastAdminDebugLogResult> SendStationTelnetCommandCoreAsync(AzuraCastStationRef station, AzuraCastAdminDebugTelnetUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastAdminDebugTelnetUpdateRequest, AzuraCastAdminDebugLogResult> builder = new(AdminDebuggingOperations.PutAdminDebugTelnetCommand);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithBody(request);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }
}
