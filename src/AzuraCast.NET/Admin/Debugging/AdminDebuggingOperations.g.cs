// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Debugging;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Admin/Debugging</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class AdminDebuggingOperations
{
    /// <summary>
    /// Clear the application cache (Redis).
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /admin/debug/clear-cache</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> AdminDebugClearCache { get; } = new
    (
        operationId: "adminDebugClearCache",
        method: HttpMethod.Put,
        pathTemplate: "/admin/debug/clear-cache",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Clear the specified message queue.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /admin/debug/clear-queue/{queue}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> AdminDebugClearQueue { get; } = new
    (
        operationId: "adminDebugClearQueue",
        method: HttpMethod.Put,
        pathTemplate: "/admin/debug/clear-queue/{queue}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "queue", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Clear the AutoCue values Liquidsoap computed for the media of this station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /admin/debug/station/{station_id}/clear-computed-autocue</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> AdminDebugClearStationComputedAutoCue { get; } = new
    (
        operationId: "adminDebugClearStationComputedAutoCue",
        method: HttpMethod.Put,
        pathTemplate: "/admin/debug/station/{station_id}/clear-computed-autocue",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Clear the upcoming song queue and generate a new one.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /admin/debug/station/{station_id}/clearqueue</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAdminDebugLogResult> AdminDebugClearStationQueue { get; } = new
    (
        operationId: "adminDebugClearStationQueue",
        method: HttpMethod.Put,
        pathTemplate: "/admin/debug/station/{station_id}/clearqueue",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminDebugLogResult
    );

    /// <summary>
    /// Manually run a scheduled synchronized task by name.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /admin/debug/sync/{task}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAdminDebugLogResult> AdminDebugRunSyncTask { get; } = new
    (
        operationId: "adminDebugRunSyncTask",
        method: HttpMethod.Put,
        pathTemplate: "/admin/debug/sync/{task}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "task", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminDebugLogResult
    );

    /// <summary>
    /// Get the next song to be played by the AutoDJ for a given station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /admin/debug/station/{station_id}/nextsong</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAdminDebugLogResult> AdminDebugStationNextSong { get; } = new
    (
        operationId: "adminDebugStationNextSong",
        method: HttpMethod.Put,
        pathTemplate: "/admin/debug/station/{station_id}/nextsong",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminDebugLogResult
    );

    /// <summary>
    /// Generate the raw Now Playing data for a given station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /admin/debug/station/{station_id}/nowplaying</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAdminDebugLogResult> AdminDebugStationNowPlaying { get; } = new
    (
        operationId: "adminDebugStationNowPlaying",
        method: HttpMethod.Put,
        pathTemplate: "/admin/debug/station/{station_id}/nowplaying",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminDebugLogResult
    );

    /// <summary>
    /// Run the media sync for this station without skipping cleanup when its storage shows no files.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /admin/debug/station/{station_id}/sync-media-allow-empty-storage</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAdminDebugLogResult> AdminDebugSyncStationMediaAllowEmptyStorage { get; } = new
    (
        operationId: "adminDebugSyncStationMediaAllowEmptyStorage",
        method: HttpMethod.Put,
        pathTemplate: "/admin/debug/station/{station_id}/sync-media-allow-empty-storage",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminDebugLogResult
    );

    /// <summary>
    /// List all message queues.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/debug/queues</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastAdminDebugQueue>> GetAdminDebugQueues { get; } = new
    (
        operationId: "getAdminDebugQueues",
        method: HttpMethod.Get,
        pathTemplate: "/admin/debug/queues",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastAdminDebugQueue
    );

    /// <summary>
    /// List all stations with their debug links.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/debug/stations</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastAdminDebugStation>> GetAdminDebugStations { get; } = new
    (
        operationId: "getAdminDebugStations",
        method: HttpMethod.Get,
        pathTemplate: "/admin/debug/stations",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastAdminDebugStation
    );

    /// <summary>
    /// List all sync tasks and details about their run times.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/debug/sync-tasks</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastAdminDebugSyncTask>> GetAdminDebugSyncTasks { get; } = new
    (
        operationId: "getAdminDebugSyncTasks",
        method: HttpMethod.Get,
        pathTemplate: "/admin/debug/sync-tasks",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastAdminDebugSyncTask
    );

    /// <summary>
    /// Manually run a Telnet command on a station backend.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /admin/debug/station/{station_id}/telnet</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastAdminDebugTelnetUpdateRequest, AzuraCastAdminDebugLogResult> PutAdminDebugTelnetCommand { get; } = new
    (
        operationId: "putAdminDebugTelnetCommand",
        method: HttpMethod.Put,
        pathTemplate: "/admin/debug/station/{station_id}/telnet",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastAdminDebugTelnetUpdateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminDebugLogResult
    );
}
