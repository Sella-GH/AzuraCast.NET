// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Globalization;
using System.Text;
using System.Text.Json;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhookConfig_Bluesky</c> schema of the AzuraCast API.
/// </summary>
/// <remarks>
/// This is the request form.
/// </remarks>
public sealed record class AzuraCastStationWebhookConfigBlueskyRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">handle</c> property of the AzuraCast API.
    /// </summary>
    public string? Handle
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">app_password</c> property of the AzuraCast API.
    /// </summary>
    public string? AppPassword
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">message</c> property of the AzuraCast API.
    /// </summary>
    public string? Message
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <c language="text">message_song_changed_live</c> property of the AzuraCast API.
    /// </summary>
    public string? MessageSongChangedLive
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// The <c language="text">message_live_connect</c> property of the AzuraCast API.
    /// </summary>
    public string? MessageLiveConnect
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    /// <summary>
    /// The <c language="text">message_live_disconnect</c> property of the AzuraCast API.
    /// </summary>
    public string? MessageLiveDisconnect
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(5);
        }
    }

    /// <summary>
    /// The <c language="text">message_station_offline</c> property of the AzuraCast API.
    /// </summary>
    public string? MessageStationOffline
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(6);
        }
    }

    /// <summary>
    /// The <c language="text">message_station_online</c> property of the AzuraCast API.
    /// </summary>
    public string? MessageStationOnline
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(7);
        }
    }

    /// <summary>
    /// The <c language="text">rate_limit</c> property of the AzuraCast API.
    /// </summary>
    public JsonElement? RateLimit
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(8);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "handle" => _setProperties.IsMarked(0),
            "app_password" => _setProperties.IsMarked(1),
            "message" => _setProperties.IsMarked(2),
            "message_song_changed_live" => _setProperties.IsMarked(3),
            "message_live_connect" => _setProperties.IsMarked(4),
            "message_live_disconnect" => _setProperties.IsMarked(5),
            "message_station_offline" => _setProperties.IsMarked(6),
            "message_station_online" => _setProperties.IsMarked(7),
            "rate_limit" => _setProperties.IsMarked(8),
            _ => true
        };

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Handle = {Handle}");
        builder.Append(CultureInfo.CurrentCulture, $", Message = {Message}");
        builder.Append(CultureInfo.CurrentCulture, $", MessageSongChangedLive = {MessageSongChangedLive}");
        builder.Append(CultureInfo.CurrentCulture, $", MessageLiveConnect = {MessageLiveConnect}");
        builder.Append(CultureInfo.CurrentCulture, $", MessageLiveDisconnect = {MessageLiveDisconnect}");
        builder.Append(CultureInfo.CurrentCulture, $", MessageStationOffline = {MessageStationOffline}");
        builder.Append(CultureInfo.CurrentCulture, $", MessageStationOnline = {MessageStationOnline}");
        builder.Append(CultureInfo.CurrentCulture, $", RateLimit = {RateLimit}");
        return true;
    }
}
