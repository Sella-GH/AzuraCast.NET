// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Podcasts;

/// <summary>
/// The body of a request that updates a <c language="text">Api_PodcastEpisode</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastPodcastEpisodeUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">title</c> property of the AzuraCast API.
    /// </summary>
    public string? Title
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">link</c> property of the AzuraCast API.
    /// </summary>
    public string? Link
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">description</c> property of the AzuraCast API.
    /// </summary>
    public string? Description
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <see langword="explicit"/> property of the AzuraCast API.
    /// </summary>
    public bool? Explicit
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// The <c language="text">season_number</c> property of the AzuraCast API.
    /// </summary>
    public long? SeasonNumber
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    /// <summary>
    /// The <c language="text">episode_number</c> property of the AzuraCast API.
    /// </summary>
    public long? EpisodeNumber
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(5);
        }
    }

    /// <summary>
    /// The <c language="text">publish_at</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset? PublishAt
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
            "title" => _setProperties.IsMarked(0),
            "link" => _setProperties.IsMarked(1),
            "description" => _setProperties.IsMarked(2),
            "explicit" => _setProperties.IsMarked(3),
            "season_number" => _setProperties.IsMarked(4),
            "episode_number" => _setProperties.IsMarked(5),
            "publish_at" => _setProperties.IsMarked(6),
            _ => true
        };
}
