using System;
using System.Collections.Frozen;
using System.Collections.Generic;

using AzuraCast.NET.ModelGenerator.Model;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// The listed rules of the generator: every table that decides something the document does not say.
/// The report of a run names the applied entries for type and request names, folders, open sets, Unix seconds, writes without a body and redirects, and the skipped schemas of the web interface, and no others.
/// </summary>
internal static class GeneratorRules
{
    /// <summary>
    /// The root namespace of the library, to which the folder segments of an area are appended.
    /// </summary>
    internal const string RootNamespace = "AzuraCast.Api";

    /// <summary>
    /// The prefix of every generated public type.
    /// </summary>
    internal const string TypePrefix = "AzuraCast";

    /// <summary>
    /// The line that marks a file as written by this generator. The writer deletes only files that contain it.
    /// </summary>
    internal const string GeneratedMarker = "// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.";

    /// <summary>
    /// Component schemas that describe the properties of a page of the web interface, not the API: the name starts with <c language="text">Vue_</c> or contains <c language="text">_Vue_</c>.
    /// </summary>
    public static bool IsWebInterfaceSchema(string schemaName)
        => schemaName.StartsWith("Vue_", StringComparison.Ordinal) || schemaName.Contains("_Vue_", StringComparison.Ordinal);

    /// <summary>
    /// Component schemas that only exist to be flattened into other schemas, and the server-owned fields they bring into a request.
    /// </summary>
    public static IReadOnlySet<string> ServerOwnedMixins { get; } = FrozenSets.Ordinal([
        "HasAutoIncrementId",
        "HasLinks",
        "HasSplitTokenFields",
        "HasUniqueId"
    ]);

    /// <summary>
    /// Enum schemas whose values are an open set: a property of that type is a string, so a new value never throws.
    /// </summary>
    public static IReadOnlySet<string> OpenSetEnums { get; } = FrozenSets.Ordinal([
        "SupportedLocales"
    ]);

    /// <summary>
    /// Enum schemas whose name ends in a plural that the singular rule would cut wrongly.
    /// </summary>
    public static IReadOnlySet<string> PluralEnumExceptions { get; } = FrozenSets.Ordinal([
        "PlaylistGroupAllowedRequests"
    ]);

    /// <summary>
    /// Names of component schemas that the derived name would give twice, or that read badly.
    /// </summary>
    public static IReadOnlyDictionary<string, string> TypeNameOverrides { get; } = CreateTypeNameOverrides();

    private static FrozenDictionary<string, string> CreateTypeNameOverrides()
    {
        Dictionary<string, string> entries = new(StringComparer.Ordinal)
        {
            // Api_StationSchedule and StationSchedule both derive AzuraCastStationSchedule.
            ["Api_StationSchedule"] = "AzuraCastStationScheduleEntry",
            // Api_StationStreamer and StationStreamer both derive AzuraCastStationStreamer.
            ["Api_StationStreamer"] = "AzuraCastStationStreamerReference",
            // Api_StationStreamerBroadcast and StationStreamerBroadcast both derive AzuraCastStationStreamerBroadcast. No operation uses the second.
            ["StationStreamerBroadcast"] = "AzuraCastStationStreamerBroadcastEntity"
        };

        return entries.ToFrozenDictionary(StringComparer.Ordinal);
    }

    /// <summary>
    /// Names of composite response types (an <c language="text">allOf</c> of references in an operation), keyed by the member schemas joined with a plus sign.
    /// Without an entry the composite takes the name of its first member, and a clash with another type stops the generator.
    /// </summary>
    public static IReadOnlyDictionary<string, string> CompositeNameOverrides { get; } = CreateCompositeNameOverrides();

    private static FrozenDictionary<string, string> CreateCompositeNameOverrides()
    {
        Dictionary<string, string> entries = new(StringComparer.Ordinal)
        {
            // UserLoginToken is also used without links, as the record of a new login token.
            ["UserLoginToken+HasLinks"] = "AzuraCastUserLoginTokenWithLinks",
            // Api_NowPlaying is also used without links, as the answer of the now playing endpoints.
            ["Api_NowPlaying+HasLinks"] = "AzuraCastNowPlayingWithLinks",
            // Api_NowPlaying_StationQueue is also the upcoming song of the now playing answer, without the queue fields.
            ["Api_NowPlaying_StationQueue+Api_StationQueueDetailed"] = "AzuraCastStationQueueItem"
        };

        return entries.ToFrozenDictionary(StringComparer.Ordinal);
    }

