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
    public async Task ClearQueueAsync(string queue, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(queue);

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
    public async Task<AzuraCastAdminDebugLogResult> RunSyncTaskAsync(string task, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(task);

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
    public async Task<AzuraCastAdminDebugLogResult> RunStationNowPlayingAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminDebugLogResult> builder = new(AdminDebuggingOperations.AdminDebugStationNowPlaying);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminDebugStationNextSong")]
    public async Task<AzuraCastAdminDebugLogResult> RunStationNextSongAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminDebugLogResult> builder = new(AdminDebuggingOperations.AdminDebugStationNextSong);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminDebugClearStationQueue")]
    public async Task<AzuraCastAdminDebugLogResult> ClearStationQueueAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminDebugLogResult> builder = new(AdminDebuggingOperations.AdminDebugClearStationQueue);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminDebugClearStationComputedAutoCue")]
    public async Task ClearStationComputedAutoCueAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminDebuggingOperations.AdminDebugClearStationComputedAutoCue);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminDebugSyncStationMediaAllowEmptyStorage")]
    public async Task<AzuraCastAdminDebugLogResult> RunStationMediaSyncAllowingEmptyStorageAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminDebugLogResult> builder = new(AdminDebuggingOperations.AdminDebugSyncStationMediaAllowEmptyStorage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("putAdminDebugTelnetCommand")]
    public async Task<AzuraCastAdminDebugLogResult> SendStationTelnetCommandAsync(AzuraCastStationRef station, AzuraCastAdminDebugTelnetUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastAdminDebugTelnetUpdateRequest, AzuraCastAdminDebugLogResult> builder = new(AdminDebuggingOperations.PutAdminDebugTelnetCommand);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithBody(request);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }
}
