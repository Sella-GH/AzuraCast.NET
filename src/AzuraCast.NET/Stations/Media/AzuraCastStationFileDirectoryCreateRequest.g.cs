// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The body of a request that creates a <c language="text">Api_Station_FileMakeDirectory</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationFileDirectoryCreateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">currentDirectory</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("currentDirectory")]
    public string? CurrentDirectory
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    public required string Name
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "currentDirectory" => _setProperties.IsMarked(0),
            "name" => _setProperties.IsMarked(1),
            _ => true
        };
}