    /// <summary>
    /// Request types named by operation, for the bodies without a schema of their own and for the cases the resource-and-verb rule names badly.
    /// </summary>
    public static IReadOnlyDictionary<string, string> RequestNameOverrides { get; } = CreateRequestNameOverrides();

    private static FrozenDictionary<string, string> CreateRequestNameOverrides()
    {
        Dictionary<string, string> entries = new(StringComparer.Ordinal)
        {
            ["adminCreateApiKey"] = "AzuraCastAdminApiKeyCreateRequest",
            ["addMyApiKey"] = "AzuraCastAccountApiKeyCreateRequest",
            ["addLoginToken"] = "AzuraCastLoginTokenCreateRequest",
            ["addUser"] = "AzuraCastUserCreateRequest",
            ["editUser"] = "AzuraCastUserUpdateRequest",
            ["changeMyPassword"] = "AzuraCastChangePasswordRequest",
            ["addFile"] = "AzuraCastStationMediaCreateRequest",
            ["postGeoLite"] = "AzuraCastGeoLiteUpdateRequest",
            ["postAdminStationsClone"] = "AzuraCastStationCloneRequest",
            ["postStationPlaylistClone"] = "AzuraCastPlaylistCloneRequest",
            ["addPodcast"] = "AzuraCastPodcastCreateRequest",
            ["editPodcast"] = "AzuraCastPodcastUpdateRequest",
            ["postStationPodcastBatch"] = "AzuraCastPodcastBatchRequest",
            ["postStationStreamerBroadcastsBatch"] = "AzuraCastStreamerBroadcastBatchRequest",
            // The schemas of the patches are named after what they carry, so the derived name would repeat a word or the verb.
            ["addStorageLocation"] = "AzuraCastStorageLocationCreateRequest",
            ["putMe"] = "AzuraCastAccountMeUpdateRequest",
            ["putAccountTwoFactor"] = "AzuraCastAccountTwoFactorUpdateRequest",
            ["putAccountWebAuthnRegister"] = "AzuraCastAccountWebAuthnRegistrationUpdateRequest",
            ["postStationFilesMkdir"] = "AzuraCastStationFileDirectoryCreateRequest",
            ["postStationFilesRename"] = "AzuraCastStationFileUpdateRequest",
            ["putStationLiquidsoapConfig"] = "AzuraCastStationLiquidsoapConfigUpdateRequest",
            ["putStationPlaylistApplyTo"] = "AzuraCastStationPlaylistApplyToUpdateRequest",
            ["putStationPlaylistOrder"] = "AzuraCastStationPlaylistOrderUpdateRequest"
        };

#pragma warning disable S5332 // This entry names a type that carries a Telnet command to the station backend, and no connection is made (2026-12-11).
        entries["putAdminDebugTelnetCommand"] = "AzuraCastAdminDebugTelnetUpdateRequest";
#pragma warning restore S5332

        return entries.ToFrozenDictionary(StringComparer.Ordinal);
    }

    /// <summary>
    /// Names of inline enums, keyed by the owner (a schema name or an operation ID) and the property.
    /// </summary>
    public static IReadOnlyDictionary<string, string> InlineEnumNames { get; } = CreateInlineEnumNames();

    private static FrozenDictionary<string, string> CreateInlineEnumNames()
    {
        Dictionary<string, string> entries = new(StringComparer.Ordinal)
        {
            ["postAdminStationsClone.clone"] = "AzuraCastStationClonePart",
            ["postStationPlaylistClone.clone"] = "AzuraCastPlaylistClonePart",
            ["postStationPodcastBatch.do"] = "AzuraCastPodcastBatchAction"
        };

        return entries.ToFrozenDictionary(StringComparer.Ordinal);
    }

    /// <summary>
    /// The member names of inline integer enums, which the document gives without names, keyed by owner and property.
    /// </summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> IntegerEnumMemberNames { get; } = CreateIntegerEnumMemberNames();

