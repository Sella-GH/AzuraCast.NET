// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

using AzuraCast.Api.Account;
using AzuraCast.Api.Admin;
using AzuraCast.Api.Admin.Backups;
using AzuraCast.Api.Admin.CustomFields;
using AzuraCast.Api.Admin.Debugging;
using AzuraCast.Api.Admin.Roles;
using AzuraCast.Api.Admin.Settings;
using AzuraCast.Api.Admin.Stations;
using AzuraCast.Api.Admin.StorageLocations;
using AzuraCast.Api.Admin.Users;
using AzuraCast.Api.PublicApi;
using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.PublicApi.Stations;
using AzuraCast.Api.Stations;
using AzuraCast.Api.Stations.Broadcasting;
using AzuraCast.Api.Stations.HlsStreams;
using AzuraCast.Api.Stations.Media;
using AzuraCast.Api.Stations.MountPoints;
using AzuraCast.Api.Stations.Playlists;
using AzuraCast.Api.Stations.Podcasts;
using AzuraCast.Api.Stations.Queue;
using AzuraCast.Api.Stations.RemoteRelays;
using AzuraCast.Api.Stations.Reports;
using AzuraCast.Api.Stations.SftpUsers;
using AzuraCast.Api.Stations.Streamers;
using AzuraCast.Api.Stations.Webhooks;

namespace AzuraCast.Api.Serialization;

