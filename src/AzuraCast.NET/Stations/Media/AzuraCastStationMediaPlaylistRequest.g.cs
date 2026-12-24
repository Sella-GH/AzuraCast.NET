// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The <c language="text">Api_StationMediaPlaylist</c> schema of the AzuraCast API.
/// </summary>
/// <remarks>
/// This is the request form.
/// </remarks>
public sealed record class AzuraCastStationMediaPlaylistRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The playlist identifier.
    /// </summary>
    /// <example>1</example>
    public long? Id
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The position of the file in the playlist, which the server reads only when the request adds the file to the playlist.
    /// </summary>
    /// <remarks>
    /// A playlist that already holds the file keeps its position.
    /// With 0 or without a weight the file goes to the end of a sequential playlist, and a shuffled or random playlist takes a random position from 1 to the weight.
    /// A negative weight fails for a shuffled or random playlist with status 500.
    /// </remarks>
    public long? Weight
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
            "id" => _setProperties.IsMarked(0),
            "weight" => _setProperties.IsMarked(1),
            _ => true
        };
}
