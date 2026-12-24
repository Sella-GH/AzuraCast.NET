// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api.Stations.Streamers;

/// <summary>
/// The <c language="text">Api_StationScheduleStreamerEvent</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationScheduleStreamerEvent
{
    /// <summary>
    /// The unique identifier of the streamer.
    /// </summary>
    /// <example>1</example>
    public required long Id { get; init; }

    /// <summary>
    /// The streamer display name representing the event title.
    /// </summary>
    /// <example>Example Streamer</example>
    public required string Title { get; init; }

    /// <summary>
    /// The type of this schedule event.
    /// </summary>
    /// <example>streamer</example>
    public required string Type { get; init; }

    /// <summary>
    /// The start time of this schedule event, in ISO 8601 format.
    /// </summary>
    /// <example>2020-02-19T03:00:00-06:00</example>
    public required string Start { get; init; }

    /// <summary>
    /// The end time of this schedule event, in ISO 8601 format.
    /// </summary>
    /// <example>2020-02-19T05:00:00-06:00</example>
    public required string End { get; init; }

    /// <summary>
    /// The API URL used to edit the underlying streamer.
    /// </summary>
    /// <example>/api/station/1/streamer/1</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string EditUrl { get; init; }

    /// <summary>
    /// The streamer login username.
    /// </summary>
    /// <example>example_dj</example>
    public required string StreamerUsername { get; init; }

    /// <summary>
    /// Comments about the streamer.
    /// </summary>
    /// <example>Live every weekday evening.</example>
    public string? Comments { get; init; }

    /// <summary>
    /// Whether the streamer has custom artwork.
    /// </summary>
    /// <example>true</example>
    public required bool HasCustomArt { get; init; }

    /// <summary>
    /// The URL of the streamer artwork, if custom artwork is present.
    /// </summary>
    /// <example>/api/station/1/streamer/1/art/1.jpg</example>
    public string? Art { get; init; }
}
