// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Stations;

/// <summary>
/// The body of a request that creates a <c language="text">Station</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationCreateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The full display name of the station.
    /// </summary>
    /// <example>AzuraTest Radio</example>
    public string? Name
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The URL-friendly name for the station, typically auto-generated from the full station name.
    /// </summary>
    /// <example>azuratest_radio</example>
    public string? ShortName
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// If set to 'false', prevents the station from broadcasting but leaves it in the database.
    /// </summary>
    /// <example>true</example>
    public bool? IsEnabled
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <c language="text">frontend_type</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastFrontendAdapter? FrontendType
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// The <c language="text">frontend_config</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastStationFrontendConfigurationRequest? FrontendConfig
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    /// <summary>
    /// The <c language="text">backend_type</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastBackendAdapter? BackendType
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(5);
        }
    }

    /// <summary>
    /// The <c language="text">backend_config</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastStationBackendConfigurationRequest? BackendConfig
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(6);
        }
    }

    /// <summary>
    /// The <c language="text">description</c> property of the AzuraCast API.
    /// </summary>
    /// <example>A sample radio station.</example>
    public string? Description
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(7);
        }
    }

    /// <summary>
    /// The <c language="text">url</c> property of the AzuraCast API.
    /// </summary>
    /// <example>https://example.com/</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? Url
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(8);
        }
    }

    /// <summary>
    /// The <c language="text">genre</c> property of the AzuraCast API.
    /// </summary>
    /// <example>Various</example>
    public string? Genre
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(9);
        }
    }

    /// <summary>
    /// The <c language="text">radio_base_dir</c> property of the AzuraCast API.
    /// </summary>
    /// <example>/var/azuracast/stations/azuratest_radio</example>
    public string? RadioBaseDir
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(10);
        }
    }

    /// <summary>
    /// Whether listeners can request songs to play on this station.
    /// </summary>
    /// <example>true</example>
    public bool? EnableRequests
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(11);
        }
    }

    /// <summary>
    /// The <c language="text">request_delay</c> property of the AzuraCast API.
    /// </summary>
    /// <example>5</example>
    public long? RequestDelay
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(12);
        }
    }

    /// <summary>
    /// The <c language="text">request_threshold</c> property of the AzuraCast API.
    /// </summary>
    /// <example>15</example>
    public long? RequestThreshold
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(13);
        }
    }

    /// <summary>
    /// The <c language="text">requests_only_via_playlists</c> property of the AzuraCast API.
    /// </summary>
    /// <example>false</example>
    public bool? RequestsOnlyViaPlaylists
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(14);
        }
    }

    /// <summary>
    /// The <c language="text">disconnect_deactivate_streamer</c> property of the AzuraCast API.
    /// </summary>
    /// <example>0</example>
    public long? DisconnectDeactivateStreamer
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(15);
        }
    }

    /// <summary>
    /// Whether streamers are allowed to broadcast to this station at all.
    /// </summary>
    /// <example>false</example>
    public bool? EnableStreamers
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(16);
        }
    }

    /// <summary>
    /// Whether this station's public pages (player, on-demand streaming, etc.) are visible to non-authenticated users.
    /// </summary>
    /// <example>true</example>
    public bool? EnablePublicPage
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(17);
        }
    }

    /// <summary>
    /// Whether the public-facing API endpoints (now playing, art, etc.) are visible to non-authenticated users.
    /// </summary>
    /// <remarks>
    /// Automatically enabled if 'enable_public_page' is true.
    /// </remarks>
    /// <example>true</example>
    public bool? EnablePublicApi
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(18);
        }
    }

    /// <summary>
    /// Whether this station has a public 'on-demand' streaming and download page.
    /// </summary>
    /// <example>true</example>
    public bool? EnableOnDemand
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(19);
        }
    }

    /// <summary>
    /// Whether the 'on-demand' page offers download capability.
    /// </summary>
    /// <example>true</example>
    public bool? EnableOnDemandDownload
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(20);
        }
    }

    /// <summary>
    /// Whether HLS streaming is enabled.
    /// </summary>
    /// <example>true</example>
    public bool? EnableHls
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(21);
        }
    }

    /// <summary>
    /// The number of 'last played' history items to show for a station in API responses.
    /// </summary>
    /// <example>5</example>
    public long? ApiHistoryItems
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(22);
        }
    }

    /// <summary>
    /// The time zone that station operations should take place in.
    /// </summary>
    /// <example>UTC</example>
    public string? Timezone
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(23);
        }
    }

    /// <summary>
    /// The maximum bitrate at which a station may broadcast, in Kbps.
    /// </summary>
    /// <remarks>
    /// 0 for unlimited.
    /// </remarks>
    /// <example>128</example>
    public long? MaxBitrate
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(24);
        }
    }

    /// <summary>
    /// The maximum number of mount points the station can have, 0 for unlimited.
    /// </summary>
    /// <example>3</example>
    public long? MaxMounts
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(25);
        }
    }

    /// <summary>
    /// The maximum number of HLS streams the station can have, 0 for unlimited.
    /// </summary>
    /// <example>3</example>
    public long? MaxHlsStreams
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(26);
        }
    }

    /// <summary>
    /// The <c language="text">branding_config</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastStationBrandingConfigurationRequest? BrandingConfig
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(27);
        }
    }

    /// <summary>
    /// The ID of the storage location of the media files.
    /// </summary>
    /// <remarks>
    /// A request with 0 or with an ID that the server does not know changes nothing, and one with the ID of a location of another kind fails with status 500.
    /// A change removes every file from the playlists of the station, clears its queue and its song requests and detaches its song history from the files.
    /// An edit of the station profile reads it only from a key with the global permission to administer stations.
    /// </remarks>
    public long? MediaStorageLocation
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(28);
        }
    }

    /// <summary>
    /// The ID of the storage location of the recordings of live broadcasts.
    /// </summary>
    /// <remarks>
    /// A request with 0 or with an ID that the server does not know changes nothing, and one with the ID of a location of another kind fails with status 500.
    /// An edit of the station profile reads it only from a key with the global permission to administer stations.
    /// </remarks>
    public long? RecordingsStorageLocation
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(29);
        }
    }

    /// <summary>
    /// The ID of the storage location of the podcasts, whose podcasts the station shows.
    /// </summary>
    /// <remarks>
    /// A request with 0 or with an ID that the server does not know changes nothing, and one with the ID of a location of another kind fails with status 500.
    /// An edit of the station profile reads it only from a key with the global permission to administer stations.
    /// </remarks>
    public long? PodcastsStorageLocation
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(30);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "name" => _setProperties.IsMarked(0),
            "short_name" => _setProperties.IsMarked(1),
            "is_enabled" => _setProperties.IsMarked(2),
            "frontend_type" => _setProperties.IsMarked(3),
            "frontend_config" => _setProperties.IsMarked(4),
            "backend_type" => _setProperties.IsMarked(5),
            "backend_config" => _setProperties.IsMarked(6),
            "description" => _setProperties.IsMarked(7),
            "url" => _setProperties.IsMarked(8),
            "genre" => _setProperties.IsMarked(9),
            "radio_base_dir" => _setProperties.IsMarked(10),
            "enable_requests" => _setProperties.IsMarked(11),
            "request_delay" => _setProperties.IsMarked(12),
            "request_threshold" => _setProperties.IsMarked(13),
            "requests_only_via_playlists" => _setProperties.IsMarked(14),
            "disconnect_deactivate_streamer" => _setProperties.IsMarked(15),
            "enable_streamers" => _setProperties.IsMarked(16),
            "enable_public_page" => _setProperties.IsMarked(17),
            "enable_public_api" => _setProperties.IsMarked(18),
            "enable_on_demand" => _setProperties.IsMarked(19),
            "enable_on_demand_download" => _setProperties.IsMarked(20),
            "enable_hls" => _setProperties.IsMarked(21),
            "api_history_items" => _setProperties.IsMarked(22),
            "timezone" => _setProperties.IsMarked(23),
            "max_bitrate" => _setProperties.IsMarked(24),
            "max_mounts" => _setProperties.IsMarked(25),
            "max_hls_streams" => _setProperties.IsMarked(26),
            "branding_config" => _setProperties.IsMarked(27),
            "media_storage_location" => _setProperties.IsMarked(28),
            "recordings_storage_location" => _setProperties.IsMarked(29),
            "podcasts_storage_location" => _setProperties.IsMarked(30),
            _ => true
        };
}
