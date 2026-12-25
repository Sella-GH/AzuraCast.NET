// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.MountPoints;

/// <summary>
/// The body of a request that updates a <c language="text">StationMount</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationMountUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    /// <example>/radio.mp3</example>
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
    /// The <c language="text">display_name</c> property of the AzuraCast API.
    /// </summary>
    /// <example>128kbps MP3</example>
    public string? DisplayName
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">is_visible_on_public_pages</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    public bool? IsVisibleOnPublicPages
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <c language="text">is_default</c> property of the AzuraCast API.
    /// </summary>
    /// <example>false</example>
    public bool? IsDefault
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// The <c language="text">is_public</c> property of the AzuraCast API.
    /// </summary>
    /// <example>false</example>
    public bool? IsPublic
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    /// <summary>
    /// The <c language="text">fallback_mount</c> property of the AzuraCast API.
    /// </summary>
    /// <example>/error.mp3</example>
    public string? FallbackMount
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(5);
        }
    }

    /// <summary>
    /// The <c language="text">relay_url</c> property of the AzuraCast API.
    /// </summary>
    /// <example>https://radio.example.com:8000/radio.mp3</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? RelayUrl
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(6);
        }
    }

    /// <summary>
    /// The <c language="text">authhash</c> property of the AzuraCast API.
    /// </summary>
    public string? Authhash
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(7);
        }
    }

    /// <summary>
    /// The <c language="text">max_listener_duration</c> property of the AzuraCast API.
    /// </summary>
    /// <example>43200</example>
    public long? MaxListenerDuration
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(8);
        }
    }

    /// <summary>
    /// The <c language="text">enable_autodj</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    public bool? EnableAutodj
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(9);
        }
    }

    /// <summary>
    /// The <c language="text">autodj_format</c> property of the AzuraCast API.
    /// </summary>
    /// <example>mp3</example>
    public AzuraCastStreamFormat? AutodjFormat
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(10);
        }
    }

    /// <summary>
    /// The <c language="text">autodj_bitrate</c> property of the AzuraCast API.
    /// </summary>
    /// <example>128</example>
    public long? AutodjBitrate
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(11);
        }
    }

    /// <summary>
    /// The <c language="text">custom_listen_url</c> property of the AzuraCast API.
    /// </summary>
    /// <example>https://custom-listen-url.example.com/stream.mp3</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? CustomListenUrl
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(12);
        }
    }

    /// <summary>
    /// The <c language="text">frontend_config</c> property of the AzuraCast API.
    /// </summary>
    public string? FrontendConfig
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(13);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "name" => _setProperties.IsMarked(0),
            "display_name" => _setProperties.IsMarked(1),
            "is_visible_on_public_pages" => _setProperties.IsMarked(2),
            "is_default" => _setProperties.IsMarked(3),
            "is_public" => _setProperties.IsMarked(4),
            "fallback_mount" => _setProperties.IsMarked(5),
            "relay_url" => _setProperties.IsMarked(6),
            "authhash" => _setProperties.IsMarked(7),
            "max_listener_duration" => _setProperties.IsMarked(8),
            "enable_autodj" => _setProperties.IsMarked(9),
            "autodj_format" => _setProperties.IsMarked(10),
            "autodj_bitrate" => _setProperties.IsMarked(11),
            "custom_listen_url" => _setProperties.IsMarked(12),
            "frontend_config" => _setProperties.IsMarked(13),
            _ => true
        };

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Name = {Name}");
        builder.Append(CultureInfo.CurrentCulture, $", DisplayName = {DisplayName}");
        builder.Append(CultureInfo.CurrentCulture, $", IsVisibleOnPublicPages = {IsVisibleOnPublicPages}");
        builder.Append(CultureInfo.CurrentCulture, $", IsDefault = {IsDefault}");
        builder.Append(CultureInfo.CurrentCulture, $", IsPublic = {IsPublic}");
        builder.Append(CultureInfo.CurrentCulture, $", FallbackMount = {FallbackMount}");
        builder.Append(CultureInfo.CurrentCulture, $", RelayUrl = {RelayUrl}");
        builder.Append(CultureInfo.CurrentCulture, $", MaxListenerDuration = {MaxListenerDuration}");
        builder.Append(CultureInfo.CurrentCulture, $", EnableAutodj = {EnableAutodj}");
        builder.Append(CultureInfo.CurrentCulture, $", AutodjFormat = {AutodjFormat}");
        builder.Append(CultureInfo.CurrentCulture, $", AutodjBitrate = {AutodjBitrate}");
        builder.Append(CultureInfo.CurrentCulture, $", CustomListenUrl = {CustomListenUrl}");
        builder.Append(CultureInfo.CurrentCulture, $", FrontendConfig = {FrontendConfig}");
        return true;
    }
}
