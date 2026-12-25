// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Globalization;
using System.Text;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">StationFrontendConfiguration</c> schema of the AzuraCast API.
/// </summary>
/// <remarks>
/// This is the request form.
/// </remarks>
public sealed record class AzuraCastStationFrontendConfigurationRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">custom_config</c> property of the AzuraCast API.
    /// </summary>
    public string? CustomConfig
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">source_pw</c> property of the AzuraCast API.
    /// </summary>
    public string? SourcePw
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">admin_pw</c> property of the AzuraCast API.
    /// </summary>
    public string? AdminPw
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <c language="text">relay_pw</c> property of the AzuraCast API.
    /// </summary>
    public string? RelayPw
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// The <c language="text">streamer_pw</c> property of the AzuraCast API.
    /// </summary>
    public string? StreamerPw
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    /// <summary>
    /// The <c language="text">port</c> property of the AzuraCast API.
    /// </summary>
    public long? Port
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(5);
        }
    }

    /// <summary>
    /// The <c language="text">max_listeners</c> property of the AzuraCast API.
    /// </summary>
    public long? MaxListeners
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(6);
        }
    }

    /// <summary>
    /// The <c language="text">banned_ips</c> property of the AzuraCast API.
    /// </summary>
    public string? BannedIps
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(7);
        }
    }

    /// <summary>
    /// The <c language="text">banned_user_agents</c> property of the AzuraCast API.
    /// </summary>
    public string? BannedUserAgents
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(8);
        }
    }

    /// <summary>
    /// The <c language="text">banned_countries</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<string>? BannedCountries
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(9);
        }
    }

    /// <summary>
    /// The <c language="text">allowed_ips</c> property of the AzuraCast API.
    /// </summary>
    public string? AllowedIps
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(10);
        }
    }

    /// <summary>
    /// The <c language="text">sc_license_id</c> property of the AzuraCast API.
    /// </summary>
    public string? ScLicenseId
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(11);
        }
    }

    /// <summary>
    /// The <c language="text">sc_user_id</c> property of the AzuraCast API.
    /// </summary>
    public string? ScUserId
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(12);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "custom_config" => _setProperties.IsMarked(0),
            "source_pw" => _setProperties.IsMarked(1),
            "admin_pw" => _setProperties.IsMarked(2),
            "relay_pw" => _setProperties.IsMarked(3),
            "streamer_pw" => _setProperties.IsMarked(4),
            "port" => _setProperties.IsMarked(5),
            "max_listeners" => _setProperties.IsMarked(6),
            "banned_ips" => _setProperties.IsMarked(7),
            "banned_user_agents" => _setProperties.IsMarked(8),
            "banned_countries" => _setProperties.IsMarked(9),
            "allowed_ips" => _setProperties.IsMarked(10),
            "sc_license_id" => _setProperties.IsMarked(11),
            "sc_user_id" => _setProperties.IsMarked(12),
            _ => true
        };

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"CustomConfig = {CustomConfig}");
        builder.Append(CultureInfo.CurrentCulture, $", Port = {Port}");
        builder.Append(CultureInfo.CurrentCulture, $", MaxListeners = {MaxListeners}");
        builder.Append(CultureInfo.CurrentCulture, $", BannedIps = {BannedIps}");
        builder.Append(CultureInfo.CurrentCulture, $", BannedUserAgents = {BannedUserAgents}");
        builder.Append(CultureInfo.CurrentCulture, $", BannedCountries = {BannedCountries}");
        builder.Append(CultureInfo.CurrentCulture, $", AllowedIps = {AllowedIps}");
        builder.Append(CultureInfo.CurrentCulture, $", ScUserId = {ScUserId}");
        return true;
    }
}
