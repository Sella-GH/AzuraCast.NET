// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Roles;

/// <summary>
/// The body of a request that updates a <c language="text">Api_Admin_Role</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminRoleUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    /// <example>Super Administrator</example>
    public required string Name
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">permissions</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastAdminRolePermissionsRequest? Permissions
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
            "name" => _setProperties.IsMarked(0),
            "permissions" => _setProperties.IsMarked(1),
            _ => true
        };
}
