// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The body of the request <c language="text">postStationPlaylistClone</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastPlaylistCloneRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The name of the newly cloned playlist.
    /// </summary>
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
    /// Which parts of the original playlist to clone.
    /// </summary>
    [JsonPropertyName("clone")]
    public IReadOnlyList<AzuraCastPlaylistClonePart>? Parts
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
            "name" => _setProperties.IsMarked(0),
            "clone" => _setProperties.IsMarked(1),
            _ => true
        };
}
