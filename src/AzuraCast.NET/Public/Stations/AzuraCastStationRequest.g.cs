// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;

#pragma warning disable CA1716 // Public is the name of the area in the API's own tags (2026-12-13).
namespace AzuraCast.Api.Public.Stations;
#pragma warning restore CA1716

/// <summary>
/// The <c language="text">Api_StationRequest</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationRequest
{
    /// <summary>
    /// Requestable ID unique identifier.
    /// </summary>
    /// <example>1</example>
    public string RequestId
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// URL to directly submit request.
    /// </summary>
    /// <example>/api/station/1/request/1</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string RequestUrl
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">song</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastSong Song { get; init; }
}
