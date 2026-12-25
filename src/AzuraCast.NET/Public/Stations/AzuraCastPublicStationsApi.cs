using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Public.NowPlaying;
using AzuraCast.Api.Stations.Podcasts;

#pragma warning disable CA1716 // Public is the name of the area in the API's own tags (2026-12-13).
namespace AzuraCast.Api.Public.Stations;
#pragma warning restore CA1716

/// <inheritdoc cref="IAzuraCastPublicStationsApi"/>
/// <param name="context">What every area of the client holds.</param>
internal sealed class AzuraCastPublicStationsApi(AzuraCastClientContext context) : IAzuraCastPublicStationsApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getStations")]
    public async Task<IReadOnlyList<AzuraCastNowPlayingStation>> ListAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastNowPlayingStation>> builder = new(PublicStationsOperations.GetStations);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStation")]
    public Task<AzuraCastNowPlayingStation> GetAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        return GetCoreAsync(station, cancellationToken);
    }

    private async Task<AzuraCastNowPlayingStation> GetCoreAsync(AzuraCastStationRef station, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastNowPlayingStation> builder = new(PublicStationsOperations.GetStation);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getSchedule")]
    public Task<IReadOnlyList<AzuraCastStationScheduleEntry>> ListScheduleAsync(AzuraCastStationRef station, AzuraCastPublicStationsListScheduleQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);
        AzuraCastDateRangeArgument.ThrowIfEndWithoutStart(query?.Start, query?.End, nameof(query));

        return (query is { Start: not null } and ({ Now: not null } or { Rows: not null }))
            ? throw new ArgumentException("The query has a start together with Now or Rows, which the server ignores for a range. Clear the start, or clear Now and Rows.", nameof(query))
            : ListScheduleCoreAsync(station, query, cancellationToken);
    }

    private async Task<IReadOnlyList<AzuraCastStationScheduleEntry>> ListScheduleCoreAsync(AzuraCastStationRef station, AzuraCastPublicStationsListScheduleQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationScheduleEntry>> builder = new(PublicStationsOperations.GetSchedule);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Now, query?.Now);
        builder.With(AzuraCastParameterNames.Rows, query?.Rows);
        builder.With(AzuraCastParameterNames.Start, query?.Start);
        builder.With(AzuraCastParameterNames.End, query?.End);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getRequestableSongs")]
    public Task<IReadOnlyList<AzuraCastStationRequest>> ListRequestableSongsAsync(AzuraCastStationRef station, AzuraCastPublicStationsListRequestableSongsQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        return ListRequestableSongsCoreAsync(station, query, cancellationToken);
    }

    private async Task<IReadOnlyList<AzuraCastStationRequest>> ListRequestableSongsCoreAsync(AzuraCastStationRef station, AzuraCastPublicStationsListRequestableSongsQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationRequest>> builder = new(PublicStationsOperations.GetRequestableSongs);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.With(AzuraCastParameterNames.Sort, query?.SortBy);
        builder.With(AzuraCastParameterNames.SortOrder, query?.SortOrder);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getRequestableSongs", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastStationRequest>> ListRequestableSongsPageAsync(AzuraCastStationRef station, AzuraCastPageRequest page, AzuraCastPublicStationsListRequestableSongsQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);
        ArgumentNullException.ThrowIfNull(page);

        return ListRequestableSongsPageCoreAsync(station, page, query, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastStationRequest>> ListRequestableSongsPageCoreAsync(AzuraCastStationRef station, AzuraCastPageRequest page, AzuraCastPublicStationsListRequestableSongsQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastStationRequest>> builder = new(PublicStationsOperations.GetRequestableSongsPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.With(AzuraCastParameterNames.Sort, query?.SortBy);
        builder.With(AzuraCastParameterNames.SortOrder, query?.SortOrder);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("submitSongRequest")]
    public Task SubmitSongRequestAsync(AzuraCastStationRef station, string requestId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);
        AzuraCastPathArgument.ThrowIfInvalid(requestId);

        return SubmitSongRequestCoreAsync(station, requestId, cancellationToken);
    }

    private async Task SubmitSongRequestCoreAsync(AzuraCastStationRef station, string requestId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(PublicStationsOperations.SubmitSongRequest);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.RequestId, requestId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationOnDemand")]
    public Task<IReadOnlyList<AzuraCastStationOnDemand>> ListOnDemandAsync(AzuraCastStationRef station, AzuraCastPublicStationsListOnDemandQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        return ListOnDemandCoreAsync(station, query, cancellationToken);
    }

    private async Task<IReadOnlyList<AzuraCastStationOnDemand>> ListOnDemandCoreAsync(AzuraCastStationRef station, AzuraCastPublicStationsListOnDemandQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationOnDemand>> builder = new(PublicStationsOperations.GetStationOnDemand);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.With(AzuraCastParameterNames.Sort, query?.SortBy);
        builder.With(AzuraCastParameterNames.SortOrder, query?.SortOrder);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationOnDemand", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastStationOnDemand>> ListOnDemandPageAsync(AzuraCastStationRef station, AzuraCastPageRequest page, AzuraCastPublicStationsListOnDemandQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);
        ArgumentNullException.ThrowIfNull(page);

        return ListOnDemandPageCoreAsync(station, page, query, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastStationOnDemand>> ListOnDemandPageCoreAsync(AzuraCastStationRef station, AzuraCastPageRequest page, AzuraCastPublicStationsListOnDemandQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastStationOnDemand>> builder = new(PublicStationsOperations.GetStationOnDemandPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.With(AzuraCastParameterNames.Sort, query?.SortBy);
        builder.With(AzuraCastParameterNames.SortOrder, query?.SortOrder);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationOnDemandDownload")]
    public Task<AzuraCastDownload> DownloadOnDemandAsync(AzuraCastStationRef station, string mediaId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);
        AzuraCastPathArgument.ThrowIfInvalid(mediaId);

        return DownloadOnDemandCoreAsync(station, mediaId, cancellationToken);
    }

    private async Task<AzuraCastDownload> DownloadOnDemandCoreAsync(AzuraCastStationRef station, string mediaId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(PublicStationsOperations.GetStationOnDemandDownload);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.MediaId, mediaId);
        return await context.SendDownloadAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationPublicPodcasts")]
    public Task<IReadOnlyList<AzuraCastPodcast>> ListPodcastsAsync(AzuraCastStationRef station, AzuraCastPublicStationsListPodcastsQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        return ListPodcastsCoreAsync(station, query, cancellationToken);
    }

    private async Task<IReadOnlyList<AzuraCastPodcast>> ListPodcastsCoreAsync(AzuraCastStationRef station, AzuraCastPublicStationsListPodcastsQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastPodcast>> builder = new(PublicStationsOperations.GetStationPublicPodcasts);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationPublicPodcasts", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastPodcast>> ListPodcastsPageAsync(AzuraCastStationRef station, AzuraCastPageRequest page, AzuraCastPublicStationsListPodcastsQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);
        ArgumentNullException.ThrowIfNull(page);

        return ListPodcastsPageCoreAsync(station, page, query, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastPodcast>> ListPodcastsPageCoreAsync(AzuraCastStationRef station, AzuraCastPageRequest page, AzuraCastPublicStationsListPodcastsQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastPodcast>> builder = new(PublicStationsOperations.GetStationPublicPodcastsPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationPublicPodcast")]
    public Task<AzuraCastPodcast> GetPodcastAsync(AzuraCastStationRef station, string podcastId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);

        return GetPodcastCoreAsync(station, podcastId, cancellationToken);
    }

    private async Task<AzuraCastPodcast> GetPodcastCoreAsync(AzuraCastStationRef station, string podcastId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPodcast> builder = new(PublicStationsOperations.GetStationPublicPodcast);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationPublicPodcastEpisodes")]
    public Task<IReadOnlyList<AzuraCastPodcastEpisode>> ListPodcastEpisodesAsync(AzuraCastStationRef station, string podcastId, AzuraCastPublicStationsListPodcastEpisodesQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);

        return ListPodcastEpisodesCoreAsync(station, podcastId, query, cancellationToken);
    }

    private async Task<IReadOnlyList<AzuraCastPodcastEpisode>> ListPodcastEpisodesCoreAsync(AzuraCastStationRef station, string podcastId, AzuraCastPublicStationsListPodcastEpisodesQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastPodcastEpisode>> builder = new(PublicStationsOperations.GetStationPublicPodcastEpisodes);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationPublicPodcastEpisodes", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastPodcastEpisode>> ListPodcastEpisodesPageAsync(AzuraCastStationRef station, string podcastId, AzuraCastPageRequest page, AzuraCastPublicStationsListPodcastEpisodesQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        ArgumentNullException.ThrowIfNull(page);

        return ListPodcastEpisodesPageCoreAsync(station, podcastId, page, query, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastPodcastEpisode>> ListPodcastEpisodesPageCoreAsync(AzuraCastStationRef station, string podcastId, AzuraCastPageRequest page, AzuraCastPublicStationsListPodcastEpisodesQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastPodcastEpisode>> builder = new(PublicStationsOperations.GetStationPublicPodcastEpisodesPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationPublicPodcastEpisode")]
    public Task<AzuraCastPodcastEpisode> GetPodcastEpisodeAsync(AzuraCastStationRef station, string podcastId, string episodeId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);
        AzuraCastPathArgument.ThrowIfInvalid(podcastId);
        AzuraCastPathArgument.ThrowIfInvalid(episodeId);

        return GetPodcastEpisodeCoreAsync(station, podcastId, episodeId, cancellationToken);
    }

    private async Task<AzuraCastPodcastEpisode> GetPodcastEpisodeCoreAsync(AzuraCastStationRef station, string podcastId, string episodeId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPodcastEpisode> builder = new(PublicStationsOperations.GetStationPublicPodcastEpisode);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.PodcastId, podcastId);
        builder.With(AzuraCastParameterNames.EpisodeId, episodeId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<Uri> GetMediaArtUriAsync(AzuraCastStationRef station, string mediaId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);
        AzuraCastPathArgument.ThrowIfInvalid(mediaId);

        return GetMediaArtUriCoreAsync(station, mediaId, cancellationToken);
    }

    private async Task<Uri> GetMediaArtUriCoreAsync(AzuraCastStationRef station, string mediaId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(PublicStationsOperations.GetMediaArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.MediaId, mediaId);
        return await context.BuildUriAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getMediaArt")]
    public Task<AzuraCastDownload> DownloadMediaArtAsync(AzuraCastStationRef station, string mediaId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);
        AzuraCastPathArgument.ThrowIfInvalid(mediaId);

        return DownloadMediaArtCoreAsync(station, mediaId, cancellationToken);
    }

    private async Task<AzuraCastDownload> DownloadMediaArtCoreAsync(AzuraCastStationRef station, string mediaId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(PublicStationsOperations.GetMediaArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.MediaId, mediaId);
        return await context.SendDownloadAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<Uri> GetStreamerArtUriAsync(AzuraCastStationRef station, long streamerId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        return GetStreamerArtUriCoreAsync(station, streamerId, cancellationToken);
    }

    private async Task<Uri> GetStreamerArtUriCoreAsync(AzuraCastStationRef station, long streamerId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(PublicStationsOperations.GetStreamerArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, streamerId);
        return await context.BuildUriAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStreamerArt")]
    public Task<AzuraCastDownload> DownloadStreamerArtAsync(AzuraCastStationRef station, long streamerId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        return DownloadStreamerArtCoreAsync(station, streamerId, cancellationToken);
    }

    private async Task<AzuraCastDownload> DownloadStreamerArtCoreAsync(AzuraCastStationRef station, long streamerId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(PublicStationsOperations.GetStreamerArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, streamerId);
        return await context.SendDownloadAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }
}
