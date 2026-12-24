// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Roles;

/// <summary>
/// The <c language="text">Api_Admin_RolePermissions</c> schema of the AzuraCast API.
/// </summary>
/// <remarks>
/// This is the request form.
/// </remarks>
public sealed record class AzuraCastAdminRolePermissionsRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">global</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastGlobalPermission> Global
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">station</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastAdminRoleStationPermissionRequest> Station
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
            "global" => _setProperties.IsMarked(0),
            "station" => _setProperties.IsMarked(1),
            _ => true
        };
}
