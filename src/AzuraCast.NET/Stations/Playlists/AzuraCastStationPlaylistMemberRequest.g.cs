// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The <c language="text">Api_Station_PlaylistMember</c> schema of the AzuraCast API.
/// </summary>
/// <remarks>
/// This is the request form.
/// </remarks>
public sealed record class AzuraCastStationPlaylistMemberRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The id of the member playlist.
    /// </summary>
    public required long Id
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">weight</c> property of the AzuraCast API.
    /// </summary>
    public long? Weight
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">consecutive_plays</c> property of the AzuraCast API.
    /// </summary>
    public long? ConsecutivePlays
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <c language="text">play_full_cycle</c> property of the AzuraCast API.
    /// </summary>
    public bool? PlayFullCycle
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// The <c language="text">preserve_queue_on_recursive_reset</c> property of the AzuraCast API.
    /// </summary>
    public bool? PreserveQueueOnRecursiveReset
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    /// <summary>
    /// The <c language="text">allowed_requests</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastPlaylistGroupAllowedRequests? AllowedRequests
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(5);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "id" => _setProperties.IsMarked(0),
            "weight" => _setProperties.IsMarked(1),
            "consecutive_plays" => _setProperties.IsMarked(2),
            "play_full_cycle" => _setProperties.IsMarked(3),
            "preserve_queue_on_recursive_reset" => _setProperties.IsMarked(4),
            "allowed_requests" => _setProperties.IsMarked(5),
            _ => true
        };
}
