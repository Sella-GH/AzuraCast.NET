// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Globalization;
using System.Text;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The <c language="text">Api_Admin_GeoLiteStatus</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminGeoLiteStatus
{
    /// <summary>
    /// The <c language="text">version</c> property of the AzuraCast API.
    /// </summary>
    public string? Version { get; init; }

    /// <summary>
    /// The <c language="text">key</c> property of the AzuraCast API.
    /// </summary>
    public string? Key { get; init; }

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Version = {Version}");
        return true;
    }
}
