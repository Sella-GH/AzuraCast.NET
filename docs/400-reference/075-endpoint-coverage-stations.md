---
title: Endpoint coverage of the station scope
type: reference
summary: Which AzuraCast operation each station client method calls, except for media, playlists and podcasts, grouped by station area; the coverage test is on the first coverage page.
audience: [agent, human]
covers: [src/AzuraCast.NET/Stations/*.cs, src/AzuraCast.NET/Stations/B*/**, src/AzuraCast.NET/Stations/H*/**, src/AzuraCast.NET/Stations/Mo*/**, src/AzuraCast.NET/Stations/Q*/**, src/AzuraCast.NET/Stations/R*/**, src/AzuraCast.NET/Stations/S*/**, src/AzuraCast.NET/Stations/W*/**, openapi/openapi.yml, openapi/patches.yml]
last_reviewed: 2026-12-24
status: current
---

# Endpoint coverage of the station scope

This page lists the operations of the station scope, counted on [Endpoint coverage](065-endpoint-coverage.md#coverage), and the methods that call them, except for media, playlists and podcasts, which are on [Endpoint coverage of the station content](145-endpoint-coverage-station-content.md).
The public, account and administration scopes, the snapshot and the test that enforces coverage are on [Endpoint coverage](065-endpoint-coverage.md), which also explains how to read the tables.
The facts come from the generated request descriptions (`*Operations.g.cs` in [src/AzuraCast.NET/Stations/](../../src/AzuraCast.NET/Stations/) and its area folders) and from the [`AzuraCastOperation`](../../src/AzuraCast.NET/Operations/AzuraCastOperationAttribute.cs) marks on the area implementations.

Every request has a `station_id` path parameter, which the client fills from the [`AzuraCastStationRef`](../../src/AzuraCast.NET/AzuraCastStationRef.cs) of [`IAzuraCastClient.Station`](../../src/AzuraCast.NET/IAzuraCastClient.cs).
The general methods are on [IAzuraCastStation](../../src/AzuraCast.NET/Stations/IAzuraCastStation.cs) itself, the others on the interface of the area.
The ten start, stop, restart, reload, skip and disconnect wrappers of [`IAzuraCastStationBroadcastingApi`](../../src/AzuraCast.NET/Stations/Broadcasting/IAzuraCastStationBroadcastingApi.cs) have no row of their own: they call the two `do...ServiceAction` operations, which the rows name.
A row of a list that the server pages names its page method after the method for the whole list ([Coverage](065-endpoint-coverage.md#coverage)).
A row marked `(patched)` shows a path that [openapi/patches.yml](../../openapi/patches.yml) corrects, because the server routes the operation elsewhere than the AzuraCast document says.

## Station scope

### IAzuraCastStation

| Request | Operation ID | Library method |
|---|---|---|
| `DELETE /station/{station_id}/custom_assets/{type}` | `deleteStationCustomAsset` | [`IAzuraCastStation.DeleteCustomAssetAsync`](../../src/AzuraCast.NET/Stations/IAzuraCastStation.cs) |
| `DELETE /station/{station_id}/fallback` | `deleteStationFallback` | `IAzuraCastStation.DeleteFallbackAsync` |
| `GET /station/{station_id}/quota` | `getQuota` | `IAzuraCastStation.GetQuotaAsync` |
| `GET /station/{station_id}/quota/{type}` | `getQuotaOfType` | `IAzuraCastStation.GetQuotaOfTypeAsync` |
| `GET /station/{station_id}/custom_assets/{type}` | `getStationCustomAsset` | `IAzuraCastStation.GetCustomAssetAsync` |
| `GET /station/{station_id}/fallback` | `getStationFallback` | `IAzuraCastStation.GetFallbackAsync` |
| `GET /station/{station_id}/log/{key}` | `getStationLog` | `IAzuraCastStation.GetLogAsync` |
| `GET /station/{station_id}/logs` | `getStationLogs` | `IAzuraCastStation.ListLogsAsync` |
| `GET /station/{station_id}/profile` | `getStationProfile` | `IAzuraCastStation.GetProfileAsync` |
| `GET /station/{station_id}/profile/edit` | `getStationProfileEdit` | `IAzuraCastStation.GetEditableProfileAsync` |
| `POST /station/{station_id}/custom_assets/{type}` | `postStationCustomAsset` | `IAzuraCastStation.UploadCustomAssetAsync` |
| `POST /station/{station_id}/fallback` | `postStationFallback` | `IAzuraCastStation.UploadFallbackAsync` |
| `POST /station/{station_id}/nowplaying/update` | `postStationNowPlayingUpdate` | `IAzuraCastStation.UpdateNowPlayingAsync` |
| `PUT /station/{station_id}/profile/edit` | `putStationProfileEdit` | `IAzuraCastStation.UpdateProfileAsync` |

### IAzuraCastStationBroadcastingApi

| Request | Operation ID | Library method |
|---|---|---|
| `POST /station/{station_id}/backend/{action}` | `doBackendServiceAction` | `IAzuraCastStationBroadcastingApi`: `StartBackendAsync`, `StopBackendAsync`, `RestartBackendAsync`, `ReloadBackendAsync`, `SkipSongAsync`, `DisconnectStreamerAsync` |
| `POST /station/{station_id}/frontend/{action}` | `doFrontendServiceAction` | `IAzuraCastStationBroadcastingApi`: `StartFrontendAsync`, `StopFrontendAsync`, `RestartFrontendAsync`, `ReloadFrontendAsync` |
| `DELETE /station/{station_id}/stereo_tool_config` (patched) | `deleteStereoToolConfiguration` | `IAzuraCastStationBroadcastingApi.DeleteStereoToolConfigAsync` |
| `GET /station/{station_id}/liquidsoap-config/export` | `exportStationLiquidsoapConfig` | `IAzuraCastStationBroadcastingApi.ExportLiquidsoapConfigAsync` |
| `GET /station/{station_id}/status` | `getServiceStatus` | `IAzuraCastStationBroadcastingApi.GetServiceStatusAsync` |
| `GET /station/{station_id}/liquidsoap-config` | `getStationLiquidsoapConfig` | `IAzuraCastStationBroadcastingApi.GetLiquidsoapConfigAsync` |
| `GET /station/{station_id}/stereo_tool_config` (patched) | `getStereoToolConfiguration` | `IAzuraCastStationBroadcastingApi.GetStereoToolConfigAsync` |
| `POST /station/{station_id}/liquidsoap-config/import` | `importStationLiquidsoapConfig` | `IAzuraCastStationBroadcastingApi.ImportLiquidsoapConfigAsync` |
| `POST /station/{station_id}/stereo_tool_config` (patched) | `postStereoToolConfiguration` | `IAzuraCastStationBroadcastingApi.UploadStereoToolConfigAsync` |
| `PUT /station/{station_id}/liquidsoap-config` | `putStationLiquidsoapConfig` | `IAzuraCastStationBroadcastingApi.UpdateLiquidsoapConfigAsync` |
| `POST /station/{station_id}/restart` | `restartServices` | `IAzuraCastStationBroadcastingApi.RestartServicesAsync` |

### IAzuraCastStationHlsStreamsApi

| Request | Operation ID | Library method |
|---|---|---|
| `POST /station/{station_id}/hls_streams` | `addHlsStream` | [`IAzuraCastStationHlsStreamsApi.CreateAsync`](../../src/AzuraCast.NET/Stations/HlsStreams/IAzuraCastStationHlsStreamsApi.cs) |
| `DELETE /station/{station_id}/hls_stream/{id}` | `deleteHlsStream` | `IAzuraCastStationHlsStreamsApi.DeleteAsync` |
| `PUT /station/{station_id}/hls_stream/{id}` | `editHlsStream` | `IAzuraCastStationHlsStreamsApi.UpdateAsync` |
| `GET /station/{station_id}/hls_stream/{id}` | `getHlsStream` | `IAzuraCastStationHlsStreamsApi.GetAsync` |
| `GET /station/{station_id}/hls_streams` | `getHlsStreams` | `IAzuraCastStationHlsStreamsApi.ListAsync`, `ListPageAsync` |

### IAzuraCastStationMountPointsApi

| Request | Operation ID | Library method |
|---|---|---|
| `POST /station/{station_id}/mounts` | `addMount` | [`IAzuraCastStationMountPointsApi.CreateAsync`](../../src/AzuraCast.NET/Stations/MountPoints/IAzuraCastStationMountPointsApi.cs) |
| `DELETE /station/{station_id}/mount/{id}` | `deleteMount` | `IAzuraCastStationMountPointsApi.DeleteAsync` |
| `DELETE /station/{station_id}/mount/{id}/intro` | `deleteMountIntro` | `IAzuraCastStationMountPointsApi.DeleteIntroAsync` |
| `PUT /station/{station_id}/mount/{id}` | `editMount` | `IAzuraCastStationMountPointsApi.UpdateAsync` |
| `GET /station/{station_id}/mount/{id}` | `getMount` | `IAzuraCastStationMountPointsApi.GetAsync` |
| `GET /station/{station_id}/mount/{id}/intro` | `getMountIntro` | `IAzuraCastStationMountPointsApi.DownloadIntroAsync` |
| `GET /station/{station_id}/mounts` | `getStationMounts` | `IAzuraCastStationMountPointsApi.ListAsync`, `ListPageAsync` |
| `POST /station/{station_id}/mount/{id}/intro` | `postMountIntro` | `IAzuraCastStationMountPointsApi.UploadIntroAsync` |

### IAzuraCastStationQueueApi

| Request | Operation ID | Library method |
|---|---|---|
| `DELETE /station/{station_id}/queue/{id}` | `deleteQueueItem` | [`IAzuraCastStationQueueApi.DeleteAsync`](../../src/AzuraCast.NET/Stations/Queue/IAzuraCastStationQueueApi.cs) |
| `GET /station/{station_id}/queue` | `getQueue` | `IAzuraCastStationQueueApi.ListAsync`, `ListPageAsync` |

### IAzuraCastStationRemoteRelaysApi

| Request | Operation ID | Library method |
|---|---|---|
| `POST /station/{station_id}/remotes` | `addRelay` | [`IAzuraCastStationRemoteRelaysApi.CreateAsync`](../../src/AzuraCast.NET/Stations/RemoteRelays/IAzuraCastStationRemoteRelaysApi.cs) |
| `DELETE /station/{station_id}/remote/{id}` | `deleteRelay` | `IAzuraCastStationRemoteRelaysApi.DeleteAsync` |
| `PUT /station/{station_id}/remote/{id}` | `editRelay` | `IAzuraCastStationRemoteRelaysApi.UpdateAsync` |
| `GET /station/{station_id}/remote/{id}` | `getRelay` | `IAzuraCastStationRemoteRelaysApi.GetAsync` |
| `GET /station/{station_id}/remotes` | `getRelays` | `IAzuraCastStationRemoteRelaysApi.ListAsync`, `ListPageAsync` |

### IAzuraCastStationReportsApi

| Request | Operation ID | Library method |
|---|---|---|
| `DELETE /station/{station_id}/reports/requests/{request_id}` | `deleteStationRequest` | [`IAzuraCastStationReportsApi.DeleteRequestAsync`](../../src/AzuraCast.NET/Stations/Reports/IAzuraCastStationReportsApi.cs) |
| `GET /station/{station_id}/history` | `getStationHistory` | `IAzuraCastStationReportsApi.ListHistoryAsync`, `ListHistoryPageAsync` |
| `GET /station/{station_id}/listeners` | `getStationListeners` | `IAzuraCastStationReportsApi.ListListenersAsync` |
| `GET /station/{station_id}/reports/overview/best-and-worst` | `getStationReportBestAndWorst` | `IAzuraCastStationReportsApi.GetBestAndWorstAsync` |
| `GET /station/{station_id}/reports/overview/by-browser` | `getStationReportByBrowser` | `IAzuraCastStationReportsApi.GetByBrowserAsync` |
| `GET /station/{station_id}/reports/overview/by-client` | `getStationReportByClient` | `IAzuraCastStationReportsApi.GetByClientAsync` |
| `GET /station/{station_id}/reports/overview/by-country` | `getStationReportByCountry` | `IAzuraCastStationReportsApi.GetByCountryAsync` |
| `GET /station/{station_id}/reports/overview/by-listening-time` | `getStationReportByListeningTime` | `IAzuraCastStationReportsApi.GetByListeningTimeAsync` |
| `GET /station/{station_id}/reports/overview/by-stream` | `getStationReportByStream` | `IAzuraCastStationReportsApi.GetByStreamAsync` |
| `GET /station/{station_id}/reports/overview/charts` | `getStationReportCharts` | `IAzuraCastStationReportsApi.GetChartsAsync` |
| `GET /station/{station_id}/reports/requests` | `getStationRequestsReport` | `IAzuraCastStationReportsApi.ListRequestsAsync`, `ListRequestsPageAsync` |
| `GET /station/{station_id}/reports/soundexchange` | `getStationSoundExchangeReport` | `IAzuraCastStationReportsApi.GetSoundExchangeAsync` |
| `POST /station/{station_id}/reports/requests/clear` | `postStationRequestsClear` | `IAzuraCastStationReportsApi.ClearRequestsAsync` |

### IAzuraCastStationSftpUsersApi

| Request | Operation ID | Library method |
|---|---|---|
| `POST /station/{station_id}/sftp-users` | `addSftpUser` | [`IAzuraCastStationSftpUsersApi.CreateAsync`](../../src/AzuraCast.NET/Stations/SftpUsers/IAzuraCastStationSftpUsersApi.cs) |
| `DELETE /station/{station_id}/sftp-user/{id}` | `deleteSftpUser` | `IAzuraCastStationSftpUsersApi.DeleteAsync` |
| `PUT /station/{station_id}/sftp-user/{id}` | `editSftpUser` | `IAzuraCastStationSftpUsersApi.UpdateAsync` |
| `GET /station/{station_id}/sftp-user/{id}` | `getSftpUser` | `IAzuraCastStationSftpUsersApi.GetAsync` |
| `GET /station/{station_id}/sftp-users` | `getSftpUsers` | `IAzuraCastStationSftpUsersApi.ListAsync`, `ListPageAsync` |

### IAzuraCastStationStreamersApi

| Request | Operation ID | Library method |
|---|---|---|
| `POST /station/{station_id}/streamers` | `addStreamer` | [`IAzuraCastStationStreamersApi.CreateAsync`](../../src/AzuraCast.NET/Stations/Streamers/IAzuraCastStationStreamersApi.cs) |
| `DELETE /station/{station_id}/streamer/{id}` | `deleteStreamer` | `IAzuraCastStationStreamersApi.DeleteAsync` |
| `DELETE /station/{station_id}/streamer/{id}/art` | `deleteStreamerArt` | `IAzuraCastStationStreamersApi.DeleteArtAsync` |
| `PUT /station/{station_id}/streamer/{id}` | `editStreamer` | `IAzuraCastStationStreamersApi.UpdateAsync` |
| `GET /station/{station_id}/streamers/broadcasts` | `getStationAllBroadcasts` | `IAzuraCastStationStreamersApi.ListAllBroadcastsAsync`, `ListAllBroadcastsPageAsync` |
| `GET /station/{station_id}/streamer/{id}/broadcasts` | `getStationStreamerBroadcasts` | `IAzuraCastStationStreamersApi.ListBroadcastsAsync`, `ListBroadcastsPageAsync` |
| `DELETE /station/{station_id}/streamer/{id}/broadcast/{broadcast_id}` | `getStationStreamerDeleteBroadcast` | `IAzuraCastStationStreamersApi.DeleteBroadcastAsync` |
| `GET /station/{station_id}/streamer/{id}/broadcast/{broadcast_id}/download` | `getStationStreamerDownloadBroadcast` | `IAzuraCastStationStreamersApi.DownloadBroadcastAsync` |
| `GET /station/{station_id}/streamers/schedule` | `getStationStreamersSchedule` | `IAzuraCastStationStreamersApi.ListScheduleAsync` |
| `GET /station/{station_id}/streamer/{id}` | `getStreamer` | `IAzuraCastStationStreamersApi.GetAsync` |
| `GET /station/{station_id}/streamers` | `getStreamers` | `IAzuraCastStationStreamersApi.ListAsync`, `ListPageAsync` |
| `POST /station/{station_id}/streamer/{id}/broadcasts/batch` | `postStationStreamerBroadcastsBatch` | `IAzuraCastStationStreamersApi.RunBroadcastsBatchAsync` |
| `POST /station/{station_id}/streamer/{id}/art` | `postStreamerArt` | `IAzuraCastStationStreamersApi.UploadArtAsync` |

### IAzuraCastStationWebhooksApi

| Request | Operation ID | Library method |
|---|---|---|
| `POST /station/{station_id}/webhooks` | `addWebhook` | [`IAzuraCastStationWebhooksApi.CreateAsync`](../../src/AzuraCast.NET/Stations/Webhooks/IAzuraCastStationWebhooksApi.cs) |
| `POST /station/{station_id}/webhook/{id}/clone` | `cloneWebhook` | `IAzuraCastStationWebhooksApi.CloneAsync` |
| `DELETE /station/{station_id}/webhook/{id}` | `deleteWebhook` | `IAzuraCastStationWebhooksApi.DeleteAsync` |
| `PUT /station/{station_id}/webhook/{id}` | `editWebhook` | `IAzuraCastStationWebhooksApi.UpdateAsync` |
| `GET /station/{station_id}/webhook/{id}` | `getWebhook` | `IAzuraCastStationWebhooksApi.GetAsync` |
| `GET /station/{station_id}/webhooks` | `getWebhooks` | `IAzuraCastStationWebhooksApi.ListAsync`, `ListPageAsync` |
| `GET /station/{station_id}/webhook/{id}/test-log/{path}` (patched) | `getWebhookTestLog` | `IAzuraCastStationWebhooksApi.GetTestLogAsync` |
| `PUT /station/{station_id}/webhook/{id}/test` | `putStationWebhookTest` | `IAzuraCastStationWebhooksApi.TestAsync` |
| `PUT /station/{station_id}/webhook/{id}/toggle` | `putStationWebhookToggle` | `IAzuraCastStationWebhooksApi.ToggleAsync` |
