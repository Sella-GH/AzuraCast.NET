// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.SftpUsers;

/// <summary>
/// The body of a request that creates a <c language="text">SftpUser</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastSftpUserCreateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">username</c> property of the AzuraCast API.
    /// </summary>
    public string? Username
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">password</c> property of the AzuraCast API.
    /// </summary>
    public string? Password
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">publicKeys</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("publicKeys")]
    public string? PublicKeys
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "username" => _setProperties.IsMarked(0),
            "password" => _setProperties.IsMarked(1),
            "publicKeys" => _setProperties.IsMarked(2),
            _ => true
        };

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Username = {Username}");
        builder.Append(CultureInfo.CurrentCulture, $", PublicKeys = {PublicKeys}");
        return true;
    }
}
