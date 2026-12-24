// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Admin.Roles;

/// <summary>
/// The <c language="text">Api_Admin_RolePermissions</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminRolePermissions
{
    /// <summary>
    /// The <c language="text">global</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastGlobalPermission> Global { get; init; }

    /// <summary>
    /// The <c language="text">station</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastAdminRoleStationPermission> Station { get; init; }
}
