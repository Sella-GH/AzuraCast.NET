// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.SftpUsers;

/// <summary>
/// The <c language="text">SftpUser</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastSftpUser
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">username</c> property of the AzuraCast API.
    /// </summary>
    public string Username
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">password</c> property of the AzuraCast API.
    /// </summary>
    public string Password
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">publicKeys</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("publicKeys")]
    public string? PublicKeys { get; init; }

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Id = {Id}");
        builder.Append(CultureInfo.CurrentCulture, $", Username = {Username}");
        builder.Append(CultureInfo.CurrentCulture, $", PublicKeys = {PublicKeys}");
        return true;
    }
}
