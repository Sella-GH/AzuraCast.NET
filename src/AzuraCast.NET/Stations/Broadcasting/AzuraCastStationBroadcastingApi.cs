using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Stations.Broadcasting;

/// <inheritdoc cref="IAzuraCastStationBroadcastingApi"/>
/// <param name="context">What every area of the client holds.</param>
/// <param name="station">The station that the area calls.</param>
internal sealed class AzuraCastStationBroadcastingApi(AzuraCastClientContext context, AzuraCastStationRef station) : IAzuraCastStationBroadcastingApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getServiceStatus")]
    public async Task<AzuraCastStationServiceStatus> GetServiceStatusAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationServiceStatus> builder = new(StationsBroadcastingOperations.GetServiceStatus);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("restartServices")]
    public async Task RestartServicesAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsBroadcastingOperations.RestartServices);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task StartBackendAsync(CancellationToken cancellationToken = default)
        => await DoBackendActionAsync("start", cancellationToken).ConfigureAwait(false);

    /// <inheritdoc/>
    public async Task StopBackendAsync(CancellationToken cancellationToken = default)
        => await DoBackendActionAsync("stop", cancellationToken).ConfigureAwait(false);

    /// <inheritdoc/>
    public async Task RestartBackendAsync(CancellationToken cancellationToken = default)
        => await DoBackendActionAsync("restart", cancellationToken).ConfigureAwait(false);

    /// <inheritdoc/>
    public async Task ReloadBackendAsync(CancellationToken cancellationToken = default)
        => await DoBackendActionAsync("reload", cancellationToken).ConfigureAwait(false);

    /// <inheritdoc/>
    public async Task SkipSongAsync(CancellationToken cancellationToken = default)
        => await DoBackendActionAsync("skip", cancellationToken).ConfigureAwait(false);

    /// <inheritdoc/>
    public async Task DisconnectStreamerAsync(CancellationToken cancellationToken = default)
        => await DoBackendActionAsync("disconnect", cancellationToken).ConfigureAwait(false);

    /// <inheritdoc/>
    public async Task StartFrontendAsync(CancellationToken cancellationToken = default)
        => await DoFrontendActionAsync("start", cancellationToken).ConfigureAwait(false);

    /// <inheritdoc/>
    public async Task StopFrontendAsync(CancellationToken cancellationToken = default)
        => await DoFrontendActionAsync("stop", cancellationToken).ConfigureAwait(false);

    /// <inheritdoc/>
    public async Task RestartFrontendAsync(CancellationToken cancellationToken = default)
        => await DoFrontendActionAsync("restart", cancellationToken).ConfigureAwait(false);

    /// <inheritdoc/>
    public async Task ReloadFrontendAsync(CancellationToken cancellationToken = default)
        => await DoFrontendActionAsync("reload", cancellationToken).ConfigureAwait(false);

    /// <inheritdoc/>
    [AzuraCastOperation("getStationLiquidsoapConfig")]
    public async Task<AzuraCastStationLiquidsoapConfig> GetLiquidsoapConfigAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationLiquidsoapConfig> builder = new(StationsBroadcastingOperations.GetStationLiquidsoapConfig);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("putStationLiquidsoapConfig")]
    public Task UpdateLiquidsoapConfigAsync(AzuraCastStationLiquidsoapConfigUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return UpdateLiquidsoapConfigCoreAsync(request, cancellationToken);
    }

    private async Task UpdateLiquidsoapConfigCoreAsync(AzuraCastStationLiquidsoapConfigUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStationLiquidsoapConfigUpdateRequest, AzuraCastStatus> builder = new(StationsBroadcastingOperations.PutStationLiquidsoapConfig);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithBody(request);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("exportStationLiquidsoapConfig")]
    public async Task<AzuraCastDownload> ExportLiquidsoapConfigAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(StationsBroadcastingOperations.ExportStationLiquidsoapConfig);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendDownloadAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("importStationLiquidsoapConfig")]
    public Task ImportLiquidsoapConfigAsync(Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return ImportLiquidsoapConfigCoreAsync(content, fileName, mediaType, cancellationToken, progress);
    }

    private async Task ImportLiquidsoapConfigCoreAsync(Stream content, string fileName, string? mediaType, CancellationToken cancellationToken, IProgress<long>? progress)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsBroadcastingOperations.ImportStationLiquidsoapConfig);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStereoToolConfiguration")]
    public async Task<AzuraCastUploadedRecordStatus> GetStereoToolConfigAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastUploadedRecordStatus> builder = new(StationsBroadcastingOperations.GetStereoToolConfiguration);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postStereoToolConfiguration")]
    public Task UploadStereoToolConfigAsync(Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return UploadStereoToolConfigCoreAsync(content, fileName, mediaType, cancellationToken, progress);
    }

    private async Task UploadStereoToolConfigCoreAsync(Stream content, string fileName, string? mediaType, CancellationToken cancellationToken, IProgress<long>? progress)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsBroadcastingOperations.PostStereoToolConfiguration);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteStereoToolConfiguration")]
    public async Task DeleteStereoToolConfigAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsBroadcastingOperations.DeleteStereoToolConfiguration);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    [AzuraCastOperation("doBackendServiceAction")]
    private async Task DoBackendActionAsync(string action, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsBroadcastingOperations.DoBackendServiceAction);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Action, action);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    [AzuraCastOperation("doFrontendServiceAction")]
    private async Task DoFrontendActionAsync(string action, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsBroadcastingOperations.DoFrontendServiceAction);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Action, action);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }
}
