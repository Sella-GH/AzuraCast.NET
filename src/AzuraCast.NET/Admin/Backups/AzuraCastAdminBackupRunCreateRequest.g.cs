// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Backups;

/// <summary>
/// The body of a request that creates a <c language="text">Api_Admin_BackupRun</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminBackupRunCreateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The ID of the storage location that takes the backup.
    /// </summary>
    /// <remarks>
    /// The server refuses a value of zero or less.
    /// </remarks>
    public required long StorageLocation
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">path</c> property of the AzuraCast API.
    /// </summary>
    public string? Path
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">exclude_media</c> property of the AzuraCast API.
    /// </summary>
    public bool? ExcludeMedia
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
            "storage_location" => _setProperties.IsMarked(0),
            "path" => _setProperties.IsMarked(1),
            "exclude_media" => _setProperties.IsMarked(2),
            _ => true
        };
}
