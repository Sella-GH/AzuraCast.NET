// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The body of a request that updates a <c language="text">Api_Station_FileBatch</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationFileBatchUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The batch action to perform.
    /// </summary>
    public required AzuraCastStationFileBatchAction Do
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">files</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<string>? Files
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">dirs</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<string>? Dirs
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// For the action playlist: the ids of the playlists, or new to create one named new_playlist_name.
    /// </summary>
    public IReadOnlyList<string>? Playlists
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// The <c language="text">new_playlist_name</c> property of the AzuraCast API.
    /// </summary>
    public string? NewPlaylistName
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    /// <summary>
    /// For the action move: the directory the paths are relative to.
    /// </summary>
    [JsonPropertyName("currentDirectory")]
    public string? CurrentDirectory
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(5);
        }
    }

    /// <summary>
    /// For the action move: the target directory.
    /// </summary>
    public string? Directory
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(6);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "do" => _setProperties.IsMarked(0),
            "files" => _setProperties.IsMarked(1),
            "dirs" => _setProperties.IsMarked(2),
            "playlists" => _setProperties.IsMarked(3),
            "new_playlist_name" => _setProperties.IsMarked(4),
            "currentDirectory" => _setProperties.IsMarked(5),
            "directory" => _setProperties.IsMarked(6),
            _ => true
        };
}
