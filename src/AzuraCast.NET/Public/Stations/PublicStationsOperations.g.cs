// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Public.NowPlaying;
using AzuraCast.Api.Serialization;
using AzuraCast.Api.Stations.Podcasts;

#pragma warning disable CA1716 // Public is the name of the area in the API's own tags (2026-12-13).
namespace AzuraCast.Api.Public.Stations;
#pragma warning restore CA1716

/// <summary>
/// The request descriptions of the operations of the <c language="text">Public/Stations</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class PublicStationsOperations
{
    /// <summary>
    /// Returns the album art for a song, or a generic image.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/art/{media_id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> GetMediaArt { get; } = new
    (
        operationId: "getMediaArt",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/art/{media_id}",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "media_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Binary,
        responseTypeInfo: null
    );

    /// <summary>
    /// Gets the album art for a podcast.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/podcast/{podcast_id}/art</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> GetPodcastArt { get; } = new
    (
        operationId: "getPodcastArt",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/podcast/{podcast_id}/art",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "podcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Binary,
        responseTypeInfo: null
    );

    /// <summary>
    /// Gets the album art for a podcast episode.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/podcast/{podcast_id}/episode/{episode_id}/art</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> GetPodcastEpisodeArt { get; } = new
    (
        operationId: "getPodcastEpisodeArt",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/podcast/{podcast_id}/episode/{episode_id}/art",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "podcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "episode_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Binary,
        responseTypeInfo: null
    );

    /// <summary>
    /// Gets the media for a podcast episode.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/podcast/{podcast_id}/episode/{episode_id}/media</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> GetPodcastEpisodeMedia { get; } = new
    (
        operationId: "getPodcastEpisodeMedia",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/podcast/{podcast_id}/episode/{episode_id}/media",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "podcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "episode_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Binary,
        responseTypeInfo: null
    );

    /// <summary>
    /// Return a list of requestable songs.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/requests</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastStationRequest>> GetRequestableSongs { get; } = new
    (
        operationId: "getRequestableSongs",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/requests",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sort", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sortOrder", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastStationRequest
    );

    /// <summary>
    /// Return a list of requestable songs.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/requests</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastStationRequest>> GetRequestableSongsPage { get; } = new
    (
        operationId: "getRequestableSongs",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/requests",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "per_page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sort", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sortOrder", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastStationRequest
    );

    /// <summary>
    /// Return upcoming and currently ongoing schedule entries.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/schedule</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastStationScheduleEntry>> GetSchedule { get; } = new
    (
        operationId: "getSchedule",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/schedule",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "now", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "rows", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "start", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime),
            new(name: "end", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastStationScheduleEntry
    );

    /// <summary>
    /// Return information about a single station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastNowPlayingStation> GetStation { get; } = new
    (
        operationId: "getStation",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastNowPlayingStation
    );

    /// <summary>
    /// List all tracks available on-demand for this station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/ondemand</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastStationOnDemand>> GetStationOnDemand { get; } = new
    (
        operationId: "getStationOnDemand",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/ondemand",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sort", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sortOrder", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastStationOnDemand
    );

    /// <summary>
    /// Download an on-demand playlist file by media unique ID.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/ondemand/download/{media_id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> GetStationOnDemandDownload { get; } = new
    (
        operationId: "getStationOnDemandDownload",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/ondemand/download/{media_id}",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "media_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Binary,
        responseTypeInfo: null
    );

    /// <summary>
    /// List all tracks available on-demand for this station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/ondemand</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastStationOnDemand>> GetStationOnDemandPage { get; } = new
    (
        operationId: "getStationOnDemand",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/ondemand",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "per_page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sort", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sortOrder", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastStationOnDemand
    );

    /// <summary>
    /// Get the public information for a given podcast.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/public/podcast/{podcast_id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPodcast> GetStationPublicPodcast { get; } = new
    (
        operationId: "getStationPublicPodcast",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/public/podcast/{podcast_id}",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "podcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPodcast
    );

    /// <summary>
    /// Get information for a public episode of a public podcast.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/public/podcast/{podcast_id}/episode/{episode_id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPodcastEpisode> GetStationPublicPodcastEpisode { get; } = new
    (
        operationId: "getStationPublicPodcastEpisode",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/public/podcast/{podcast_id}/episode/{episode_id}",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "podcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "episode_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPodcastEpisode
    );

    /// <summary>
    /// List all visible episodes for a given podcast.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/public/podcast/{podcast_id}/episodes</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastPodcastEpisode>> GetStationPublicPodcastEpisodes { get; } = new
    (
        operationId: "getStationPublicPodcastEpisodes",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/public/podcast/{podcast_id}/episodes",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "podcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastPodcastEpisode
    );

    /// <summary>
    /// List all visible episodes for a given podcast.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/public/podcast/{podcast_id}/episodes</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastPodcastEpisode>> GetStationPublicPodcastEpisodesPage { get; } = new
    (
        operationId: "getStationPublicPodcastEpisodes",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/public/podcast/{podcast_id}/episodes",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "podcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "per_page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastPodcastEpisode
    );

    /// <summary>
    /// List all visible public podcasts.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/public/podcasts</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastPodcast>> GetStationPublicPodcasts { get; } = new
    (
        operationId: "getStationPublicPodcasts",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/public/podcasts",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastPodcast
    );

    /// <summary>
    /// List all visible public podcasts.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/public/podcasts</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastPodcast>> GetStationPublicPodcastsPage { get; } = new
    (
        operationId: "getStationPublicPodcasts",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/public/podcasts",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "per_page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastPodcast
    );

    /// <summary>
    /// Returns a list of stations.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /stations</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastNowPlayingStation>> GetStations { get; } = new
    (
        operationId: "getStations",
        method: HttpMethod.Get,
        pathTemplate: "/stations",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastNowPlayingStation
    );

    /// <summary>
    /// Gets the default album art for a streamer.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/streamer/{id}/art</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> GetStreamerArt { get; } = new
    (
        operationId: "getStreamerArt",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/streamer/{id}/art",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Binary,
        responseTypeInfo: null
    );

    /// <summary>
    /// Submit a song request.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/request/{request_id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> SubmitSongRequest { get; } = new
    (
        operationId: "submitSongRequest",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/request/{request_id}",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "request_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );
}
