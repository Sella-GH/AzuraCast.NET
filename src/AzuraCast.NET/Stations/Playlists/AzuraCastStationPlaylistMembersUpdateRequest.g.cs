// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The body of a request that updates a <c language="text">Api_Station_PlaylistMembers</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationPlaylistMembersUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">members</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationPlaylistMemberRequest> Members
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
            "members" => _setProperties.IsMarked(0),
            _ => true
        };
}
