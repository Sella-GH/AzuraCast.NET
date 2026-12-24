// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The body of a request that updates a <c language="text">Api_Station_PlaylistOrderRequest</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationPlaylistOrderUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The position of every playlist item, keyed by the id of the item.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<long>))]
    public IReadOnlyDictionary<string, long>? Order
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "order" => _setProperties.IsMarked(0),
            _ => true
        };
}
