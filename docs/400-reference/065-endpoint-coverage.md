---
title: Endpoint coverage
type: reference
summary: Which AzuraCast operation each client method calls, for the public, account and administration scopes, and how the test enforces that every operation is covered.
audience: [agent, human]
covers: [src/AzuraCast.NET/PublicApi/**, src/AzuraCast.NET/Account/**, src/AzuraCast.NET/Admin/**, src/AzuraCast.NET/RootOperations.g.cs, openapi/openapi.yml, openapi/patches.yml, openapi/upstream-commit.txt, openapi/uncovered-operations.txt, tests/AzuraCast.NET.Tests/Contract/OperationCoverageTests.cs, tests/AzuraCast.NET.Tests/Contract/OperationCoverage.cs]
last_reviewed: 2026-12-24
status: current
---

# Endpoint coverage

This page lists the client methods of the public, account and administration scopes next to the operation of the [AzuraCast](https://github.com/AzuraCast/AzuraCast) API that each calls; the station scope is in [Endpoint coverage of the station scope](075-endpoint-coverage-stations.md) and [Endpoint coverage of the station content](145-endpoint-coverage-station-content.md).
The facts come from the generated request descriptions (`*Operations.g.cs` in the area folders of [src/AzuraCast.NET/](../../src/AzuraCast.NET/) and [RootOperations.g.cs](../../src/AzuraCast.NET/RootOperations.g.cs)) and from the [`AzuraCastOperation`](../../src/AzuraCast.NET/Operations/AzuraCastOperationAttribute.cs) marks on the area implementations.

## Coverage

The snapshot [openapi/openapi.yml](../../openapi/openapi.yml) is AzuraCast `0.24.4` (`info.version`) at the commit `d71de3b46973a75498864a592333a20f693b1d89` of its release tag `0.24.4` ([openapi/upstream-commit.txt](../../openapi/upstream-commit.txt)).
It describes 271 operations; the overlay [openapi/patches.yml](../../openapi/patches.yml) removes `getQueueItem`, so the library covers 270 operations and each appears exactly once in the coverage pages: 19 public, 18 account, 84 administration and 149 station operations.

Every operation is covered, so the tables have no status column.
The test [OperationCoverageTests.cs](../../tests/AzuraCast.NET.Tests/Contract/OperationCoverageTests.cs) compares the operation IDs of the patched snapshot with the marks and with [openapi/uncovered-operations.txt](../../openapi/uncovered-operations.txt), which is empty.
It fails when an operation has no method, a mark names an unknown operation or two methods claim one operation for the same kind of answer.
The server pages the lists of 34 operations, and each of those has a second method that reads one page, named `List...PageAsync` and listed after the method for the whole list in the same row ([Read a large list page by page](../300-guides/call-the-api.md#read-a-large-list-page-by-page)).
The test requires both for such an operation.
Of these lists, 22 take a query record for the search, the sorting or the filters of the server ([Search, sort and filter a list](../300-guides/call-the-api.md#search-sort-and-filter-a-list)).
The snapshot is described on [its own page](../500-operations/105-openapi-snapshot.md), and [Add an endpoint](../200-development/155-add-an-endpoint.md) covers a new operation.

## How to read the tables

- The request is the HTTP method and the path of the generated request description.
  The path is relative to the `api/` address below the base address of the installation, and `{...}` names a path parameter.
- The tables are grouped by the interface that holds the method.
  The interfaces hang below [IAzuraCastClient](../../src/AzuraCast.NET/IAzuraCastClient.cs): `PublicApi`, `Account` and `Admin` are properties, and `Station(AzuraCastStationRef)` ([AzuraCastStationRef](../../src/AzuraCast.NET/AzuraCastStationRef.cs)) returns [IAzuraCastStation](../../src/AzuraCast.NET/Stations/IAzuraCastStation.cs), whose properties give the station areas.
- The operation ID is the `operationId` of the OpenAPI document and the argument of the mark.
- A second method in a row, without the name of the interface, is the page method of the same interface.

## Methods without an operation of their own

Besides the ten broadcasting wrappers, five public methods carry no `AzuraCastOperation` mark, because they make no request or are built from other calls.
The ten wrappers of the broadcasting area call a private method that carries the mark, and the [station scope](075-endpoint-coverage-stations.md#iazuracaststationbroadcastingapi) lists them.

| Library method | What it does |
|---|---|
| [`IAzuraCastPublicNowPlayingApi.GetArtUriAsync`](../../src/AzuraCast.NET/PublicApi/NowPlaying/IAzuraCastPublicNowPlayingApi.cs) | Builds the URI of the `getStationNowPlayingArt` request and sends nothing. |
| [`IAzuraCastPublicStationsApi.GetMediaArtUriAsync`](../../src/AzuraCast.NET/PublicApi/Stations/IAzuraCastPublicStationsApi.cs) | Builds the URI of the `getMediaArt` request and sends nothing. |
| `IAzuraCastPublicStationsApi.GetStreamerArtUriAsync` | Builds the URI of the `getStreamerArt` request and sends nothing. |
| `IAzuraCastPublicNowPlayingApi.WatchAsync` (two overloads) | Opens the live feed of [the now playing watcher](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs), which has no operation in the OpenAPI document; the overload without options passes a default [`AzuraCastNowPlayingWatchOptions`](../../src/AzuraCast.NET/PublicApi/NowPlaying/AzuraCastNowPlayingWatchOptions.cs). |

## Public scope

### IAzuraCastPublicApi

| Request | Operation ID | Library method |
|---|---|---|
| `GET /openapi.yml` | `getOpenApiSpec` | [`IAzuraCastPublicApi.GetOpenApiSpecAsync`](../../src/AzuraCast.NET/PublicApi/IAzuraCastPublicApi.cs) |
| `GET /status` | `getStatus` | `IAzuraCastPublicApi.GetStatusAsync` |
| `GET /time` | `getTime` | `IAzuraCastPublicApi.GetTimeAsync` |

### IAzuraCastPublicNowPlayingApi

| Request | Operation ID | Library method |
|---|---|---|
| `GET /nowplaying` | `getAllNowPlaying` | `IAzuraCastPublicNowPlayingApi.ListAsync` |
| `GET /nowplaying/{station_id}` | `getStationNowPlaying` | `IAzuraCastPublicNowPlayingApi.GetAsync` |
| `GET /nowplaying/{station_id}/art` | `getStationNowPlayingArt` | `IAzuraCastPublicNowPlayingApi.DownloadArtAsync` |

### IAzuraCastPublicStationsApi

| Request | Operation ID | Library method |
|---|---|---|
| `GET /station/{station_id}/art/{media_id}` | `getMediaArt` | `IAzuraCastPublicStationsApi.DownloadMediaArtAsync` |
| `GET /station/{station_id}/requests` | `getRequestableSongs` | `IAzuraCastPublicStationsApi.ListRequestableSongsAsync`, `ListRequestableSongsPageAsync` |
| `GET /station/{station_id}/schedule` | `getSchedule` | `IAzuraCastPublicStationsApi.ListScheduleAsync` |
| `GET /station/{station_id}` | `getStation` | `IAzuraCastPublicStationsApi.GetAsync` |
| `GET /station/{station_id}/ondemand` | `getStationOnDemand` | `IAzuraCastPublicStationsApi.ListOnDemandAsync`, `ListOnDemandPageAsync` |
| `GET /station/{station_id}/ondemand/download/{media_id}` | `getStationOnDemandDownload` | `IAzuraCastPublicStationsApi.DownloadOnDemandAsync` |
| `GET /station/{station_id}/public/podcast/{podcast_id}` | `getStationPublicPodcast` | `IAzuraCastPublicStationsApi.GetPodcastAsync` |
| `GET /station/{station_id}/public/podcast/{podcast_id}/episode/{episode_id}` | `getStationPublicPodcastEpisode` | `IAzuraCastPublicStationsApi.GetPodcastEpisodeAsync` |
| `GET /station/{station_id}/public/podcast/{podcast_id}/episodes` | `getStationPublicPodcastEpisodes` | `IAzuraCastPublicStationsApi.ListPodcastEpisodesAsync`, `ListPodcastEpisodesPageAsync` |
| `GET /station/{station_id}/public/podcasts` | `getStationPublicPodcasts` | `IAzuraCastPublicStationsApi.ListPodcastsAsync`, `ListPodcastsPageAsync` |
| `GET /stations` | `getStations` | `IAzuraCastPublicStationsApi.ListAsync` |
| `GET /station/{station_id}/streamer/{id}/art` | `getStreamerArt` | `IAzuraCastPublicStationsApi.DownloadStreamerArtAsync` |
| `POST /station/{station_id}/request/{request_id}` | `submitSongRequest` | `IAzuraCastPublicStationsApi.SubmitSongRequestAsync` |

## Account scope

### IAzuraCastAccountApi

| Request | Operation ID | Library method |
|---|---|---|
| `POST /frontend/account/api-keys` | `addMyApiKey` | [`IAzuraCastAccountApi.CreateApiKeyAsync`](../../src/AzuraCast.NET/Account/IAzuraCastAccountApi.cs) |
| `PUT /frontend/account/password` | `changeMyPassword` | `IAzuraCastAccountApi.ChangePasswordAsync` |
| `DELETE /frontend/account/passkey/{id}` | `deleteAccountPasskey` | `IAzuraCastAccountApi.DeletePasskeyAsync` |
| `DELETE /frontend/account/api-key/{id}` | `deleteMyApiKey` | `IAzuraCastAccountApi.DeleteApiKeyAsync` |
| `DELETE /frontend/account/two-factor` | `deleteMyTwoFactor` | `IAzuraCastAccountApi.DeleteTwoFactorAsync` |
| `GET /frontend/account/passkey/{id}` | `getAccountGetPasskey` | `IAzuraCastAccountApi.GetPasskeyAsync` |
| `GET /frontend/account/passkeys` | `getAccountListPasskeys` | `IAzuraCastAccountApi.ListPasskeysAsync`, `ListPasskeysPageAsync` |
| `GET /frontend/account/webauthn/register` | `getAccountWebAuthnRegister` | `IAzuraCastAccountApi.GetPasskeyRegistrationAsync` |
| `GET /frontend/dashboard/charts` | `getDashboardCharts` | `IAzuraCastAccountApi.GetDashboardChartsAsync` |
| `GET /frontend/dashboard/stations` | `getDashboardStations` | `IAzuraCastAccountApi.ListDashboardStationsAsync`, `ListDashboardStationsPageAsync` |
| `GET /frontend/account/me` | `getMe` | `IAzuraCastAccountApi.GetMeAsync` |
| `GET /frontend/account/api-key/{id}` | `getMyApiKey` | `IAzuraCastAccountApi.GetApiKeyAsync` |
| `GET /frontend/account/api-keys` | `getMyApiKeys` | `IAzuraCastAccountApi.ListApiKeysAsync`, `ListApiKeysPageAsync` |
| `GET /frontend/account/two-factor` | `getMyTwoFactor` | `IAzuraCastAccountApi.GetTwoFactorAsync` |
| `GET /frontend/dashboard/notifications` | `getNotifications` | `IAzuraCastAccountApi.ListNotificationsAsync` |
| `PUT /frontend/account/two-factor` | `putAccountTwoFactor` | `IAzuraCastAccountApi.RegisterTwoFactorAsync` |
| `PUT /frontend/account/webauthn/register` | `putAccountWebAuthnRegister` | `IAzuraCastAccountApi.RegisterPasskeyAsync` |
| `PUT /frontend/account/me` | `putMe` | `IAzuraCastAccountApi.UpdateMeAsync` |

## Administration scope

### IAzuraCastAdminApi

| Request | Operation ID | Library method |
|---|---|---|
| `GET /admin/acme-log/{path}` | `adminAcmeViewLog` | [`IAzuraCastAdminApi.GetAcmeLogAsync`](../../src/AzuraCast.NET/Admin/IAzuraCastAdminApi.cs) |
| `POST /admin/api-keys` | `adminCreateApiKey` | `IAzuraCastAdminApi.CreateApiKeyAsync` |
| `DELETE /admin/api-key/{id}` | `adminDeleteApiKey` | `IAzuraCastAdminApi.DeleteApiKeyAsync` |
| `GET /admin/relays/list` | `adminGetRelays` | `IAzuraCastAdminApi.ListRelaysAsync`, `ListRelaysPageAsync` |
| `GET /admin/api-keys` | `adminListApiKeys` | `IAzuraCastAdminApi.ListApiKeysAsync`, `ListApiKeysPageAsync` |
| `GET /admin/logs` | `adminListLogs` | `IAzuraCastAdminApi.ListLogsAsync` |
| `POST /admin/send-test-message` | `adminSendTestEmail` | `IAzuraCastAdminApi.SendTestEmailAsync` |
| `GET /admin/log/{key}` | `adminViewLog` | `IAzuraCastAdminApi.GetLogAsync` |
| `DELETE /admin/custom_assets/{type}` | `deleteAdminCustomAsset` | `IAzuraCastAdminApi.DeleteCustomAssetAsync` |
| `DELETE /admin/rsas` | `deleteRsas` | `IAzuraCastAdminApi.DeleteRsasAsync` |
| `DELETE /admin/rsas/license` | `deleteRsasLicense` | `IAzuraCastAdminApi.DeleteRsasLicenseAsync` |
| `DELETE /admin/shoutcast` | `deleteShoutcast` | `IAzuraCastAdminApi.DeleteShoutcastAsync` |
| `DELETE /admin/stereo_tool` | `deleteStereoTool` | `IAzuraCastAdminApi.DeleteStereoToolAsync` |
| `GET /admin/custom_assets/{type}` | `getAdminCustomAsset` | `IAzuraCastAdminApi.GetCustomAssetAsync` |
| `GET /admin/auditlog` | `getAuditlog` | `IAzuraCastAdminApi.ListAuditLogAsync`, `ListAuditLogPageAsync` |
| `GET /admin/geolite` | `getGeoLite` | `IAzuraCastAdminApi.GetGeoLiteAsync` |
| `GET /prometheus` | `getPrometheus` | `IAzuraCastAdminApi.GetPrometheusMetricsAsync` |
| `GET /admin/rsas` | `getRsas` | `IAzuraCastAdminApi.GetRsasAsync` |
| `GET /admin/server/stats` | `getServerStats` | `IAzuraCastAdminApi.GetServerStatsAsync` |
| `GET /admin/services` | `getServiceDetails` | `IAzuraCastAdminApi.ListServicesAsync` |
| `GET /admin/shoutcast` | `getShoutcast` | `IAzuraCastAdminApi.GetShoutcastAsync` |
| `GET /admin/stereo_tool` | `getStereoTool` | `IAzuraCastAdminApi.GetStereoToolAsync` |
| `GET /admin/updates` | `getUpdateStatus` | `IAzuraCastAdminApi.GetUpdateStatusAsync` |
| `GET /internal/relays` | `internalGetRelayDetails` | `IAzuraCastAdminApi.ListRelayStationsAsync` |
| `POST /admin/custom_assets/{type}` | `postAdminCustomAsset` | `IAzuraCastAdminApi.UploadCustomAssetAsync` |
| `POST /admin/geolite` | `postGeoLite` | `IAzuraCastAdminApi.UpdateGeoLiteAsync` |
| `POST /admin/rsas` | `postRsas` | `IAzuraCastAdminApi.UploadRsasAsync` |
| `POST /admin/rsas/license` | `postRsasLicense` | `IAzuraCastAdminApi.UploadRsasLicenseAsync` |
| `POST /admin/shoutcast` | `postShoutcast` | `IAzuraCastAdminApi.UploadShoutcastAsync` |
| `POST /admin/stereo_tool` | `postStereoTool` | `IAzuraCastAdminApi.UploadStereoToolAsync` |
| `PUT /admin/acme` | `putAdminGenerateAcmeCert` | `IAzuraCastAdminApi.GenerateAcmeCertificateAsync` |
| `PUT /admin/updates` | `putWebUpdate` | `IAzuraCastAdminApi.StartWebUpdateAsync` |
| `POST /admin/services/restart/{service}` | `restartService` | `IAzuraCastAdminApi.RestartServiceAsync` |

### IAzuraCastAdminBackupsApi

| Request | Operation ID | Library method |
|---|---|---|
| `GET /admin/backups/log/{path}` | `adminBackupsViewLog` | [`IAzuraCastAdminBackupsApi.GetLogAsync`](../../src/AzuraCast.NET/Admin/Backups/IAzuraCastAdminBackupsApi.cs) |
| `DELETE /admin/backups/delete/{path}` | `deleteBackup` | `IAzuraCastAdminBackupsApi.DeleteAsync` |
| `GET /admin/backups/download/{path}` | `downloadBackup` | `IAzuraCastAdminBackupsApi.DownloadAsync` |
| `GET /admin/backups` | `getBackups` | `IAzuraCastAdminBackupsApi.ListAsync`, `ListPageAsync` |
| `POST /admin/backups/run` | `postAdminDoBackup` | `IAzuraCastAdminBackupsApi.RunAsync` |

### IAzuraCastAdminCustomFieldsApi

| Request | Operation ID | Library method |
|---|---|---|
| `POST /admin/custom_fields` | `addCustomField` | [`IAzuraCastAdminCustomFieldsApi.CreateAsync`](../../src/AzuraCast.NET/Admin/CustomFields/IAzuraCastAdminCustomFieldsApi.cs) |
| `DELETE /admin/custom_field/{id}` | `deleteCustomField` | `IAzuraCastAdminCustomFieldsApi.DeleteAsync` |
| `PUT /admin/custom_field/{id}` | `editCustomField` | `IAzuraCastAdminCustomFieldsApi.UpdateAsync` |
| `GET /admin/custom_field/{id}` | `getCustomField` | `IAzuraCastAdminCustomFieldsApi.GetAsync` |
| `GET /admin/custom_fields` | `getCustomFields` | `IAzuraCastAdminCustomFieldsApi.ListAsync`, `ListPageAsync` |

### IAzuraCastAdminDebuggingApi

| Request | Operation ID | Library method |
|---|---|---|
| `PUT /admin/debug/clear-cache` | `adminDebugClearCache` | [`IAzuraCastAdminDebuggingApi.ClearCacheAsync`](../../src/AzuraCast.NET/Admin/Debugging/IAzuraCastAdminDebuggingApi.cs) |
| `PUT /admin/debug/clear-queue/{queue}` | `adminDebugClearQueue` | `IAzuraCastAdminDebuggingApi.ClearQueueAsync` |
| `PUT /admin/debug/station/{station_id}/clear-computed-autocue` | `adminDebugClearStationComputedAutoCue` | `IAzuraCastAdminDebuggingApi.ClearStationComputedAutoCueAsync` |
| `PUT /admin/debug/station/{station_id}/clearqueue` | `adminDebugClearStationQueue` | `IAzuraCastAdminDebuggingApi.ClearStationQueueAsync` |
| `PUT /admin/debug/sync/{task}` | `adminDebugRunSyncTask` | `IAzuraCastAdminDebuggingApi.RunSyncTaskAsync` |
| `PUT /admin/debug/station/{station_id}/nextsong` | `adminDebugStationNextSong` | `IAzuraCastAdminDebuggingApi.RunStationNextSongAsync` |
| `PUT /admin/debug/station/{station_id}/nowplaying` | `adminDebugStationNowPlaying` | `IAzuraCastAdminDebuggingApi.RunStationNowPlayingAsync` |
| `PUT /admin/debug/station/{station_id}/sync-media-allow-empty-storage` | `adminDebugSyncStationMediaAllowEmptyStorage` | `IAzuraCastAdminDebuggingApi.RunStationMediaSyncAllowingEmptyStorageAsync` |
| `GET /admin/debug/queues` | `getAdminDebugQueues` | `IAzuraCastAdminDebuggingApi.ListQueuesAsync` |
| `GET /admin/debug/stations` | `getAdminDebugStations` | `IAzuraCastAdminDebuggingApi.ListStationsAsync` |
| `GET /admin/debug/sync-tasks` | `getAdminDebugSyncTasks` | `IAzuraCastAdminDebuggingApi.ListSyncTasksAsync` |
| `PUT /admin/debug/station/{station_id}/telnet` | `putAdminDebugTelnetCommand` | `IAzuraCastAdminDebuggingApi.SendStationTelnetCommandAsync` |

### IAzuraCastAdminRolesApi

| Request | Operation ID | Library method |
|---|---|---|
| `POST /admin/roles` | `addRole` | [`IAzuraCastAdminRolesApi.CreateAsync`](../../src/AzuraCast.NET/Admin/Roles/IAzuraCastAdminRolesApi.cs) |
| `DELETE /admin/role/{id}` | `deleteRole` | `IAzuraCastAdminRolesApi.DeleteAsync` |
| `PUT /admin/role/{id}` | `editRole` | `IAzuraCastAdminRolesApi.UpdateAsync` |
| `GET /admin/permissions` | `getPermissions` | `IAzuraCastAdminRolesApi.GetPermissionsAsync` |
| `GET /admin/role/{id}` | `getRole` | `IAzuraCastAdminRolesApi.GetAsync` |
| `GET /admin/roles` | `getRoles` | `IAzuraCastAdminRolesApi.ListAsync`, `ListPageAsync` |

### IAzuraCastAdminSettingsApi

| Request | Operation ID | Library method |
|---|---|---|
| `PUT /admin/settings` | `editSettings` | [`IAzuraCastAdminSettingsApi.UpdateAsync`](../../src/AzuraCast.NET/Admin/Settings/IAzuraCastAdminSettingsApi.cs) |
| `GET /admin/settings` | `getSettings` | `IAzuraCastAdminSettingsApi.GetAsync` |

### IAzuraCastAdminStationsApi

| Request | Operation ID | Library method |
|---|---|---|
| `POST /admin/stations` | `adminAddStation` | [`IAzuraCastAdminStationsApi.CreateAsync`](../../src/AzuraCast.NET/Admin/Stations/IAzuraCastAdminStationsApi.cs) |
| `DELETE /admin/station/{id}` | `adminDeleteStation` | `IAzuraCastAdminStationsApi.DeleteAsync` |
| `PUT /admin/station/{id}` | `adminEditStation` | `IAzuraCastAdminStationsApi.UpdateAsync` |
| `GET /admin/station/{id}` | `adminGetStation` | `IAzuraCastAdminStationsApi.GetAsync` |
| `GET /admin/stations` | `adminGetStations` | `IAzuraCastAdminStationsApi.ListAsync`, `ListPageAsync` |
| `GET /admin/stations/storage-locations` | `getAdminStationStorageLocations` | `IAzuraCastAdminStationsApi.ListStorageLocationsAsync` |
| `POST /admin/station/{id}/clone` | `postAdminStationsClone` | `IAzuraCastAdminStationsApi.CloneAsync` |

### IAzuraCastAdminStorageLocationsApi

| Request | Operation ID | Library method |
|---|---|---|
| `POST /admin/storage_locations` | `addStorageLocation` | [`IAzuraCastAdminStorageLocationsApi.CreateAsync`](../../src/AzuraCast.NET/Admin/StorageLocations/IAzuraCastAdminStorageLocationsApi.cs) |
| `DELETE /admin/storage_location/{id}` | `deleteStorageLocation` | `IAzuraCastAdminStorageLocationsApi.DeleteAsync` |
| `PUT /admin/storage_location/{id}` | `editStorageLocation` | `IAzuraCastAdminStorageLocationsApi.UpdateAsync` |
| `GET /admin/storage_location/{id}` | `getStorageLocation` | `IAzuraCastAdminStorageLocationsApi.GetAsync` |
| `GET /admin/storage_locations` | `getStorageLocations` | `IAzuraCastAdminStorageLocationsApi.ListAsync`, `ListPageAsync` |

### IAzuraCastAdminUsersApi

| Request | Operation ID | Library method |
|---|---|---|
| `POST /admin/login_tokens` | `addLoginToken` | [`IAzuraCastAdminUsersApi.CreateLoginTokenAsync`](../../src/AzuraCast.NET/Admin/Users/IAzuraCastAdminUsersApi.cs) |
| `POST /admin/users` | `addUser` | `IAzuraCastAdminUsersApi.CreateAsync` |
| `DELETE /admin/login_token/{id}` | `deleteLoginToken` | `IAzuraCastAdminUsersApi.DeleteLoginTokenAsync` |
| `DELETE /admin/user/{id}` | `deleteUser` | `IAzuraCastAdminUsersApi.DeleteAsync` |
| `PUT /admin/user/{id}` | `editUser` | `IAzuraCastAdminUsersApi.UpdateAsync` |
| `GET /admin/login_token/{id}` | `getLoginToken` | `IAzuraCastAdminUsersApi.GetLoginTokenAsync` |
| `GET /admin/login_tokens` | `getLoginTokens` | `IAzuraCastAdminUsersApi.ListLoginTokensAsync`, `ListLoginTokensPageAsync` |
| `GET /admin/user/{id}` | `getUser` | `IAzuraCastAdminUsersApi.GetAsync` |
| `GET /admin/users` | `getUsers` | `IAzuraCastAdminUsersApi.ListAsync`, `ListPageAsync` |
