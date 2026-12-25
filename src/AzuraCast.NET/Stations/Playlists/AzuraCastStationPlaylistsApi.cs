using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Stations.Playlists;

/// <inheritdoc cref="IAzuraCastStationPlaylistsApi"/>
/// <param name="context">What every area of the client holds.</param>
/// <param name="station">The station that the area calls.</param>
internal sealed class AzuraCastStationPlaylistsApi(AzuraCastClientContext context, AzuraCastStationRef station) : IAzuraCastStationPlaylistsApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getPlaylists")]
    public async Task<IReadOnlyList<AzuraCastStationPlaylist>> ListAsync(AzuraCastStationPlaylistsListQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationPlaylist>> builder = new(StationsPlaylistsOperations.GetPlaylists);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.FilterSource, query?.Source);
        builder.With(AzuraCastParameterNames.FilterType, query?.Type);
        builder.With(AzuraCastParameterNames.FilterOrder, query?.Order);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithSortOrder(AzuraCastSortFields.Name, query?.SortOrder);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getPlaylists", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastStationPlaylist>> ListPageAsync(AzuraCastPageRequest page, AzuraCastStationPlaylistsListQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListPageCoreAsync(page, query, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastStationPlaylist>> ListPageCoreAsync(AzuraCastPageRequest page, AzuraCastStationPlaylistsListQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastStationPlaylist>> builder = new(StationsPlaylistsOperations.GetPlaylistsPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.FilterSource, query?.Source);
        builder.With(AzuraCastParameterNames.FilterType, query?.Type);
        builder.With(AzuraCastParameterNames.FilterOrder, query?.Order);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithSortOrder(AzuraCastSortFields.Name, query?.SortOrder);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getPlaylist")]
    public async Task<AzuraCastStationPlaylist> GetAsync(long playlistId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationPlaylist> builder = new(StationsPlaylistsOperations.GetPlaylist);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, playlistId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("addPlaylist")]
    public Task<AzuraCastStationPlaylist> CreateAsync(AzuraCastStationPlaylistCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return CreateCoreAsync(request, cancellationToken);
    }

    private async Task<AzuraCastStationPlaylist> CreateCoreAsync(AzuraCastStationPlaylistCreateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStationPlaylistCreateRequest, AzuraCastStationPlaylist> builder = new(StationsPlaylistsOperations.AddPlaylist);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithBody(request);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("editPlaylist")]
    public Task UpdateAsync(long playlistId, AzuraCastStationPlaylistUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return UpdateCoreAsync(playlistId, request, cancellationToken);
    }

    private async Task UpdateCoreAsync(long playlistId, AzuraCastStationPlaylistUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStationPlaylistUpdateRequest, AzuraCastStatus> builder = new(StationsPlaylistsOperations.EditPlaylist);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, playlistId);
        builder.WithBody(request);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deletePlaylist")]
    public async Task DeleteAsync(long playlistId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsPlaylistsOperations.DeletePlaylist);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, playlistId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteEmptyPlaylist")]
    public async Task ClearAsync(long playlistId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsPlaylistsOperations.DeleteEmptyPlaylist);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, playlistId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("putReshufflePlaylist")]
    public async Task ReshuffleAsync(long playlistId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsPlaylistsOperations.PutReshufflePlaylist);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, playlistId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("putTogglePlaylist")]
    public async Task ToggleAsync(long playlistId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsPlaylistsOperations.PutTogglePlaylist);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, playlistId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postStationPlaylistClone")]
    public Task CloneAsync(long playlistId, AzuraCastPlaylistCloneRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return CloneCoreAsync(playlistId, request, cancellationToken);
    }

    private async Task CloneCoreAsync(long playlistId, AzuraCastPlaylistCloneRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastPlaylistCloneRequest, AzuraCastStatus> builder = new(StationsPlaylistsOperations.PostStationPlaylistClone);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, playlistId);
        builder.WithBody(request);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationPlaylistApplyTo")]
    public async Task<AzuraCastStationPlaylistApplyTo> GetApplyToAsync(long playlistId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationPlaylistApplyTo> builder = new(StationsPlaylistsOperations.GetStationPlaylistApplyTo);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, playlistId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("putStationPlaylistApplyTo")]
    public Task UpdateApplyToAsync(long playlistId, AzuraCastStationPlaylistApplyToUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return UpdateApplyToCoreAsync(playlistId, request, cancellationToken);
    }

    private async Task UpdateApplyToCoreAsync(long playlistId, AzuraCastStationPlaylistApplyToUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStationPlaylistApplyToUpdateRequest, AzuraCastStatus> builder = new(StationsPlaylistsOperations.PutStationPlaylistApplyTo);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, playlistId);
        builder.WithBody(request);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationPlaylistOrder")]
    public async Task<IReadOnlyList<AzuraCastStationPlaylistOrderItem>> ListOrderAsync(long playlistId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationPlaylistOrderItem>> builder = new(StationsPlaylistsOperations.GetStationPlaylistOrder);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, playlistId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("putStationPlaylistOrder")]
    public Task<IReadOnlyDictionary<string, long>> UpdateOrderAsync(long playlistId, AzuraCastStationPlaylistOrderUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return UpdateOrderCoreAsync(playlistId, request, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<string, long>> UpdateOrderCoreAsync(long playlistId, AzuraCastStationPlaylistOrderUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStationPlaylistOrderUpdateRequest, IReadOnlyDictionary<string, long>> builder = new(StationsPlaylistsOperations.PutStationPlaylistOrder);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, playlistId);
        builder.WithBody(request);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("putStationPlaylistMembers")]
    public Task UpdateMembersAsync(long playlistId, AzuraCastStationPlaylistMembersUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return UpdateMembersCoreAsync(playlistId, request, cancellationToken);
    }

    private async Task UpdateMembersCoreAsync(long playlistId, AzuraCastStationPlaylistMembersUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastStationPlaylistMembersUpdateRequest, AzuraCastSuccess> builder = new(StationsPlaylistsOperations.PutStationPlaylistMembers);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, playlistId);
        builder.WithBody(request);
        await context.SendCheckedAsync(station, builder, FailureReasons, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationPlaylistQueue")]
    public async Task<IReadOnlyList<AzuraCastStationPlaylistQueue>> ListQueueAsync(long playlistId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationPlaylistQueue>> builder = new(StationsPlaylistsOperations.GetStationPlaylistQueue);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, playlistId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationPlaylistQueue", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastStationPlaylistQueue>> ListQueuePageAsync(long playlistId, AzuraCastPageRequest page, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListQueuePageCoreAsync(playlistId, page, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastStationPlaylistQueue>> ListQueuePageCoreAsync(long playlistId, AzuraCastPageRequest page, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastStationPlaylistQueue>> builder = new(StationsPlaylistsOperations.GetStationPlaylistQueuePage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, playlistId);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deletePlaylistQueue")]
    public async Task ClearQueueAsync(long playlistId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsPlaylistsOperations.DeletePlaylistQueue);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, playlistId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationPlaylistsSchedule")]
    public Task<IReadOnlyList<AzuraCastStationSchedulePlaylistEvent>> ListScheduleAsync(AzuraCastStationPlaylistsListScheduleQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastDateRangeArgument.ThrowIfEndWithoutStart(query?.Start, query?.End, nameof(query));

        return ListScheduleCoreAsync(query, cancellationToken);
    }

    private async Task<IReadOnlyList<AzuraCastStationSchedulePlaylistEvent>> ListScheduleCoreAsync(AzuraCastStationPlaylistsListScheduleQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationSchedulePlaylistEvent>> builder = new(StationsPlaylistsOperations.GetStationPlaylistsSchedule);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Start, query?.Start);
        builder.With(AzuraCastParameterNames.End, query?.End);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getExportPlaylist")]
    public Task<AzuraCastDownload> ExportAsync(long playlistId, string format, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(format);

        return ExportCoreAsync(playlistId, format, cancellationToken);
    }

    private async Task<AzuraCastDownload> ExportCoreAsync(long playlistId, string format, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(StationsPlaylistsOperations.GetExportPlaylist);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, playlistId);
        builder.With(AzuraCastParameterNames.Format, format);
        return await context.SendDownloadAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postStationPlaylistImport")]
    public Task<AzuraCastStationPlaylistImportResult> ImportAsync(long playlistId, Stream content, string fileName, string? mediaType = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return ImportCoreAsync(playlistId, content, fileName, mediaType, cancellationToken);
    }

    private async Task<AzuraCastStationPlaylistImportResult> ImportCoreAsync(long playlistId, Stream content, string fileName, string? mediaType, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStationPlaylistImportResult> builder = new(StationsPlaylistsOperations.PostStationPlaylistImport);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, playlistId);
        builder.WithFile(AzuraCastParameterNames.PlaylistFile, content, fileName, mediaType);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationPlaylistExportConfig")]
    public async Task<AzuraCastDownload> ExportConfigurationAsync(long playlistId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(StationsPlaylistsOperations.GetStationPlaylistExportConfig);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, playlistId);
        return await context.SendDownloadAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationPlaylistsExportConfig")]
    public async Task<AzuraCastDownload> ExportAllConfigurationsAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(StationsPlaylistsOperations.GetStationPlaylistsExportConfig);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendDownloadAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postStationPlaylistsImportConfig")]
    public Task<AzuraCastPlaylistConfigurationImportResult> ImportConfigurationAsync(Stream content, string fileName, string? namePrefix = null, string? mediaType = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return ImportConfigurationCoreAsync(content, fileName, namePrefix, mediaType, cancellationToken);
    }

    private async Task<AzuraCastPlaylistConfigurationImportResult> ImportConfigurationCoreAsync(Stream content, string fileName, string? namePrefix, string? mediaType, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastPlaylistConfigurationImportResult> builder = new(StationsPlaylistsOperations.PostStationPlaylistsImportConfig);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithFile(AzuraCastParameterNames.ConfigFile, content, fileName, mediaType);
        builder.WithText(AzuraCastParameterNames.NamePrefix, namePrefix);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    private static IReadOnlyList<string>? FailureReasons(AzuraCastSuccess result)
        => (result.Success) ? null : [];
}
