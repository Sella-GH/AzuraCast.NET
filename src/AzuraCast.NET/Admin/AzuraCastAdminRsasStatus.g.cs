// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The <c language="text">Api_Admin_RsasStatus</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminRsasStatus
{
    /// <summary>
    /// The <c language="text">version</c> property of the AzuraCast API.
    /// </summary>
    public string? Version { get; init; }

    /// <summary>
    /// The <c language="text">hasLicense</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("hasLicense")]
    public required bool HasLicense { get; init; }
}