[JsonSerializable(typeof(AzuraCastAccountApiKeyCreateRequest), TypeInfoPropertyName = "AzuraCastAccountApiKeyCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastAccountAvatar))]
[JsonSerializable(typeof(AzuraCastAccountMe))]
[JsonSerializable(typeof(AzuraCastAccountMeRole))]
[JsonSerializable(typeof(AzuraCastAccountMeUpdateRequest), TypeInfoPropertyName = "AzuraCastAccountMeUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastAccountNewApiKey))]
[JsonSerializable(typeof(AzuraCastAccountPasskey))]
[JsonSerializable(typeof(AzuraCastAccountTwoFactorRegistrationResult))]
[JsonSerializable(typeof(AzuraCastAccountTwoFactorStatus))]
[JsonSerializable(typeof(AzuraCastAccountTwoFactorUpdateRequest), TypeInfoPropertyName = "AzuraCastAccountTwoFactorUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastAccountWebAuthnAttestationRequest), TypeInfoPropertyName = "AzuraCastAccountWebAuthnAttestationRequestUntracked")]
[JsonSerializable(typeof(AzuraCastAccountWebAuthnRegistration))]
[JsonSerializable(typeof(AzuraCastAccountWebAuthnRegistrationUpdateRequest), TypeInfoPropertyName = "AzuraCastAccountWebAuthnRegistrationUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastAdminApiKeyCreateRequest), TypeInfoPropertyName = "AzuraCastAdminApiKeyCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastAdminAuditLogChangeset))]
[JsonSerializable(typeof(AzuraCastAdminBackup))]
[JsonSerializable(typeof(AzuraCastAdminBackupRunCreateRequest), TypeInfoPropertyName = "AzuraCastAdminBackupRunCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastAdminDebugLogEntry))]
[JsonSerializable(typeof(AzuraCastAdminDebugLogResult))]
[JsonSerializable(typeof(AzuraCastAdminDebugQueue))]
[JsonSerializable(typeof(AzuraCastAdminDebugStation))]
[JsonSerializable(typeof(AzuraCastAdminDebugSyncTask))]
[JsonSerializable(typeof(AzuraCastAdminDebugTelnetUpdateRequest), TypeInfoPropertyName = "AzuraCastAdminDebugTelnetUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastAdminGeoLiteStatus))]
[JsonSerializable(typeof(AzuraCastAdminLogList))]
[JsonSerializable(typeof(AzuraCastAdminNewLoginTokenResponse))]
[JsonSerializable(typeof(AzuraCastAdminPermission))]
[JsonSerializable(typeof(AzuraCastAdminPermissions))]
[JsonSerializable(typeof(AzuraCastAdminRelay))]
[JsonSerializable(typeof(AzuraCastAdminRole))]
[JsonSerializable(typeof(AzuraCastAdminRoleCreateRequest), TypeInfoPropertyName = "AzuraCastAdminRoleCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastAdminRolePermissions))]
[JsonSerializable(typeof(AzuraCastAdminRolePermissionsRequest), TypeInfoPropertyName = "AzuraCastAdminRolePermissionsRequestUntracked")]
[JsonSerializable(typeof(AzuraCastAdminRoleStationPermission))]
[JsonSerializable(typeof(AzuraCastAdminRoleStationPermissionRequest), TypeInfoPropertyName = "AzuraCastAdminRoleStationPermissionRequestUntracked")]
[JsonSerializable(typeof(AzuraCastAdminRoleUpdateRequest), TypeInfoPropertyName = "AzuraCastAdminRoleUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastAdminRsasStatus))]
[JsonSerializable(typeof(AzuraCastAdminServerStats))]
[JsonSerializable(typeof(AzuraCastAdminServerStatsCpuStats))]
[JsonSerializable(typeof(AzuraCastAdminServerStatsCpuStatsSection))]
[JsonSerializable(typeof(AzuraCastAdminServerStatsMemoryStats))]
[JsonSerializable(typeof(AzuraCastAdminServerStatsNetworkInterfaceReceived))]
[JsonSerializable(typeof(AzuraCastAdminServerStatsNetworkInterfaceStats))]
[JsonSerializable(typeof(AzuraCastAdminServerStatsNetworkInterfaceTransmitted))]
[JsonSerializable(typeof(AzuraCastAdminServerStatsStorageStats))]
[JsonSerializable(typeof(AzuraCastAdminServiceData))]
[JsonSerializable(typeof(AzuraCastAdminShoutcastStatus))]
[JsonSerializable(typeof(AzuraCastAdminStationLogList))]
[JsonSerializable(typeof(AzuraCastAdminStereoToolStatus))]
[JsonSerializable(typeof(AzuraCastAdminTestMessageCreateRequest), TypeInfoPropertyName = "AzuraCastAdminTestMessageCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastAdminUpdateDetails))]
[JsonSerializable(typeof(AzuraCastAdminUserWithDetails))]
[JsonSerializable(typeof(AzuraCastApiKey))]
[JsonSerializable(typeof(AzuraCastAuditLog))]
[JsonSerializable(typeof(AzuraCastChangePasswordRequest), TypeInfoPropertyName = "AzuraCastChangePasswordRequestUntracked")]
[JsonSerializable(typeof(AzuraCastCustomField))]
[JsonSerializable(typeof(AzuraCastCustomFieldCreateRequest), TypeInfoPropertyName = "AzuraCastCustomFieldCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastCustomFieldUpdateRequest), TypeInfoPropertyName = "AzuraCastCustomFieldUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastDashboardChartPoint))]
[JsonSerializable(typeof(AzuraCastDashboardChartSeries))]
[JsonSerializable(typeof(AzuraCastDashboardChartSet))]
[JsonSerializable(typeof(AzuraCastDashboardCharts))]
[JsonSerializable(typeof(AzuraCastDetailedSongHistory))]
[JsonSerializable(typeof(AzuraCastError))]
[JsonSerializable(typeof(AzuraCastFileList))]
[JsonSerializable(typeof(AzuraCastFileListDir))]
[JsonSerializable(typeof(AzuraCastFormOption))]
[JsonSerializable(typeof(AzuraCastFormOptionGroup))]
[JsonSerializable(typeof(AzuraCastGenericBatchResult))]
[JsonSerializable(typeof(AzuraCastGenericBatchResultRecord))]
[JsonSerializable(typeof(AzuraCastGeoLiteUpdateRequest), TypeInfoPropertyName = "AzuraCastGeoLiteUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastListener))]
[JsonSerializable(typeof(AzuraCastListenerDevice))]
[JsonSerializable(typeof(AzuraCastListenerLocation))]
[JsonSerializable(typeof(AzuraCastLogContents))]
[JsonSerializable(typeof(AzuraCastLogType))]
[JsonSerializable(typeof(AzuraCastLoginTokenCreateRequest), TypeInfoPropertyName = "AzuraCastLoginTokenCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastMediaBatchResult))]
[JsonSerializable(typeof(AzuraCastMediaBatchResultRecord))]
[JsonSerializable(typeof(AzuraCastNotification))]
[JsonSerializable(typeof(AzuraCastNowPlaying))]
[JsonSerializable(typeof(AzuraCastNowPlayingCurrentSong))]
[JsonSerializable(typeof(AzuraCastNowPlayingListeners))]
[JsonSerializable(typeof(AzuraCastNowPlayingLive))]
[JsonSerializable(typeof(AzuraCastNowPlayingSongHistory))]
[JsonSerializable(typeof(AzuraCastNowPlayingStation))]
[JsonSerializable(typeof(AzuraCastNowPlayingStationMount))]
[JsonSerializable(typeof(AzuraCastNowPlayingStationQueue))]
[JsonSerializable(typeof(AzuraCastNowPlayingStationRemote))]
[JsonSerializable(typeof(AzuraCastNowPlayingWithLinks))]
[JsonSerializable(typeof(AzuraCastPlaylistCloneRequest), TypeInfoPropertyName = "AzuraCastPlaylistCloneRequestUntracked")]
[JsonSerializable(typeof(AzuraCastPlaylistConfigurationImportResult))]
[JsonSerializable(typeof(AzuraCastPodcast))]
[JsonSerializable(typeof(AzuraCastPodcastBatchRequest), TypeInfoPropertyName = "AzuraCastPodcastBatchRequestUntracked")]
[JsonSerializable(typeof(AzuraCastPodcastBatchResult))]
[JsonSerializable(typeof(AzuraCastPodcastBatchResultEpisode))]
[JsonSerializable(typeof(AzuraCastPodcastBrandingConfiguration))]
[JsonSerializable(typeof(AzuraCastPodcastBrandingConfigurationRequest), TypeInfoPropertyName = "AzuraCastPodcastBrandingConfigurationRequestUntracked")]
[JsonSerializable(typeof(AzuraCastPodcastCategory))]
[JsonSerializable(typeof(AzuraCastPodcastCreateRequest), TypeInfoPropertyName = "AzuraCastPodcastCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastPodcastEpisode))]
[JsonSerializable(typeof(AzuraCastPodcastEpisodeCreateRequest), TypeInfoPropertyName = "AzuraCastPodcastEpisodeCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastPodcastEpisodeUpdateRequest), TypeInfoPropertyName = "AzuraCastPodcastEpisodeUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastPodcastMedia))]
[JsonSerializable(typeof(AzuraCastPodcastUpdateRequest), TypeInfoPropertyName = "AzuraCastPodcastUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastRelay))]
[JsonSerializable(typeof(AzuraCastSettings))]
[JsonSerializable(typeof(AzuraCastSettingsUpdateRequest), TypeInfoPropertyName = "AzuraCastSettingsUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastSftpUser))]
[JsonSerializable(typeof(AzuraCastSftpUserCreateRequest), TypeInfoPropertyName = "AzuraCastSftpUserCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastSftpUserUpdateRequest), TypeInfoPropertyName = "AzuraCastSftpUserUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastSong))]
[JsonSerializable(typeof(AzuraCastStation))]
[JsonSerializable(typeof(AzuraCastStationBackendConfiguration))]
[JsonSerializable(typeof(AzuraCastStationBackendConfigurationRequest), TypeInfoPropertyName = "AzuraCastStationBackendConfigurationRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationBrandingConfiguration))]
[JsonSerializable(typeof(AzuraCastStationBrandingConfigurationRequest), TypeInfoPropertyName = "AzuraCastStationBrandingConfigurationRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationBulkMediaChange))]
[JsonSerializable(typeof(AzuraCastStationBulkMediaImport))]
[JsonSerializable(typeof(AzuraCastStationBulkMediaImportRow))]
[JsonSerializable(typeof(AzuraCastStationBulkMediaPreview))]
[JsonSerializable(typeof(AzuraCastStationBulkMediaPreviewRow))]
[JsonSerializable(typeof(AzuraCastStationBulkMediaPreviewRowChanges))]
[JsonSerializable(typeof(AzuraCastStationBulkMediaPreviewRowPlaylists))]
[JsonSerializable(typeof(AzuraCastStationCloneRequest), TypeInfoPropertyName = "AzuraCastStationCloneRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationCreateRequest), TypeInfoPropertyName = "AzuraCastStationCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationFileBatchUpdateRequest), TypeInfoPropertyName = "AzuraCastStationFileBatchUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationFileDirectories))]
[JsonSerializable(typeof(AzuraCastStationFileDirectory))]
[JsonSerializable(typeof(AzuraCastStationFileDirectoryCreateRequest), TypeInfoPropertyName = "AzuraCastStationFileDirectoryCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationFileUpdateRequest), TypeInfoPropertyName = "AzuraCastStationFileUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationFrontendConfiguration))]
[JsonSerializable(typeof(AzuraCastStationFrontendConfigurationRequest), TypeInfoPropertyName = "AzuraCastStationFrontendConfigurationRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationHlsStream))]
[JsonSerializable(typeof(AzuraCastStationHlsStreamCreateRequest), TypeInfoPropertyName = "AzuraCastStationHlsStreamCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationHlsStreamUpdateRequest), TypeInfoPropertyName = "AzuraCastStationHlsStreamUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationLiquidsoapConfig))]
[JsonSerializable(typeof(AzuraCastStationLiquidsoapConfigArea))]
[JsonSerializable(typeof(AzuraCastStationLiquidsoapConfigContents))]
[JsonSerializable(typeof(AzuraCastStationLiquidsoapConfigUpdateRequest), TypeInfoPropertyName = "AzuraCastStationLiquidsoapConfigUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationMedia))]
[JsonSerializable(typeof(AzuraCastStationMediaCreateRequest), TypeInfoPropertyName = "AzuraCastStationMediaCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationMediaMetadata))]
[JsonSerializable(typeof(AzuraCastStationMediaPlaylist))]
[JsonSerializable(typeof(AzuraCastStationMediaPlaylistRequest), TypeInfoPropertyName = "AzuraCastStationMediaPlaylistRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationMediaRecord))]
[JsonSerializable(typeof(AzuraCastStationMediaUpdateRequest), TypeInfoPropertyName = "AzuraCastStationMediaUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationMount))]
[JsonSerializable(typeof(AzuraCastStationMountCreateRequest), TypeInfoPropertyName = "AzuraCastStationMountCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationMountUpdateRequest), TypeInfoPropertyName = "AzuraCastStationMountUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationOnDemand))]
[JsonSerializable(typeof(AzuraCastStationPlaylist))]
[JsonSerializable(typeof(AzuraCastStationPlaylistApplyTo))]
[JsonSerializable(typeof(AzuraCastStationPlaylistApplyToPlaylist))]
[JsonSerializable(typeof(AzuraCastStationPlaylistApplyToUpdateRequest), TypeInfoPropertyName = "AzuraCastStationPlaylistApplyToUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationPlaylistCreateRequest), TypeInfoPropertyName = "AzuraCastStationPlaylistCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationPlaylistGroup))]
[JsonSerializable(typeof(AzuraCastStationPlaylistImportResult))]
[JsonSerializable(typeof(AzuraCastStationPlaylistImportResultImportResult))]
[JsonSerializable(typeof(AzuraCastStationPlaylistMemberRequest), TypeInfoPropertyName = "AzuraCastStationPlaylistMemberRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationPlaylistMembersUpdateRequest), TypeInfoPropertyName = "AzuraCastStationPlaylistMembersUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationPlaylistOrderItem))]
[JsonSerializable(typeof(AzuraCastStationPlaylistOrderUpdateRequest), TypeInfoPropertyName = "AzuraCastStationPlaylistOrderUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationPlaylistParentGroup))]
[JsonSerializable(typeof(AzuraCastStationPlaylistQueue))]
[JsonSerializable(typeof(AzuraCastStationPlaylistUpdateRequest), TypeInfoPropertyName = "AzuraCastStationPlaylistUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationProfile))]
[JsonSerializable(typeof(AzuraCastStationQueueItem))]
[JsonSerializable(typeof(AzuraCastStationQuota))]
[JsonSerializable(typeof(AzuraCastStationRemote))]
[JsonSerializable(typeof(AzuraCastStationRemoteCreateRequest), TypeInfoPropertyName = "AzuraCastStationRemoteCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationRemoteUpdateRequest), TypeInfoPropertyName = "AzuraCastStationRemoteUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationReportAltSeries))]
[JsonSerializable(typeof(AzuraCastStationReportAltValue))]
[JsonSerializable(typeof(AzuraCastStationReportBestAndWorst))]
[JsonSerializable(typeof(AzuraCastStationReportBestAndWorstSongs))]
[JsonSerializable(typeof(AzuraCastStationReportBrowserRow))]
[JsonSerializable(typeof(AzuraCastStationReportByBrowser))]
[JsonSerializable(typeof(AzuraCastStationReportByClient))]
[JsonSerializable(typeof(AzuraCastStationReportByCountry))]
[JsonSerializable(typeof(AzuraCastStationReportByListeningTime))]
[JsonSerializable(typeof(AzuraCastStationReportByStream))]
[JsonSerializable(typeof(AzuraCastStationReportChart))]
[JsonSerializable(typeof(AzuraCastStationReportChartDataset))]
[JsonSerializable(typeof(AzuraCastStationReportCharts))]
[JsonSerializable(typeof(AzuraCastStationReportClientRow))]
[JsonSerializable(typeof(AzuraCastStationReportCountryRow))]
[JsonSerializable(typeof(AzuraCastStationReportDailyChart))]
[JsonSerializable(typeof(AzuraCastStationReportHourlyCharts))]
[JsonSerializable(typeof(AzuraCastStationReportLineSeries))]
[JsonSerializable(typeof(AzuraCastStationReportListeningTimeRow))]
[JsonSerializable(typeof(AzuraCastStationReportMostPlayed))]
[JsonSerializable(typeof(AzuraCastStationReportPoint))]
[JsonSerializable(typeof(AzuraCastStationReportSeriesChart))]
[JsonSerializable(typeof(AzuraCastStationReportSongRequest))]
[JsonSerializable(typeof(AzuraCastStationReportSongStat))]
[JsonSerializable(typeof(AzuraCastStationReportStreamRow))]
[JsonSerializable(typeof(AzuraCastStationReportValueSeries))]
[JsonSerializable(typeof(AzuraCastStationRequest))]
[JsonSerializable(typeof(AzuraCastStationSchedule))]
[JsonSerializable(typeof(AzuraCastStationScheduleEntry))]
[JsonSerializable(typeof(AzuraCastStationScheduleGroupMember))]
[JsonSerializable(typeof(AzuraCastStationSchedulePlaylistEvent))]
[JsonSerializable(typeof(AzuraCastStationScheduleRequest), TypeInfoPropertyName = "AzuraCastStationScheduleRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationScheduleStreamerEvent))]
[JsonSerializable(typeof(AzuraCastStationServiceStatus))]
[JsonSerializable(typeof(AzuraCastStationStreamer))]
[JsonSerializable(typeof(AzuraCastStationStreamerBroadcast))]
[JsonSerializable(typeof(AzuraCastStationStreamerBroadcastEntity))]
[JsonSerializable(typeof(AzuraCastStationStreamerBroadcastRecording))]
[JsonSerializable(typeof(AzuraCastStationStreamerCreateRequest), TypeInfoPropertyName = "AzuraCastStationStreamerCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationStreamerReference))]
[JsonSerializable(typeof(AzuraCastStationStreamerUpdateRequest), TypeInfoPropertyName = "AzuraCastStationStreamerUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationUpdateRequest), TypeInfoPropertyName = "AzuraCastStationUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWaveform))]
[JsonSerializable(typeof(AzuraCastStationWaveformCreateRequest), TypeInfoPropertyName = "AzuraCastStationWaveformCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhook))]
[JsonSerializable(typeof(AzuraCastStationWebhookBluesky))]
[JsonSerializable(typeof(AzuraCastStationWebhookBlueskyCreateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookBlueskyCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookBlueskyUpdateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookBlueskyUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigBluesky))]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigBlueskyRequest), TypeInfoPropertyName = "AzuraCastStationWebhookConfigBlueskyRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigDiscord))]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigDiscordRequest), TypeInfoPropertyName = "AzuraCastStationWebhookConfigDiscordRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigEmail))]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigEmailRequest), TypeInfoPropertyName = "AzuraCastStationWebhookConfigEmailRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigGeneric))]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigGenericRequest), TypeInfoPropertyName = "AzuraCastStationWebhookConfigGenericRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigGetMeRadio))]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigGetMeRadioRequest), TypeInfoPropertyName = "AzuraCastStationWebhookConfigGetMeRadioRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigGoogleAnalyticsV4))]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigGoogleAnalyticsV4Request), TypeInfoPropertyName = "AzuraCastStationWebhookConfigGoogleAnalyticsV4RequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigGroupMe))]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigGroupMeRequest), TypeInfoPropertyName = "AzuraCastStationWebhookConfigGroupMeRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigMastodon))]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigMastodonRequest), TypeInfoPropertyName = "AzuraCastStationWebhookConfigMastodonRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigMatomoAnalytics))]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigMatomoAnalyticsRequest), TypeInfoPropertyName = "AzuraCastStationWebhookConfigMatomoAnalyticsRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigRadioDe))]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigRadioDeRequest), TypeInfoPropertyName = "AzuraCastStationWebhookConfigRadioDeRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigRadioReg))]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigRadioRegRequest), TypeInfoPropertyName = "AzuraCastStationWebhookConfigRadioRegRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigTelegram))]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigTelegramRequest), TypeInfoPropertyName = "AzuraCastStationWebhookConfigTelegramRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigTuneIn))]
[JsonSerializable(typeof(AzuraCastStationWebhookConfigTuneInRequest), TypeInfoPropertyName = "AzuraCastStationWebhookConfigTuneInRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookCreateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookDiscord))]
[JsonSerializable(typeof(AzuraCastStationWebhookDiscordCreateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookDiscordCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookDiscordUpdateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookDiscordUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookEmail))]
[JsonSerializable(typeof(AzuraCastStationWebhookEmailCreateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookEmailCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookEmailUpdateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookEmailUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookGeneric))]
[JsonSerializable(typeof(AzuraCastStationWebhookGenericCreateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookGenericCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookGenericUpdateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookGenericUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookGetMeRadio))]
[JsonSerializable(typeof(AzuraCastStationWebhookGetMeRadioCreateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookGetMeRadioCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookGetMeRadioUpdateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookGetMeRadioUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookGoogleAnalyticsV3))]
[JsonSerializable(typeof(AzuraCastStationWebhookGoogleAnalyticsV3CreateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookGoogleAnalyticsV3CreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookGoogleAnalyticsV3UpdateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookGoogleAnalyticsV3UpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookGoogleAnalyticsV4))]
[JsonSerializable(typeof(AzuraCastStationWebhookGoogleAnalyticsV4CreateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookGoogleAnalyticsV4CreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookGoogleAnalyticsV4UpdateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookGoogleAnalyticsV4UpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookGroupMe))]
[JsonSerializable(typeof(AzuraCastStationWebhookGroupMeCreateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookGroupMeCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookGroupMeUpdateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookGroupMeUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookMastodon))]
[JsonSerializable(typeof(AzuraCastStationWebhookMastodonCreateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookMastodonCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookMastodonUpdateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookMastodonUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookMatomoAnalytics))]
[JsonSerializable(typeof(AzuraCastStationWebhookMatomoAnalyticsCreateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookMatomoAnalyticsCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookMatomoAnalyticsUpdateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookMatomoAnalyticsUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookRadioDe))]
[JsonSerializable(typeof(AzuraCastStationWebhookRadioDeCreateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookRadioDeCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookRadioDeUpdateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookRadioDeUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookRadioReg))]
[JsonSerializable(typeof(AzuraCastStationWebhookRadioRegCreateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookRadioRegCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookRadioRegUpdateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookRadioRegUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookTelegram))]
[JsonSerializable(typeof(AzuraCastStationWebhookTelegramCreateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookTelegramCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookTelegramUpdateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookTelegramUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookTuneIn))]
[JsonSerializable(typeof(AzuraCastStationWebhookTuneInCreateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookTuneInCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookTuneInUpdateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookTuneInUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookTwitter))]
[JsonSerializable(typeof(AzuraCastStationWebhookTwitterCreateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookTwitterCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookTwitterUpdateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookTwitterUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStationWebhookUpdateRequest), TypeInfoPropertyName = "AzuraCastStationWebhookUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStatus))]
[JsonSerializable(typeof(AzuraCastStorageLocation))]
[JsonSerializable(typeof(AzuraCastStorageLocationCreateRequest), TypeInfoPropertyName = "AzuraCastStorageLocationCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStorageLocationUpdateRequest), TypeInfoPropertyName = "AzuraCastStorageLocationUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastStreamerBroadcastBatchRequest), TypeInfoPropertyName = "AzuraCastStreamerBroadcastBatchRequestUntracked")]
[JsonSerializable(typeof(AzuraCastSuccess))]
[JsonSerializable(typeof(AzuraCastSystemStatus))]
[JsonSerializable(typeof(AzuraCastTaskWithLog))]
[JsonSerializable(typeof(AzuraCastTime))]
[JsonSerializable(typeof(AzuraCastToastNotification))]
[JsonSerializable(typeof(AzuraCastUploadedRecordStatus))]
[JsonSerializable(typeof(AzuraCastUser))]
[JsonSerializable(typeof(AzuraCastUserCreateRequest), TypeInfoPropertyName = "AzuraCastUserCreateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastUserLoginToken))]
[JsonSerializable(typeof(AzuraCastUserLoginTokenWithLinks))]
[JsonSerializable(typeof(AzuraCastUserRole))]
[JsonSerializable(typeof(AzuraCastUserUpdateRequest), TypeInfoPropertyName = "AzuraCastUserUpdateRequestUntracked")]
[JsonSerializable(typeof(AzuraCastWidgetCustomization))]
[JsonSerializable(typeof(AzuraCastAdminDebugLogEntryLevel))]
[JsonSerializable(typeof(AzuraCastAdminDebugQueueName))]
[JsonSerializable(typeof(AzuraCastAnalyticsLevel))]
[JsonSerializable(typeof(AzuraCastAudioProcessingMethod))]
[JsonSerializable(typeof(AzuraCastAuditLogOperation))]
[JsonSerializable(typeof(AzuraCastBackendAdapter))]
[JsonSerializable(typeof(AzuraCastCrossfadeMode))]
[JsonSerializable(typeof(AzuraCastDashboardStationSortField))]
[JsonSerializable(typeof(AzuraCastDayOfWeek))]
[JsonSerializable(typeof(AzuraCastFileType))]
[JsonSerializable(typeof(AzuraCastFlashLevel))]
[JsonSerializable(typeof(AzuraCastFrontendAdapter))]
[JsonSerializable(typeof(AzuraCastGlobalPermission))]
[JsonSerializable(typeof(AzuraCastHlsStreamProfile))]
[JsonSerializable(typeof(AzuraCastIpSource))]
[JsonSerializable(typeof(AzuraCastLoginTokenType))]
[JsonSerializable(typeof(AzuraCastMasterMePreset))]
[JsonSerializable(typeof(AzuraCastNowPlayingCache))]
[JsonSerializable(typeof(AzuraCastPlaylistBackendOption))]
[JsonSerializable(typeof(AzuraCastPlaylistClonePart))]
[JsonSerializable(typeof(AzuraCastPlaylistGroupAllowedRequests))]
[JsonSerializable(typeof(AzuraCastPlaylistOrder))]
[JsonSerializable(typeof(AzuraCastPlaylistRemoteType))]
[JsonSerializable(typeof(AzuraCastPlaylistSource))]
[JsonSerializable(typeof(AzuraCastPlaylistType))]
[JsonSerializable(typeof(AzuraCastPodcastBatchAction))]
[JsonSerializable(typeof(AzuraCastPodcastSource))]
[JsonSerializable(typeof(AzuraCastReleaseChannel))]
[JsonSerializable(typeof(AzuraCastRemoteAdapter))]
[JsonSerializable(typeof(AzuraCastSongSortField))]
[JsonSerializable(typeof(AzuraCastSortOrder))]
[JsonSerializable(typeof(AzuraCastStationBackendPerformanceMode))]
[JsonSerializable(typeof(AzuraCastStationClonePart))]
[JsonSerializable(typeof(AzuraCastStationFileBatchAction))]
[JsonSerializable(typeof(AzuraCastStationMediaSortField))]
[JsonSerializable(typeof(AzuraCastStationMountSortField))]
[JsonSerializable(typeof(AzuraCastStationPermission))]
[JsonSerializable(typeof(AzuraCastStationReportChartType))]
[JsonSerializable(typeof(AzuraCastStationReportSongRequestType))]
[JsonSerializable(typeof(AzuraCastStationScheduleEntryType))]
[JsonSerializable(typeof(AzuraCastStationStreamerSortField))]
[JsonSerializable(typeof(AzuraCastStorageLocationAdapter))]
[JsonSerializable(typeof(AzuraCastStorageLocationType))]
[JsonSerializable(typeof(AzuraCastStreamFormat))]
[JsonSerializable(typeof(AzuraCastSupportedTheme))]
[JsonSerializable(typeof(AzuraCastWebhookTrigger))]
[JsonSerializable(typeof(AzuraCastWebhookType))]
[JsonSerializable(typeof(AzuraCastDoubleOrDoubleList))]
[JsonSerializable(typeof(AzuraCastInt64OrString))]
[JsonSerializable(typeof(AzuraCastStationMediaPlaylistOrInt64))]
[JsonSerializable(typeof(AzuraCastStationMediaPlaylistRequestOrInt64))]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastAccountPasskey>), TypeInfoPropertyName = "AzuraCastPageAzuraCastAccountPasskey")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastAdminBackup>), TypeInfoPropertyName = "AzuraCastPageAzuraCastAdminBackup")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastAdminRole>), TypeInfoPropertyName = "AzuraCastPageAzuraCastAdminRole")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastAdminUserWithDetails>), TypeInfoPropertyName = "AzuraCastPageAzuraCastAdminUserWithDetails")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastApiKey>), TypeInfoPropertyName = "AzuraCastPageAzuraCastApiKey")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastAuditLog>), TypeInfoPropertyName = "AzuraCastPageAzuraCastAuditLog")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastCustomField>), TypeInfoPropertyName = "AzuraCastPageAzuraCastCustomField")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastDetailedSongHistory>), TypeInfoPropertyName = "AzuraCastPageAzuraCastDetailedSongHistory")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastFileList>), TypeInfoPropertyName = "AzuraCastPageAzuraCastFileList")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastNowPlayingWithLinks>), TypeInfoPropertyName = "AzuraCastPageAzuraCastNowPlayingWithLinks")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastPodcast>), TypeInfoPropertyName = "AzuraCastPageAzuraCastPodcast")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastPodcastEpisode>), TypeInfoPropertyName = "AzuraCastPageAzuraCastPodcastEpisode")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastRelay>), TypeInfoPropertyName = "AzuraCastPageAzuraCastRelay")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastSftpUser>), TypeInfoPropertyName = "AzuraCastPageAzuraCastSftpUser")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastStation>), TypeInfoPropertyName = "AzuraCastPageAzuraCastStation")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastStationHlsStream>), TypeInfoPropertyName = "AzuraCastPageAzuraCastStationHlsStream")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastStationMedia>), TypeInfoPropertyName = "AzuraCastPageAzuraCastStationMedia")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastStationMount>), TypeInfoPropertyName = "AzuraCastPageAzuraCastStationMount")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastStationOnDemand>), TypeInfoPropertyName = "AzuraCastPageAzuraCastStationOnDemand")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastStationPlaylist>), TypeInfoPropertyName = "AzuraCastPageAzuraCastStationPlaylist")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastStationPlaylistQueue>), TypeInfoPropertyName = "AzuraCastPageAzuraCastStationPlaylistQueue")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastStationQueueItem>), TypeInfoPropertyName = "AzuraCastPageAzuraCastStationQueueItem")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastStationRemote>), TypeInfoPropertyName = "AzuraCastPageAzuraCastStationRemote")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastStationReportSongRequest>), TypeInfoPropertyName = "AzuraCastPageAzuraCastStationReportSongRequest")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastStationRequest>), TypeInfoPropertyName = "AzuraCastPageAzuraCastStationRequest")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastStationStreamer>), TypeInfoPropertyName = "AzuraCastPageAzuraCastStationStreamer")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastStationStreamerBroadcast>), TypeInfoPropertyName = "AzuraCastPageAzuraCastStationStreamerBroadcast")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastStationWebhook>), TypeInfoPropertyName = "AzuraCastPageAzuraCastStationWebhook")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastStorageLocation>), TypeInfoPropertyName = "AzuraCastPageAzuraCastStorageLocation")]
[JsonSerializable(typeof(AzuraCastPage<AzuraCastUserLoginTokenWithLinks>), TypeInfoPropertyName = "AzuraCastPageAzuraCastUserLoginTokenWithLinks")]
[JsonSerializable(typeof(IReadOnlyDictionary<string, IReadOnlyList<AzuraCastFormOption>>), TypeInfoPropertyName = "IReadOnlyDictionaryStringIReadOnlyListAzuraCastFormOption")]
[JsonSerializable(typeof(IReadOnlyDictionary<string, JsonElement>), TypeInfoPropertyName = "IReadOnlyDictionaryStringJsonElement")]
[JsonSerializable(typeof(IReadOnlyDictionary<string, long>), TypeInfoPropertyName = "IReadOnlyDictionaryStringInt64")]
[JsonSerializable(typeof(IReadOnlyDictionary<string, string>), TypeInfoPropertyName = "IReadOnlyDictionaryStringString")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastAccountPasskey>), TypeInfoPropertyName = "IReadOnlyListAzuraCastAccountPasskey")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastAdminBackup>), TypeInfoPropertyName = "IReadOnlyListAzuraCastAdminBackup")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastAdminDebugQueue>), TypeInfoPropertyName = "IReadOnlyListAzuraCastAdminDebugQueue")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastAdminDebugStation>), TypeInfoPropertyName = "IReadOnlyListAzuraCastAdminDebugStation")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastAdminDebugSyncTask>), TypeInfoPropertyName = "IReadOnlyListAzuraCastAdminDebugSyncTask")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastAdminRelay>), TypeInfoPropertyName = "IReadOnlyListAzuraCastAdminRelay")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastAdminRole>), TypeInfoPropertyName = "IReadOnlyListAzuraCastAdminRole")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastAdminServiceData>), TypeInfoPropertyName = "IReadOnlyListAzuraCastAdminServiceData")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastAdminUserWithDetails>), TypeInfoPropertyName = "IReadOnlyListAzuraCastAdminUserWithDetails")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastApiKey>), TypeInfoPropertyName = "IReadOnlyListAzuraCastApiKey")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastAuditLog>), TypeInfoPropertyName = "IReadOnlyListAzuraCastAuditLog")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastCustomField>), TypeInfoPropertyName = "IReadOnlyListAzuraCastCustomField")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastDetailedSongHistory>), TypeInfoPropertyName = "IReadOnlyListAzuraCastDetailedSongHistory")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastFileList>), TypeInfoPropertyName = "IReadOnlyListAzuraCastFileList")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastFormOption>), TypeInfoPropertyName = "IReadOnlyListAzuraCastFormOption")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastListener>), TypeInfoPropertyName = "IReadOnlyListAzuraCastListener")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastLogType>), TypeInfoPropertyName = "IReadOnlyListAzuraCastLogType")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastNotification>), TypeInfoPropertyName = "IReadOnlyListAzuraCastNotification")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastNowPlaying>), TypeInfoPropertyName = "IReadOnlyListAzuraCastNowPlaying")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastNowPlayingStation>), TypeInfoPropertyName = "IReadOnlyListAzuraCastNowPlayingStation")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastNowPlayingWithLinks>), TypeInfoPropertyName = "IReadOnlyListAzuraCastNowPlayingWithLinks")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastPodcast>), TypeInfoPropertyName = "IReadOnlyListAzuraCastPodcast")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastPodcastEpisode>), TypeInfoPropertyName = "IReadOnlyListAzuraCastPodcastEpisode")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastRelay>), TypeInfoPropertyName = "IReadOnlyListAzuraCastRelay")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastSftpUser>), TypeInfoPropertyName = "IReadOnlyListAzuraCastSftpUser")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStation>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStation")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStationHlsStream>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStationHlsStream")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStationMedia>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStationMedia")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStationMount>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStationMount")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStationOnDemand>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStationOnDemand")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStationPlaylist>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStationPlaylist")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStationPlaylistOrderItem>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStationPlaylistOrderItem")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStationPlaylistQueue>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStationPlaylistQueue")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStationQueueItem>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStationQueueItem")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStationRemote>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStationRemote")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStationReportSongRequest>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStationReportSongRequest")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStationRequest>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStationRequest")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStationScheduleEntry>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStationScheduleEntry")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStationSchedulePlaylistEvent>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStationSchedulePlaylistEvent")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStationScheduleStreamerEvent>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStationScheduleStreamerEvent")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStationStreamer>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStationStreamer")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStationStreamerBroadcast>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStationStreamerBroadcast")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStationWebhook>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStationWebhook")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastStorageLocation>), TypeInfoPropertyName = "IReadOnlyListAzuraCastStorageLocation")]
[JsonSerializable(typeof(IReadOnlyList<AzuraCastUserLoginTokenWithLinks>), TypeInfoPropertyName = "IReadOnlyListAzuraCastUserLoginTokenWithLinks")]
internal sealed partial class AzuraCastJsonContext
{
    /// <summary>
    /// The request records, the only types whose properties are written when they were set.
    /// </summary>
    private static readonly FrozenSet<Type> RequestBodyTypes = FrozenSet.ToFrozenSet<Type>
    ([
        typeof(AzuraCastAccountApiKeyCreateRequest),
        typeof(AzuraCastAccountMeUpdateRequest),
        typeof(AzuraCastAccountTwoFactorUpdateRequest),
        typeof(AzuraCastAccountWebAuthnAttestationRequest),
        typeof(AzuraCastAccountWebAuthnRegistrationUpdateRequest),
        typeof(AzuraCastAdminApiKeyCreateRequest),
        typeof(AzuraCastAdminBackupRunCreateRequest),
        typeof(AzuraCastAdminDebugTelnetUpdateRequest),
        typeof(AzuraCastAdminRoleCreateRequest),
        typeof(AzuraCastAdminRolePermissionsRequest),
        typeof(AzuraCastAdminRoleStationPermissionRequest),
        typeof(AzuraCastAdminRoleUpdateRequest),
        typeof(AzuraCastAdminTestMessageCreateRequest),
        typeof(AzuraCastChangePasswordRequest),
        typeof(AzuraCastCustomFieldCreateRequest),
        typeof(AzuraCastCustomFieldUpdateRequest),
        typeof(AzuraCastGeoLiteUpdateRequest),
        typeof(AzuraCastLoginTokenCreateRequest),
        typeof(AzuraCastPlaylistCloneRequest),
        typeof(AzuraCastPodcastBatchRequest),
        typeof(AzuraCastPodcastBrandingConfigurationRequest),
        typeof(AzuraCastPodcastCreateRequest),
        typeof(AzuraCastPodcastEpisodeCreateRequest),
        typeof(AzuraCastPodcastEpisodeUpdateRequest),
        typeof(AzuraCastPodcastUpdateRequest),
        typeof(AzuraCastSettingsUpdateRequest),
        typeof(AzuraCastSftpUserCreateRequest),
        typeof(AzuraCastSftpUserUpdateRequest),
        typeof(AzuraCastStationBackendConfigurationRequest),
        typeof(AzuraCastStationBrandingConfigurationRequest),
        typeof(AzuraCastStationCloneRequest),
        typeof(AzuraCastStationCreateRequest),
        typeof(AzuraCastStationFileBatchUpdateRequest),
        typeof(AzuraCastStationFileDirectoryCreateRequest),
        typeof(AzuraCastStationFileUpdateRequest),
        typeof(AzuraCastStationFrontendConfigurationRequest),
        typeof(AzuraCastStationHlsStreamCreateRequest),
        typeof(AzuraCastStationHlsStreamUpdateRequest),
        typeof(AzuraCastStationLiquidsoapConfigUpdateRequest),
        typeof(AzuraCastStationMediaCreateRequest),
        typeof(AzuraCastStationMediaPlaylistRequest),
        typeof(AzuraCastStationMediaUpdateRequest),
        typeof(AzuraCastStationMountCreateRequest),
        typeof(AzuraCastStationMountUpdateRequest),
        typeof(AzuraCastStationPlaylistApplyToUpdateRequest),
        typeof(AzuraCastStationPlaylistCreateRequest),
        typeof(AzuraCastStationPlaylistMemberRequest),
        typeof(AzuraCastStationPlaylistMembersUpdateRequest),
        typeof(AzuraCastStationPlaylistOrderUpdateRequest),
        typeof(AzuraCastStationPlaylistUpdateRequest),
        typeof(AzuraCastStationRemoteCreateRequest),
        typeof(AzuraCastStationRemoteUpdateRequest),
        typeof(AzuraCastStationScheduleRequest),
        typeof(AzuraCastStationStreamerCreateRequest),
        typeof(AzuraCastStationStreamerUpdateRequest),
        typeof(AzuraCastStationUpdateRequest),
        typeof(AzuraCastStationWaveformCreateRequest),
        typeof(AzuraCastStationWebhookBlueskyCreateRequest),
        typeof(AzuraCastStationWebhookBlueskyUpdateRequest),
        typeof(AzuraCastStationWebhookConfigBlueskyRequest),
        typeof(AzuraCastStationWebhookConfigDiscordRequest),
        typeof(AzuraCastStationWebhookConfigEmailRequest),
        typeof(AzuraCastStationWebhookConfigGenericRequest),
        typeof(AzuraCastStationWebhookConfigGetMeRadioRequest),
        typeof(AzuraCastStationWebhookConfigGoogleAnalyticsV4Request),
        typeof(AzuraCastStationWebhookConfigGroupMeRequest),
        typeof(AzuraCastStationWebhookConfigMastodonRequest),
        typeof(AzuraCastStationWebhookConfigMatomoAnalyticsRequest),
        typeof(AzuraCastStationWebhookConfigRadioDeRequest),
        typeof(AzuraCastStationWebhookConfigRadioRegRequest),
        typeof(AzuraCastStationWebhookConfigTelegramRequest),
        typeof(AzuraCastStationWebhookConfigTuneInRequest),
        typeof(AzuraCastStationWebhookCreateRequest),
        typeof(AzuraCastStationWebhookDiscordCreateRequest),
        typeof(AzuraCastStationWebhookDiscordUpdateRequest),
        typeof(AzuraCastStationWebhookEmailCreateRequest),
        typeof(AzuraCastStationWebhookEmailUpdateRequest),
        typeof(AzuraCastStationWebhookGenericCreateRequest),
        typeof(AzuraCastStationWebhookGenericUpdateRequest),
        typeof(AzuraCastStationWebhookGetMeRadioCreateRequest),
        typeof(AzuraCastStationWebhookGetMeRadioUpdateRequest),
        typeof(AzuraCastStationWebhookGoogleAnalyticsV3CreateRequest),
        typeof(AzuraCastStationWebhookGoogleAnalyticsV3UpdateRequest),
        typeof(AzuraCastStationWebhookGoogleAnalyticsV4CreateRequest),
        typeof(AzuraCastStationWebhookGoogleAnalyticsV4UpdateRequest),
        typeof(AzuraCastStationWebhookGroupMeCreateRequest),
        typeof(AzuraCastStationWebhookGroupMeUpdateRequest),
        typeof(AzuraCastStationWebhookMastodonCreateRequest),
        typeof(AzuraCastStationWebhookMastodonUpdateRequest),
        typeof(AzuraCastStationWebhookMatomoAnalyticsCreateRequest),
        typeof(AzuraCastStationWebhookMatomoAnalyticsUpdateRequest),
        typeof(AzuraCastStationWebhookRadioDeCreateRequest),
        typeof(AzuraCastStationWebhookRadioDeUpdateRequest),
        typeof(AzuraCastStationWebhookRadioRegCreateRequest),
        typeof(AzuraCastStationWebhookRadioRegUpdateRequest),
        typeof(AzuraCastStationWebhookTelegramCreateRequest),
        typeof(AzuraCastStationWebhookTelegramUpdateRequest),
        typeof(AzuraCastStationWebhookTuneInCreateRequest),
        typeof(AzuraCastStationWebhookTuneInUpdateRequest),
        typeof(AzuraCastStationWebhookTwitterCreateRequest),
        typeof(AzuraCastStationWebhookTwitterUpdateRequest),
        typeof(AzuraCastStationWebhookUpdateRequest),
        typeof(AzuraCastStorageLocationCreateRequest),
        typeof(AzuraCastStorageLocationUpdateRequest),
        typeof(AzuraCastStreamerBroadcastBatchRequest),
        typeof(AzuraCastUserCreateRequest),
        typeof(AzuraCastUserUpdateRequest)
    ]);

