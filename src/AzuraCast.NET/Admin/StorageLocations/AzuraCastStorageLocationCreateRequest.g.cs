// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.StorageLocations;

/// <summary>
/// The body of a request that creates a <c language="text">Api_Admin_StorageLocationCreate</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStorageLocationCreateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">type</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStorageLocationType Type
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">adapter</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStorageLocationAdapter Adapter
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The local path, if the local adapter is used, or path prefix for S3/remote adapters.
    /// </summary>
    /// <example>/var/azuracast/stations/azuratest_radio/media</example>
    public string? Path
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The credential key for S3 adapters.
    /// </summary>
    /// <example>your-key-here</example>
    [JsonPropertyName("s3CredentialKey")]
    public string? S3CredentialKey
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// The credential secret for S3 adapters.
    /// </summary>
    /// <example>your-secret-here</example>
    [JsonPropertyName("s3CredentialSecret")]
    public string? S3CredentialSecret
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    /// <summary>
    /// The region for S3 adapters.
    /// </summary>
    /// <example>your-region</example>
    [JsonPropertyName("s3Region")]
    public string? S3Region
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(5);
        }
    }

    /// <summary>
    /// The API version for S3 adapters.
    /// </summary>
    /// <example>latest</example>
    [JsonPropertyName("s3Version")]
    public string? S3Version
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(6);
        }
    }

    /// <summary>
    /// The S3 bucket name for S3 adapters.
    /// </summary>
    /// <example>your-bucket-name</example>
    [JsonPropertyName("s3Bucket")]
    public string? S3Bucket
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(7);
        }
    }

    /// <summary>
    /// The optional custom S3 endpoint S3 adapters.
    /// </summary>
    /// <example>https://example.com</example>
    [JsonPropertyName("s3Endpoint")]
    public string? S3Endpoint
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(8);
        }
    }

    /// <summary>
    /// The <c language="text">s3UsePathStyle</c> property of the AzuraCast API.
    /// </summary>
    /// <example>false</example>
    [JsonPropertyName("s3UsePathStyle")]
    public bool? S3UsePathStyle
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(9);
        }
    }

    /// <summary>
    /// The optional Dropbox App Key.
    /// </summary>
    [JsonPropertyName("dropboxAppKey")]
    public string? DropboxAppKey
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(10);
        }
    }

    /// <summary>
    /// The optional Dropbox App Secret.
    /// </summary>
    [JsonPropertyName("dropboxAppSecret")]
    public string? DropboxAppSecret
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(11);
        }
    }

    /// <summary>
    /// The optional Dropbox Auth Token.
    /// </summary>
    [JsonPropertyName("dropboxAuthToken")]
    public string? DropboxAuthToken
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(12);
        }
    }

    /// <summary>
    /// The host for SFTP adapters.
    /// </summary>
    /// <example>127.0.0.1</example>
    [JsonPropertyName("sftpHost")]
    public string? SftpHost
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(13);
        }
    }

    /// <summary>
    /// The username for SFTP adapters.
    /// </summary>
    /// <example>root</example>
    [JsonPropertyName("sftpUsername")]
    public string? SftpUsername
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(14);
        }
    }

    /// <summary>
    /// The password for SFTP adapters.
    /// </summary>
    /// <example>abc123</example>
    [JsonPropertyName("sftpPassword")]
    public string? SftpPassword
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(15);
        }
    }

    /// <summary>
    /// The port for SFTP adapters.
    /// </summary>
    /// <example>20</example>
    [JsonPropertyName("sftpPort")]
    public long? SftpPort
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(16);
        }
    }

    /// <summary>
    /// The private key for SFTP adapters.
    /// </summary>
    [JsonPropertyName("sftpPrivateKey")]
    public string? SftpPrivateKey
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(17);
        }
    }

    /// <summary>
    /// The private key pass phrase for SFTP adapters.
    /// </summary>
    [JsonPropertyName("sftpPrivateKeyPassPhrase")]
    public string? SftpPrivateKeyPassPhrase
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(18);
        }
    }

    /// <summary>
    /// The <c language="text">storageQuotaBytes</c> property of the AzuraCast API.
    /// </summary>
    /// <example>120000</example>
    [JsonPropertyName("storageQuotaBytes")]
    public JsonElement? StorageQuotaBytes
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(19);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "type" => _setProperties.IsMarked(0),
            "adapter" => _setProperties.IsMarked(1),
            "path" => _setProperties.IsMarked(2),
            "s3CredentialKey" => _setProperties.IsMarked(3),
            "s3CredentialSecret" => _setProperties.IsMarked(4),
            "s3Region" => _setProperties.IsMarked(5),
            "s3Version" => _setProperties.IsMarked(6),
            "s3Bucket" => _setProperties.IsMarked(7),
            "s3Endpoint" => _setProperties.IsMarked(8),
            "s3UsePathStyle" => _setProperties.IsMarked(9),
            "dropboxAppKey" => _setProperties.IsMarked(10),
            "dropboxAppSecret" => _setProperties.IsMarked(11),
            "dropboxAuthToken" => _setProperties.IsMarked(12),
            "sftpHost" => _setProperties.IsMarked(13),
            "sftpUsername" => _setProperties.IsMarked(14),
            "sftpPassword" => _setProperties.IsMarked(15),
            "sftpPort" => _setProperties.IsMarked(16),
            "sftpPrivateKey" => _setProperties.IsMarked(17),
            "sftpPrivateKeyPassPhrase" => _setProperties.IsMarked(18),
            "storageQuotaBytes" => _setProperties.IsMarked(19),
            _ => true
        };

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Type = {Type}");
        builder.Append(CultureInfo.CurrentCulture, $", Adapter = {Adapter}");
        builder.Append(CultureInfo.CurrentCulture, $", Path = {Path}");
        builder.Append(CultureInfo.CurrentCulture, $", S3Region = {S3Region}");
        builder.Append(CultureInfo.CurrentCulture, $", S3Version = {S3Version}");
        builder.Append(CultureInfo.CurrentCulture, $", S3Bucket = {S3Bucket}");
        builder.Append(CultureInfo.CurrentCulture, $", S3Endpoint = {S3Endpoint}");
        builder.Append(CultureInfo.CurrentCulture, $", S3UsePathStyle = {S3UsePathStyle}");
        builder.Append(CultureInfo.CurrentCulture, $", SftpHost = {SftpHost}");
        builder.Append(CultureInfo.CurrentCulture, $", SftpUsername = {SftpUsername}");
        builder.Append(CultureInfo.CurrentCulture, $", SftpPort = {SftpPort}");
        builder.Append(CultureInfo.CurrentCulture, $", StorageQuotaBytes = {StorageQuotaBytes}");
        return true;
    }
}
