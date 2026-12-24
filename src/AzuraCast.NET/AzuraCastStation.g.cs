// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">Station</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStation
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The full display name of the station.
    /// </summary>
    /// <example>AzuraTest Radio</example>
    public string Name
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The URL-friendly name for the station, typically auto-generated from the full station name.
    /// </summary>
    /// <example>azuratest_radio</example>
    public string ShortName
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// If set to 'false', prevents the station from broadcasting but leaves it in the database.
    /// </summary>
    /// <example>true</example>
    public bool IsEnabled { get; init; }

    /// <summary>
    /// The <c language="text">frontend_type</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastFrontendAdapter FrontendType { get; init; }

    /// <summary>
    /// The <c language="text">frontend_config</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationFrontendConfiguration FrontendConfig { get; init; }

    /// <summary>
    /// The <c language="text">backend_type</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastBackendAdapter BackendType { get; init; }

    /// <summary>
    /// The <c language="text">backend_config</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationBackendConfiguration BackendConfig { get; init; }

    /// <summary>
    /// The <c language="text">description</c> property of the AzuraCast API.
    /// </summary>
    /// <example>A sample radio station.</example>
    public string? Description { get; init; }

    /// <summary>
    /// The <c language="text">url</c> property of the AzuraCast API.
    /// </summary>
    /// <example>https://example.com/</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? Url { get; init; }

    /// <summary>
    /// The <c language="text">genre</c> property of the AzuraCast API.
    /// </summary>
    /// <example>Various</example>
    public string? Genre { get; init; }

    /// <summary>
    /// The <c language="text">radio_base_dir</c> property of the AzuraCast API.
    /// </summary>
    /// <example>/var/azuracast/stations/azuratest_radio</example>
    public string RadioBaseDir
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// Whether listeners can request songs to play on this station.
    /// </summary>
    /// <example>true</example>
    public bool EnableRequests { get; init; }

    /// <summary>
    /// The <c language="text">request_delay</c> property of the AzuraCast API.
    /// </summary>
    /// <example>5</example>
    public long? RequestDelay { get; init; }

    /// <summary>
    /// The <c language="text">request_threshold</c> property of the AzuraCast API.
    /// </summary>
    /// <example>15</example>
    public long? RequestThreshold { get; init; }

    /// <summary>
    /// The <c language="text">requests_only_via_playlists</c> property of the AzuraCast API.
    /// </summary>
    /// <example>false</example>
    public bool RequestsOnlyViaPlaylists { get; init; }

    /// <summary>
    /// The <c language="text">disconnect_deactivate_streamer</c> property of the AzuraCast API.
    /// </summary>
    /// <example>0</example>
    public long? DisconnectDeactivateStreamer { get; init; }

    /// <summary>
    /// Whether streamers are allowed to broadcast to this station at all.
    /// </summary>
    /// <example>false</example>
    public bool EnableStreamers { get; init; }

    /// <summary>
    /// Whether a streamer is currently active on the station.
    /// </summary>
    /// <example>false</example>
    public bool IsStreamerLive { get; init; }

    /// <summary>
    /// Whether this station's public pages (player, on-demand streaming, etc.) are visible to non-authenticated users.
    /// </summary>
    /// <example>true</example>
    public bool EnablePublicPage { get; init; }

    /// <summary>
    /// Whether the public-facing API endpoints (now playing, art, etc.) are visible to non-authenticated users.
    /// </summary>
    /// <remarks>
    /// Automatically enabled if 'enable_public_page' is true.
    /// </remarks>
    /// <example>true</example>
    public bool EnablePublicApi { get; init; }

    /// <summary>
    /// Whether this station has a public 'on-demand' streaming and download page.
    /// </summary>
    /// <example>true</example>
    public bool EnableOnDemand { get; init; }

    /// <summary>
    /// Whether the 'on-demand' page offers download capability.
    /// </summary>
    /// <example>true</example>
    public bool EnableOnDemandDownload { get; init; }

    /// <summary>
    /// Whether HLS streaming is enabled.
    /// </summary>
    /// <example>true</example>
    public bool EnableHls { get; init; }

    /// <summary>
    /// The number of 'last played' history items to show for a station in API responses.
    /// </summary>
    /// <example>5</example>
    public long ApiHistoryItems { get; init; }

    /// <summary>
    /// The time zone that station operations should take place in.
    /// </summary>
    /// <example>UTC</example>
    public string Timezone
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The maximum bitrate at which a station may broadcast, in Kbps.
    /// </summary>
    /// <remarks>
    /// 0 for unlimited.
    /// </remarks>
    /// <example>128</example>
    public long MaxBitrate { get; init; }

    /// <summary>
    /// The maximum number of mount points the station can have, 0 for unlimited.
    /// </summary>
    /// <example>3</example>
    public long MaxMounts { get; init; }

    /// <summary>
    /// The maximum number of HLS streams the station can have, 0 for unlimited.
    /// </summary>
    /// <example>3</example>
    public long MaxHlsStreams { get; init; }

    /// <summary>
    /// The <c language="text">branding_config</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationBrandingConfiguration BrandingConfig { get; init; }

    /// <summary>
    /// The ID of the storage location of the media files.
    /// </summary>
    /// <remarks>
    /// A request with 0 or with an ID that the server does not know changes nothing, and one with the ID of a location of another kind fails with status 500.
    /// A change removes every file from the playlists of the station, clears its queue and its song requests and detaches its song history from the files.
    /// An edit of the station profile reads it only from a key with the global permission to administer stations.
    /// </remarks>
    public long MediaStorageLocation { get; init; }

    /// <summary>
    /// The ID of the storage location of the recordings of live broadcasts.
    /// </summary>
    /// <remarks>
    /// A request with 0 or with an ID that the server does not know changes nothing, and one with the ID of a location of another kind fails with status 500.
    /// An edit of the station profile reads it only from a key with the global permission to administer stations.
    /// </remarks>
    public long RecordingsStorageLocation { get; init; }

    /// <summary>
    /// The ID of the storage location of the podcasts, whose podcasts the station shows.
    /// </summary>
    /// <remarks>
    /// A request with 0 or with an ID that the server does not know changes nothing, and one with the ID of a location of another kind fails with status 500.
    /// An edit of the station profile reads it only from a key with the global permission to administer stations.
    /// </remarks>
    public long PodcastsStorageLocation { get; init; }
}
