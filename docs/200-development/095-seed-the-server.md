---
title: Seed a local AzuraCast for the recording
type: guide
summary: Give the local AzuraCast the data that the committed fixtures show with the seed list and the history script, and reset the server when a run left a state that a recording must not see.
audience: [agent, human]
covers: [tests/AzuraCast.NET.Recorder/seed.json, tests/AzuraCast.NET.Recorder/bodies/seed-*.json, tests/AzuraCast.NET.Recorder/bodies/uploads/seed/**, scripts/Add-AzuraCastHistory.ps1, scripts/AzuraCastHistory.psm1, scripts/AzuraCastWebhooks.psm1, scripts/AzuraCastStation.psm1]
last_reviewed: 2026-12-25
status: current
---

# Seed a local AzuraCast for the recording

This guide gives a freshly installed local AzuraCast the data that the committed fixtures show, and it says how to reset the server.
It belongs to [Record test fixtures from a local AzuraCast](055-record-fixtures.md).

A fresh server answers with empty lists and no history, and a test cannot tell a list that the library reads wrongly from one that is empty.
The seed gives the server what the committed fixtures show, in three parts, in this order.
Only the seed list runs once per install.

## Before you start

- Install the server and load its test data, as [Install AzuraCast with Docker](055-record-fixtures.md#install-azuracast-with-docker) and [Load the test data](055-record-fixtures.md#load-the-test-data) of [Record test fixtures](055-record-fixtures.md) describe.
- Store the base URL and the key, as [Record test fixtures](055-record-fixtures.md#store-the-base-url-and-the-key) describes.

## Steps

### Run the seed list

The seed list [seed.json](../../tests/AzuraCast.NET.Recorder/seed.json) holds the calls of the API.
The recorder sends it with `--list`, and it writes no fixture, because every entry is a `setup` operation:

```bash
dotnet run --project tests/AzuraCast.NET.Recorder -c Release -- --list seed.json
```

It does the following:

- It enables streamers, on-demand media and requests on station 1, sets its AutoDJ queue length to four, restarts the station (the DJ port opens only after a restart, and without it the DJ sessions make no broadcast), uploads the default album art and creates a custom field, a role and two users.
- It uploads eight six-second tracks from [bodies/uploads/seed/](../../tests/AzuraCast.NET.Recorder/bodies/uploads/seed/) into three more playlists beside the default one, of which one is scheduled and one plays every fourth song, and it sets the custom field on two tracks.
- It creates two directories, a podcast, the DJ `probe_dj`, a DJ with a schedule for every day and a webhook that points at the name `azuracast.example`, which no server resolves.
- It creates six more stations, one of them a clone of another, so that the lists of stations and storage locations hold several rows, and a storage location, a backup location and a backup.
- It requests two songs.
- It creates an SFTP user of station 1.

`seed-request-second` waits 15 seconds before it is sent, because AzuraCast refuses a second request without a key from the same address within that time with 500.
The tracks were made with `ffmpeg -f lavfi -i sine=frequency=440:duration=6 -ac 1 -ar 22050 -c:a libmp3lame -b:a 32k` and the ID3 tags title, artist, album and genre.
Run the list on a server that holds only the test data of [Load the test data](055-record-fixtures.md#load-the-test-data), because it creates the same names again on a second run; after a [reset](#reset-the-server) the server is in that state again.
The seed also writes the custom top and bottom section of the Liquidsoap configuration of station 1 (`seed-liquidsoap-config`), which the fixture `station-1-broadcasting-liquidsoap-config` shows.

### Run the history script

The script [Add-AzuraCastHistory.ps1](../../scripts/Add-AzuraCastHistory.ps1) adds what only the container can do.
It needs now playing of station 1, which a server that has just been installed answers about 20 seconds after the load of the test data (measured on AzuraCast 0.24.3 on 2026-12-23).
Wait until this command shows 200:

```bash
curl -s -o /dev/null -w "%{http_code}\n" -A AzuraCast.NET http://127.0.0.1/api/nowplaying/1
```

The script refuses to start while now playing answers 404, because the station then sends the webhook nothing.
It needs the container of AzuraCast (`-Container`, `azuracast` by default) and the environment variables `AzuraCast__BaseUrl` and `AzuraCast__ApiKey`:

```bash
pwsh scripts/Add-AzuraCastHistory.ps1
```

With `-WhatIf` it names the container and changes nothing.

It does the following:

- It lets the webhook of the seed send one message, as [Let the seed webhook send](085-record-webhook-payloads.md#let-the-seed-webhook-send) describes.
- It gives `probe_dj` a new random password that only the run knows.
- It deletes the broadcasts that `probe_dj` made in an earlier run, so the station holds only the twelve of this run, which have [fixed IDs](075-fixture-fixed-ids.md).
- It switches `record_streams` of station 1 on and restarts the station, because the running station takes the setting over only then.
- It streams twelve DJ sessions of a tone from inside the container and collects the recording of each before the next one starts.
  AzuraCast [gives](https://github.com/AzuraCast/AzuraCast/blob/0.24.3/backend/src/Entity/Repository/StationStreamerBroadcastRepository.php) a recording to any broadcast without one that started within a minute of it, so sessions that are collected together get the recordings of their neighbours.
  The script stops with an error when a session makes no broadcast or no recording.
- It gives `record_streams` its earlier value back and restarts the station again, also when a session fails or you stop the script with Ctrl+C.
  A script whose process is killed cannot do that: the next run then warns that the setting is on, so switch it off and restart the station before a recording.
- It reloads the web server and waits until it serves the playlist of the HLS stream.
- It starts nine listeners: four user agents on the mount, each also as a visit of 20, 45 or 60 seconds that ends, so that the reports hold finished visits of different lengths, and one on the HLS stream.
  The listeners follow redirects, because Icecast-KH answers a Safari user agent, the phone's among them, with a redirect to the same mount, and a listener that stops there is never counted.
  Now playing looks at the listeners every 10 to 15 seconds, so a visit counts a few seconds longer than planned.
  The report by listening time then [subtracts](https://github.com/AzuraCast/AzuraCast/blob/0.24.3/backend/src/Controller/Api/Stations/Reports/Overview/ByListeningTime.php) the start of a visit from its end as numbers of the form `YYYYMMDDHHMMSS`, so each minute boundary that a visit crosses adds 40 seconds, and the boundary of an hour 4,040.
  The rows of that report therefore differ between runs.
- It waits until `-Minutes` (90 by default) have passed since the listeners started, which come after the DJ sessions because a restart of the station ends every connected listener.
- It stops with an error when the station counts no HLS listener then, because the report by stream would lack its row.
- It runs the synchronised tasks and the analytics task.

The history script streams a tone without titles.
The reports show only the listeners of the seed, none of them a real browser.

### Run the recorder

[Run the recorder](055-record-fixtures.md#run-the-recorder), which creates and deletes the rest itself, as [success answers](../400-reference/135-recorded-answers.md#success-answers) describes.
Every number that a test or a path names has a [fixed ID](075-fixture-fixed-ids.md), including the seeded streamers, the broadcast, the queue entry and the history row, so a recording on another server changes none of them.
The [webhook payloads](085-record-webhook-payloads.md) are captured with a script of their own, after the recording.

## Check the result

- The log of the seed list shows the status of every entry, so read it.
  An entry that the server refused is no failure of the run, unless the entry captures a value from that answer.
- The history script ends without an error.

The listeners stay connected for `-KeepMinutes` more (30 by default), because the listener list and the listener numbers of now playing are empty without them: record within that time.
In a [contributor box](105-contributor-box.md#when-the-box-runs), keep the box running from the start of the script to the end of the recording, because WSL stops it with its listeners when its last shell closes.
The reports count only the visits that have ended ([what a fixture needs](065-fixture-runs.md#what-a-fixture-needs-at-the-time-of-the-call)).

## The answers that stay empty

The passkeys of the account (`account-passkeys` and `account-passkeys-page`) stay empty, because only an authenticator can create one.
`station-1-reports-soundexchange` reports the previous calendar month by default, so a server whose history began this month gives only the header line, and the `-range` fixture holds the rows.
`station-1-reports-by-country` stays empty, because the listeners of the history connect from internal addresses, for which AzuraCast stores no country.

## Reset the server

The local AzuraCast exists only for the recording: it has no productive use, so a run may change it anywhere, and a reset restores it.
Reset it when a run left it in a state that a later recording must not see, such as a station that a run stopped, a setting that a run wrote or a seed that ran twice.

### Remove the containers and volumes

> [!WARNING]
> This deletes every volume of the installation for good, with its database, its station files and its backups.
> Run it only on the server that you installed for the recording.

In the folder of the installation (in the WSL distribution on Windows), remove the containers and every volume, which holds the database, the station files and the backups:

```bash
docker compose down -v
```

### Install again and load the test data

Install again and load the test data, as [Install AzuraCast with Docker](055-record-fixtures.md#install-azuracast-with-docker) and [Load the test data](055-record-fixtures.md#load-the-test-data) of [Record test fixtures](055-record-fixtures.md) describe.
Give the test data the same key as before, and the user secrets stay valid.

### Seed the server again

[Run the seed list](#run-the-seed-list), which may run again because the server is empty, and then [the history script](#run-the-history-script).

[Which run a fixture needs](065-fixture-runs.md#which-runs-a-situation-needs) says which of these runs a situation needs, so reset only when the state is wrong, not to refresh the history.

## Related

- [Record test fixtures from a local AzuraCast](055-record-fixtures.md) installs the server and runs the recorder.
- [Which run a fixture needs](065-fixture-runs.md) says what each run leaves on the server and for how long.
- [Capture the webhook payloads](085-record-webhook-payloads.md) runs after the recording.
