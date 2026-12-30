// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Users;

/// <summary>
/// The body of the request <c language="text">editUser</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastUserUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">email</c> property of the AzuraCast API.
    /// </summary>
    /// <example>demo@example.com</example>
    public string? Email
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">auth_password</c> property of the AzuraCast API.
    /// </summary>
    public string? AuthPassword
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    /// <example>Demo Account</example>
    public string? Name
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <c language="text">locale</c> property of the AzuraCast API.
    /// </summary>
    /// <example>en_US</example>
    public string? Locale
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// The <c language="text">show_24_hour_time</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    [JsonPropertyName("show_24_hour_time")]
    public bool? Show24HourTime
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    /// <summary>
    /// The first day of the week in the web interface, from 0 for Sunday to 6 for Saturday, or null for the default of the system.
    /// </summary>
    /// <example>1</example>
    public long? StartOfWeek
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(5);
        }
    }

    /// <summary>
    /// The <c language="text">two_factor_secret</c> property of the AzuraCast API.
    /// </summary>
    /// <example>A1B2C3D4</example>
    public string? TwoFactorSecret
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(6);
        }
    }

    /// <summary>
    /// The <c language="text">roles</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<long>? Roles
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(7);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "email" => _setProperties.IsMarked(0),
            "auth_password" => _setProperties.IsMarked(1),
            "name" => _setProperties.IsMarked(2),
            "locale" => _setProperties.IsMarked(3),
            "show_24_hour_time" => _setProperties.IsMarked(4),
            "start_of_week" => _setProperties.IsMarked(5),
            "two_factor_secret" => _setProperties.IsMarked(6),
            "roles" => _setProperties.IsMarked(7),
            _ => true
        };

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Email = {Email}");
        builder.Append(CultureInfo.CurrentCulture, $", Name = {Name}");
        builder.Append(CultureInfo.CurrentCulture, $", Locale = {Locale}");
        builder.Append(CultureInfo.CurrentCulture, $", Show24HourTime = {Show24HourTime}");
        builder.Append(CultureInfo.CurrentCulture, $", StartOfWeek = {StartOfWeek}");
        builder.Append(CultureInfo.CurrentCulture, $", Roles = {Roles}");
        return true;
    }
}
