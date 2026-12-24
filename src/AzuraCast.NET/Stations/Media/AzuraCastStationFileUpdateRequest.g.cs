// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The body of a request that updates a <c language="text">Api_Station_FileRename</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationFileUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The current path of the file or directory.
    /// </summary>
    public required string File
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The new path of the file or directory.
    /// </summary>
    [JsonPropertyName("newPath")]
    public required string NewPath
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
            "file" => _setProperties.IsMarked(0),
            "newPath" => _setProperties.IsMarked(1),
            _ => true
        };
}
