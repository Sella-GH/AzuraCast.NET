// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The body of a request that updates a <c language="text">Api_Station_PlaylistApplyToRequest</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationPlaylistApplyToUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// Whether to copy the playlist for every directory instead of applying the playlist itself.
    /// </summary>
    [JsonPropertyName("copyPlaylist")]
    public bool? CopyPlaylist
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">directories</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<string>? Directories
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
            "copyPlaylist" => _setProperties.IsMarked(0),
            "directories" => _setProperties.IsMarked(1),
            _ => true
        };
}
