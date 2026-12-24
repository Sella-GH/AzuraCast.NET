// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The body of a request that creates a <c language="text">Api_Admin_NewApiKey</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminApiKeyCreateRequest : IAzuraCastRequestBody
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
    /// The <c language="text">comment</c> property of the AzuraCast API.
    /// </summary>
    /// <example>Admin-generated API key</example>
    public string? Comment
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
            "user" => _setProperties.IsMarked(0),
            "comment" => _setProperties.IsMarked(1),
            _ => true
        };
}
