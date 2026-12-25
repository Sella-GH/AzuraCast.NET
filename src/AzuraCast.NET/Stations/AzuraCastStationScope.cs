using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Stations.Broadcasting;
using AzuraCast.Api.Stations.HlsStreams;
using AzuraCast.Api.Stations.Media;
using AzuraCast.Api.Stations.MountPoints;
using AzuraCast.Api.Stations.Playlists;
using AzuraCast.Api.Stations.Podcasts;
using AzuraCast.Api.Stations.Queue;
using AzuraCast.Api.Stations.RemoteRelays;
using AzuraCast.Api.Stations.Reports;
using AzuraCast.Api.Stations.SftpUsers;
using AzuraCast.Api.Stations.Streamers;
using AzuraCast.Api.Stations.Webhooks;

namespace AzuraCast.Api.Stations;

/// <inheritdoc cref="IAzuraCastStation"/>
/// <param name="context">What every area of the client holds.</param>
/// <param name="station">The station that the scope calls.</param>
internal sealed class AzuraCastStationScope(AzuraCastClientContext context, AzuraCastStationRef station) : IAzuraCastStation
{
    /// <inheritdoc/>
    public AzuraCastStationRef Station { get; } = station;

    /// <inheritdoc/>
    public IAzuraCastStationBroadcastingApi Broadcasting { get; } = new AzuraCastStationBroadcastingApi(context, station);

    /// <inheritdoc/>
    public IAzuraCastStationQueueApi Queue { get; } = new AzuraCastStationQueueApi(context, station);

    /// <inheritdoc/>
    public IAzuraCastStationReportsApi Reports { get; } = new AzuraCastStationReportsApi(context, station);

    /// <inheritdoc/>
    public IAzuraCastStationMediaApi Media { get; } = new AzuraCastStationMediaApi(context, station);

    /// <inheritdoc/>
    public IAzuraCastStationPlaylistsApi Playlists { get; } = new AzuraCastStationPlaylistsApi(context, station);

    /// <inheritdoc/>
    public IAzuraCastStationPodcastsApi Podcasts { get; } = new AzuraCastStationPodcastsApi(context, station);

    /// <inheritdoc/>
    public IAzuraCastStationStreamersApi Streamers { get; } = new AzuraCastStationStreamersApi(context, station);

    /// <inheritdoc/>
    public IAzuraCastStationMountPointsApi MountPoints { get; } = new AzuraCastStationMountPointsApi(context, station);

    /// <inheritdoc/>
    public IAzuraCastStationHlsStreamsApi HlsStreams { get; } = new AzuraCastStationHlsStreamsApi(context, station);

    /// <inheritdoc/>
    public IAzuraCastStationRemoteRelaysApi RemoteRelays { get; } = new AzuraCastStationRemoteRelaysApi(context, station);

    /// <inheritdoc/>
    public IAzuraCastStationSftpUsersApi SftpUsers { get; } = new AzuraCastStationSftpUsersApi(context, station);

    /// <inheritdoc/>
    public IAzuraCastStationWebhooksApi Webhooks { get; } = new AzuraCastStationWebhooksApi(context, station);

