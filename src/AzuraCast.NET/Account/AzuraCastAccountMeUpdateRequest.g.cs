// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Account;

/// <summary>
/// The body of a request that updates a <c language="text">Api_Account_MeEdit</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAccountMeUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">email</c> property of the AzuraCast API.
    /// </summary>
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
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    public string? Name
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">locale</c> property of the AzuraCast API.
    /// </summary>
    public string? Locale
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <c language="text">show_24_hour_time</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("show_24_hour_time")]
    public bool? Show24HourTime
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// The first day of the week in the web interface, from 0 for Sunday to 6 for Saturday, or null for the default of the system.
    /// </summary>
    public long? StartOfWeek
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "email" => _setProperties.IsMarked(0),
            "name" => _setProperties.IsMarked(1),
            "locale" => _setProperties.IsMarked(2),
            "show_24_hour_time" => _setProperties.IsMarked(3),
            "start_of_week" => _setProperties.IsMarked(4),
            _ => true
        };
}
