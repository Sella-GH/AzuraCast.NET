using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Stations.Streamers;

/// <inheritdoc cref="IAzuraCastStationStreamersApi"/>
/// <param name="context">What every area of the client holds.</param>
/// <param name="station">The station that the area calls.</param>
internal sealed class AzuraCastStationStreamersApi(AzuraCastClientContext context, AzuraCastStationRef station) : IAzuraCastStationStreamersApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getStreamers")]
    public async Task<IReadOnlyList<AzuraCastStationStreamer>> ListAsync(AzuraCastStationStreamersListQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationStreamer>> builder = new(StationsStreamersOperations.GetStreamers);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.With(AzuraCastParameterNames.Sort, query?.SortBy);
        builder.With(AzuraCastParameterNames.SortOrder, query?.SortOrder);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStreamers", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastStationStreamer>> ListPageAsync(AzuraCastPageRequest page, AzuraCastStationStreamersListQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListPageCoreAsync(page, query, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastStationStreamer>> ListPageCoreAsync(AzuraCastPageRequest page, AzuraCastStationStreamersListQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastStationStreamer>> builder = new(StationsStreamersOperations.GetStreamersPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.With(AzuraCastParameterNames.Sort, query?.SortBy);
        builder.With(AzuraCastParameterNames.SortOrder, query?.SortOrder);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStreamer")]
    public async Task<AzuraCastStationStreamer> GetAsync(long streamerId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationStreamer> builder = new(StationsStreamersOperations.GetStreamer);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, streamerId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("addStreamer")]
    public Task<AzuraCastStationStreamer> CreateAsync(AzuraCastStationStreamerCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return CreateCoreAsync(request, cancellationToken);
    }

    private async Task<AzuraCastStationStreamer> CreateCoreAsync(AzuraCastStationStreamerCreateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStationStreamerCreateRequest, AzuraCastStationStreamer> builder = new(StationsStreamersOperations.AddStreamer);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithBody(request);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("editStreamer")]
    public Task UpdateAsync(long streamerId, AzuraCastStationStreamerUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return UpdateCoreAsync(streamerId, request, cancellationToken);
    }

    private async Task UpdateCoreAsync(long streamerId, AzuraCastStationStreamerUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStationStreamerUpdateRequest, AzuraCastStatus> builder = new(StationsStreamersOperations.EditStreamer);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, streamerId);
        builder.WithBody(request);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteStreamer")]
    public async Task DeleteAsync(long streamerId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsStreamersOperations.DeleteStreamer);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, streamerId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postStreamerArt")]
    public Task UploadArtAsync(long streamerId, Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return UploadArtCoreAsync(streamerId, content, fileName, mediaType, cancellationToken, progress);
    }

    private async Task UploadArtCoreAsync(long streamerId, Stream content, string fileName, string? mediaType, CancellationToken cancellationToken, IProgress<long>? progress)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsStreamersOperations.PostStreamerArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, streamerId);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteStreamerArt")]
    public async Task DeleteArtAsync(long streamerId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsStreamersOperations.DeleteStreamerArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, streamerId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationAllBroadcasts")]
    public async Task<IReadOnlyList<AzuraCastStationStreamerBroadcast>> ListAllBroadcastsAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationStreamerBroadcast>> builder = new(StationsStreamersOperations.GetStationAllBroadcasts);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationAllBroadcasts", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastStationStreamerBroadcast>> ListAllBroadcastsPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListAllBroadcastsPageCoreAsync(page, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastStationStreamerBroadcast>> ListAllBroadcastsPageCoreAsync(AzuraCastPageRequest page, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastStationStreamerBroadcast>> builder = new(StationsStreamersOperations.GetStationAllBroadcastsPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationStreamerBroadcasts")]
    public async Task<IReadOnlyList<AzuraCastStationStreamerBroadcast>> ListBroadcastsAsync(long streamerId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationStreamerBroadcast>> builder = new(StationsStreamersOperations.GetStationStreamerBroadcasts);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, streamerId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationStreamerBroadcasts", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastStationStreamerBroadcast>> ListBroadcastsPageAsync(long streamerId, AzuraCastPageRequest page, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListBroadcastsPageCoreAsync(streamerId, page, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastStationStreamerBroadcast>> ListBroadcastsPageCoreAsync(long streamerId, AzuraCastPageRequest page, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastStationStreamerBroadcast>> builder = new(StationsStreamersOperations.GetStationStreamerBroadcastsPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, streamerId);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationStreamerDeleteBroadcast")]
    public async Task DeleteBroadcastAsync(long streamerId, long broadcastId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsStreamersOperations.GetStationStreamerDeleteBroadcast);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, streamerId);
        builder.With(AzuraCastParameterNames.BroadcastId, broadcastId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationStreamerDownloadBroadcast")]
    public async Task<AzuraCastDownload> DownloadBroadcastAsync(long streamerId, long broadcastId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(StationsStreamersOperations.GetStationStreamerDownloadBroadcast);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, streamerId);
        builder.With(AzuraCastParameterNames.BroadcastId, broadcastId);
        return await context.SendDownloadAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postStationStreamerBroadcastsBatch")]
    public Task<AzuraCastGenericBatchResult> RunBroadcastsBatchAsync(long streamerId, AzuraCastStreamerBroadcastBatchRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return RunBroadcastsBatchCoreAsync(streamerId, request, cancellationToken);
    }

    private async Task<AzuraCastGenericBatchResult> RunBroadcastsBatchCoreAsync(long streamerId, AzuraCastStreamerBroadcastBatchRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStreamerBroadcastBatchRequest, AzuraCastGenericBatchResult> builder = new(StationsStreamersOperations.PostStationStreamerBroadcastsBatch);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, streamerId);
        builder.WithBody(request);
        return await context.SendCheckedAsync(station, builder, FailureReasons, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationStreamersSchedule")]
    public Task<IReadOnlyList<AzuraCastStationScheduleStreamerEvent>> ListScheduleAsync(AzuraCastStationStreamersListScheduleQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastDateRangeArgument.ThrowIfEndWithoutStart(query?.Start, query?.End, nameof(query));

        return ListScheduleCoreAsync(query, cancellationToken);
    }

    private async Task<IReadOnlyList<AzuraCastStationScheduleStreamerEvent>> ListScheduleCoreAsync(AzuraCastStationStreamersListScheduleQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationScheduleStreamerEvent>> builder = new(StationsStreamersOperations.GetStationStreamersSchedule);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Start, query?.Start);
        builder.With(AzuraCastParameterNames.End, query?.End);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    private static IReadOnlyList<string>? FailureReasons(AzuraCastGenericBatchResult result)
        => (result.Success) ? null : result.Errors;
}
