// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;
using AzuraCast.Api.Stations.Podcasts;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Stations/Playlists</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class StationsPlaylistsOperations
{
    /// <summary>
    /// Create a new playlist.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/playlists</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationPlaylistCreateRequest, AzuraCastStationPlaylist> AddPlaylist { get; } = new
    (
        operationId: "addPlaylist",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/playlists",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationPlaylistCreateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationPlaylist
    );

    /// <summary>
    /// Empty the contents of a song-based playlist.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/playlist/{id}/empty</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteEmptyPlaylist { get; } = new
    (
        operationId: "deleteEmptyPlaylist",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/playlist/{id}/empty",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Delete a single playlist.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/playlist/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeletePlaylist { get; } = new
    (
        operationId: "deletePlaylist",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/playlist/{id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Reset the internal playback queue of a shuffled, song-based playlist.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/playlist/{id}/queue</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeletePlaylistQueue { get; } = new
    (
        operationId: "deletePlaylistQueue",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/playlist/{id}/queue",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Update details of a single playlist.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/playlist/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationPlaylistUpdateRequest, AzuraCastStatus> EditPlaylist { get; } = new
    (
        operationId: "editPlaylist",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/playlist/{id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationPlaylistUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Export a playlist contents in standard media player playlist format.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/playlist/{id}/export/{format}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> GetExportPlaylist { get; } = new
    (
        operationId: "getExportPlaylist",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/playlist/{id}/export/{format}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer),
            new(name: "format", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Binary,
        responseTypeInfo: null
    );

    /// <summary>
    /// Retrieve details for a single playlist.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/playlist/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationPlaylist> GetPlaylist { get; } = new
    (
        operationId: "getPlaylist",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/playlist/{id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationPlaylist
    );

    /// <summary>
    /// List all current playlists.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/playlists</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastStationPlaylist>> GetPlaylists { get; } = new
    (
        operationId: "getPlaylists",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/playlists",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "filter[source]", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "filter[type]", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "filter[order]", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sort", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sortOrder", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastStationPlaylist
    );

    /// <summary>
    /// List all current playlists.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/playlists</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastStationPlaylist>> GetPlaylistsPage { get; } = new
    (
        operationId: "getPlaylists",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/playlists",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "filter[source]", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "filter[type]", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "filter[order]", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastStationPlaylist
    );

    /// <summary>
    /// Get a list of directories that the given playlist can apply to.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/playlist/{id}/apply-to</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationPlaylistApplyTo> GetStationPlaylistApplyTo { get; } = new
    (
        operationId: "getStationPlaylistApplyTo",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/playlist/{id}/apply-to",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationPlaylistApplyTo
    );

    /// <summary>
    /// Export a single playlist (and any group members) as a JSON configuration dump.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/playlist/{id}/export-config</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> GetStationPlaylistExportConfig { get; } = new
    (
        operationId: "getStationPlaylistExportConfig",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/playlist/{id}/export-config",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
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
    /// Get the current order of sequential tracks in the specified playlist.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/playlist/{id}/order</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastStationPlaylistOrderItem>> GetStationPlaylistOrder { get; } = new
    (
        operationId: "getStationPlaylistOrder",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/playlist/{id}/order",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastStationPlaylistOrderItem
    );

    /// <summary>
    /// Get the current playback queue for the specified playlist.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/playlist/{id}/queue</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastStationPlaylistQueue>> GetStationPlaylistQueue { get; } = new
    (
        operationId: "getStationPlaylistQueue",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/playlist/{id}/queue",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastStationPlaylistQueue
    );

    /// <summary>
    /// Get the current playback queue for the specified playlist.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/playlist/{id}/queue</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastStationPlaylistQueue>> GetStationPlaylistQueuePage { get; } = new
    (
        operationId: "getStationPlaylistQueue",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/playlist/{id}/queue",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer),
            new(name: "per_page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastStationPlaylistQueue
    );

    /// <summary>
    /// Export all of a station's playlists as a JSON configuration dump.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/playlists/export-config</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> GetStationPlaylistsExportConfig { get; } = new
    (
        operationId: "getStationPlaylistsExportConfig",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/playlists/export-config",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Binary,
        responseTypeInfo: null
    );

    /// <summary>
    /// Return calendar events for the station's playlist schedule.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/playlists/schedule</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastStationSchedulePlaylistEvent>> GetStationPlaylistsSchedule { get; } = new
    (
        operationId: "getStationPlaylistsSchedule",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/playlists/schedule",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "start", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime),
            new(name: "end", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastStationSchedulePlaylistEvent
    );

    /// <summary>
    /// Create a copy of the specified playlist.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/playlist/{id}/clone</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastPlaylistCloneRequest, AzuraCastStatus> PostStationPlaylistClone { get; } = new
    (
        operationId: "postStationPlaylistClone",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/playlist/{id}/clone",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastPlaylistCloneRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Import the contents of an uploaded playlist (PLS/M3U) file into the specified playlist.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/playlist/{id}/import</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStationPlaylistImportResult> PostStationPlaylistImport { get; } = new
    (
        operationId: "postStationPlaylistImport",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/playlist/{id}/import",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts: [new(name: "playlist_file", isFile: true, isRequired: true)],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationPlaylistImportResult
    );

    /// <summary>
    /// Import playlists from a JSON configuration dump, creating new playlists on the station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/playlists/import-config</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastPlaylistConfigurationImportResult> PostStationPlaylistsImportConfig { get; } = new
    (
        operationId: "postStationPlaylistsImportConfig",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/playlists/import-config",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts:
        [
            new(name: "config_file", isFile: true, isRequired: false),
            new(name: "name_prefix", isFile: false, isRequired: false)
        ],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPlaylistConfigurationImportResult
    );

    /// <summary>
    /// Run a batch action (list, delete or edit) on episodes of a podcast.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/podcast/{podcast_id}/batch</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastPodcastBatchRequest, AzuraCastPodcastBatchResult> PostStationPodcastBatch { get; } = new
    (
        operationId: "postStationPodcastBatch",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/podcast/{podcast_id}/batch",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "podcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastPodcastBatchRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPodcastBatchResult
    );

    /// <summary>
    /// Re-shuffle a shuffled playlist or restart a sequential playlist from the top.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/playlist/{id}/reshuffle</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> PutReshufflePlaylist { get; } = new
    (
        operationId: "putReshufflePlaylist",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/playlist/{id}/reshuffle",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Apply the specified playlist to the specified directories.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/playlist/{id}/apply-to</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationPlaylistApplyToUpdateRequest, AzuraCastStatus> PutStationPlaylistApplyTo { get; } = new
    (
        operationId: "putStationPlaylistApplyTo",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/playlist/{id}/apply-to",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationPlaylistApplyToUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Set the member playlists of the specified playlist group.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/playlist/{id}/members</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationPlaylistMembersUpdateRequest, AzuraCastSuccess> PutStationPlaylistMembers { get; } = new
    (
        operationId: "putStationPlaylistMembers",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/playlist/{id}/members",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationPlaylistMembersUpdateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastSuccess
    );

    /// <summary>
    /// Set the order of sequential tracks in the specified playlist.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/playlist/{id}/order</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationPlaylistOrderUpdateRequest, IReadOnlyDictionary<string, long>> PutStationPlaylistOrder { get; } = new
    (
        operationId: "putStationPlaylistOrder",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/playlist/{id}/order",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationPlaylistOrderUpdateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyDictionaryStringInt64
    );

    /// <summary>
    /// Toggle a playlist between enabled and disabled status.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/playlist/{id}/toggle</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> PutTogglePlaylist { get; } = new
    (
        operationId: "putTogglePlaylist",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/playlist/{id}/toggle",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );
}