    /// <inheritdoc/>
    [AzuraCastOperation("getStationProfile")]
    public async Task<AzuraCastStationProfile> GetProfileAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationProfile> builder = new(StationsOperations.GetStationProfile);
        builder.With(AzuraCastParameterNames.StationId, Station.PathValue);
        return await context.SendAsync(Station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationProfileEdit")]
    public async Task<AzuraCastStation> GetEditableProfileAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStation> builder = new(StationsOperations.GetStationProfileEdit);
        builder.With(AzuraCastParameterNames.StationId, Station.PathValue);
        return await context.SendAsync(Station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("putStationProfileEdit")]
    public Task UpdateProfileAsync(AzuraCastStationUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return UpdateProfileCoreAsync(request, cancellationToken);
    }

    private async Task UpdateProfileCoreAsync(AzuraCastStationUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStationUpdateRequest, AzuraCastStatus> builder = new(StationsOperations.PutStationProfileEdit);
        builder.With(AzuraCastParameterNames.StationId, Station.PathValue);
        builder.WithBody(request);
        await context.SendStatusAsync(Station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getQuota")]
    public async Task<AzuraCastStationQuota> GetQuotaAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationQuota> builder = new(StationsOperations.GetQuota);
        builder.With(AzuraCastParameterNames.StationId, Station.PathValue);
        return await context.SendAsync(Station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getQuotaOfType")]
    public Task<AzuraCastStationQuota> GetQuotaOfTypeAsync(string type, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(type);

        return GetQuotaOfTypeCoreAsync(type, cancellationToken);
    }

    private async Task<AzuraCastStationQuota> GetQuotaOfTypeCoreAsync(string type, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationQuota> builder = new(StationsOperations.GetQuotaOfType);
        builder.With(AzuraCastParameterNames.StationId, Station.PathValue);
        builder.With(AzuraCastParameterNames.Type, type);
        return await context.SendAsync(Station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationCustomAsset")]
    public Task<AzuraCastUploadedRecordStatus> GetCustomAssetAsync(string type, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(type);

        return GetCustomAssetCoreAsync(type, cancellationToken);
    }

    private async Task<AzuraCastUploadedRecordStatus> GetCustomAssetCoreAsync(string type, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastUploadedRecordStatus> builder = new(StationsOperations.GetStationCustomAsset);
        builder.With(AzuraCastParameterNames.StationId, Station.PathValue);
        builder.With(AzuraCastParameterNames.Type, type);
        return await context.SendAsync(Station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postStationCustomAsset")]
    public Task UploadCustomAssetAsync(string type, Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(type);
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return UploadCustomAssetCoreAsync(type, content, fileName, mediaType, cancellationToken, progress);
    }

    private async Task UploadCustomAssetCoreAsync(string type, Stream content, string fileName, string? mediaType, CancellationToken cancellationToken, IProgress<long>? progress)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsOperations.PostStationCustomAsset);
        builder.With(AzuraCastParameterNames.StationId, Station.PathValue);
        builder.With(AzuraCastParameterNames.Type, type);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        await context.SendStatusAsync(Station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteStationCustomAsset")]
    public Task DeleteCustomAssetAsync(string type, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(type);

        return DeleteCustomAssetCoreAsync(type, cancellationToken);
    }

    private async Task DeleteCustomAssetCoreAsync(string type, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsOperations.DeleteStationCustomAsset);
        builder.With(AzuraCastParameterNames.StationId, Station.PathValue);
        builder.With(AzuraCastParameterNames.Type, type);
        await context.SendStatusAsync(Station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationFallback")]
    public async Task<AzuraCastUploadedRecordStatus> GetFallbackAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastUploadedRecordStatus> builder = new(StationsOperations.GetStationFallback);
        builder.With(AzuraCastParameterNames.StationId, Station.PathValue);
        return await context.SendAsync(Station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postStationFallback")]
    public Task UploadFallbackAsync(Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return UploadFallbackCoreAsync(content, fileName, mediaType, cancellationToken, progress);
    }

    private async Task UploadFallbackCoreAsync(Stream content, string fileName, string? mediaType, CancellationToken cancellationToken, IProgress<long>? progress)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsOperations.PostStationFallback);
        builder.With(AzuraCastParameterNames.StationId, Station.PathValue);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        await context.SendStatusAsync(Station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteStationFallback")]
    public async Task DeleteFallbackAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsOperations.DeleteStationFallback);
        builder.With(AzuraCastParameterNames.StationId, Station.PathValue);
        await context.SendStatusAsync(Station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationLogs")]
    public async Task<IReadOnlyList<AzuraCastLogType>> ListLogsAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastLogType>> builder = new(StationsOperations.GetStationLogs);
        builder.With(AzuraCastParameterNames.StationId, Station.PathValue);
        return await context.SendAsync(Station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationLog")]
    public Task<AzuraCastLogContents> GetLogAsync(string logKey, long? position = null, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(logKey);

        return GetLogCoreAsync(logKey, position, cancellationToken);
    }

    private async Task<AzuraCastLogContents> GetLogCoreAsync(string logKey, long? position, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastLogContents> builder = new(StationsOperations.GetStationLog);
        builder.With(AzuraCastParameterNames.StationId, Station.PathValue);
        builder.With(AzuraCastParameterNames.Key, logKey);
        builder.With(AzuraCastParameterNames.Position, position);
        return await context.SendAsync(Station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postStationNowPlayingUpdate")]
    public Task UpdateNowPlayingAsync(IReadOnlyDictionary<string, string> metadata, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(metadata);

        return UpdateNowPlayingCoreAsync(metadata, cancellationToken);
    }

    private async Task UpdateNowPlayingCoreAsync(IReadOnlyDictionary<string, string> metadata, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<IReadOnlyDictionary<string, string>, AzuraCastStatus> builder = new(StationsOperations.PostStationNowPlayingUpdate);
        builder.With(AzuraCastParameterNames.StationId, Station.PathValue);
        builder.WithBody(metadata);
        await context.SendStatusAsync(Station, builder, cancellationToken).ConfigureAwait(false);
    }
}
