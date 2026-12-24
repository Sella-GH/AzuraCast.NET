// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Account;

/// <summary>
/// The body of a request that updates a <c language="text">Api_Account_ChangePassword</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastChangePasswordRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The current account password.
    /// </summary>
    public required string CurrentPassword
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The new account password.
    /// </summary>
    public required string NewPassword
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "current_password" => _setProperties.IsMarked(0),
            "new_password" => _setProperties.IsMarked(1),
            _ => true
        };
}
