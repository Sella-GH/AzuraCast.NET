// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Admin.StorageLocations;

/// <summary>
/// The kind of storage that a storage location uses.
/// </summary>
public enum AzuraCastStorageLocationAdapter
{
    /// <summary>
    /// Storage in the file system of the server.
    /// </summary>
    [JsonStringEnumMemberName("local")]
    Local,

    /// <summary>
    /// Storage in an S3-compatible bucket.
    /// </summary>
    [JsonStringEnumMemberName("s3")]
    S3,

    /// <summary>
    /// Storage in a Dropbox account.
    /// </summary>
    [JsonStringEnumMemberName("dropbox")]
    Dropbox,

    /// <summary>
    /// Storage on a remote server over SFTP.
    /// </summary>
    [JsonStringEnumMemberName("sftp")]
    Sftp
}