    private static FrozenDictionary<string, IReadOnlyList<string>> CreateIntegerEnumMemberNames()
    {
        Dictionary<string, IReadOnlyList<string>> entries = new(StringComparer.Ordinal)
        {
            // The values of the PHP class AuditLog (OPER_INSERT, OPER_UPDATE, OPER_DELETE).
            ["AuditLog.operation"] = ["Insert", "Update", "Delete"],
            // The Monolog levels: DEBUG, INFO, NOTICE, WARNING, ERROR, CRITICAL, ALERT, EMERGENCY.
            ["Api_Admin_Debug_LogEntry.level"] = ["Debug", "Info", "Notice", "Warning", "Error", "Critical", "Alert", "Emergency"]
        };

        return entries.ToFrozenDictionary(StringComparer.Ordinal);
    }

    /// <summary>
    /// Names of properties whose value is an object that PHP writes as <c language="json">[]</c> when it is empty (the webhook configuration, which is empty until it is set, and the changes of a row in the preview of a bulk media import, which are empty for a row that stays as it is).
    /// A property of this name that holds a record gets a converter that reads <c language="json">[]</c> as <see langword="null"/>.
    /// </summary>
    public static IReadOnlySet<string> PhpEmptyArrayObjectProperties { get; } = FrozenSets.Ordinal(["changes", "config"]);

    /// <summary>
    /// Names of properties that are lists of enum values which the server stores without a check.
    /// Their entries can be unknown, and a list that PHP builds with <c language="text">explode</c> is written <c language="json">[""]</c> when it is empty.
    /// A property of this name that holds a list of an enum gets a converter that skips every text that the enum does not have.
    /// </summary>
    public static IReadOnlySet<string> LenientEnumListProperties { get; } = FrozenSets.Ordinal(["backend_options", "triggers"]);

    /// <summary>
    /// The enum settings of an answer that the server stores without a check and treats like an unset one when it does not know the value, as the schema and the property with a dot between them.
    /// Such a property gets a converter that reads an unknown value as the default of the enum.
    /// </summary>
    public static IReadOnlySet<string> LenientEnumProperties { get; } = FrozenSets.Ordinal(["StationBackendConfiguration.crossfade_type"]);

    /// <summary>
    /// The start of the names of the schemas whose values the server stores and answers in the form in which a client sent them.
    /// A text or a switch of an answer from such a schema gets a converter that also reads the other forms of the value.
    /// </summary>
    public const string StoredAsSentSchemaPrefix = "StationWebhookConfig_";

    /// <summary>
    /// The texts of an answer that the server takes from the keys of a PHP array, as the schema and the property with a dot between them.
    /// PHP turns a key of digits into a number, so such a text or list of texts gets a converter that also reads numbers.
    /// </summary>
    public static IReadOnlySet<string> PhpArrayKeyProperties { get; } = FrozenSets.Ordinal(["Api_Station_BulkMediaChange.field", "Api_Station_Report_AltValue.label", "Api_Station_Report_Chart.labels"]);

    /// <summary>
    /// Names of integer properties that hold Unix seconds although the document does not always say so.
    /// </summary>
    public static IReadOnlySet<string> UnixSecondNames { get; } = FrozenSets.Ordinal([
        "timestamp",
        "time",
        "mtime",
        "played_at",
        "cued_at",
        "last_played",
        "connected_on",
        "connected_until",
        "broadcast_start",
        "nextRun",
        "setup_complete_time",
        "reactivate_at",
        "start_timestamp",
        "end_timestamp"
    ]);

    /// <summary>
    /// Name suffixes of integer properties that hold Unix seconds.
    /// </summary>
    public static IReadOnlyList<string> UnixSecondSuffixes { get; } = ["_at", "_last_run"];

    /// <summary>
    /// Phrases of a description that mark an integer as Unix seconds.
    /// </summary>
    public static IReadOnlyList<string> UnixSecondPhrases { get; } = ["UNIX timestamp", "UNIX format"];

    /// <summary>
    /// Properties that the server computes, per schema, and that a request does not carry.
    /// The properties of the mixins <see cref="ServerOwnedMixins"/>, every <c language="text">readOnly</c> property and the entries of this dictionary are dropped.
    /// </summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> ServerOwnedProperties { get; } = CreateServerOwnedProperties();

