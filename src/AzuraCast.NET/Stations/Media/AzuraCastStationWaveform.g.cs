// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The <c language="text">Api_Station_Waveform</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationWaveform
{
    /// <summary>
    /// The <c language="text">data</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastDoubleOrDoubleList> Data { get; init; }

    /// <summary>
    /// The <c language="text">source</c> property of the AzuraCast API.
    /// </summary>
    public string Source
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">channels</c> property of the AzuraCast API.
    /// </summary>
    public long Channels { get; init; }

    /// <summary>
    /// The <c language="text">sample_rate</c> property of the AzuraCast API.
    /// </summary>
    public long SampleRate { get; init; }

    /// <summary>
    /// The <c language="text">length</c> property of the AzuraCast API.
    /// </summary>
    public long Length { get; init; }
}
