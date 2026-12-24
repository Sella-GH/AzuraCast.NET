// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

#pragma warning disable CA1716 // Public is the name of the area in the API's own tags (2026-12-13).
namespace AzuraCast.Api.Public;
#pragma warning restore CA1716

/// <summary>
/// The <c language="text">Api_Time</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastTime
{
    /// <summary>
    /// The current UNIX timestamp.
    /// </summary>
    /// <example>1497652397</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// The <c language="text">utc_datetime</c> property of the AzuraCast API.
    /// </summary>
    /// <example>2017-06-16 10:33:17</example>
    public required string UtcDatetime { get; init; }

    /// <summary>
    /// The <c language="text">utc_date</c> property of the AzuraCast API.
    /// </summary>
    /// <example>June 16, 2017</example>
    public required string UtcDate { get; init; }

    /// <summary>
    /// The <c language="text">utc_time</c> property of the AzuraCast API.
    /// </summary>
    /// <example>10:33pm</example>
    public required string UtcTime { get; init; }

    /// <summary>
    /// The <c language="text">utc_json</c> property of the AzuraCast API.
    /// </summary>
    /// <example>2012-12-25T16:30:00.000000Z</example>
    public required string UtcJson { get; init; }
}
