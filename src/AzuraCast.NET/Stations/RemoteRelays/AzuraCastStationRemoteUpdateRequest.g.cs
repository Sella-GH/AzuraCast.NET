// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.RemoteRelays;

/// <summary>
/// The body of a request that updates a <c language="text">StationRemote</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationRemoteUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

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
            _setProperties.Mark(0);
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
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">type</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastRemoteAdapter? Type
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <c language="text">enable_autodj</c> property of the AzuraCast API.
    /// </summary>
    /// <example>false</example>
    public bool? EnableAutodj
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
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
            _setProperties.Mark(4);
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
            _setProperties.Mark(5);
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
            _setProperties.Mark(6);
        }
    }

    /// <summary>
    /// The <c language="text">url</c> property of the AzuraCast API.
    /// </summary>
    /// <example>https://custom-url.example.com</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? Url
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(7);
        }
    }

    /// <summary>
    /// The <c language="text">mount</c> property of the AzuraCast API.
    /// </summary>
    /// <example>/stream.mp3</example>
    public string? Mount
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(8);
        }
    }

    /// <summary>
    /// The <c language="text">admin_password</c> property of the AzuraCast API.
    /// </summary>
    /// <example>password</example>
    public string? AdminPassword
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(9);
        }
    }

    /// <summary>
    /// The <c language="text">source_port</c> property of the AzuraCast API.
    /// </summary>
    /// <example>8000</example>
    public long? SourcePort
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(10);
        }
    }

    /// <summary>
    /// The <c language="text">source_mount</c> property of the AzuraCast API.
    /// </summary>
    /// <example>/</example>
    public string? SourceMount
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(11);
        }
    }

    /// <summary>
    /// The <c language="text">source_username</c> property of the AzuraCast API.
    /// </summary>
    /// <example>source</example>
    public string? SourceUsername
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(12);
        }
    }

    /// <summary>
    /// The <c language="text">source_password</c> property of the AzuraCast API.
    /// </summary>
    /// <example>password</example>
    public string? SourcePassword
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(13);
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
            _setProperties.Mark(14);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "display_name" => _setProperties.IsMarked(0),
            "is_visible_on_public_pages" => _setProperties.IsMarked(1),
            "type" => _setProperties.IsMarked(2),
            "enable_autodj" => _setProperties.IsMarked(3),
            "autodj_format" => _setProperties.IsMarked(4),
            "autodj_bitrate" => _setProperties.IsMarked(5),
            "custom_listen_url" => _setProperties.IsMarked(6),
            "url" => _setProperties.IsMarked(7),
            "mount" => _setProperties.IsMarked(8),
            "admin_password" => _setProperties.IsMarked(9),
            "source_port" => _setProperties.IsMarked(10),
            "source_mount" => _setProperties.IsMarked(11),
            "source_username" => _setProperties.IsMarked(12),
            "source_password" => _setProperties.IsMarked(13),
            "is_public" => _setProperties.IsMarked(14),
            _ => true
        };

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"DisplayName = {DisplayName}");
        builder.Append(CultureInfo.CurrentCulture, $", IsVisibleOnPublicPages = {IsVisibleOnPublicPages}");
        builder.Append(CultureInfo.CurrentCulture, $", Type = {Type}");
        builder.Append(CultureInfo.CurrentCulture, $", EnableAutodj = {EnableAutodj}");
        builder.Append(CultureInfo.CurrentCulture, $", AutodjFormat = {AutodjFormat}");
        builder.Append(CultureInfo.CurrentCulture, $", AutodjBitrate = {AutodjBitrate}");
        builder.Append(CultureInfo.CurrentCulture, $", CustomListenUrl = {CustomListenUrl}");
        builder.Append(CultureInfo.CurrentCulture, $", Url = {Url}");
        builder.Append(CultureInfo.CurrentCulture, $", Mount = {Mount}");
        builder.Append(CultureInfo.CurrentCulture, $", SourcePort = {SourcePort}");
        builder.Append(CultureInfo.CurrentCulture, $", SourceMount = {SourceMount}");
        builder.Append(CultureInfo.CurrentCulture, $", SourceUsername = {SourceUsername}");
        builder.Append(CultureInfo.CurrentCulture, $", IsPublic = {IsPublic}");
        return true;
    }
}
