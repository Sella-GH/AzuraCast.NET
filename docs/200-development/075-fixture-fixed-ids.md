---
title: Fixed IDs of the recorded fixtures
type: reference
summary: Which IDs the recorder writes as fixed values into the fixtures, how an operation gives a captured value its fixed value, and which values the tests use.
audience: [agent, human]
covers: [tests/AzuraCast.NET.Recorder/operations.json, tests/AzuraCast.NET.Recorder/CanonicalIds.cs, tests/AzuraCast.NET.Recorder/MovingValues.cs, tests/AzuraCast.NET.Recorder/RecordingState.cs, tests/AzuraCast.NET.Recorder/FixtureRecorder.cs]
last_reviewed: 2026-12-24
status: current
---

# Fixed IDs of the recorded fixtures

This page lists the fixed IDs and dates that the fixtures of [Record test fixtures from a local AzuraCast](055-record-fixtures.md) show.

A new server gives every created resource the next free number, so the IDs of two servers differ, and so do the fixtures that name them.
The tests read the IDs from the fixtures, so the recorder writes fixed values instead.
An operation that captures a value gives it a fixed value with `canonical`, such as `"capture": { "playlist": "id" }, "canonical": { "playlist": "36" }`.
Choose a fixed value that no seeded resource of the same kind on station 1 has, because the list writes on station 1 and a fixture must never show two resources with one ID.
A seeded resource with a fixed value of its own keeps its real ID in an answer that does not rewrite it, so an answer that lists it beside a created one rewrites both, as `station-1-sftp-users-list` does with `sftpSeed` and `sftpCreated`.
From then on a `{playlist}` in a path sends the real value and writes the fixed one.
An answer names an ID in more places than a path, so an operation that holds an ID in its answer lists the names in `rewrite`, each with the places where a number is that ID: `"rewrite": { "media": ["id", "file", "[line]"] }`.
A place that starts with `~` is a regular expression for the text before the number, such as `~"last_played"\s*:\s*\d+\s*,\s*"id"\s*:\s*`.
A place is the name of a property or of a path segment before the number (`id` for `"id": 18`, `media_id` for `media_id="18"`, `file` for `/file/18`), `[key]` for a number that is the name of a property (`"18": {}`) and `[line]` for the number that starts a line of a CSV file.
A number that is outside these places stays, because a small number is also a weight, a length or the ID of another resource.
Name only the places that the answer holds, and put a name before another one that needs the same place.
A value that is no number, such as a unique ID or the ID of a key, has no places (`[]`) and is replaced where no letter or digit touches it.
The recorder refuses an operation that gives a fixed value to a name that it does not capture, or that rewrites a name without a fixed value.
A deliberately missing ID, such as 99999, is written into the list and stays as it is.

The fixed values are the IDs that the tests use:

