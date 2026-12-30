using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.PublicApi.Stations;
using AzuraCast.Api.Stations.Playlists;

namespace AzuraCast.Api.Stations.Podcasts;

/// <inheritdoc cref="IAzuraCastStationPodcastsApi"/>
/// <param name="context">What every area of the client holds.</param>
/// <param name="station">The station that the area calls.</param>
internal sealed class AzuraCastStationPodcastsApi(AzuraCastClientContext context, AzuraCastStationRef station) : IAzuraCastStationPodcastsApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getPodcasts")]
    public async Task<IReadOnlyList<AzuraCastPodcast>> ListAsync(AzuraCastStationPodcastsListQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastPodcast>> builder = new(StationsPodcastsOperations.GetPodcasts);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getPodcasts", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastPodcast>> ListPageAsync(AzuraCastPageRequest page, AzuraCastStationPodcastsListQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListPageCoreAsync(page, query, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastPodcast>> ListPageCoreAsync(AzuraCastPageRequest page, AzuraCastStationPodcastsListQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastPodcast>> builder = new(StationsPodcastsOperations.GetPodcastsPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getPodcast")]
    public Task<AzuraCastPodcast> GetAsync(string podcastId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);

        return GetCoreAsync(podcastId, cancellationToken);
    }

    private async Task<AzuraCastPodcast> GetCoreAsync(string podcastId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPodcast> builder = new(StationsPodcastsOperations.GetPodcast);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, podcastId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("addPodcast")]
    public Task<AzuraCastPodcast> CreateAsync(AzuraCastPodcastCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return CreateCoreAsync(request, cancellationToken);
    }

    private async Task<AzuraCastPodcast> CreateCoreAsync(AzuraCastPodcastCreateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastPodcastCreateRequest, AzuraCastPodcast> builder = new(StationsPodcastsOperations.AddPodcast);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithBody(request);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("editPodcast")]
    public Task UpdateAsync(string podcastId, AzuraCastPodcastUpdateRequest request, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        ArgumentNullException.ThrowIfNull(request);

        return UpdateCoreAsync(podcastId, request, cancellationToken);
    }

    private async Task UpdateCoreAsync(string podcastId, AzuraCastPodcastUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastPodcastUpdateRequest, AzuraCastStatus> builder = new(StationsPodcastsOperations.EditPodcast);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, podcastId);
        builder.WithBody(request);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deletePodcast")]
    public Task DeleteAsync(string podcastId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);

        return DeleteCoreAsync(podcastId, cancellationToken);
    }

    private async Task DeleteCoreAsync(string podcastId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsPodcastsOperations.DeletePodcast);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, podcastId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationPodcastPlaylists")]
    public async Task<IReadOnlyList<AzuraCastFormOption>> ListPlaylistsAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastFormOption>> builder = new(StationsPodcastsOperations.GetStationPodcastPlaylists);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postPodcastArt")]
    public Task UploadArtAsync(string podcastId, Stream content, string fileName, string? mediaType = null, CancellationToken cancellationToken = default, IProgress<long>? progress = null)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return UploadArtCoreAsync(podcastId, content, fileName, mediaType, cancellationToken, progress);
    }

    private async Task UploadArtCoreAsync(string podcastId, Stream content, string fileName, string? mediaType, CancellationToken cancellationToken, IProgress<long>? progress)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsPodcastsOperations.PostPodcastArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deletePodcastArt")]
    public Task DeleteArtAsync(string podcastId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);

        return DeleteArtCoreAsync(podcastId, cancellationToken);
    }

    private async Task DeleteArtCoreAsync(string podcastId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsPodcastsOperations.DeletePodcastArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getEpisodes")]
    public Task<IReadOnlyList<AzuraCastPodcastEpisode>> ListEpisodesAsync(string podcastId, AzuraCastStationPodcastsListEpisodesQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);

        return ListEpisodesCoreAsync(podcastId, query, cancellationToken);
    }

    private async Task<IReadOnlyList<AzuraCastPodcastEpisode>> ListEpisodesCoreAsync(string podcastId, AzuraCastStationPodcastsListEpisodesQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastPodcastEpisode>> builder = new(StationsPodcastsOperations.GetEpisodes);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithSortOrder(AzuraCastSortFields.PublishAt, query?.SortOrder);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getEpisodes", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastPodcastEpisode>> ListEpisodesPageAsync(string podcastId, AzuraCastPageRequest page, AzuraCastStationPodcastsListEpisodesQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        ArgumentNullException.ThrowIfNull(page);

        return ListEpisodesPageCoreAsync(podcastId, page, query, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastPodcastEpisode>> ListEpisodesPageCoreAsync(string podcastId, AzuraCastPageRequest page, AzuraCastStationPodcastsListEpisodesQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastPodcastEpisode>> builder = new(StationsPodcastsOperations.GetEpisodesPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithSortOrder(AzuraCastSortFields.PublishAt, query?.SortOrder);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getEpisode")]
    public Task<AzuraCastPodcastEpisode> GetEpisodeAsync(string podcastId, string episodeId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);

        return GetEpisodeCoreAsync(podcastId, episodeId, cancellationToken);
    }

    private async Task<AzuraCastPodcastEpisode> GetEpisodeCoreAsync(string podcastId, string episodeId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPodcastEpisode> builder = new(StationsPodcastsOperations.GetEpisode);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.Id, episodeId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("addEpisode")]
    public Task<AzuraCastPodcastEpisode> CreateEpisodeAsync(string podcastId, AzuraCastPodcastEpisodeCreateRequest request, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        ArgumentNullException.ThrowIfNull(request);

        return CreateEpisodeCoreAsync(podcastId, request, cancellationToken);
    }

    private async Task<AzuraCastPodcastEpisode> CreateEpisodeCoreAsync(string podcastId, AzuraCastPodcastEpisodeCreateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastPodcastEpisodeCreateRequest, AzuraCastPodcastEpisode> builder = new(StationsPodcastsOperations.AddEpisode);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.WithBody(request);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("editEpisode")]
    public Task UpdateEpisodeAsync(string podcastId, string episodeId, AzuraCastPodcastEpisodeUpdateRequest request, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);
        ArgumentNullException.ThrowIfNull(request);

        return UpdateEpisodeCoreAsync(podcastId, episodeId, request, cancellationToken);
    }

    private async Task UpdateEpisodeCoreAsync(string podcastId, string episodeId, AzuraCastPodcastEpisodeUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastPodcastEpisodeUpdateRequest, AzuraCastStatus> builder = new(StationsPodcastsOperations.EditEpisode);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.Id, episodeId);
        builder.WithBody(request);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteEpisode")]
    public Task DeleteEpisodeAsync(string podcastId, string episodeId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);

        return DeleteEpisodeCoreAsync(podcastId, episodeId, cancellationToken);
    }

    private async Task DeleteEpisodeCoreAsync(string podcastId, string episodeId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsPodcastsOperations.DeleteEpisode);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.Id, episodeId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postPodcastEpisodeArt")]
    public Task UploadEpisodeArtAsync(string podcastId, string episodeId, Stream content, string fileName, string? mediaType = null, CancellationToken cancellationToken = default, IProgress<long>? progress = null)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return UploadEpisodeArtCoreAsync(podcastId, episodeId, content, fileName, mediaType, cancellationToken, progress);
    }

    private async Task UploadEpisodeArtCoreAsync(string podcastId, string episodeId, Stream content, string fileName, string? mediaType, CancellationToken cancellationToken, IProgress<long>? progress)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsPodcastsOperations.PostPodcastEpisodeArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.EpisodeId, episodeId);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deletePodcastEpisodeArt")]
    public Task DeleteEpisodeArtAsync(string podcastId, string episodeId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);

        return DeleteEpisodeArtCoreAsync(podcastId, episodeId, cancellationToken);
    }

    private async Task DeleteEpisodeArtCoreAsync(string podcastId, string episodeId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsPodcastsOperations.DeletePodcastEpisodeArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.EpisodeId, episodeId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postPodcastEpisodeMedia")]
    public Task UploadEpisodeMediaAsync(string podcastId, string episodeId, Stream content, string fileName, string? mediaType = null, CancellationToken cancellationToken = default, IProgress<long>? progress = null)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return UploadEpisodeMediaCoreAsync(podcastId, episodeId, content, fileName, mediaType, cancellationToken, progress);
    }

    private async Task UploadEpisodeMediaCoreAsync(string podcastId, string episodeId, Stream content, string fileName, string? mediaType, CancellationToken cancellationToken, IProgress<long>? progress)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsPodcastsOperations.PostPodcastEpisodeMedia);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.EpisodeId, episodeId);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deletePodcastEpisodeMedia")]
    public Task DeleteEpisodeMediaAsync(string podcastId, string episodeId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);

        return DeleteEpisodeMediaCoreAsync(podcastId, episodeId, cancellationToken);
    }

    private async Task DeleteEpisodeMediaCoreAsync(string podcastId, string episodeId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsPodcastsOperations.DeletePodcastEpisodeMedia);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.EpisodeId, episodeId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getPodcastArt")]
    public Task<AzuraCastDownload> DownloadArtAsync(string podcastId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);

        return DownloadArtCoreAsync(podcastId, cancellationToken);
    }

    private async Task<AzuraCastDownload> DownloadArtCoreAsync(string podcastId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(PublicApiStationsOperations.GetPodcastArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        return await context.SendDownloadAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getPodcastEpisodeArt")]
    public Task<AzuraCastDownload> DownloadEpisodeArtAsync(string podcastId, string episodeId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);

        return DownloadEpisodeArtCoreAsync(podcastId, episodeId, cancellationToken);
    }

    private async Task<AzuraCastDownload> DownloadEpisodeArtCoreAsync(string podcastId, string episodeId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(PublicApiStationsOperations.GetPodcastEpisodeArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.EpisodeId, episodeId);
        return await context.SendDownloadAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getPodcastEpisodeMedia")]
    public Task<AzuraCastDownload> DownloadEpisodeMediaAsync(string podcastId, string episodeId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);

        return DownloadEpisodeMediaCoreAsync(podcastId, episodeId, cancellationToken);
    }

    private async Task<AzuraCastDownload> DownloadEpisodeMediaCoreAsync(string podcastId, string episodeId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(PublicApiStationsOperations.GetPodcastEpisodeMedia);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.EpisodeId, episodeId);
        return await context.SendDownloadAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postStationPodcastBatch")]
    public Task<AzuraCastPodcastBatchResult> RunBatchAsync(string podcastId, AzuraCastPodcastBatchRequest request, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        ArgumentNullException.ThrowIfNull(request);

        return RunBatchCoreAsync(podcastId, request, cancellationToken);
    }

    private async Task<AzuraCastPodcastBatchResult> RunBatchCoreAsync(string podcastId, AzuraCastPodcastBatchRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastPodcastBatchRequest, AzuraCastPodcastBatchResult> builder = new(StationsPlaylistsOperations.PostStationPodcastBatch);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.WithBody(request);
        return await context.SendCheckedAsync(station, builder, FailureReasons, cancellationToken).ConfigureAwait(false);
    }

    private static IReadOnlyList<string>? FailureReasons(AzuraCastPodcastBatchResult result)
        => (result.Success) ? null : result.Errors;
}
