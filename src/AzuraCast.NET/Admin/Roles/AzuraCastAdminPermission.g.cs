// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api.Admin.Roles;

/// <summary>
/// The <c language="text">Api_Admin_Permission</c> schema of the AzuraCast API.
/// </summary>
[SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "The name follows the schema in the AzuraCast API, and the type is a plain record, not a .NET Permission (2026-12-13).")]
public sealed record class AzuraCastAdminPermission
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    public required string Name { get; init; }
}
