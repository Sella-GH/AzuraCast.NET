---
title: Endpoint coverage of the station content
type: reference
summary: Which AzuraCast operation each client method of the media, playlists and podcasts areas of a station calls; the other station areas are on the station coverage page.
audience: [agent, human]
covers: [src/AzuraCast.NET/Stations/Media/**, src/AzuraCast.NET/Stations/Playlists/**, src/AzuraCast.NET/Stations/Podcasts/**, openapi/openapi.yml, openapi/patches.yml]
last_reviewed: 2026-12-24
status: current
---

# Endpoint coverage of the station content

This page continues [Endpoint coverage of the station scope](075-endpoint-coverage-stations.md) with the media, playlists and podcasts areas; [Endpoint coverage](065-endpoint-coverage.md) explains how to read the tables.
The facts come from the generated request descriptions (`*Operations.g.cs` in each area folder of [src/AzuraCast.NET/Stations/](../../src/AzuraCast.NET/Stations/)) and from the [`AzuraCastOperation`](../../src/AzuraCast.NET/Operations/AzuraCastOperationAttribute.cs) marks on the area implementations.

Every request has a `station_id` path parameter, which the client fills from the [`AzuraCastStationRef`](../../src/AzuraCast.NET/AzuraCastStationRef.cs) of [`IAzuraCastClient.Station`](../../src/AzuraCast.NET/IAzuraCastClient.cs).
A row of a list that the server pages names its page method after the method for the whole list ([Coverage](065-endpoint-coverage.md#coverage)).

## Station scope

### IAzuraCastStationMediaApi

| Request | Operation ID | Library method |
|---|---|---|
| `POST /station/{station_id}/files` | `addFile` | [`IAzuraCastStationMediaApi.CreateAsync`](../../src/AzuraCast.NET/Stations/Media/IAzuraCastStationMediaApi.cs) |
| `DELETE /station/{station_id}/file/{id}` | `deleteFile` | `IAzuraCastStationMediaApi.DeleteAsync` |
| `DELETE /station/{station_id}/art/{media_id}` | `deleteMediaArt` | `IAzuraCastStationMediaApi.DeleteArtAsync` |
| `PUT /station/{station_id}/file/{id}` | `editFile` | `IAzuraCastStationMediaApi.UpdateAsync` |
| `GET /station/{station_id}/file/{id}` | `getFile` | `IAzuraCastStationMediaApi.GetAsync` |
| `GET /station/{station_id}/files` | `getFiles` | `IAzuraCastStationMediaApi.ListAsync`, `ListPageAsync` |
| `GET /station/{station_id}/file/{id}/play` | `getPlayFile` | `IAzuraCastStationMediaApi.DownloadAsync` |
| `GET /station/{station_id}/file/{song_id}/play` | `getPlayFileSongId` | `IAzuraCastStationMediaApi.DownloadByUniqueIdAsync` |
| `GET /station/{station_id}/files/bulk` | `getStationBulkMediaDownload` | `IAzuraCastStationMediaApi.ExportBulkAsync` |
| `GET /station/{station_id}/files/directories` | `getStationFileDirectories` | `IAzuraCastStationMediaApi.ListDirectoriesAsync` |
| `GET /station/{station_id}/files/download` | `getStationFileDownload` | `IAzuraCastStationMediaApi.DownloadByPathAsync` |
| `GET /station/{station_id}/files/list` | `getStationFileList` | `IAzuraCastStationMediaApi.ListEntriesAsync`, `ListEntriesPageAsync` |
| `GET /station/{station_id}/waveform/{media_id}` | `getStationMediaWaveform` | `IAzuraCastStationMediaApi.GetWaveformAsync` |
| `POST /station/{station_id}/art/{media_id}` | `postMediaArt` | `IAzuraCastStationMediaApi.UploadArtAsync` |
| `POST /station/{station_id}/files/bulk/preview` | `postStationBulkMediaPreview` | `IAzuraCastStationMediaApi.PreviewBulkImportAsync` |
| `POST /station/{station_id}/files/bulk` | `postStationBulkMediaUpload` | `IAzuraCastStationMediaApi.ImportBulkAsync` |
| `POST /station/{station_id}/files/mkdir` | `postStationFilesMkdir` | `IAzuraCastStationMediaApi.CreateDirectoryAsync` |
| `PUT /station/{station_id}/files/rename` | `postStationFilesRename` | `IAzuraCastStationMediaApi.RenameAsync` |
| `POST /station/{station_id}/waveform/{media_id}` | `postStationMediaWaveform` | `IAzuraCastStationMediaApi.CreateWaveformAsync` |
| `POST /station/{station_id}/files/upload` | `postUploadFile` | `IAzuraCastStationMediaApi.UploadAsync` |
| `PUT /station/{station_id}/files/batch` | `putStationFileBatchAction` | `IAzuraCastStationMediaApi.RunBatchAsync` |

### IAzuraCastStationPlaylistsApi

| Request | Operation ID | Library method |
|---|---|---|
| `POST /station/{station_id}/playlists` | `addPlaylist` | [`IAzuraCastStationPlaylistsApi.CreateAsync`](../../src/AzuraCast.NET/Stations/Playlists/IAzuraCastStationPlaylistsApi.cs) |
| `DELETE /station/{station_id}/playlist/{id}/empty` | `deleteEmptyPlaylist` | `IAzuraCastStationPlaylistsApi.ClearAsync` |
| `DELETE /station/{station_id}/playlist/{id}` | `deletePlaylist` | `IAzuraCastStationPlaylistsApi.DeleteAsync` |
| `DELETE /station/{station_id}/playlist/{id}/queue` | `deletePlaylistQueue` | `IAzuraCastStationPlaylistsApi.ClearQueueAsync` |
| `PUT /station/{station_id}/playlist/{id}` | `editPlaylist` | `IAzuraCastStationPlaylistsApi.UpdateAsync` |
| `GET /station/{station_id}/playlist/{id}/export/{format}` | `getExportPlaylist` | `IAzuraCastStationPlaylistsApi.ExportAsync` |
| `GET /station/{station_id}/playlist/{id}` | `getPlaylist` | `IAzuraCastStationPlaylistsApi.GetAsync` |
| `GET /station/{station_id}/playlists` | `getPlaylists` | `IAzuraCastStationPlaylistsApi.ListAsync`, `ListPageAsync` |
| `GET /station/{station_id}/playlist/{id}/apply-to` | `getStationPlaylistApplyTo` | `IAzuraCastStationPlaylistsApi.GetApplyToAsync` |
| `GET /station/{station_id}/playlist/{id}/export-config` | `getStationPlaylistExportConfig` | `IAzuraCastStationPlaylistsApi.ExportConfigurationAsync` |
| `GET /station/{station_id}/playlist/{id}/order` | `getStationPlaylistOrder` | `IAzuraCastStationPlaylistsApi.ListOrderAsync` |
| `GET /station/{station_id}/playlist/{id}/queue` | `getStationPlaylistQueue` | `IAzuraCastStationPlaylistsApi.ListQueueAsync`, `ListQueuePageAsync` |
| `GET /station/{station_id}/playlists/export-config` | `getStationPlaylistsExportConfig` | `IAzuraCastStationPlaylistsApi.ExportAllConfigurationsAsync` |
| `GET /station/{station_id}/playlists/schedule` | `getStationPlaylistsSchedule` | `IAzuraCastStationPlaylistsApi.ListScheduleAsync` |
| `POST /station/{station_id}/playlist/{id}/clone` | `postStationPlaylistClone` | `IAzuraCastStationPlaylistsApi.CloneAsync` |
| `POST /station/{station_id}/playlist/{id}/import` | `postStationPlaylistImport` | `IAzuraCastStationPlaylistsApi.ImportAsync` |
| `POST /station/{station_id}/playlists/import-config` | `postStationPlaylistsImportConfig` | `IAzuraCastStationPlaylistsApi.ImportConfigurationAsync` |
| `PUT /station/{station_id}/playlist/{id}/reshuffle` | `putReshufflePlaylist` | `IAzuraCastStationPlaylistsApi.ReshuffleAsync` |
| `PUT /station/{station_id}/playlist/{id}/apply-to` | `putStationPlaylistApplyTo` | `IAzuraCastStationPlaylistsApi.UpdateApplyToAsync` |
| `PUT /station/{station_id}/playlist/{id}/members` | `putStationPlaylistMembers` | `IAzuraCastStationPlaylistsApi.UpdateMembersAsync` |
| `PUT /station/{station_id}/playlist/{id}/order` | `putStationPlaylistOrder` | `IAzuraCastStationPlaylistsApi.UpdateOrderAsync` |
| `PUT /station/{station_id}/playlist/{id}/toggle` | `putTogglePlaylist` | `IAzuraCastStationPlaylistsApi.ToggleAsync` |

### IAzuraCastStationPodcastsApi

| Request | Operation ID | Library method |
|---|---|---|
| `POST /station/{station_id}/podcast/{podcast_id}/episodes` | `addEpisode` | [`IAzuraCastStationPodcastsApi.CreateEpisodeAsync`](../../src/AzuraCast.NET/Stations/Podcasts/IAzuraCastStationPodcastsApi.cs) |
| `POST /station/{station_id}/podcasts` | `addPodcast` | `IAzuraCastStationPodcastsApi.CreateAsync` |
| `DELETE /station/{station_id}/podcast/{podcast_id}/episode/{id}` | `deleteEpisode` | `IAzuraCastStationPodcastsApi.DeleteEpisodeAsync` |
| `DELETE /station/{station_id}/podcast/{id}` | `deletePodcast` | `IAzuraCastStationPodcastsApi.DeleteAsync` |
| `DELETE /station/{station_id}/podcast/{podcast_id}/art` | `deletePodcastArt` | `IAzuraCastStationPodcastsApi.DeleteArtAsync` |
| `DELETE /station/{station_id}/podcast/{podcast_id}/episode/{episode_id}/art` | `deletePodcastEpisodeArt` | `IAzuraCastStationPodcastsApi.DeleteEpisodeArtAsync` |
| `DELETE /station/{station_id}/podcast/{podcast_id}/episode/{episode_id}/media` | `deletePodcastEpisodeMedia` | `IAzuraCastStationPodcastsApi.DeleteEpisodeMediaAsync` |
| `PUT /station/{station_id}/podcast/{podcast_id}/episode/{id}` | `editEpisode` | `IAzuraCastStationPodcastsApi.UpdateEpisodeAsync` |
| `PUT /station/{station_id}/podcast/{id}` | `editPodcast` | `IAzuraCastStationPodcastsApi.UpdateAsync` |
| `GET /station/{station_id}/podcast/{podcast_id}/episode/{id}` | `getEpisode` | `IAzuraCastStationPodcastsApi.GetEpisodeAsync` |
| `GET /station/{station_id}/podcast/{podcast_id}/episodes` | `getEpisodes` | `IAzuraCastStationPodcastsApi.ListEpisodesAsync`, `ListEpisodesPageAsync` |
| `GET /station/{station_id}/podcast/{id}` | `getPodcast` | `IAzuraCastStationPodcastsApi.GetAsync` |
| `GET /station/{station_id}/podcast/{podcast_id}/art` | `getPodcastArt` | `IAzuraCastStationPodcastsApi.DownloadArtAsync` |
| `GET /station/{station_id}/podcast/{podcast_id}/episode/{episode_id}/art` | `getPodcastEpisodeArt` | `IAzuraCastStationPodcastsApi.DownloadEpisodeArtAsync` |
| `GET /station/{station_id}/podcast/{podcast_id}/episode/{episode_id}/media` | `getPodcastEpisodeMedia` | `IAzuraCastStationPodcastsApi.DownloadEpisodeMediaAsync` |
| `GET /station/{station_id}/podcasts` | `getPodcasts` | `IAzuraCastStationPodcastsApi.ListAsync`, `ListPageAsync` |
| `GET /station/{station_id}/podcasts/playlists` | `getStationPodcastPlaylists` | `IAzuraCastStationPodcastsApi.ListPlaylistsAsync` |
| `POST /station/{station_id}/podcast/{podcast_id}/art` | `postPodcastArt` | `IAzuraCastStationPodcastsApi.UploadArtAsync` |
| `POST /station/{station_id}/podcast/{podcast_id}/episode/{episode_id}/art` | `postPodcastEpisodeArt` | `IAzuraCastStationPodcastsApi.UploadEpisodeArtAsync` |
| `POST /station/{station_id}/podcast/{podcast_id}/episode/{episode_id}/media` | `postPodcastEpisodeMedia` | `IAzuraCastStationPodcastsApi.UploadEpisodeMediaAsync` |
| `POST /station/{station_id}/podcast/{podcast_id}/batch` | `postStationPodcastBatch` | `IAzuraCastStationPodcastsApi.RunBatchAsync` |
