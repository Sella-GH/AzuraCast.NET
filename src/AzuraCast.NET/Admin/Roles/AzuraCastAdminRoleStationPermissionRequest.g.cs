// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Roles;

/// <summary>
/// The <c language="text">Api_Admin_RoleStationPermission</c> schema of the AzuraCast API.
/// </summary>
/// <remarks>
/// This is the request form.
/// </remarks>
public sealed record class AzuraCastAdminRoleStationPermissionRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The station ID.
    /// </summary>
    public required long Id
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
    public required IReadOnlyList<AzuraCastStationPermission> Permissions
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
            "id" => _setProperties.IsMarked(0),
            "permissions" => _setProperties.IsMarked(1),
            _ => true
        };
}