    /// <summary>
    /// The type info of <see cref="AzuraCastAccountApiKeyCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastAccountApiKeyCreateRequest> AzuraCastAccountApiKeyCreateRequest
        => GetTrackedTypeInfo<AzuraCastAccountApiKeyCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastAccountMeUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastAccountMeUpdateRequest> AzuraCastAccountMeUpdateRequest
        => GetTrackedTypeInfo<AzuraCastAccountMeUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastAccountTwoFactorUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastAccountTwoFactorUpdateRequest> AzuraCastAccountTwoFactorUpdateRequest
        => GetTrackedTypeInfo<AzuraCastAccountTwoFactorUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastAccountWebAuthnAttestationRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastAccountWebAuthnAttestationRequest> AzuraCastAccountWebAuthnAttestationRequest
        => GetTrackedTypeInfo<AzuraCastAccountWebAuthnAttestationRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastAccountWebAuthnRegistrationUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastAccountWebAuthnRegistrationUpdateRequest> AzuraCastAccountWebAuthnRegistrationUpdateRequest
        => GetTrackedTypeInfo<AzuraCastAccountWebAuthnRegistrationUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastAdminApiKeyCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastAdminApiKeyCreateRequest> AzuraCastAdminApiKeyCreateRequest
        => GetTrackedTypeInfo<AzuraCastAdminApiKeyCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastAdminBackupRunCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastAdminBackupRunCreateRequest> AzuraCastAdminBackupRunCreateRequest
        => GetTrackedTypeInfo<AzuraCastAdminBackupRunCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastAdminDebugTelnetUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastAdminDebugTelnetUpdateRequest> AzuraCastAdminDebugTelnetUpdateRequest
        => GetTrackedTypeInfo<AzuraCastAdminDebugTelnetUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastAdminRoleCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastAdminRoleCreateRequest> AzuraCastAdminRoleCreateRequest
        => GetTrackedTypeInfo<AzuraCastAdminRoleCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastAdminRolePermissionsRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastAdminRolePermissionsRequest> AzuraCastAdminRolePermissionsRequest
        => GetTrackedTypeInfo<AzuraCastAdminRolePermissionsRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastAdminRoleStationPermissionRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastAdminRoleStationPermissionRequest> AzuraCastAdminRoleStationPermissionRequest
        => GetTrackedTypeInfo<AzuraCastAdminRoleStationPermissionRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastAdminRoleUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastAdminRoleUpdateRequest> AzuraCastAdminRoleUpdateRequest
        => GetTrackedTypeInfo<AzuraCastAdminRoleUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastAdminTestMessageCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastAdminTestMessageCreateRequest> AzuraCastAdminTestMessageCreateRequest
        => GetTrackedTypeInfo<AzuraCastAdminTestMessageCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastChangePasswordRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastChangePasswordRequest> AzuraCastChangePasswordRequest
        => GetTrackedTypeInfo<AzuraCastChangePasswordRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastCustomFieldCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastCustomFieldCreateRequest> AzuraCastCustomFieldCreateRequest
        => GetTrackedTypeInfo<AzuraCastCustomFieldCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastCustomFieldUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastCustomFieldUpdateRequest> AzuraCastCustomFieldUpdateRequest
        => GetTrackedTypeInfo<AzuraCastCustomFieldUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastGeoLiteUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastGeoLiteUpdateRequest> AzuraCastGeoLiteUpdateRequest
        => GetTrackedTypeInfo<AzuraCastGeoLiteUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastLoginTokenCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastLoginTokenCreateRequest> AzuraCastLoginTokenCreateRequest
        => GetTrackedTypeInfo<AzuraCastLoginTokenCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastPlaylistCloneRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastPlaylistCloneRequest> AzuraCastPlaylistCloneRequest
        => GetTrackedTypeInfo<AzuraCastPlaylistCloneRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastPodcastBatchRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastPodcastBatchRequest> AzuraCastPodcastBatchRequest
        => GetTrackedTypeInfo<AzuraCastPodcastBatchRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastPodcastBrandingConfigurationRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastPodcastBrandingConfigurationRequest> AzuraCastPodcastBrandingConfigurationRequest
        => GetTrackedTypeInfo<AzuraCastPodcastBrandingConfigurationRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastPodcastCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastPodcastCreateRequest> AzuraCastPodcastCreateRequest
        => GetTrackedTypeInfo<AzuraCastPodcastCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastPodcastEpisodeCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastPodcastEpisodeCreateRequest> AzuraCastPodcastEpisodeCreateRequest
        => GetTrackedTypeInfo<AzuraCastPodcastEpisodeCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastPodcastEpisodeUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastPodcastEpisodeUpdateRequest> AzuraCastPodcastEpisodeUpdateRequest
        => GetTrackedTypeInfo<AzuraCastPodcastEpisodeUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastPodcastUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastPodcastUpdateRequest> AzuraCastPodcastUpdateRequest
        => GetTrackedTypeInfo<AzuraCastPodcastUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastSettingsUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastSettingsUpdateRequest> AzuraCastSettingsUpdateRequest
        => GetTrackedTypeInfo<AzuraCastSettingsUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastSftpUserCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastSftpUserCreateRequest> AzuraCastSftpUserCreateRequest
        => GetTrackedTypeInfo<AzuraCastSftpUserCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastSftpUserUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastSftpUserUpdateRequest> AzuraCastSftpUserUpdateRequest
        => GetTrackedTypeInfo<AzuraCastSftpUserUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationBackendConfigurationRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationBackendConfigurationRequest> AzuraCastStationBackendConfigurationRequest
        => GetTrackedTypeInfo<AzuraCastStationBackendConfigurationRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationBrandingConfigurationRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationBrandingConfigurationRequest> AzuraCastStationBrandingConfigurationRequest
        => GetTrackedTypeInfo<AzuraCastStationBrandingConfigurationRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationCloneRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationCloneRequest> AzuraCastStationCloneRequest
        => GetTrackedTypeInfo<AzuraCastStationCloneRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationCreateRequest> AzuraCastStationCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationFileBatchUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationFileBatchUpdateRequest> AzuraCastStationFileBatchUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationFileBatchUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationFileDirectoryCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationFileDirectoryCreateRequest> AzuraCastStationFileDirectoryCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationFileDirectoryCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationFileUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationFileUpdateRequest> AzuraCastStationFileUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationFileUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationFrontendConfigurationRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationFrontendConfigurationRequest> AzuraCastStationFrontendConfigurationRequest
        => GetTrackedTypeInfo<AzuraCastStationFrontendConfigurationRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationHlsStreamCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationHlsStreamCreateRequest> AzuraCastStationHlsStreamCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationHlsStreamCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationHlsStreamUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationHlsStreamUpdateRequest> AzuraCastStationHlsStreamUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationHlsStreamUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationLiquidsoapConfigUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationLiquidsoapConfigUpdateRequest> AzuraCastStationLiquidsoapConfigUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationLiquidsoapConfigUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationMediaCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationMediaCreateRequest> AzuraCastStationMediaCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationMediaCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationMediaPlaylistRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationMediaPlaylistRequest> AzuraCastStationMediaPlaylistRequest
        => GetTrackedTypeInfo<AzuraCastStationMediaPlaylistRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationMediaUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationMediaUpdateRequest> AzuraCastStationMediaUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationMediaUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationMountCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationMountCreateRequest> AzuraCastStationMountCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationMountCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationMountUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationMountUpdateRequest> AzuraCastStationMountUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationMountUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationPlaylistApplyToUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationPlaylistApplyToUpdateRequest> AzuraCastStationPlaylistApplyToUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationPlaylistApplyToUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationPlaylistCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationPlaylistCreateRequest> AzuraCastStationPlaylistCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationPlaylistCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationPlaylistMemberRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationPlaylistMemberRequest> AzuraCastStationPlaylistMemberRequest
        => GetTrackedTypeInfo<AzuraCastStationPlaylistMemberRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationPlaylistMembersUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationPlaylistMembersUpdateRequest> AzuraCastStationPlaylistMembersUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationPlaylistMembersUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationPlaylistOrderUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationPlaylistOrderUpdateRequest> AzuraCastStationPlaylistOrderUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationPlaylistOrderUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationPlaylistUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationPlaylistUpdateRequest> AzuraCastStationPlaylistUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationPlaylistUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationRemoteCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationRemoteCreateRequest> AzuraCastStationRemoteCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationRemoteCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationRemoteUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationRemoteUpdateRequest> AzuraCastStationRemoteUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationRemoteUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationScheduleRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationScheduleRequest> AzuraCastStationScheduleRequest
        => GetTrackedTypeInfo<AzuraCastStationScheduleRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationStreamerCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationStreamerCreateRequest> AzuraCastStationStreamerCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationStreamerCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationStreamerUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationStreamerUpdateRequest> AzuraCastStationStreamerUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationStreamerUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationUpdateRequest> AzuraCastStationUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWaveformCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWaveformCreateRequest> AzuraCastStationWaveformCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationWaveformCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookBlueskyCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookBlueskyCreateRequest> AzuraCastStationWebhookBlueskyCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookBlueskyCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookBlueskyUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookBlueskyUpdateRequest> AzuraCastStationWebhookBlueskyUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookBlueskyUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookConfigBlueskyRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookConfigBlueskyRequest> AzuraCastStationWebhookConfigBlueskyRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookConfigBlueskyRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookConfigDiscordRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookConfigDiscordRequest> AzuraCastStationWebhookConfigDiscordRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookConfigDiscordRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookConfigEmailRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookConfigEmailRequest> AzuraCastStationWebhookConfigEmailRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookConfigEmailRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookConfigGenericRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookConfigGenericRequest> AzuraCastStationWebhookConfigGenericRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookConfigGenericRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookConfigGetMeRadioRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookConfigGetMeRadioRequest> AzuraCastStationWebhookConfigGetMeRadioRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookConfigGetMeRadioRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookConfigGoogleAnalyticsV4Request"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookConfigGoogleAnalyticsV4Request> AzuraCastStationWebhookConfigGoogleAnalyticsV4Request
        => GetTrackedTypeInfo<AzuraCastStationWebhookConfigGoogleAnalyticsV4Request>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookConfigGroupMeRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookConfigGroupMeRequest> AzuraCastStationWebhookConfigGroupMeRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookConfigGroupMeRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookConfigMastodonRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookConfigMastodonRequest> AzuraCastStationWebhookConfigMastodonRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookConfigMastodonRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookConfigMatomoAnalyticsRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookConfigMatomoAnalyticsRequest> AzuraCastStationWebhookConfigMatomoAnalyticsRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookConfigMatomoAnalyticsRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookConfigRadioDeRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookConfigRadioDeRequest> AzuraCastStationWebhookConfigRadioDeRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookConfigRadioDeRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookConfigRadioRegRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookConfigRadioRegRequest> AzuraCastStationWebhookConfigRadioRegRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookConfigRadioRegRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookConfigTelegramRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookConfigTelegramRequest> AzuraCastStationWebhookConfigTelegramRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookConfigTelegramRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookConfigTuneInRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookConfigTuneInRequest> AzuraCastStationWebhookConfigTuneInRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookConfigTuneInRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookCreateRequest> AzuraCastStationWebhookCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookDiscordCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookDiscordCreateRequest> AzuraCastStationWebhookDiscordCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookDiscordCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookDiscordUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookDiscordUpdateRequest> AzuraCastStationWebhookDiscordUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookDiscordUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookEmailCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookEmailCreateRequest> AzuraCastStationWebhookEmailCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookEmailCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookEmailUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookEmailUpdateRequest> AzuraCastStationWebhookEmailUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookEmailUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookGenericCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookGenericCreateRequest> AzuraCastStationWebhookGenericCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookGenericCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookGenericUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookGenericUpdateRequest> AzuraCastStationWebhookGenericUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookGenericUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookGetMeRadioCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookGetMeRadioCreateRequest> AzuraCastStationWebhookGetMeRadioCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookGetMeRadioCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookGetMeRadioUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookGetMeRadioUpdateRequest> AzuraCastStationWebhookGetMeRadioUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookGetMeRadioUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookGoogleAnalyticsV3CreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookGoogleAnalyticsV3CreateRequest> AzuraCastStationWebhookGoogleAnalyticsV3CreateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookGoogleAnalyticsV3CreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookGoogleAnalyticsV3UpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookGoogleAnalyticsV3UpdateRequest> AzuraCastStationWebhookGoogleAnalyticsV3UpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookGoogleAnalyticsV3UpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookGoogleAnalyticsV4CreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookGoogleAnalyticsV4CreateRequest> AzuraCastStationWebhookGoogleAnalyticsV4CreateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookGoogleAnalyticsV4CreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookGoogleAnalyticsV4UpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookGoogleAnalyticsV4UpdateRequest> AzuraCastStationWebhookGoogleAnalyticsV4UpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookGoogleAnalyticsV4UpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookGroupMeCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookGroupMeCreateRequest> AzuraCastStationWebhookGroupMeCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookGroupMeCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookGroupMeUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookGroupMeUpdateRequest> AzuraCastStationWebhookGroupMeUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookGroupMeUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookMastodonCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookMastodonCreateRequest> AzuraCastStationWebhookMastodonCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookMastodonCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookMastodonUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookMastodonUpdateRequest> AzuraCastStationWebhookMastodonUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookMastodonUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookMatomoAnalyticsCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookMatomoAnalyticsCreateRequest> AzuraCastStationWebhookMatomoAnalyticsCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookMatomoAnalyticsCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookMatomoAnalyticsUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookMatomoAnalyticsUpdateRequest> AzuraCastStationWebhookMatomoAnalyticsUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookMatomoAnalyticsUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookRadioDeCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookRadioDeCreateRequest> AzuraCastStationWebhookRadioDeCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookRadioDeCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookRadioDeUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookRadioDeUpdateRequest> AzuraCastStationWebhookRadioDeUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookRadioDeUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookRadioRegCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookRadioRegCreateRequest> AzuraCastStationWebhookRadioRegCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookRadioRegCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookRadioRegUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookRadioRegUpdateRequest> AzuraCastStationWebhookRadioRegUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookRadioRegUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookTelegramCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookTelegramCreateRequest> AzuraCastStationWebhookTelegramCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookTelegramCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookTelegramUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookTelegramUpdateRequest> AzuraCastStationWebhookTelegramUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookTelegramUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookTuneInCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookTuneInCreateRequest> AzuraCastStationWebhookTuneInCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookTuneInCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookTuneInUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookTuneInUpdateRequest> AzuraCastStationWebhookTuneInUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookTuneInUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookTwitterCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookTwitterCreateRequest> AzuraCastStationWebhookTwitterCreateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookTwitterCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookTwitterUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookTwitterUpdateRequest> AzuraCastStationWebhookTwitterUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookTwitterUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStationWebhookUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStationWebhookUpdateRequest> AzuraCastStationWebhookUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStationWebhookUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStorageLocationCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStorageLocationCreateRequest> AzuraCastStorageLocationCreateRequest
        => GetTrackedTypeInfo<AzuraCastStorageLocationCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStorageLocationUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStorageLocationUpdateRequest> AzuraCastStorageLocationUpdateRequest
        => GetTrackedTypeInfo<AzuraCastStorageLocationUpdateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastStreamerBroadcastBatchRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastStreamerBroadcastBatchRequest> AzuraCastStreamerBroadcastBatchRequest
        => GetTrackedTypeInfo<AzuraCastStreamerBroadcastBatchRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastUserCreateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastUserCreateRequest> AzuraCastUserCreateRequest
        => GetTrackedTypeInfo<AzuraCastUserCreateRequest>();

    /// <summary>
    /// The type info of <see cref="AzuraCastUserUpdateRequest"/>, which writes only the properties that were set.
    /// </summary>
    public static JsonTypeInfo<AzuraCastUserUpdateRequest> AzuraCastUserUpdateRequest
        => GetTrackedTypeInfo<AzuraCastUserUpdateRequest>();
}
