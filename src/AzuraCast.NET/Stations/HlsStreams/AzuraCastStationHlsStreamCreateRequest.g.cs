// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.HlsStreams;

/// <summary>
/// The body of a request that creates a <c language="text">StationHlsStream</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationHlsStreamCreateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    /// <example>aac_lofi</example>
    public string? Name
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">format</c> property of the AzuraCast API.
    /// </summary>
    /// <example>aac</example>
    public AzuraCastHlsStreamProfile? Format
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">bitrate</c> property of the AzuraCast API.
    /// </summary>
    /// <example>128</example>
    public long? Bitrate
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "name" => _setProperties.IsMarked(0),
            "format" => _setProperties.IsMarked(1),
            "bitrate" => _setProperties.IsMarked(2),
            _ => true
        };
}
