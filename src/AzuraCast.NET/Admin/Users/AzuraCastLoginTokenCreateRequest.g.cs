// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Users;

/// <summary>
/// The body of a request that creates a <c language="text">Api_Admin_NewLoginToken</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastLoginTokenCreateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// User ID or e-mail address.
    /// </summary>
    public required AzuraCastInt64OrString User
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">type</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastLoginTokenType? Type
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">comment</c> property of the AzuraCast API.
    /// </summary>
    /// <example>SSO Login</example>
    public string? Comment
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <c language="text">expires_minutes</c> property of the AzuraCast API.
    /// </summary>
    public long? ExpiresMinutes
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
            "user" => _setProperties.IsMarked(0),
            "type" => _setProperties.IsMarked(1),
            "comment" => _setProperties.IsMarked(2),
            "expires_minutes" => _setProperties.IsMarked(3),
            _ => true
        };
}