    private static FrozenDictionary<string, IReadOnlyList<string>> CreateServerOwnedProperties()
    {
        Dictionary<string, IReadOnlyList<string>> entries = new(StringComparer.Ordinal)
        {
            ["Api_Podcast"] = ["id", "description_short", "language_name", "has_custom_art", "art", "art_updated_at", "guid", "is_published", "episodes", "storage_location_id"],
            ["Api_PodcastEpisode"] = ["id", "description_short", "created_at", "is_published", "has_media", "playlist_media", "playlist_media_id", "media", "has_custom_art", "art", "art_updated_at"],
            ["Api_StationMedia"] = ["id", "unique_id", "song_id", "art", "size", "mtime", "uploaded_at", "art_updated_at", "length", "length_text"],
            ["Settings"] = ["app_unique_identifier", "update_results", "update_last_run", "backup_last_run", "backup_last_output", "setup_complete_time", "sync_last_run", "geolite_last_run"],
            ["Station"] = ["is_streamer_live"],
            ["StationMount"] = ["listeners_unique", "listeners_total"],
            ["StationPlaylist"] = ["podcasts", "playlists"],
            ["StationRemote"] = ["listeners_unique", "listeners_total"],
            ["StationWebhook"] = ["metadata"],
            ["StorageLocation"] = ["storageQuota", "storageUsedBytes", "storageUsed", "storageAvailableBytes", "storageAvailable"],
            ["User"] = ["created_at", "updated_at"]
        };

        return entries.ToFrozenDictionary(StringComparer.Ordinal);
    }

    /// <summary>
    /// The folder (an area) of the models of each operation tag, relative to the library project.
    /// </summary>
    public static IReadOnlyDictionary<string, string> TagFolders { get; } = CreateTagFolders();

    private static FrozenDictionary<string, string> CreateTagFolders()
    {
        Dictionary<string, string> entries = new(StringComparer.Ordinal)
        {
            ["Administration: Backups"] = "Admin/Backups",
            ["Administration: Custom Fields"] = "Admin/CustomFields",
            ["Administration: Debugging"] = "Admin/Debugging",
            ["Administration: General"] = "Admin",
            ["Administration: Roles"] = "Admin/Roles",
            ["Administration: Settings"] = "Admin/Settings",
            ["Administration: Stations"] = "Admin/Stations",
            ["Administration: Storage Locations"] = "Admin/StorageLocations",
            ["Administration: Users"] = "Admin/Users",
            ["Miscellaneous"] = string.Empty,
            ["My Account"] = "Account",
            ["Public: Miscellaneous"] = "PublicApi",
            ["Public: Now Playing"] = "PublicApi/NowPlaying",
            ["Public: Stations"] = "PublicApi/Stations",
            ["Stations: Broadcasting"] = "Stations/Broadcasting",
            ["Stations: General"] = "Stations",
            ["Stations: HLS Streams"] = "Stations/HlsStreams",
            ["Stations: Media"] = "Stations/Media",
            ["Stations: Mount Points"] = "Stations/MountPoints",
            ["Stations: Playlists"] = "Stations/Playlists",
            ["Stations: Podcasts"] = "Stations/Podcasts",
            ["Stations: Queue"] = "Stations/Queue",
            ["Stations: Remote Relays"] = "Stations/RemoteRelays",
            ["Stations: Reports"] = "Stations/Reports",
            ["Stations: SFTP Users"] = "Stations/SftpUsers",
            ["Stations: Streamers/DJs"] = "Stations/Streamers",
            ["Stations: Web Hooks"] = "Stations/Webhooks"
        };

        return entries.ToFrozenDictionary(StringComparer.Ordinal);
    }

    /// <summary>
    /// The scope of the operations of each tag: who may call them.
    /// A tag that is not listed here needs an entry of <see cref="OperationScopes"/> for each of its operations.
    /// </summary>
    public static IReadOnlyDictionary<string, OperationScope> TagScopes { get; } = CreateTagScopes();

