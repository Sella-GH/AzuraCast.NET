// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhookConfig_Email</c> schema of the AzuraCast API.
/// </summary>
/// <remarks>
/// This is the request form.
/// </remarks>
public sealed record class AzuraCastStationWebhookConfigEmailRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">to</c> property of the AzuraCast API.
    /// </summary>
    public string? To
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">subject</c> property of the AzuraCast API.
    /// </summary>
    public string? Subject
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
    /// The <c language="text">rate_limit</c> property of the AzuraCast API.
    /// </summary>
    public JsonElement? RateLimit
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "to" => _setProperties.IsMarked(0),
            "subject" => _setProperties.IsMarked(1),
            "message" => _setProperties.IsMarked(2),
            "rate_limit" => _setProperties.IsMarked(3),
            _ => true
        };
}
