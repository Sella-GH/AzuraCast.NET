using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Stations.Media;

/// <inheritdoc cref="IAzuraCastStationMediaApi"/>
/// <param name="context">What every area of the client holds.</param>
/// <param name="station">The station that the area calls.</param>
internal sealed class AzuraCastStationMediaApi(AzuraCastClientContext context, AzuraCastStationRef station) : IAzuraCastStationMediaApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getFiles")]
    public async Task<IReadOnlyList<AzuraCastStationMedia>> ListAsync(AzuraCastStationMediaListQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationMedia>> builder = new(StationsMediaOperations.GetFiles);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.With(AzuraCastParameterNames.Sort, query?.SortBy);
        builder.With(AzuraCastParameterNames.SortOrder, query?.SortOrder);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getFiles", IsPage = true)]
    public async Task<AzuraCastPage<AzuraCastStationMedia>> ListPageAsync(AzuraCastPageRequest page, AzuraCastStationMediaListQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastStationMedia>> builder = new(StationsMediaOperations.GetFilesPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.With(AzuraCastParameterNames.Sort, query?.SortBy);
        builder.With(AzuraCastParameterNames.SortOrder, query?.SortOrder);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getFile")]
    public async Task<AzuraCastStationMedia> GetAsync(long mediaId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationMedia> builder = new(StationsMediaOperations.GetFile);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, mediaId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("addFile")]
    public async Task<AzuraCastStationMedia> CreateAsync(AzuraCastStationMediaCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastStationMediaCreateRequest, AzuraCastStationMedia> builder = new(StationsMediaOperations.AddFile);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithBody(request);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("editFile")]
    public async Task UpdateAsync(long mediaId, AzuraCastStationMediaUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastStationMediaUpdateRequest, AzuraCastStatus> builder = new(StationsMediaOperations.EditFile);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, mediaId);
        builder.WithBody(request);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteFile")]
    public async Task DeleteAsync(long mediaId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsMediaOperations.DeleteFile);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, mediaId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getPlayFile")]
    public async Task<AzuraCastDownload> DownloadAsync(long mediaId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(StationsMediaOperations.GetPlayFile);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, mediaId);
        return await context.SendDownloadAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getPlayFileSongId")]
    public async Task<AzuraCastDownload> DownloadByUniqueIdAsync(string mediaUniqueId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(mediaUniqueId);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(StationsMediaOperations.GetPlayFileSongId);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SongId, mediaUniqueId);
        return await context.SendDownloadAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationFileDownload")]
    public async Task<AzuraCastDownload> DownloadByPathAsync(string path, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(StationsMediaOperations.GetStationFileDownload);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.File, path);
        return await context.SendDownloadAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationFileList")]
    public async Task<IReadOnlyList<AzuraCastFileList>> ListEntriesAsync(AzuraCastStationMediaListEntriesQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastFileList>> builder = new(StationsMediaOperations.GetStationFileList);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.CurrentDirectory, query.CurrentDirectory);
        builder.With(AzuraCastParameterNames.SearchPhrase, query.SearchPhrase);
        builder.With(AzuraCastParameterNames.Sort, query.SortBy);
        builder.With(AzuraCastParameterNames.SortOrder, query.SortOrder);
        builder.With(AzuraCastParameterNames.FlushCache, query.FlushCache);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationFileList", IsPage = true)]
    public async Task<AzuraCastPage<AzuraCastFileList>> ListEntriesPageAsync(AzuraCastPageRequest page, AzuraCastStationMediaListEntriesQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastFileList>> builder = new(StationsMediaOperations.GetStationFileListPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.CurrentDirectory, query.CurrentDirectory);
        builder.With(AzuraCastParameterNames.SearchPhrase, query.SearchPhrase);
        builder.With(AzuraCastParameterNames.Sort, query.SortBy);
        builder.With(AzuraCastParameterNames.SortOrder, query.SortOrder);
        builder.With(AzuraCastParameterNames.FlushCache, query.FlushCache);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationFileDirectories")]
    public async Task<AzuraCastStationFileDirectories> ListDirectoriesAsync(string? currentDirectory = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationFileDirectories> builder = new(StationsMediaOperations.GetStationFileDirectories);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.CurrentDirectory, currentDirectory);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postStationFilesMkdir")]
    public async Task CreateDirectoryAsync(AzuraCastStationFileDirectoryCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastStationFileDirectoryCreateRequest, AzuraCastStatus> builder = new(StationsMediaOperations.PostStationFilesMkdir);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithBody(request);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postStationFilesRename")]
    public async Task RenameAsync(AzuraCastStationFileUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastStationFileUpdateRequest, AzuraCastStatus> builder = new(StationsMediaOperations.PostStationFilesRename);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithBody(request);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("putStationFileBatchAction")]
    public async Task<AzuraCastMediaBatchResult> RunBatchAsync(AzuraCastStationFileBatchUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastStationFileBatchUpdateRequest, AzuraCastMediaBatchResult> builder = new(StationsMediaOperations.PutStationFileBatchAction);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithBody(request);
        return await context.SendCheckedAsync(station, builder, FailureReasons, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postUploadFile")]
    public async Task UploadAsync(Stream content, string fileName, string? currentDirectory = null, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsMediaOperations.PostUploadFile);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        builder.WithText(AzuraCastParameterNames.CurrentDirectory, currentDirectory);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postMediaArt")]
    public async Task UploadArtAsync(string mediaUniqueId, Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(mediaUniqueId);
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsMediaOperations.PostMediaArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.MediaId, mediaUniqueId);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteMediaArt")]
    public async Task DeleteArtAsync(string mediaUniqueId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(mediaUniqueId);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsMediaOperations.DeleteMediaArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.MediaId, mediaUniqueId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationMediaWaveform")]
    public async Task<AzuraCastStationWaveform> GetWaveformAsync(string mediaUniqueId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(mediaUniqueId);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationWaveform> builder = new(StationsMediaOperations.GetStationMediaWaveform);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.MediaId, mediaUniqueId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postStationMediaWaveform")]
    public async Task CreateWaveformAsync(string mediaUniqueId, AzuraCastStationWaveformCreateRequest request, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(mediaUniqueId);
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastStationWaveformCreateRequest, AzuraCastStatus> builder = new(StationsMediaOperations.PostStationMediaWaveform);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.MediaId, mediaUniqueId);
        builder.WithBody(request);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationBulkMediaDownload")]
    public async Task<string> ExportBulkAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, string> builder = new(StationsMediaOperations.GetStationBulkMediaDownload);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendTextAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postStationBulkMediaPreview")]
    public async Task<AzuraCastStationBulkMediaPreview> PreviewBulkImportAsync(Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStationBulkMediaPreview> builder = new(StationsMediaOperations.PostStationBulkMediaPreview);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postStationBulkMediaUpload")]
    public async Task<AzuraCastStationBulkMediaImport> ImportBulkAsync(Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStationBulkMediaImport> builder = new(StationsMediaOperations.PostStationBulkMediaUpload);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    private static IReadOnlyList<string>? FailureReasons(AzuraCastMediaBatchResult result)
        => (result.Success) ? null : result.Errors;
}