    private static FrozenDictionary<string, OperationScope> CreateTagScopes()
    {
        Dictionary<string, OperationScope> entries = new(StringComparer.Ordinal)
        {
            ["Administration: Backups"] = OperationScope.Admin,
            ["Administration: Custom Fields"] = OperationScope.Admin,
            ["Administration: Debugging"] = OperationScope.Admin,
            ["Administration: General"] = OperationScope.Admin,
            ["Administration: Roles"] = OperationScope.Admin,
            ["Administration: Settings"] = OperationScope.Admin,
            ["Administration: Stations"] = OperationScope.Admin,
            ["Administration: Storage Locations"] = OperationScope.Admin,
            ["Administration: Users"] = OperationScope.Admin,
            ["My Account"] = OperationScope.Account,
            ["Public: Miscellaneous"] = OperationScope.Public,
            ["Public: Now Playing"] = OperationScope.Public,
            ["Public: Stations"] = OperationScope.Public,
            ["Stations: Broadcasting"] = OperationScope.Station,
            ["Stations: General"] = OperationScope.Station,
            ["Stations: HLS Streams"] = OperationScope.Station,
            ["Stations: Media"] = OperationScope.Station,
            ["Stations: Mount Points"] = OperationScope.Station,
            ["Stations: Playlists"] = OperationScope.Station,
            ["Stations: Podcasts"] = OperationScope.Station,
            ["Stations: Queue"] = OperationScope.Station,
            ["Stations: Remote Relays"] = OperationScope.Station,
            ["Stations: Reports"] = OperationScope.Station,
            ["Stations: SFTP Users"] = OperationScope.Station,
            ["Stations: Streamers/DJs"] = OperationScope.Station,
            ["Stations: Web Hooks"] = OperationScope.Station
        };

        return entries.ToFrozenDictionary(StringComparer.Ordinal);
    }

    /// <summary>
    /// The scope of operations whose tag does not say it or says it wrongly.
    /// The <c language="text">Miscellaneous</c> tag holds the dashboard of the logged-in user and the Prometheus measurements, and <c language="text">Public: Stations</c> holds the art and the episode media of a podcast, which need a station permission.
    /// </summary>
    public static IReadOnlyDictionary<string, OperationScope> OperationScopes { get; } = CreateOperationScopes();

    private static FrozenDictionary<string, OperationScope> CreateOperationScopes()
    {
        Dictionary<string, OperationScope> entries = new(StringComparer.Ordinal)
        {
            // The routes /frontend/dashboard/* are the pages of the user's own account (backend/config/routes/api_frontend.php).
            ["getDashboardCharts"] = OperationScope.Account,
            ["getDashboardStations"] = OperationScope.Account,
            ["getNotifications"] = OperationScope.Account,
            // The route /prometheus requires the View permission of the administration (backend/config/routes/api_admin.php:13-17).
            ["getPrometheus"] = OperationScope.Admin,
            // The art and the episode media of a podcast sit in the station's podcast group, which requires the Podcasts permission (backend/config/routes/api_station.php:205-330).
            ["getPodcastArt"] = OperationScope.Station,
            ["getPodcastEpisodeArt"] = OperationScope.Station,
            ["getPodcastEpisodeMedia"] = OperationScope.Station
        };

        return entries.ToFrozenDictionary(StringComparer.Ordinal);
    }

    /// <summary>
    /// Writes (POST, PUT, PATCH) whose action reads no request body, each with the evidence from the AzuraCast source at the commit of <c language="text">openapi/upstream-commit.txt</c>.
    /// A write that is neither here nor given a body by a patch is a remaining defect of the document.
    /// </summary>
    public static IReadOnlyDictionary<string, string> WritesWithoutBody { get; } = CreateWritesWithoutBody();

