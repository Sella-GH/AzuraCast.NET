// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.StorageLocations;

/// <summary>
/// The combination StorageLocation and Api_Admin_StorageLocation of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStorageLocation
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">type</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastStorageLocationType Type { get; init; }

    /// <summary>
    /// The <c language="text">adapter</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastStorageLocationAdapter Adapter { get; init; }

    /// <summary>
    /// The local path, if the local adapter is used, or path prefix for S3/remote adapters.
    /// </summary>
    /// <example>/var/azuracast/stations/azuratest_radio/media</example>
    public string Path
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The credential key for S3 adapters.
    /// </summary>
    /// <example>your-key-here</example>
    [JsonPropertyName("s3CredentialKey")]
    public string? S3CredentialKey { get; init; }

    /// <summary>
    /// The credential secret for S3 adapters.
    /// </summary>
    /// <example>your-secret-here</example>
    [JsonPropertyName("s3CredentialSecret")]
    public string? S3CredentialSecret { get; init; }

    /// <summary>
    /// The region for S3 adapters.
    /// </summary>
    /// <example>your-region</example>
    [JsonPropertyName("s3Region")]
    public string? S3Region { get; init; }

    /// <summary>
    /// The API version for S3 adapters.
    /// </summary>
    /// <example>latest</example>
    [JsonPropertyName("s3Version")]
    public string? S3Version { get; init; }

    /// <summary>
    /// The S3 bucket name for S3 adapters.
    /// </summary>
    /// <example>your-bucket-name</example>
    [JsonPropertyName("s3Bucket")]
    public string? S3Bucket { get; init; }

    /// <summary>
    /// The optional custom S3 endpoint S3 adapters.
    /// </summary>
    /// <example>https://example.com</example>
    [JsonPropertyName("s3Endpoint")]
    public string? S3Endpoint { get; init; }

    /// <summary>
    /// The <c language="text">s3UsePathStyle</c> property of the AzuraCast API.
    /// </summary>
    /// <example>false</example>
    [JsonPropertyName("s3UsePathStyle")]
    public bool? S3UsePathStyle { get; init; }

    /// <summary>
    /// The optional Dropbox App Key.
    /// </summary>
    [JsonPropertyName("dropboxAppKey")]
    public string? DropboxAppKey { get; init; }

    /// <summary>
    /// The optional Dropbox App Secret.
    /// </summary>
    [JsonPropertyName("dropboxAppSecret")]
    public string? DropboxAppSecret { get; init; }

    /// <summary>
    /// The optional Dropbox Auth Token.
    /// </summary>
    [JsonPropertyName("dropboxAuthToken")]
    public string? DropboxAuthToken { get; init; }

    /// <summary>
    /// The host for SFTP adapters.
    /// </summary>
    /// <example>127.0.0.1</example>
    [JsonPropertyName("sftpHost")]
    public string? SftpHost { get; init; }

    /// <summary>
    /// The username for SFTP adapters.
    /// </summary>
    /// <example>root</example>
    [JsonPropertyName("sftpUsername")]
    public string? SftpUsername { get; init; }

    /// <summary>
    /// The password for SFTP adapters.
    /// </summary>
    /// <example>abc123</example>
    [JsonPropertyName("sftpPassword")]
    public string? SftpPassword { get; init; }

    /// <summary>
    /// The port for SFTP adapters.
    /// </summary>
    /// <example>20</example>
    [JsonPropertyName("sftpPort")]
    public long? SftpPort { get; init; }

    /// <summary>
    /// The private key for SFTP adapters.
    /// </summary>
    [JsonPropertyName("sftpPrivateKey")]
    public string? SftpPrivateKey { get; init; }

    /// <summary>
    /// The private key pass phrase for SFTP adapters.
    /// </summary>
    [JsonPropertyName("sftpPrivateKeyPassPhrase")]
    public string? SftpPrivateKeyPassPhrase { get; init; }

    /// <summary>
    /// The <c language="text">storageQuotaBytes</c> property of the AzuraCast API.
    /// </summary>
    /// <example>120000</example>
    [JsonPropertyName("storageQuotaBytes")]
    public JsonElement? StorageQuotaBytes { get; init; }

    /// <summary>
    /// The <c language="text">storageQuota</c> property of the AzuraCast API.
    /// </summary>
    /// <example>50 GB</example>
    [JsonPropertyName("storageQuota")]
    public string? StorageQuota { get; init; }

    /// <summary>
    /// The <c language="text">storageUsedBytes</c> property of the AzuraCast API.
    /// </summary>
    /// <example>60000</example>
    [JsonPropertyName("storageUsedBytes")]
    public JsonElement? StorageUsedBytes { get; init; }

    /// <summary>
    /// The <c language="text">storageUsed</c> property of the AzuraCast API.
    /// </summary>
    /// <example>1 GB</example>
    [JsonPropertyName("storageUsed")]
    public string StorageUsed
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">storageAvailableBytes</c> property of the AzuraCast API.
    /// </summary>
    /// <example>120000</example>
    [JsonPropertyName("storageAvailableBytes")]
    public JsonElement? StorageAvailableBytes { get; init; }

    /// <summary>
    /// The <c language="text">storageAvailable</c> property of the AzuraCast API.
    /// </summary>
    /// <example>1 GB</example>
    [JsonPropertyName("storageAvailable")]
    public string StorageAvailable
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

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
    /// The <c language="text">storageUsedPercent</c> property of the AzuraCast API.
    /// </summary>
    /// <example>75</example>
    [JsonPropertyName("storageUsedPercent")]
    public long? StorageUsedPercent { get; init; }

    /// <summary>
    /// The <c language="text">isFull</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    [JsonPropertyName("isFull")]
    public bool IsFull { get; init; }

    /// <summary>
    /// The URI associated with the storage location.
    /// </summary>
    /// <example>/var/azuracast/www</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string Uri
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The stations using this storage location, if any.
    /// </summary>
    public IReadOnlyList<string>? Stations { get; init; }

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Id = {Id}");
        builder.Append(CultureInfo.CurrentCulture, $", Type = {Type}");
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
        builder.Append(CultureInfo.CurrentCulture, $", StorageQuota = {StorageQuota}");
        builder.Append(CultureInfo.CurrentCulture, $", StorageUsedBytes = {StorageUsedBytes}");
        builder.Append(CultureInfo.CurrentCulture, $", StorageUsed = {StorageUsed}");
        builder.Append(CultureInfo.CurrentCulture, $", StorageAvailableBytes = {StorageAvailableBytes}");
        builder.Append(CultureInfo.CurrentCulture, $", StorageAvailable = {StorageAvailable}");
        builder.Append(CultureInfo.CurrentCulture, $", Links = {Links}");
        builder.Append(CultureInfo.CurrentCulture, $", StorageUsedPercent = {StorageUsedPercent}");
        builder.Append(CultureInfo.CurrentCulture, $", IsFull = {IsFull}");
        builder.Append(CultureInfo.CurrentCulture, $", Uri = {Uri}");
        builder.Append(CultureInfo.CurrentCulture, $", Stations = {Stations}");
        return true;
    }
}
