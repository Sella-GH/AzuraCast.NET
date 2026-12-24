// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Stations/Media</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class StationsMediaOperations
{
    /// <summary>
    /// Upload a new file.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/files</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationMediaCreateRequest, AzuraCastStationMedia> AddFile { get; } = new
    (
        operationId: "addFile",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/files",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationMediaCreateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationMedia
    );

    /// <summary>
    /// Delete a single file.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/file/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteFile { get; } = new
    (
        operationId: "deleteFile",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/file/{id}",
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
    /// Removes the album art for a track.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/art/{media_id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteMediaArt { get; } = new
    (
        operationId: "deleteMediaArt",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/art/{media_id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "media_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Update details of a single file.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/file/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationMediaUpdateRequest, AzuraCastStatus> EditFile { get; } = new
    (
        operationId: "editFile",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/file/{id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationMediaUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Retrieve details for a single file.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/file/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationMedia> GetFile { get; } = new
    (
        operationId: "getFile",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/file/{id}",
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationMedia
    );

    /// <summary>
    /// List all current uploaded files.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/files</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastStationMedia>> GetFiles { get; } = new
    (
        operationId: "getFiles",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/files",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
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
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastStationMedia
    );

    /// <summary>
    /// List all current uploaded files.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/files</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastStationMedia>> GetFilesPage { get; } = new
    (
        operationId: "getFiles",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/files",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastStationMedia
    );

    /// <summary>
    /// Download or play a given file by ID.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/file/{id}/play</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> GetPlayFile { get; } = new
    (
        operationId: "getPlayFile",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/file/{id}/play",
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
    /// Download or play a given file by its unique ID.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/file/{song_id}/play</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> GetPlayFileSongId { get; } = new
    (
        operationId: "getPlayFileSongId",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/file/{song_id}/play",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "song_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Binary,
        responseTypeInfo: null
    );

    /// <summary>
    /// Download a CSV containing details about all station media.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/files/bulk</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, string> GetStationBulkMediaDownload { get; } = new
    (
        operationId: "getStationBulkMediaDownload",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/files/bulk",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Text,
        responseTypeInfo: null
    );

    /// <summary>
    /// List directories in a station media library for moving/renaming.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/files/directories</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationFileDirectories> GetStationFileDirectories { get; } = new
    (
        operationId: "getStationFileDirectories",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/files/directories",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "currentDirectory", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationFileDirectories
    );

    /// <summary>
    /// Download a file by relative path.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/files/download</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> GetStationFileDownload { get; } = new
    (
        operationId: "getStationFileDownload",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/files/download",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "file", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Binary,
        responseTypeInfo: null
    );

    /// <summary>
    /// List files in the media directory by path.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/files/list</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastFileList>> GetStationFileList { get; } = new
    (
        operationId: "getStationFileList",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/files/list",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "currentDirectory", location: AzuraCastParameterLocation.Query, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "flushCache", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Boolean),
            new(name: "sort", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sortOrder", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastFileList
    );

    /// <summary>
    /// List files in the media directory by path.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/files/list</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastFileList>> GetStationFileListPage { get; } = new
    (
        operationId: "getStationFileList",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/files/list",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "currentDirectory", location: AzuraCastParameterLocation.Query, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "flushCache", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Boolean),
            new(name: "per_page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "sort", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sortOrder", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastFileList
    );

    /// <summary>
    /// Get waveform data for a media ID (for the Visual Cue Editor).
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/waveform/{media_id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationWaveform> GetStationMediaWaveform { get; } = new
    (
        operationId: "getStationMediaWaveform",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/waveform/{media_id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "media_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationWaveform
    );

    /// <summary>
    /// Sets the album art for a track.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/art/{media_id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStatus> PostMediaArt { get; } = new
    (
        operationId: "postMediaArt",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/art/{media_id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "media_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts: [new(name: "file", isFile: true, isRequired: false)],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Preview changes from a CSV containing details about all station media.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/files/bulk/preview</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStationBulkMediaPreview> PostStationBulkMediaPreview { get; } = new
    (
        operationId: "postStationBulkMediaPreview",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/files/bulk/preview",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts: [new(name: "file", isFile: true, isRequired: false)],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationBulkMediaPreview
    );

    /// <summary>
    /// Upload a CSV containing details about all station media.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/files/bulk</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStationBulkMediaImport> PostStationBulkMediaUpload { get; } = new
    (
        operationId: "postStationBulkMediaUpload",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/files/bulk",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts: [new(name: "file", isFile: true, isRequired: false)],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationBulkMediaImport
    );

    /// <summary>
    /// Create a directory in a station media directory.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/files/mkdir</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationFileDirectoryCreateRequest, AzuraCastStatus> PostStationFilesMkdir { get; } = new
    (
        operationId: "postStationFilesMkdir",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/files/mkdir",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationFileDirectoryCreateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Rename the specified files in the station media directory.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/files/rename</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationFileUpdateRequest, AzuraCastStatus> PostStationFilesRename { get; } = new
    (
        operationId: "postStationFilesRename",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/files/rename",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationFileUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Save cached waveform data for a media ID (for the Visual Cue Editor).
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/waveform/{media_id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationWaveformCreateRequest, AzuraCastStatus> PostStationMediaWaveform { get; } = new
    (
        operationId: "postStationMediaWaveform",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/waveform/{media_id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "media_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationWaveformCreateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Upload and process a new media file.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/files/upload</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStatus> PostUploadFile { get; } = new
    (
        operationId: "postUploadFile",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/files/upload",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts:
        [
            new(name: "file", isFile: true, isRequired: true),
            new(name: "currentDirectory", isFile: false, isRequired: false)
        ],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Perform a batch action on a collection of files/directories.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/files/batch</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationFileBatchUpdateRequest, AzuraCastMediaBatchResult> PutStationFileBatchAction { get; } = new
    (
        operationId: "putStationFileBatchAction",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/files/batch",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationFileBatchUpdateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastMediaBatchResult
    );
}