    private static FrozenDictionary<string, string> CreateWritesWithoutBody()
    {
        Dictionary<string, string> entries = new(StringComparer.Ordinal)
        {
            ["adminDebugClearCache"] = "ClearCacheAction.php:36-43 reads no body",
            ["adminDebugClearQueue"] = "ClearQueueAction.php:55-70 takes the queue from the path",
            ["adminDebugClearStationComputedAutoCue"] = "ClearStationComputedAutoCueAction.php:39-52 reads no body",
            ["adminDebugClearStationQueue"] = "ClearStationQueueAction.php:50-72 reads no body",
            ["adminDebugRunSyncTask"] = "SyncAction.php:62-85 takes the task from the path",
            ["adminDebugStationNextSong"] = "NextSongAction.php:48-70 reads no body",
            ["adminDebugStationNowPlaying"] = "NowPlayingAction.php:48-68 reads no body",
            ["adminDebugSyncStationMediaAllowEmptyStorage"] = "SyncMediaAllowEmptyStorageAction.php:50-72 reads no body",
            ["cloneWebhook"] = "WebhooksController.php:232-256 clones the webhook of the path",
            ["doBackendServiceAction"] = "ServicesController.php:228-279 takes the action from the path",
            ["doFrontendServiceAction"] = "ServicesController.php:186-226 takes the action from the path",
            ["postStationRequestsClear"] = "RequestsController.php:178-186 reads no body",
            ["putAdminGenerateAcmeCert"] = "GenerateCertificateAction.php:43-63 reads no body",
            ["putReshufflePlaylist"] = "ReshuffleAction.php:52-76 reads no body",
            ["putStationWebhookTest"] = "TestAction.php:58-90 reads no body",
            ["putStationWebhookToggle"] = "ToggleAction.php:45-65 reads no body",
            ["putTogglePlaylist"] = "ToggleAction.php:45-65 reads no body",
            ["putWebUpdate"] = "PutUpdatesAction.php:34-40 reads no body",
            ["restartService"] = "ServiceControlController.php:94-105 takes the service from the path",
            ["restartServices"] = "ServicesController.php:160-168 reads no body",
            ["submitSongRequest"] = "SubmitAction.php:70 takes the request from the path"
        };

        return entries.ToFrozenDictionary(StringComparer.Ordinal);
    }

    /// <summary>
    /// GET operations whose answer is a redirect to an image or another binary that the client follows, each with the evidence from the AzuraCast source at the commit of <c language="text">openapi/upstream-commit.txt</c>.
    /// The document documents no 2xx answer for them, and the request description types the answer as binary.
    /// An entry whose operation is missing or documents a 2xx answer stops the generator.
    /// </summary>
    public static IReadOnlyDictionary<string, string> RedirectsToBinary { get; } = CreateRedirectsToBinary();

    private static FrozenDictionary<string, string> CreateRedirectsToBinary()
    {
        Dictionary<string, string> entries = new(StringComparer.Ordinal)
        {
            ["getStationNowPlayingArt"] = "NowPlayingArtAction.php:18-29 declares the answers Redirect and NotFound, and line 54 redirects to the art URL with 302"
        };

        return entries.ToFrozenDictionary(StringComparer.Ordinal);
    }

    /// <summary>
    /// C# names for wire names that a record cannot use as a member name.
    /// </summary>
    public static IReadOnlyDictionary<string, string> PropertyNameOverrides { get; } = CreatePropertyNameOverrides();

    private static FrozenDictionary<string, string> CreatePropertyNameOverrides()
    {
        Dictionary<string, string> entries = new(StringComparer.Ordinal)
        {
            // A record cannot have a member named Clone (CS8859).
            ["clone"] = "Parts"
        };

        return entries.ToFrozenDictionary(StringComparer.Ordinal);
    }

    /// <summary>
    /// Model families pinned to a folder, whatever their usage says: every type whose name starts with the prefix goes to the folder.
    /// Without an entry a model used by more than one top-level area (PublicApi, Account, Admin, Stations) goes to the library root, and a model used within one area goes to the nearest common folder of its operations.
    /// </summary>
    public static IReadOnlyList<FolderOverride> FolderOverrides { get; } = CreateFolderOverrides();

    private static List<FolderOverride> CreateFolderOverrides()
    {
        // The now-playing models are served by the public endpoints and by the station endpoints, and their home is the public now-playing area.
        FolderOverride nowPlaying = new() { Prefix = "AzuraCastNowPlaying", Folder = "PublicApi/NowPlaying" };
        // The podcast models are served by the station endpoints and by the public ones, and their home is the podcast area of the station.
        FolderOverride podcast = new() { Prefix = "AzuraCastPodcast", Folder = "Stations/Podcasts" };
        return [nowPlaying, podcast];
    }
}
