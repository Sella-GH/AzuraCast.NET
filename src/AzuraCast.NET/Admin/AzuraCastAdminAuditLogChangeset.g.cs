// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Globalization;
using System.Text;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The <c language="text">Api_Admin_AuditLogChangeset</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminAuditLogChangeset
{
    /// <summary>
    /// The <c language="text">field</c> property of the AzuraCast API.
    /// </summary>
    public required string Field { get; init; }

    /// <summary>
    /// The <c language="text">from</c> property of the AzuraCast API.
    /// </summary>
    public required string From { get; init; }

    /// <summary>
    /// The <c language="text">to</c> property of the AzuraCast API.
    /// </summary>
    public required string To { get; init; }

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Field = {Field}");
        return true;
    }
}
