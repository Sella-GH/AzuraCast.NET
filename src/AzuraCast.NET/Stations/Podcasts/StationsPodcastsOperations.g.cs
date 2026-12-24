// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Podcasts;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Stations/Podcasts</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class StationsPodcastsOperations
{
    /// <summary>
    /// Create a new podcast episode.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/podcast/{podcast_id}/episodes</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastPodcastEpisodeCreateRequest, AzuraCastPodcastEpisode> AddEpisode { get; } = new
    (
        operationId: "addEpisode",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/podcast/{podcast_id}/episodes",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "podcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastPodcastEpisodeCreateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPodcastEpisode
    );

    /// <summary>
    /// Create a new podcast.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/podcasts</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastPodcastCreateRequest, AzuraCastPodcast> AddPodcast { get; } = new
    (
        operationId: "addPodcast",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/podcasts",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastPodcastCreateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPodcast
    );

    /// <summary>
    /// Delete a single podcast episode.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/podcast/{podcast_id}/episode/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteEpisode { get; } = new
    (
        operationId: "deleteEpisode",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/podcast/{podcast_id}/episode/{id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "podcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Delete a single podcast.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/podcast/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeletePodcast { get; } = new
    (
        operationId: "deletePodcast",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/podcast/{id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Removes the album art for a podcast.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/podcast/{podcast_id}/art</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeletePodcastArt { get; } = new
    (
        operationId: "deletePodcastArt",
        method: HttpMethod.Delete,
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
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Removes the album art for a podcast episode.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/podcast/{podcast_id}/episode/{episode_id}/art</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeletePodcastEpisodeArt { get; } = new
    (
        operationId: "deletePodcastEpisodeArt",
        method: HttpMethod.Delete,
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
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Removes the media for a podcast episode.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/podcast/{podcast_id}/episode/{episode_id}/media</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeletePodcastEpisodeMedia { get; } = new
    (
        operationId: "deletePodcastEpisodeMedia",
        method: HttpMethod.Delete,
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
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Update details of a single podcast episode.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/podcast/{podcast_id}/episode/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastPodcastEpisodeUpdateRequest, AzuraCastStatus> EditEpisode { get; } = new
    (
        operationId: "editEpisode",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/podcast/{podcast_id}/episode/{id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "podcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastPodcastEpisodeUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Update details of a single podcast.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/podcast/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastPodcastUpdateRequest, AzuraCastStatus> EditPodcast { get; } = new
    (
        operationId: "editPodcast",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/podcast/{id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastPodcastUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Retrieve details for a single podcast episode.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/podcast/{podcast_id}/episode/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPodcastEpisode> GetEpisode { get; } = new
    (
        operationId: "getEpisode",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/podcast/{podcast_id}/episode/{id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "podcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPodcastEpisode
    );

    /// <summary>
    /// List all current episodes for a given podcast ID.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/podcast/{podcast_id}/episodes</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastPodcastEpisode>> GetEpisodes { get; } = new
    (
        operationId: "getEpisodes",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/podcast/{podcast_id}/episodes",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "podcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sort", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sortOrder", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastPodcastEpisode
    );

    /// <summary>
    /// List all current episodes for a given podcast ID.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/podcast/{podcast_id}/episodes</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastPodcastEpisode>> GetEpisodesPage { get; } = new
    (
        operationId: "getEpisodes",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/podcast/{podcast_id}/episodes",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "podcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastPodcastEpisode
    );

    /// <summary>
    /// Retrieve details for a single podcast.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/podcast/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPodcast> GetPodcast { get; } = new
    (
        operationId: "getPodcast",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/podcast/{id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPodcast
    );

    /// <summary>
    /// List all current podcasts.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/podcasts</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastPodcast>> GetPodcasts { get; } = new
    (
        operationId: "getPodcasts",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/podcasts",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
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
    /// List all current podcasts.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/podcasts</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastPodcast>> GetPodcastsPage { get; } = new
    (
        operationId: "getPodcasts",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/podcasts",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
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
    /// Get a list of playlists that can be associated with a podcast.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/podcasts/playlists</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastFormOption>> GetStationPodcastPlaylists { get; } = new
    (
        operationId: "getStationPodcastPlaylists",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/podcasts/playlists",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastFormOption
    );

    /// <summary>
    /// Sets the album art for a podcast.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/podcast/{podcast_id}/art</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStatus> PostPodcastArt { get; } = new
    (
        operationId: "postPodcastArt",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/podcast/{podcast_id}/art",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "podcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts: [new(name: "file", isFile: true, isRequired: false)],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Sets the album art for a podcast episode.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/podcast/{podcast_id}/episode/{episode_id}/art</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStatus> PostPodcastEpisodeArt { get; } = new
    (
        operationId: "postPodcastEpisodeArt",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/podcast/{podcast_id}/episode/{episode_id}/art",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "podcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "episode_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts: [new(name: "file", isFile: true, isRequired: false)],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Sets the media for a podcast episode.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/podcast/{podcast_id}/episode/{episode_id}/media</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStatus> PostPodcastEpisodeMedia { get; } = new
    (
        operationId: "postPodcastEpisodeMedia",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/podcast/{podcast_id}/episode/{episode_id}/media",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "podcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "episode_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts: [new(name: "file", isFile: true, isRequired: false)],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );
}
