namespace AzuraCast.NET.Tests.Contract;

/// <summary>
/// The examples of the AzuraCast document whose JSON kind does not fit the type of their schema.
/// The PHP attributes write them as strings ("true" for a boolean, "-1.5" for a number) or as numbers for a string. The types are right and the examples are documentation only, so no patch changes them.
/// The contract test requires this list to match the document exactly, so an upstream fix shows up as a stale entry.
/// </summary>
internal static class KnownExampleMismatches
{
    public static string[] Locations { get; } =
    [
        "#/components/schemas/Api_Admin_StorageLocation allOf[1].isFull",
        "#/components/schemas/Api_Admin_StorageLocation allOf[1].storageUsedPercent",
        "#/components/schemas/Api_ListenerLocation.lat",
        "#/components/schemas/Api_ListenerLocation.lon",
        "#/components/schemas/Api_NowPlaying_Live.broadcast_start",
        "#/components/schemas/Api_StationOnDemand.track_id",
        "#/components/schemas/Api_StationRequest.request_id",
        "#/components/schemas/Settings.always_use_ssl",
        "#/components/schemas/Settings.backup_enabled",
        "#/components/schemas/Settings.backup_exclude_media",
        "#/components/schemas/Settings.backup_time_code",
        "#/components/schemas/Settings.check_for_updates",
        "#/components/schemas/Settings.enable_all_webhooks",
        "#/components/schemas/Settings.enable_liquidsoap_editing",
        "#/components/schemas/Settings.enable_static_nowplaying",
        "#/components/schemas/Settings.filter_local_user_urls",
        "#/components/schemas/Settings.hide_album_art",
        "#/components/schemas/Settings.hide_product_name",
        "#/components/schemas/Settings.mail_enabled",
        "#/components/schemas/Settings.mail_smtp_secure",
        "#/components/schemas/Settings.prefer_browser_url",
        "#/components/schemas/Settings.sync_disabled",
        "#/components/schemas/Settings.use_external_album_art_in_apis",
        "#/components/schemas/Settings.use_external_album_art_when_processing_media",
        "#/components/schemas/Settings.use_radio_proxy",
        "#/components/schemas/StationMediaMetadata.amplify",
        "#/components/schemas/StationMediaMetadata.cross_start_next",
        "#/components/schemas/StationMediaMetadata.cue_in",
        "#/components/schemas/StationMediaMetadata.cue_out",
        "#/components/schemas/StationMediaMetadata.fade_in",
        "#/components/schemas/StationMediaMetadata.fade_out",
        "#/components/schemas/StationPlaylist allOf[1].backend_options",
        "#/components/schemas/StationRemote allOf[1].is_editable",
        "#/components/schemas/StationSchedule allOf[0].days"
    ];
}
