// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The body of a request that creates a <c language="text">Api_Station_Waveform</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationWaveformCreateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">data</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastDoubleOrDoubleList> Data
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">source</c> property of the AzuraCast API.
    /// </summary>
    public string? Source
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">channels</c> property of the AzuraCast API.
    /// </summary>
    public long? Channels
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <c language="text">sample_rate</c> property of the AzuraCast API.
    /// </summary>
    public long? SampleRate
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// The <c language="text">length</c> property of the AzuraCast API.
    /// </summary>
    public long? Length
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "data" => _setProperties.IsMarked(0),
            "source" => _setProperties.IsMarked(1),
            "channels" => _setProperties.IsMarked(2),
            "sample_rate" => _setProperties.IsMarked(3),
            "length" => _setProperties.IsMarked(4),
            _ => true
        };
}
