// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The body of a request that updates a <c language="text">Api_StationMedia</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationMediaUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The song title, usually "Artist - Title".
    /// </summary>
    /// <example>Chet Porter - Aluko River</example>
    public string? Text
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The song artist.
    /// </summary>
    /// <example>Chet Porter</example>
    public string? Artist
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The song title.
    /// </summary>
    /// <example>Aluko River</example>
    public string? Title
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The song album.
    /// </summary>
    /// <example>Moving Castle</example>
    public string? Album
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// The song genre.
    /// </summary>
    /// <example>Rock</example>
    public string? Genre
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    /// <summary>
    /// The International Standard Recording Code (ISRC) of the file.
    /// </summary>
    /// <example>US28E1600021</example>
    public string? Isrc
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(5);
        }
    }

    /// <summary>
    /// Lyrics to the song.
    /// </summary>
    public string? Lyrics
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(6);
        }
    }

    /// <summary>
    /// The relative path of the media file.
    /// </summary>
    /// <example>test.mp3</example>
    public string? Path
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(7);
        }
    }

    /// <summary>
    /// A hash-map array represented as an object.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<JsonElement>))]
    public IReadOnlyDictionary<string, JsonElement>? CustomFields
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(8);
        }
    }

    /// <summary>
    /// A hash-map array represented as an object.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<JsonElement>))]
    public IReadOnlyDictionary<string, JsonElement>? ExtraMetadata
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(9);
        }
    }

    /// <summary>
    /// The <c language="text">playlists</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<AzuraCastStationMediaPlaylistRequestOrInt64>? Playlists
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(10);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "text" => _setProperties.IsMarked(0),
            "artist" => _setProperties.IsMarked(1),
            "title" => _setProperties.IsMarked(2),
            "album" => _setProperties.IsMarked(3),
            "genre" => _setProperties.IsMarked(4),
            "isrc" => _setProperties.IsMarked(5),
            "lyrics" => _setProperties.IsMarked(6),
            "path" => _setProperties.IsMarked(7),
            "custom_fields" => _setProperties.IsMarked(8),
            "extra_metadata" => _setProperties.IsMarked(9),
            "playlists" => _setProperties.IsMarked(10),
            _ => true
        };
}
