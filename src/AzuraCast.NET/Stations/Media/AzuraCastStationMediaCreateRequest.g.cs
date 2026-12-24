// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The body of a request that creates a <c language="text">Api_UploadFile</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationMediaCreateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The destination path of the uploaded file.
    /// </summary>
    /// <example>relative/path/to/file.mp3</example>
    public required string Path
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The base64-encoded contents of the file to upload.
    /// </summary>
    public required string File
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
            "path" => _setProperties.IsMarked(0),
            "file" => _setProperties.IsMarked(1),
            _ => true
        };
}
