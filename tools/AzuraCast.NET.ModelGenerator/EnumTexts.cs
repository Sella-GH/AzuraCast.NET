using System;
using System.Collections.Generic;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// The summaries of the generated enums and their members, which the document does not give: one sentence for each value, and one for each enum that the document does not describe.
/// The sentences are written from the AzuraCast source of the snapshot: the PHP enums, the code that reads a value, and the labels and help texts of the web interface.
/// A value or an enum without a sentence, and a sentence that no enum needs, stops the generator.
/// </summary>
internal static class EnumTexts
{
    /// <summary>
    /// The sentences as XML documentation text, keyed by the type name for an enum and by <see cref="KeyOf"/> for a member, in the order of the files of the enums, followed by the enums of the sortings and filters.
    /// </summary>
    public static IReadOnlyDictionary<string, string> All { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["AzuraCastAuditLogOperation"] = "The kind of change that an audit log entry records.",
        ["AzuraCastAuditLogOperation.1"] = "A change that created a record.",
        ["AzuraCastAuditLogOperation.2"] = "A change that modified an existing record.",
        ["AzuraCastAuditLogOperation.3"] = "A change that removed a record.",

        ["AzuraCastAdminDebugLogEntryLevel"] = "The severity of a log entry, as a Monolog level number.",
        ["AzuraCastAdminDebugLogEntryLevel.100"] = "Detailed information for debugging.",
        ["AzuraCastAdminDebugLogEntryLevel.200"] = "An interesting event, such as a normal step of a task.",
        ["AzuraCastAdminDebugLogEntryLevel.250"] = "A normal but significant event.",
        ["AzuraCastAdminDebugLogEntryLevel.300"] = "An exceptional occurrence that is not an error.",
        ["AzuraCastAdminDebugLogEntryLevel.400"] = "A runtime error that does not need immediate action.",
        ["AzuraCastAdminDebugLogEntryLevel.500"] = "A critical condition, such as an unavailable component.",
        ["AzuraCastAdminDebugLogEntryLevel.550"] = "A condition that needs action immediately.",
        ["AzuraCastAdminDebugLogEntryLevel.600"] = "A condition that makes the system unusable.",

        ["AzuraCastAdminDebugQueueName"] = "The message queue of AzuraCast that holds background tasks.",
        ["AzuraCastAdminDebugQueueName.high_priority"] = "A fast queue for urgent tasks such as dispatching webhooks.",
        ["AzuraCastAdminDebugQueueName.normal_priority"] = "A fast queue for the tasks that name no other queue.",
        ["AzuraCastAdminDebugQueueName.low_priority"] = "A fast queue for tasks of low urgency, into which AzuraCast puts no task.",
        ["AzuraCastAdminDebugQueueName.media"] = "The slow queue for long media tasks, such as adding, reprocessing or cover art processing.",
        ["AzuraCastAdminDebugQueueName.backup"] = "The slow queue for backup tasks.",

        ["AzuraCastGlobalPermission"] = "A permission that a role grants for the whole AzuraCast installation.",
        ["AzuraCastGlobalPermission.administer all"] = "Permission to do everything on the installation.",
        ["AzuraCastGlobalPermission.view administration"] = "Permission to open the administration page.",
        ["AzuraCastGlobalPermission.view system logs"] = "Permission to view the system logs.",
        ["AzuraCastGlobalPermission.administer settings"] = "Permission to change the system settings.",
        ["AzuraCastGlobalPermission.administer api keys"] = "Permission to view and delete the API keys of all users, but not enough to create one.",
        ["AzuraCastGlobalPermission.administer stations"] = "Permission to manage all stations.",
        ["AzuraCastGlobalPermission.administer custom fields"] = "Permission to manage custom fields.",
        ["AzuraCastGlobalPermission.administer backups"] = "Permission to manage backups.",
        ["AzuraCastGlobalPermission.administer storage locations"] = "Permission to manage storage locations.",

        ["AzuraCastStationPermission"] = "A permission that a role grants for one station.",
        ["AzuraCastStationPermission.administer all"] = "Permission to do everything on the station.",
        ["AzuraCastStationPermission.view station management"] = "Permission to open the management page of the station.",
        ["AzuraCastStationPermission.view station reports"] = "Permission to view the reports of the station.",
        ["AzuraCastStationPermission.view station logs"] = "Permission to view the logs of the station.",
        ["AzuraCastStationPermission.manage station profile"] = "Permission to change the profile of the station.",
        ["AzuraCastStationPermission.manage station broadcasting"] = "Permission to manage the broadcasting of the station.",
        ["AzuraCastStationPermission.manage station streamers"] = "Permission to manage the streamers of the station.",
        ["AzuraCastStationPermission.manage station mounts"] = "Permission to manage the mount points of the station.",
        ["AzuraCastStationPermission.manage station remotes"] = "Permission to manage the remote relays of the station.",
        ["AzuraCastStationPermission.manage station media"] = "Permission to manage the media of the station.",
        ["AzuraCastStationPermission.delete station media"] = "Permission to delete media of the station.",
        ["AzuraCastStationPermission.manage station sftp users"] = "Permission to manage the SFTP users of the station.",
        ["AzuraCastStationPermission.manage station automation"] = "Permission for the automation of the station, which AzuraCast still lists but checks nowhere.",
        ["AzuraCastStationPermission.manage station web hooks"] = "Permission to manage the webhooks of the station.",
        ["AzuraCastStationPermission.manage station podcasts"] = "Permission to manage the podcasts of the station.",

        ["AzuraCastAnalyticsLevel"] = "The amount of listener analytics that AzuraCast collects.",
        ["AzuraCastAnalyticsLevel.all"] = "Collection of aggregate listener statistics and IP-based listener statistics.",
        ["AzuraCastAnalyticsLevel.no_ip"] = "Collection of aggregate listener statistics only, without IP-based statistics.",
        ["AzuraCastAnalyticsLevel.none"] = "No collection of listener analytics.",

        ["AzuraCastIpSource"] = "The source from which AzuraCast reads the IP address of a remote user.",
        ["AzuraCastIpSource.local"] = "The address of the direct connection to the server.",
        ["AzuraCastIpSource.xff"] = """The address in the <c language="text">X-Forwarded-For</c> header, for servers behind a reverse proxy.""",
        ["AzuraCastIpSource.cloudflare"] = """The address in the <c language="text">CF-Connecting-IP</c> header that Cloudflare sets.""",

        ["AzuraCastSupportedTheme"] = "The base theme of the public pages and the login page.",
        ["AzuraCastSupportedTheme.browser"] = "The theme that follows the system default of the browser.",
        ["AzuraCastSupportedTheme.light"] = "The light theme.",
        ["AzuraCastSupportedTheme.dark"] = "The dark theme.",

        ["AzuraCastStationClonePart"] = "A part of the original station that the new station takes over when a station is cloned.",
        ["AzuraCastStationClonePart.media_storage"] = "The media storage location, which the new station shares with the original instead of getting its own.",
        ["AzuraCastStationClonePart.recordings_storage"] = "The recordings storage location, which the new station shares with the original instead of getting its own.",
        ["AzuraCastStationClonePart.podcasts_storage"] = "The podcasts storage location, which the new station shares with the original instead of getting its own.",
        ["AzuraCastStationClonePart.playlists"] = "Copies of the playlists with their schedules, and with their media and folders when the media storage is shared too.",
        ["AzuraCastStationClonePart.mounts"] = "Copies of the mount points, instead of the default mount points of a new station.",
        ["AzuraCastStationClonePart.remotes"] = "Copies of the remote relays.",
        ["AzuraCastStationClonePart.streamers"] = "Copies of the streamers with their schedules.",
        ["AzuraCastStationClonePart.permissions"] = "Copies of the permissions that roles hold for the station.",
        ["AzuraCastStationClonePart.webhooks"] = "Copies of the webhooks.",

        ["AzuraCastStorageLocationAdapter"] = "The kind of storage that a storage location uses.",
        ["AzuraCastStorageLocationAdapter.local"] = "Storage in the file system of the server.",
        ["AzuraCastStorageLocationAdapter.s3"] = "Storage in an S3-compatible bucket.",
        ["AzuraCastStorageLocationAdapter.dropbox"] = "Storage in a Dropbox account.",
        ["AzuraCastStorageLocationAdapter.sftp"] = "Storage on a remote server over SFTP.",

        ["AzuraCastStorageLocationType"] = "The purpose for which a storage location is used.",
        ["AzuraCastStorageLocationType.backup"] = "A location that stores backups.",
        ["AzuraCastStorageLocationType.station_media"] = "A location that stores the media files of a station.",
        ["AzuraCastStorageLocationType.station_recordings"] = "A location that stores the recordings of a station.",
        ["AzuraCastStorageLocationType.station_podcasts"] = "A location that stores the podcasts of a station.",

        ["AzuraCastLoginTokenType"] = "The purpose of a login token.",
        ["AzuraCastLoginTokenType.reset_password"] = "A token that opens the account recovery page, where the user sets a new password.",
        ["AzuraCastLoginTokenType.login"] = "A token that logs the user in directly and leads to the dashboard.",

        ["AzuraCastAudioProcessingMethod"] = "The method that post-processes the audio of a station.",
        ["AzuraCastAudioProcessingMethod."] = "No method is stored, and the server processes no audio.",
        ["AzuraCastAudioProcessingMethod.none"] = "No post-processing.",
        ["AzuraCastAudioProcessingMethod.nrj"] = "Basic normalisation and compression by Liquidsoap.",
        ["AzuraCastAudioProcessingMethod.master_me"] = "Post-processing with the master_me automatic mastering plugin.",
        ["AzuraCastAudioProcessingMethod.stereo_tool"] = "Post-processing with Stereo Tool, which is offered only when Stereo Tool is installed.",

        ["AzuraCastBackendAdapter"] = "The AutoDJ software that a station uses to play its music.",
        ["AzuraCastBackendAdapter.liquidsoap"] = "Liquidsoap as the AutoDJ.",
        ["AzuraCastBackendAdapter.none"] = "No AutoDJ, so the station runs without Liquidsoap.",

        ["AzuraCastCrossfadeMode"] = "The way in which Liquidsoap overlaps one song with the next.",
        ["AzuraCastCrossfadeMode."] = "No kind is stored, and the server crossfades as with the normal kind.",
        ["AzuraCastCrossfadeMode.normal"] = "A crossfade that overlaps the songs for one and a half times the set crossfade duration.",
        ["AzuraCastCrossfadeMode.smart"] = "A crossfade that considers the volume of the two songs for a smoother effect, at the cost of more CPU.",
        ["AzuraCastCrossfadeMode.none"] = "No crossfade, so songs follow each other without overlapping.",

        ["AzuraCastDayOfWeek.1"] = "Monday, day 1 of the ISO-8601 week.",
        ["AzuraCastDayOfWeek.2"] = "Tuesday, day 2 of the ISO-8601 week.",
        ["AzuraCastDayOfWeek.3"] = "Wednesday, day 3 of the ISO-8601 week.",
        ["AzuraCastDayOfWeek.4"] = "Thursday, day 4 of the ISO-8601 week.",
        ["AzuraCastDayOfWeek.5"] = "Friday, day 5 of the ISO-8601 week.",
        ["AzuraCastDayOfWeek.6"] = "Saturday, day 6 of the ISO-8601 week.",
        ["AzuraCastDayOfWeek.7"] = "Sunday, day 7 of the ISO-8601 week.",

        ["AzuraCastFlashLevel"] = "The severity of a notification that AzuraCast shows to a user.",
        ["AzuraCastFlashLevel.success"] = "A notification that reports success.",
        ["AzuraCastFlashLevel.warning"] = "A notification that warns the user.",
        ["AzuraCastFlashLevel.danger"] = "A notification that reports an error.",
        ["AzuraCastFlashLevel.info"] = "A notification that only informs the user.",

        ["AzuraCastFrontendAdapter"] = "The broadcasting software that delivers the stream of a station to its listeners.",
        ["AzuraCastFrontendAdapter.icecast"] = "Broadcasting with Icecast 2.4.",
        ["AzuraCastFrontendAdapter.shoutcast2"] = "Broadcasting with Shoutcast DNAS 2.",
        ["AzuraCastFrontendAdapter.rsas"] = "Broadcasting with the Rocket Streaming Audio Server (RSAS).",
        ["AzuraCastFrontendAdapter.remote"] = "No local broadcasting service, so the station broadcasts through an external server.",

        ["AzuraCastMasterMePreset"] = "The preset of the master_me post-processing.",
        ["AzuraCastMasterMePreset."] = "No preset, which the server stores as null and treats as the general preset for music.",
        ["AzuraCastMasterMePreset.music_general"] = "A general preset for music.",
        ["AzuraCastMasterMePreset.speech_general"] = "A general preset for speech.",
        ["AzuraCastMasterMePreset.ebu_r128"] = "A preset for the EBU R128 loudness standard, whose target of -23 LUFS applies only while the loudness target of the station is 0.",
        ["AzuraCastMasterMePreset.apple_podcasts"] = "A preset for the loudness that Apple Podcasts asks for, whose target of -16 LUFS applies only while the loudness target of the station is 0.",
        ["AzuraCastMasterMePreset.youtube"] = "A preset for the loudness that YouTube asks for, whose target of -14 LUFS applies only while the loudness target of the station is 0.",

        ["AzuraCastPlaylistSource"] = "Where the songs of a playlist come from.",
        ["AzuraCastPlaylistSource.songs"] = "A playlist of songs from the media of the station.",
        ["AzuraCastPlaylistSource.playlists"] = "A playlist group, which plays other playlists as its members.",
        ["AzuraCastPlaylistSource.remote_url"] = "A playlist that plays audio from a remote URL.",
        ["AzuraCastPlaylistSource.requests"] = "A playlist that plays the songs that listeners requested and that the AutoDJ skips while no request is pending.",

        ["AzuraCastReleaseChannel"] = "The release channel from which AzuraCast takes its updates.",
        ["AzuraCastReleaseChannel.latest"] = "The rolling release, which follows every change of the development branch.",
        ["AzuraCastReleaseChannel.stable"] = "The stable channel, which follows only the tagged releases.",

        ["AzuraCastStationBackendPerformanceMode"] = "The tuning of the memory management of Liquidsoap, which trades CPU against memory.",
        ["AzuraCastStationBackendPerformanceMode."] = "No mode is stored, and the server applies no tuning.",
        ["AzuraCastStationBackendPerformanceMode.less_memory"] = "Tuning that uses less memory and more CPU.",
        ["AzuraCastStationBackendPerformanceMode.less_cpu"] = "Tuning that uses less CPU and more memory.",
        ["AzuraCastStationBackendPerformanceMode.balanced"] = "Tuning that balances CPU and memory use.",
        ["AzuraCastStationBackendPerformanceMode.disabled"] = "No tuning, so Liquidsoap keeps the settings of its own memory management.",

        ["AzuraCastStationScheduleEntryType.playlist"] = "A schedule entry that plays a playlist.",
        ["AzuraCastStationScheduleEntryType.streamer"] = "A schedule entry that lets a streamer or DJ broadcast live.",

        ["AzuraCastWebhookType"] = "The service that a webhook sends its notification to.",
        ["AzuraCastWebhookType.generic"] = "A message to any URL when the data of the station changes.",
        ["AzuraCastWebhookType.email"] = "An email to the given addresses.",
        ["AzuraCastWebhookType.tunein"] = "The changes of the song metadata, sent to TuneIn AIR.",
        ["AzuraCastWebhookType.radiode"] = "The changes of the song metadata, sent to radio.de.",
        ["AzuraCastWebhookType.radioreg"] = "The changes of the song metadata, sent to RadioReg.net.",
        ["AzuraCastWebhookType.getmeradio"] = "The changes of the song metadata, sent to GetMeRadio.",
        ["AzuraCastWebhookType.discord"] = "A custom message to a Discord server.",
        ["AzuraCastWebhookType.telegram"] = "A message to a Telegram channel through the Telegram Bot API.",
        ["AzuraCastWebhookType.groupme"] = "A message to a GroupMe channel through the GroupMe Bot API.",
        ["AzuraCastWebhookType.mastodon"] = "A post on a Mastodon instance.",
        ["AzuraCastWebhookType.bluesky"] = "A post on Bluesky.",
        ["AzuraCastWebhookType.google_analytics_v4"] = "The listener details of the stream, sent to Google Analytics 4.",
        ["AzuraCastWebhookType.matomo_analytics"] = "The listener details of the stream, sent to Matomo Analytics.",
        ["AzuraCastWebhookType.twitter"] = "A retired type for posts on Twitter, which the server still lists but no connector handles.",
        ["AzuraCastWebhookType.google_analytics"] = "A retired type for Google Analytics 3, which the server still lists but no connector handles.",

        ["AzuraCastNowPlayingCache.hit"] = "Data from the now-playing cache, a value that the document lists but the server does not send.",
        ["AzuraCastNowPlayingCache.database"] = "Data from the database, a value that the document lists but the server does not send.",
        ["AzuraCastNowPlayingCache.station"] = "Data built from the station, a value that the document lists but the server does not send.",
        ["AzuraCastNowPlayingCache.event"] = "Data that a webhook sends, which the server marks before it dispatches the webhooks.",

        ["AzuraCastStreamFormat"] = "The audio format of a station stream.",
        ["AzuraCastStreamFormat.mp3"] = "MP3 audio, the default format.",
        ["AzuraCastStreamFormat.ogg"] = "Ogg Vorbis audio.",
        ["AzuraCastStreamFormat.aac"] = "AAC audio in an ADTS stream.",
        ["AzuraCastStreamFormat.opus"] = "Opus audio in the Ogg container.",
        ["AzuraCastStreamFormat.flac"] = "Lossless FLAC audio in the Ogg container.",

        ["AzuraCastHlsStreamProfile"] = "The AAC encoding profile of an HLS stream.",
        ["AzuraCastHlsStreamProfile.aac"] = "AAC Low Complexity, the default profile.",
        ["AzuraCastHlsStreamProfile.aac_he"] = "High-Efficiency AAC (HE-AAC), for low bitrates.",
        ["AzuraCastHlsStreamProfile.aac_he_v2"] = "High-Efficiency AAC version 2 (HE-AAC v2), for very low bitrates.",

        ["AzuraCastFileType"] = "The kind of an entry in the media file list of a station.",
        ["AzuraCastFileType.directory"] = "A directory of the media storage.",
        ["AzuraCastFileType.media"] = "A media file that AzuraCast has processed.",
        ["AzuraCastFileType.cover_art"] = "An image file that serves as cover art.",
        ["AzuraCastFileType.unprocessable_file"] = "A file that AzuraCast could not process as media.",
        ["AzuraCastFileType.other"] = "Any other file, such as one that AzuraCast has not processed yet or one of a type that it never processes.",

        ["AzuraCastStationFileBatchAction.delete"] = "Delete the selected files and directories.",
        ["AzuraCastStationFileBatchAction.playlist"] = "Set the playlists of the selected files and directories to the given ones, which can include a new playlist.",
        ["AzuraCastStationFileBatchAction.move"] = "Move the selected files and directories to another directory.",
        ["AzuraCastStationFileBatchAction.queue"] = "Add the selected files to the queue of the AutoDJ.",
        ["AzuraCastStationFileBatchAction.immediate"] = "Play the selected files immediately, interrupting the current song.",
        ["AzuraCastStationFileBatchAction.reprocess"] = "Process the selected files again.",
        ["AzuraCastStationFileBatchAction.clear-extra"] = "Clear the extra metadata of the selected files and process them again.",
        ["AzuraCastStationFileBatchAction.clear-computed-autocue"] = "Clear the computed AutoCue values of the selected files and directories.",

        ["AzuraCastPlaylistBackendOption.interrupt"] = "Interrupt other songs to play at the scheduled time.",
        ["AzuraCastPlaylistBackendOption.single_track"] = "Play only one track at the scheduled time.",
        ["AzuraCastPlaylistBackendOption.merge"] = "Merge the playlist to play as a single track.",
        ["AzuraCastPlaylistBackendOption.loop_once"] = "A retired option, which a server that was upgraded from an old version can still hold and which has no effect.",

        ["AzuraCastPlaylistClonePart"] = "A part of a playlist that a clone copies.",
        ["AzuraCastPlaylistClonePart.schedule"] = "The scheduled playback times.",
        ["AzuraCastPlaylistClonePart.media"] = "The associated media and folders.",
        ["AzuraCastPlaylistClonePart.members"] = "The associated playlists of a playlist group.",

        ["AzuraCastPlaylistGroupAllowedRequests"] = "Which requests a member of a playlist group accepts.",
        ["AzuraCastPlaylistGroupAllowedRequests.any"] = "Requests for any song are accepted.",
        ["AzuraCastPlaylistGroupAllowedRequests.playlist"] = "Only requests for songs of the member playlist, or of its own members when it is a group, are accepted.",
        ["AzuraCastPlaylistGroupAllowedRequests.none"] = "No requests are accepted.",

        ["AzuraCastPlaylistOrder"] = "The order in which the AutoDJ plays the songs of a playlist.",
        ["AzuraCastPlaylistOrder.random"] = "A random song each time the queue is filled.",
        ["AzuraCastPlaylistOrder.shuffle"] = "The whole playlist shuffled once and then played through in that order.",
        ["AzuraCastPlaylistOrder.sequential"] = "The order of the playlist, as set by hand.",

        ["AzuraCastPlaylistRemoteType"] = "The kind of remote URL that a remote playlist plays from.",
        ["AzuraCastPlaylistRemoteType.stream"] = "An Icecast or Shoutcast stream URL.",
        ["AzuraCastPlaylistRemoteType.playlist"] = "The URL of an M3U or PLS playlist.",
        ["AzuraCastPlaylistRemoteType.other"] = "Any other remote URL, such as a file or an HLS stream.",

        ["AzuraCastPlaylistType"] = "How often and when the AutoDJ plays a playlist.",
        ["AzuraCastPlaylistType.default"] = "General rotation, shuffled with the other standard playlists by weight.",
        ["AzuraCastPlaylistType.once_per_x_songs"] = "Play once every set number of songs.",
        ["AzuraCastPlaylistType.once_per_x_minutes"] = "Play once every set number of minutes.",
        ["AzuraCastPlaylistType.once_per_hour"] = "Play once per hour at a set minute.",
        ["AzuraCastPlaylistType.custom"] = "A playlist whose use is defined by hand in the Liquidsoap configuration.",

        ["AzuraCastPodcastBatchAction.list"] = "List the selected episodes with their details.",
        ["AzuraCastPodcastBatchAction.delete"] = "Delete the selected episodes.",
        ["AzuraCastPodcastBatchAction.edit"] = "Edit the selected episodes with the records that the request sends.",

        ["AzuraCastPodcastSource"] = "Where the episodes of a podcast come from.",
        ["AzuraCastPodcastSource.manual"] = "Episodes whose audio is uploaded to each episode.",
        ["AzuraCastPodcastSource.playlist"] = "Episodes made from the media of a station playlist.",

        ["AzuraCastRemoteAdapter"] = "The type of server that a remote relay connects to.",
        ["AzuraCastRemoteAdapter.shoutcast1"] = "A Shoutcast 1 server.",
        ["AzuraCastRemoteAdapter.shoutcast2"] = "A Shoutcast 2 server.",
        ["AzuraCastRemoteAdapter.icecast"] = "An Icecast server.",
        ["AzuraCastRemoteAdapter.azurarelay"] = "An AzuraRelay server.",

        ["AzuraCastWebhookTrigger"] = "An event of the station that fires a webhook.",
        ["AzuraCastWebhookTrigger.song_changed"] = "When the currently playing song changes.",
        ["AzuraCastWebhookTrigger.song_changed_live"] = "When the song changes and a live streamer or DJ is connected.",
        ["AzuraCastWebhookTrigger.listener_gained"] = "When the listener count increases.",
        ["AzuraCastWebhookTrigger.listener_lost"] = "When the listener count decreases.",
        ["AzuraCastWebhookTrigger.live_connect"] = "When a live streamer or DJ connects to the stream.",
        ["AzuraCastWebhookTrigger.live_disconnect"] = "When a live streamer or DJ disconnects from the stream.",
        ["AzuraCastWebhookTrigger.station_offline"] = "When the station broadcast goes offline.",
        ["AzuraCastWebhookTrigger.station_online"] = "When the station broadcast comes online.",

        ["AzuraCastSortOrder.asc"] = "From the lowest value to the highest, and a text from A to Z.",
        ["AzuraCastSortOrder.desc"] = "From the highest value to the lowest, and a text from Z to A.",

        ["AzuraCastSongSortField.title"] = "The title of the song.",
        ["AzuraCastSongSortField.artist"] = "The artist of the song.",
        ["AzuraCastSongSortField.album"] = "The album of the song.",
        ["AzuraCastSongSortField.genre"] = "The genre of the song.",

        ["AzuraCastStationMediaSortField.path"] = "The path of the file below the media root.",
        ["AzuraCastStationMediaSortField.title"] = "The title of the song.",
        ["AzuraCastStationMediaSortField.artist"] = "The artist of the song.",
        ["AzuraCastStationMediaSortField.album"] = "The album of the song.",
        ["AzuraCastStationMediaSortField.genre"] = "The genre of the song.",
        ["AzuraCastStationMediaSortField.length"] = "The length of the song.",
        ["AzuraCastStationMediaSortField.mtime"] = "The time at which the file was last modified.",

        ["AzuraCastStationMountSortField.display_name"] = "The display name as it is stored, which is empty for a mount point or a relay that shows a generated name.",
        ["AzuraCastStationMountSortField.enable_autodj"] = "Whether the AutoDJ streams to the mount point or the relay.",

        ["AzuraCastStationStreamerSortField.display_name"] = "The display name of the streamer.",
        ["AzuraCastStationStreamerSortField.streamer_username"] = "The user name of the streamer.",

        ["AzuraCastDashboardStationSortField.name"] = "The name of the station.",
        ["AzuraCastDashboardStationSortField.listeners"] = "The current number of listeners.",
        ["AzuraCastDashboardStationSortField.now_playing"] = "Whether the station is on air.",

        ["AzuraCastStationReportSongRequestType.recent"] = "The requests that are not played yet.",
        ["AzuraCastStationReportSongRequestType.history"] = "The requests that were played.",

        ["AzuraCastStationReportChartType.unique"] = "The unique listeners.",
        ["AzuraCastStationReportChartType.average"] = "The average number of listeners."
    };

    /// <summary>
    /// The key of the sentence of a member: the type name and the wire value, joined by a full stop.
    /// </summary>
    public static string KeyOf(string typeName, string wireValue)
    {
        ArgumentNullException.ThrowIfNull(typeName);
        ArgumentNullException.ThrowIfNull(wireValue);

        return typeName + '.' + wireValue;
    }
}
