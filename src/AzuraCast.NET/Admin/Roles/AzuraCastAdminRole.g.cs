// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Roles;

/// <summary>
/// The <c language="text">Api_Admin_Role</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminRole
{
    /// <summary>
    /// The <c language="text">links</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<string>))]
    public IReadOnlyDictionary<string, string> Links
    {
        get;
        init => field = value ?? new Dictionary<string, string>(StringComparer.Ordinal);
    } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public long Id { get; init; }

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    /// <example>Super Administrator</example>
    public required string Name { get; init; }

    /// <summary>
    /// The <c language="text">permissions</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastAdminRolePermissions Permissions { get; init; }

    /// <summary>
    /// Whether this role is the protected "Super Administrator" role.
    /// </summary>
    public bool IsSuperAdmin { get; init; }
}
