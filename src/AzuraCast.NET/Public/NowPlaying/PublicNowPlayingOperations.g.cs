// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

#pragma warning disable CA1716 // Public is the name of the area in the API's own tags (2026-12-13).
namespace AzuraCast.Api.Public.NowPlaying;
#pragma warning restore CA1716

/// <summary>
/// The request descriptions of the operations of the <c language="text">Public/NowPlaying</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class PublicNowPlayingOperations
{
    /// <summary>
    /// The <c language="text">getAllNowPlaying</c> operation of the AzuraCast API.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /nowplaying</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastNowPlaying>> GetAllNowPlaying { get; } = new
    (
        operationId: "getAllNowPlaying",
        method: HttpMethod.Get,
        pathTemplate: "/nowplaying",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastNowPlaying
    );

    /// <summary>
    /// The <c language="text">getStationNowPlaying</c> operation of the AzuraCast API.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /nowplaying/{station_id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastNowPlaying> GetStationNowPlaying { get; } = new
    (
        operationId: "getStationNowPlaying",
        method: HttpMethod.Get,
        pathTemplate: "/nowplaying/{station_id}",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastNowPlaying
    );

    /// <summary>
    /// Always redirects to the current art for the given station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /nowplaying/{station_id}/art</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> GetStationNowPlayingArt { get; } = new
    (
        operationId: "getStationNowPlayingArt",
        method: HttpMethod.Get,
        pathTemplate: "/nowplaying/{station_id}/art",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Binary,
        responseTypeInfo: null
    );
}
