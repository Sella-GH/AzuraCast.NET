// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Broadcasting;

/// <summary>
/// The body of a request that updates a <c language="text">Api_Station_LiquidsoapConfigContents</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationLiquidsoapConfigUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">custom_config_top</c> property of the AzuraCast API.
    /// </summary>
    public string? CustomConfigTop
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">custom_config_pre_playlists</c> property of the AzuraCast API.
    /// </summary>
    public string? CustomConfigPrePlaylists
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">custom_config_pre_fade</c> property of the AzuraCast API.
    /// </summary>
    public string? CustomConfigPreFade
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <c language="text">custom_config_pre_live</c> property of the AzuraCast API.
    /// </summary>
    public string? CustomConfigPreLive
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// The <c language="text">custom_config</c> property of the AzuraCast API.
    /// </summary>
    public string? CustomConfig
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    /// <summary>
    /// The <c language="text">custom_config_bottom</c> property of the AzuraCast API.
    /// </summary>
    public string? CustomConfigBottom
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
            "custom_config_top" => _setProperties.IsMarked(0),
            "custom_config_pre_playlists" => _setProperties.IsMarked(1),
            "custom_config_pre_fade" => _setProperties.IsMarked(2),
            "custom_config_pre_live" => _setProperties.IsMarked(3),
            "custom_config" => _setProperties.IsMarked(4),
            "custom_config_bottom" => _setProperties.IsMarked(5),
            _ => true
        };
}
