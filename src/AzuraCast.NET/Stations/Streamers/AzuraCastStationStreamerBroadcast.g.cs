// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Streamers;

/// <summary>
/// The <c language="text">Api_StationStreamerBroadcast</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationStreamerBroadcast
{
    /// <summary>
    /// The <c language="text">links</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<string>))]
    public IReadOnlyDictionary<string, string> Links
    {
        get;
        init => field = value ?? new Dictionary<string, string>(StringComparer.Ordinal);
    } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">timestampStart</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("timestampStart")]
    public required DateTimeOffset TimestampStart { get; init; }

    /// <summary>
    /// The <c language="text">timestampEnd</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("timestampEnd")]
    public DateTimeOffset? TimestampEnd { get; init; }

    /// <summary>
    /// The <c language="text">streamer</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastStationStreamerReference? Streamer { get; init; }

    /// <summary>
    /// The <c language="text">recording</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastStationStreamerBroadcastRecording? Recording { get; init; }
}
