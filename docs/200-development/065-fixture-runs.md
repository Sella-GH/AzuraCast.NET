---
title: Which run a fixture needs
type: reference
summary: What each run of the fixture recording leaves on the local AzuraCast and for how long, what each fixture needs at the time of the call, and which runs a situation needs.
audience: [agent, human]
covers: [tests/AzuraCast.NET.Recorder/seed.json, tests/AzuraCast.NET.Recorder/operations.json, scripts/Add-AzuraCastHistory.ps1, scripts/AzuraCastHistory.psm1, scripts/Save-AzuraCastWebhookPayloads.ps1, scripts/AzuraCastWebhooks.psm1, scripts/AzuraCastStation.psm1, tests/AzuraCast.NET.Recorder/livefeed-prepare.json, tests/AzuraCast.NET.Recorder/livefeed-restore.json]
last_reviewed: 2026-12-24
status: current
---

# Which run a fixture needs

This page lists which of the runs that [Record test fixtures](055-record-fixtures.md) describes a fixture depends on, so that a recording repeats only the runs whose state is gone.
The facts come from the lists, the scripts and the source of AzuraCast 0.24.1, and were checked against the local server on 2026-12-18, the live-feed capture and the row of a new AzuraCast version on 2026-12-20.

## What each run leaves

| Run | What it leaves on the server | How long that lasts | How long the run takes |
|---|---|---|---|
| Install and test data ([install](055-record-fixtures.md#install-azuracast-with-docker), [test data](055-record-fixtures.md#load-the-test-data)) | The administrator, station 1 with two mounts, the role Demo Account and the API key | Until the server is wiped or reset | Not measured |
| Seed list ([seed.json](../../tests/AzuraCast.NET.Recorder/seed.json)) | The stations, media, playlists, podcast, DJs, webhook, users, storage and backups that the [seed](095-seed-the-server.md#run-the-seed-list) lists, and two requests | Until the server is wiped; the AutoDJ plays the two requests within minutes | Not measured |
| History script ([Add-AzuraCastHistory.ps1](../../scripts/Add-AzuraCastHistory.ps1)) | Listeners that stay connected, finished listener visits, the twelve DJ broadcasts of `probe_dj` of this run, each with its recording (it deletes those of an earlier run), song history with listener numbers, the reports of the analytics task and the `last_message_sent` of the seed webhook | The connected listeners until `-Minutes` plus `-KeepMinutes` have passed or until something stops station 1; the broadcasts until the next run of the script; the rest for `history_keep_days` (60 days, which the recording writes) | About 8 minutes for the twelve DJ sessions and the two restarts of station 1, then `-Minutes` (90 by default) for the listeners |
| Recording ([operations.json](../../tests/AzuraCast.NET.Recorder/operations.json)) | The fixtures; it writes the settings `instance_name` and `history_keep_days`, writes on station 1 and deletes again what it creates there, deletes the global resources of [the recorder run](055-record-fixtures.md#run-the-recorder), rebuilds the queue of station 1 and stops and starts station 1 at its end, which ends the connected listeners; it requests a song of station 1 and clears the pending requests, and it creates a relay with a remote relay on each mount of every station | Until the server is wiped; a request that the AutoDJ has queued before the clear keeps its song from a new request for about ten minutes, the relay lives 90 seconds, and its remote relays, which answer `is_editable` false, stay on station 1 until a reset | About 5 minutes (4 minutes 40 seconds on 2026-12-18) |
| Payload capture ([Save-AzuraCastWebhookPayloads.ps1](../../scripts/Save-AzuraCastWebhookPayloads.ps1)) | The raw webhook bodies for `--payloads`, one more finished visit of a command line client, a thirteenth broadcast of `probe_dj` without a recording and a new password of `probe_dj` | The broadcast until the next run of the history script, which deletes it; the visit like those of the history script | About 5 minutes |
| Live-feed capture ([livefeed-prepare.json](../../tests/AzuraCast.NET.Recorder/livefeed-prepare.json), [livefeed-restore.json](../../tests/AzuraCast.NET.Recorder/livefeed-restore.json)) | The fixture of the live feed; a playlist and a track on station 1 that the restore list deletes again, a used playlist id and the track in the song history | The song history for `history_keep_days`; a second capture within the duplicate prevention time range of station 1 needs a track with another title and artist | Not measured |

## What a fixture needs at the time of the call

The reports and the history answer for a default range from midnight 14 days ago to the end of the day of the call, and a report counts only a listener whose visit has ended.

| Fixtures | Need | Which run gives it |
|---|---|---|
| `station-1-listeners`, and the current listener numbers in `nowplaying`, `nowplaying-1`, `station-1`, `stations`, `station-1-profile`, `dashboard-stations` and `admin-internal-relays` | Listeners connected at the call | The history script, within its `-KeepMinutes` and before anything stops station 1 |
| `station-1-listeners-range` | Finished visits of the last 24 hours (`{reportStart}` and `{reportEnd}`), among them two of one listener | The history script within the last 24 hours |
| `station-1-reports-by-browser`, `-by-client`, `-by-country`, `-by-stream`, `-by-listening-time` | Finished visits in the default range; the row of the HLS stream needs a finished HLS visit | The history script within the last 14 days |
| `station-1-reports-best-and-worst`, `station-1-reports-history-default` | Song history with listener numbers in the default range | The history script within the last 14 days, while the AutoDJ adds more history whenever station 1 runs |
| `station-1-reports-history` | Songs of the last five minutes (`{historyStart}` and `{historyEnd}`, see [dates of the run](075-fixture-fixed-ids.md#dates-of-the-run)) | Station 1 running for five minutes before the call; no run needed |
| `station-1-reports-charts`, `dashboard-charts` | Rows of the analytics task, which AzuraCast runs at four minutes past every hour and the history script runs at its end | The history script within the last 14 days |
| `station-1-reports-charts-range` | A row of the analytics task for the day of the call, with an average above zero | The history script on the same day in UTC |
| `station-1-reports-soundexchange-range` | Song history of the last 14 days (`{soundExchangeStart}` and `{soundExchangeEnd}`) | The history script within the last 14 days |
| `station-1-reports-soundexchange` | Song history of the previous calendar month, the default range of the call; without it the answer holds only its header line | The history script in the previous month |
| `station-1-streamers`, `station-1-streamers-broadcasts`, `station-1-streamer-1-broadcasts` | The twelve DJ broadcasts of `probe_dj`, each with its own recording | The history script within `history_keep_days`, which [switches `record_streams` on](095-seed-the-server.md#run-the-history-script) for the sessions alone, because the other fixtures show it off |
| `admin-log-azuracast-sync-log` | A sync log of the day, which is gone after an update of the server and which an hourly task writes at 24 minutes past the hour; without it the call answers 404 | The server running at that minute since the update and since midnight |
| `station-1-webhooks`, `station-1-webhook-1` | The `last_message_sent` of the seed webhook | The history script |
| `station-1-reports-requests` | A request that is not played yet | The recording, which requests a song right before the call |
| `station-1-reports-requests-played` | A request that the AutoDJ has played | The seed list, whose two requests are played within minutes while station 1 runs |
| `station-1-reports-history-search` | Five plays of the song `Rock & Roll #1` in the default range | Station 1 running for some minutes; no run needed |
| [Fixtures/Webhooks/](../../tests/AzuraCast.NET.Tests/Fixtures/Webhooks/) | No connected listener and a quiet station 1 | The [payload capture](085-record-webhook-payloads.md), after the recording |
| Every other fixture | The seed, or what the recording creates and deletes itself | The seed list, once per install |

## Which runs a situation needs

| Situation | Runs, in this order | Why |
|---|---|---|
| A new or [reset](095-seed-the-server.md#reset-the-server) server, or the proof of a clean install | Install and test data, seed list, history script, recording within `-KeepMinutes`, payload capture | Every state is missing |
| A new AzuraCast version of the [snapshot](../500-operations/095-update-the-openapi-snapshot.md) on a seeded server | [Update the server](115-update-the-server.md), the runs of the row below that fits the last history script, then the payload capture and the [live-feed capture](125-capture-the-live-feed.md) | Every fixture and every webhook body has to come from a server of the new version; the update keeps the seed and the history, and it restarts the stations, which ends the connected listeners |
| A seeded server whose last history script ran within 14 days, with no listener connected | History script with `-Minutes 10`, then the recording within `-KeepMinutes` | Only the connected listeners are gone; 10 minutes let every visit end |
| A seeded server whose last history script ran more than 14 days ago | History script, then the recording within `-KeepMinutes` | The visits and the history have left the default range; the committed fixtures come from the default of 90 minutes |
| A seeded server within `-KeepMinutes` of the history script, with station 1 not stopped since | The recording | Every state is there |
| A second recording right after a recording | History script with `-Minutes 10` first, if the connected-listener fixtures are wanted, and the recording at least ten minutes after the first | The first recording stopped station 1, which ended the listeners, and a request of it that the AutoDJ has queued keeps the same song from a new request for about ten minutes |
| A new operation that reads | The recording into a scratch folder (its first argument), then copy only the new fixture; the history script first if the table above says that the fixture needs it and its window has passed | The other fixtures would change only in their live values |
| A new write on station 1 | The recording | It creates and deletes what it needs itself, and the [rules of the writes](../400-reference/135-recorded-answers.md#success-answers) keep the seed of station 1 as it was |
| A new step of the seed on a seeded server | Only the new step, in a list file of its own in the recorder project, with a `Content` item in its [project file](../../tests/AzuraCast.NET.Recorder/AzuraCast.NET.Recorder.csproj), sent with `--list`, then the recording | The seed list creates its names again on a second run |
| A change of the anonymiser or of the fixed IDs | The recording | The committed fixtures hold only the anonymised answers, so the raw answer has to come from the server again |
| New webhook payloads | The payload capture, once no listener is connected | The script refuses to run while a listener is connected |
| A change of the tests only | None | The tests replay the committed fixtures |

## Record the listener numbers

Since AzuraCast 0.24.4 the seed tracks of six seconds are too short for the station to count the listeners of its mounts, so the recording after the history script shows only the HLS listener (2026-12-30).
Record the fixtures of the listeners again while the 180-second track of the [live-feed capture](125-capture-the-live-feed.md) plays, after the full recording:

1. Write a list file with the first entry of [operations.json](../../tests/AzuraCast.NET.Recorder/operations.json) and the entries of `station-1-listeners`, `station-1-listeners-range`, `nowplaying`, `nowplaying-1`, `station-1`, `stations`, `station-1-profile`, `dashboard-stations` and `admin-internal-relays` into the output folder of the recorder, where `--list` looks for it.
2. Stop the listeners that are left, send `livefeed-prepare.json` and wait until now playing shows the track.
3. Start the nine listeners of the [history script](095-seed-the-server.md#run-the-history-script) for 170 seconds, the visits for their own lengths, and the visit of the first user agent a second time after its first one has ended, because a test needs two visits of one listener.
4. When `GET /api/station/1/listeners` shows the five listeners that stay and no visit, send the list file with `--list` and a folder outside the repository, and copy the nine files.
5. Send `livefeed-restore.json`.

On 2026-12-30 this took under two minutes.
The payload capture needs the track as well: [send the list right before the script](085-record-webhook-payloads.md#run-the-script).

## The order of a second recording

The reports count the listeners that have finished, and the history script gives them the visits of the four user agents and the check of the HLS playlist, which the station counts as a listener of the HLS stream.
Of these the curl visit and the check are `non_browser`, and the phone visit is `mobile`.
The committed fixtures count the visits of every history run of the last 14 days.
Record the reports first, right after the history script.
The recorder stops the backend of station 1, which ends the listeners that stay connected, so a later recording of the same history counts them as well and shows more rows.
The reports count one listener per address and user agent, so the finished curl listener of the payload script, which has the user agent of the curl listener of the history, adds no row.
