// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.Json;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhookConfig_Mastodon</c> schema of the AzuraCast API.
/// </summary>
/// <remarks>
/// This is the request form.
/// </remarks>
public sealed record class AzuraCastStationWebhookConfigMastodonRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">instance_url</c> property of the AzuraCast API.
    /// </summary>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? InstanceUrl
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">access_token</c> property of the AzuraCast API.
    /// </summary>
    public string? AccessToken
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">visibility</c> property of the AzuraCast API.
    /// </summary>
    public string? Visibility
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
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
            _setProperties.Mark(3);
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
            _setProperties.Mark(4);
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
            _setProperties.Mark(5);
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
            _setProperties.Mark(6);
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
            _setProperties.Mark(7);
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
            _setProperties.Mark(8);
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
            _setProperties.Mark(9);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "instance_url" => _setProperties.IsMarked(0),
            "access_token" => _setProperties.IsMarked(1),
            "visibility" => _setProperties.IsMarked(2),
            "message" => _setProperties.IsMarked(3),
            "message_song_changed_live" => _setProperties.IsMarked(4),
            "message_live_connect" => _setProperties.IsMarked(5),
            "message_live_disconnect" => _setProperties.IsMarked(6),
            "message_station_offline" => _setProperties.IsMarked(7),
            "message_station_online" => _setProperties.IsMarked(8),
            "rate_limit" => _setProperties.IsMarked(9),
            _ => true
        };

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"InstanceUrl = {InstanceUrl}");
        builder.Append(CultureInfo.CurrentCulture, $", Visibility = {Visibility}");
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
