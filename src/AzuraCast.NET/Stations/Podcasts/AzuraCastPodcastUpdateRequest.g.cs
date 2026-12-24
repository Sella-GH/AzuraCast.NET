// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Podcasts;

/// <summary>
/// The body of the request <c language="text">editPodcast</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastPodcastUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">source</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastPodcastSource? Source
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">playlist_id</c> property of the AzuraCast API.
    /// </summary>
    public long? PlaylistId
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">playlist_auto_publish</c> property of the AzuraCast API.
    /// </summary>
    public bool? PlaylistAutoPublish
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <c language="text">title</c> property of the AzuraCast API.
    /// </summary>
    public string? Title
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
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
            _setProperties.Mark(4);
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
            _setProperties.Mark(5);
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
            _setProperties.Mark(6);
        }
    }

    /// <summary>
    /// The <c language="text">is_enabled</c> property of the AzuraCast API.
    /// </summary>
    public bool? IsEnabled
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(7);
        }
    }

    /// <summary>
    /// The <c language="text">branding_config</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastPodcastBrandingConfigurationRequest? BrandingConfig
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(8);
        }
    }

    /// <summary>
    /// The <c language="text">language</c> property of the AzuraCast API.
    /// </summary>
    public string? Language
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(9);
        }
    }

    /// <summary>
    /// The <c language="text">author</c> property of the AzuraCast API.
    /// </summary>
    public string? Author
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(10);
        }
    }

    /// <summary>
    /// The <c language="text">email</c> property of the AzuraCast API.
    /// </summary>
    public string? Email
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(11);
        }
    }

    /// <summary>
    /// The <c language="text">categories</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<string>? Categories
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(12);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "source" => _setProperties.IsMarked(0),
            "playlist_id" => _setProperties.IsMarked(1),
            "playlist_auto_publish" => _setProperties.IsMarked(2),
            "title" => _setProperties.IsMarked(3),
            "link" => _setProperties.IsMarked(4),
            "description" => _setProperties.IsMarked(5),
            "explicit" => _setProperties.IsMarked(6),
            "is_enabled" => _setProperties.IsMarked(7),
            "branding_config" => _setProperties.IsMarked(8),
            "language" => _setProperties.IsMarked(9),
            "author" => _setProperties.IsMarked(10),
            "email" => _setProperties.IsMarked(11),
            "categories" => _setProperties.IsMarked(12),
            _ => true
        };
}
