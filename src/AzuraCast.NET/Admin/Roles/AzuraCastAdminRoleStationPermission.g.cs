// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api.Admin.Roles;

/// <summary>
/// The <c language="text">Api_Admin_RoleStationPermission</c> schema of the AzuraCast API.
/// </summary>
[SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "The name follows the schema in the AzuraCast API, and the type is a plain record, not a .NET Permission (2026-12-13).")]
public sealed record class AzuraCastAdminRoleStationPermission
{
    /// <summary>
    /// The station ID.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">permissions</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationPermission> Permissions { get; init; }
}