| Name | Fixed value | What it is |
|---|---|---|
| `role` | 6 | The role `rw88-no-permissions`. |
| `user` | 5 | The user `rw88-limited@example.com`. |
| `playlist` | 36 | The playlist `rw88-list` of that station. |
| `playlistBatch` | 37 | The playlist that a batch of files creates. |
| `media` | 18 | The first uploaded file of that station. |
| `mediaUnique`, `request` | `944cae03be361a4e25a81508` | The unique ID of that file. |
| `mount` | 16 | The mount `/rw88.mp3`. |
| `streamer` | 9 | The streamer `rw88_dj`. |
| `queue` | 513 | The queue entry that the next-song call creates. |
| `queueFirst`, `queueSecond`, `queueThird`, `queueFourth` | 666, 667, 668, 669 | The four queue entries of station 1. |
| `historyFirst` | 632 | The newest history row (`sh_id`) of station 1. |
| `streamerDj`, `streamerScheduled` | 1, 5 | The seeded streamers `probe_dj` and `scheduled_dj`, found by `[streamer_username=probe_dj].id`. |
| `broadcast`, `broadcastB`, `broadcastC`, `broadcastD` | 12, 11, 10, 9 | The newest four of the twelve broadcasts of the streamer `probe_dj`. |
| `broadcastRw` | 13 | The broadcast of the streamer `rw88_dj` that the DJ session on station 1 makes. |
| `mediaSecond`, `mediaThird`, `mediaCreated` | 19, 20, 22 | The other `rw88` files on station 1. |
| `playlistExtra`, `playlistGroup`, `playlistDoomed`, `playlistCreated` | 8, 12, 13, 14 | The other `rw88` playlists on station 1: the sequential one, the group, the one that a call deletes and the one that a call creates. |
| `spmA`, `spmB`, `spmC` | 3, 4, 5 | The rows of the sequential playlist (`spm_id`). |
| `mountCreated`, `hlsCreated`, `relayCreated`, `sftpCreated`, `streamerCreated` | 5, 7, 3, 3, 10 | What the create calls on station 1 return. |
| `webhookCreated`, `webhookClone` | 2, 3 | The webhook that the list creates on station 1 and its clone. |
| `customFieldCreated`, `roleCreated`, `userCreated`, `stationCreated`, `storageCreated` | 2, 5, 4, 9, 17 | What the create calls of the administration return; the station `rw88_doomed` also answers the calls of a station without a feature. |
| `loginToken`, `adminKey` | `4c6d6cd09f516803`, `8f99ccc1ec730fca` | The login token and the key that the administration creates. |
| `acmeLog`, `webhookLog`, `backupLog` | `acme_test_9899f70c.log`, `webhook_test_2_053e15ae.log`, `backup_d0fb450f.log` | The names of the logs of a test or run. |
| `apiKey` | `a6eb59be7bca79a6` | The key that the account creates and deletes. |
| `probeAccountKey` | `e010078f28a7bb42` | The key `Probe account key` of the administrator. |
| `probeAdminKey` | `a29bedd20471cbc6` | The key `Probe admin key` of the first user. |
| `media1` | `6b329e3b351ea0588d973e29` | The unique ID of the first file of station 1. |
| `probeToken` | `2ce9c3d162134ecb` | The login token that the recorder creates for the first user and deletes at its end. |
| `webhook` | 1 | The webhook of station 1. |
| `mediaRequest` | `ca52bdfb2ff7483ba938d14f` | The unique ID of the first song that station 1 offers for a request, which the on-demand list, the queue and the history show too. |
| `relay`, `remoteFirst`, `remoteSecond` | 1, 1, 2 | The relay `probe-relay`, which `station-1-relays` captures from the `relay_id` of its first remote relay and `admin-relays` no longer shows, because the relay list sends no `id`. |
| `sftpSeed` | 2 | The SFTP user `seed-sftp` of station 1. |
| `reportRequest` | 3 | The row of the request report of station 1 that the list creates and clears. |
| `broadcastE` to `broadcastL` | 8 to 1 | The other eight broadcasts of the streamer `probe_dj`, which the twelve DJ sessions of the history script make. |
| `mediaDir`, `queueSpm`, `queueMedia` | 21, 6, 18 | The file `rw88-d.mp3` in the `rw88-dir` folder of station 1, the row of its playlist queue and the file that the queue shows, whichever of the two files the shuffled playlist queued. |
| `mediaDirUnique`, `mediaSecondUnique`, `mediaThirdUnique`, `mediaCreatedUnique` | `6a420af011e94b1b2d016643`, `665e14e77cb8aca8b1650db4`, `0e6ef100d90891bde929bb0b`, `60f6e8393e2e9a1ea086f371` | The unique IDs of those files and of the created one. |
| `createdMedia`, `createdRecordings`, `createdPodcasts` | 33, 34, 35 | The storage locations of the station that the administration creates. |

The unique IDs of the other seeded files of station 1 differ on every server, and no test names them: a test that needs the unique ID of the song that plays reads it from the fixture, such as the `Location` of `nowplaying-1-art`.
The UUIDs of a podcast and an episode need no fixed value, because the UUID rule of [What the recorder replaces](055-record-fixtures.md#what-the-recorder-replaces) numbers them.
A server whose first webhook has another number still records `/api/station/1/webhook/1`.

## Dates of the run

An answer that depends on a date, such as a window of the history or a schedule, cannot have a date in the list that stays right.
The names `{historyStart}` and `{historyEnd}` (the last five minutes), `{scheduleStart}` and `{scheduleEnd}` (from midnight UTC, seven days), `{soundExchangeStart}` and `{soundExchangeEnd}` (the last 14 days, as dates) and `{reportStart}` and `{reportEnd}` (the last 24 hours) hold the real values of the run in the path.
The fixture holds the fixed values `2026-12-11T19:00:00.0000000Z`, `2026-12-11T19:10:00.0000000Z`, `2026-12-14T00:00:00.0000000Z`, `2026-12-21T00:00:00.0000000Z`, `2026-12-01`, `2026-12-10`, `2026-12-10T19:10:00.0000000Z` and `2026-12-11T19:10:00.0000000Z` in the same order.
The path of a fixture thus stays the same on every day, and the answer holds the data of the day of the run.
