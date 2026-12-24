// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">Api_StationSchedule</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationScheduleEntry
{
    /// <summary>
    /// Unique identifier for this schedule entry.
    /// </summary>
    /// <example>1</example>
    public long Id { get; init; }

    /// <summary>
    /// The type of this schedule entry.
    /// </summary>
    /// <example>playlist</example>
    public AzuraCastStationScheduleEntryType Type { get; init; }

    /// <summary>
    /// Either the playlist or streamer's display name.
    /// </summary>
    /// <example>Example Schedule Entry</example>
    public string Name
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The name of the event.
    /// </summary>
    /// <example>Example Schedule Entry</example>
    public string Title
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The full name of the type and name combined.
    /// </summary>
    /// <example>Playlist: Example Schedule Entry</example>
    public string Description
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The start time of the schedule entry, in UNIX format.
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset StartTimestamp { get; init; }

    /// <summary>
    /// The start time of the schedule entry, in ISO 8601 format.
    /// </summary>
    /// <example>2020-02-19T03:00:00-06:00</example>
    public string Start
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The end time of the schedule entry, in UNIX format.
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset EndTimestamp { get; init; }

    /// <summary>
    /// The end time of the schedule entry, in ISO 8601 format.
    /// </summary>
    /// <example>2020-02-19T05:00:00-06:00</example>
    public string End
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// Whether the event is currently ongoing.
    /// </summary>
    /// <example>true</example>
    public bool IsNow { get; init; }
}
