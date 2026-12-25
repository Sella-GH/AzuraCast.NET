// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.Json;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhookConfig_Discord</c> schema of the AzuraCast API.
/// </summary>
/// <remarks>
/// This is the request form.
/// </remarks>
public sealed record class AzuraCastStationWebhookConfigDiscordRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">webhook_url</c> property of the AzuraCast API.
    /// </summary>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? WebhookUrl
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">content</c> property of the AzuraCast API.
    /// </summary>
    public string? Content
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">title</c> property of the AzuraCast API.
    /// </summary>
    public string? Title
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <c language="text">description</c> property of the AzuraCast API.
    /// </summary>
    public string? Description
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// The <c language="text">url</c> property of the AzuraCast API.
    /// </summary>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? Url
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    /// <summary>
    /// The <c language="text">author</c> property of the AzuraCast API.
    /// </summary>
    public string? Author
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(5);
        }
    }

    /// <summary>
    /// The <c language="text">thumbnail</c> property of the AzuraCast API.
    /// </summary>
    public string? Thumbnail
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(6);
        }
    }

    /// <summary>
    /// The <c language="text">footer</c> property of the AzuraCast API.
    /// </summary>
    public string? Footer
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(7);
        }
    }

    /// <summary>
    /// The <c language="text">color</c> property of the AzuraCast API.
    /// </summary>
    public string? Color
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(8);
        }
    }

    /// <summary>
    /// The <c language="text">include_timestamp</c> property of the AzuraCast API.
    /// </summary>
    public bool? IncludeTimestamp
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(9);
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
            _setProperties.Mark(10);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "webhook_url" => _setProperties.IsMarked(0),
            "content" => _setProperties.IsMarked(1),
            "title" => _setProperties.IsMarked(2),
            "description" => _setProperties.IsMarked(3),
            "url" => _setProperties.IsMarked(4),
            "author" => _setProperties.IsMarked(5),
            "thumbnail" => _setProperties.IsMarked(6),
            "footer" => _setProperties.IsMarked(7),
            "color" => _setProperties.IsMarked(8),
            "include_timestamp" => _setProperties.IsMarked(9),
            "rate_limit" => _setProperties.IsMarked(10),
            _ => true
        };

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Content = {Content}");
        builder.Append(CultureInfo.CurrentCulture, $", Title = {Title}");
        builder.Append(CultureInfo.CurrentCulture, $", Description = {Description}");
        builder.Append(CultureInfo.CurrentCulture, $", Url = {Url}");
        builder.Append(CultureInfo.CurrentCulture, $", Author = {Author}");
        builder.Append(CultureInfo.CurrentCulture, $", Thumbnail = {Thumbnail}");
        builder.Append(CultureInfo.CurrentCulture, $", Footer = {Footer}");
        builder.Append(CultureInfo.CurrentCulture, $", Color = {Color}");
        builder.Append(CultureInfo.CurrentCulture, $", IncludeTimestamp = {IncludeTimestamp}");
        builder.Append(CultureInfo.CurrentCulture, $", RateLimit = {RateLimit}");
        return true;
    }
}
