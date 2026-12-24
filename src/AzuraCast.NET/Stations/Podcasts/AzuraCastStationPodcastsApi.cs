using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Public.Stations;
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
    public async Task<AzuraCastPage<AzuraCastPodcast>> ListPageAsync(AzuraCastPageRequest page, AzuraCastStationPodcastsListQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastPodcast>> builder = new(StationsPodcastsOperations.GetPodcastsPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getPodcast")]
    public async Task<AzuraCastPodcast> GetAsync(string podcastId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPodcast> builder = new(StationsPodcastsOperations.GetPodcast);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, podcastId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("addPodcast")]
    public async Task<AzuraCastPodcast> CreateAsync(AzuraCastPodcastCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastPodcastCreateRequest, AzuraCastPodcast> builder = new(StationsPodcastsOperations.AddPodcast);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithBody(request);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("editPodcast")]
    public async Task UpdateAsync(string podcastId, AzuraCastPodcastUpdateRequest request, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastPodcastUpdateRequest, AzuraCastStatus> builder = new(StationsPodcastsOperations.EditPodcast);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, podcastId);
        builder.WithBody(request);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deletePodcast")]
    public async Task DeleteAsync(string podcastId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);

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
    public async Task UploadArtAsync(string podcastId, Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsPodcastsOperations.PostPodcastArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deletePodcastArt")]
    public async Task DeleteArtAsync(string podcastId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsPodcastsOperations.DeletePodcastArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getEpisodes")]
    public async Task<IReadOnlyList<AzuraCastPodcastEpisode>> ListEpisodesAsync(string podcastId, AzuraCastStationPodcastsListEpisodesQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);

        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastPodcastEpisode>> builder = new(StationsPodcastsOperations.GetEpisodes);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithSortOrder(AzuraCastSortFields.PublishAt, query?.SortOrder);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getEpisodes", IsPage = true)]
    public async Task<AzuraCastPage<AzuraCastPodcastEpisode>> ListEpisodesPageAsync(string podcastId, AzuraCastPageRequest page, AzuraCastStationPodcastsListEpisodesQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);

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
    public async Task<AzuraCastPodcastEpisode> GetEpisodeAsync(string podcastId, string episodeId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPodcastEpisode> builder = new(StationsPodcastsOperations.GetEpisode);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.Id, episodeId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("addEpisode")]
    public async Task<AzuraCastPodcastEpisode> CreateEpisodeAsync(string podcastId, AzuraCastPodcastEpisodeCreateRequest request, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastPodcastEpisodeCreateRequest, AzuraCastPodcastEpisode> builder = new(StationsPodcastsOperations.AddEpisode);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.WithBody(request);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("editEpisode")]
    public async Task UpdateEpisodeAsync(string podcastId, string episodeId, AzuraCastPodcastEpisodeUpdateRequest request, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastPodcastEpisodeUpdateRequest, AzuraCastStatus> builder = new(StationsPodcastsOperations.EditEpisode);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.Id, episodeId);
        builder.WithBody(request);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteEpisode")]
    public async Task DeleteEpisodeAsync(string podcastId, string episodeId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsPodcastsOperations.DeleteEpisode);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.Id, episodeId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postPodcastEpisodeArt")]
    public async Task UploadEpisodeArtAsync(string podcastId, string episodeId, Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsPodcastsOperations.PostPodcastEpisodeArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.EpisodeId, episodeId);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deletePodcastEpisodeArt")]
    public async Task DeleteEpisodeArtAsync(string podcastId, string episodeId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsPodcastsOperations.DeletePodcastEpisodeArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.EpisodeId, episodeId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postPodcastEpisodeMedia")]
    public async Task UploadEpisodeMediaAsync(string podcastId, string episodeId, Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsPodcastsOperations.PostPodcastEpisodeMedia);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.EpisodeId, episodeId);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deletePodcastEpisodeMedia")]
    public async Task DeleteEpisodeMediaAsync(string podcastId, string episodeId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsPodcastsOperations.DeletePodcastEpisodeMedia);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.EpisodeId, episodeId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getPodcastArt")]
    public async Task<AzuraCastDownload> DownloadArtAsync(string podcastId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(PublicStationsOperations.GetPodcastArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        return await context.SendDownloadAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getPodcastEpisodeArt")]
    public async Task<AzuraCastDownload> DownloadEpisodeArtAsync(string podcastId, string episodeId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(PublicStationsOperations.GetPodcastEpisodeArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.EpisodeId, episodeId);
        return await context.SendDownloadAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getPodcastEpisodeMedia")]
    public async Task<AzuraCastDownload> DownloadEpisodeMediaAsync(string podcastId, string episodeId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(PublicStationsOperations.GetPodcastEpisodeMedia);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.EpisodeId, episodeId);
        return await context.SendDownloadAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postStationPodcastBatch")]
    public async Task<AzuraCastPodcastBatchResult> RunBatchAsync(string podcastId, AzuraCastPodcastBatchRequest request, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastPodcastBatchRequest, AzuraCastPodcastBatchResult> builder = new(StationsPlaylistsOperations.PostStationPodcastBatch);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.WithBody(request);
        return await context.SendCheckedAsync(station, builder, FailureReasons, cancellationToken).ConfigureAwait(false);
    }

    private static IReadOnlyList<string>? FailureReasons(AzuraCastPodcastBatchResult result)
        => (result.Success) ? null : result.Errors;
}
