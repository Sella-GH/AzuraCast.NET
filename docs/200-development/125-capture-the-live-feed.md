---
title: Capture the live feed of now playing from a local AzuraCast
type: guide
summary: Play a track of 180 seconds on the local AzuraCast, read its live feed of now playing for a minute, anonymise the frames into the fixture of the feed tests and put the server back into its seed state.
audience: [agent, human]
covers: [tests/AzuraCast.NET.Recorder/**/livefeed-*.json, tests/AzuraCast.NET.Recorder/bodies/uploads/rw88-long.mp3, tests/AzuraCast.NET.Recorder/PayloadAnonymiser.cs, tests/AzuraCast.NET.Tests/Fixtures/public-nowplaying-live-station-1.json, tests/AzuraCast.NET.Tests/PublicApi/NowPlaying/PublicNowPlayingWatchTests.cs, tests/AzuraCast.NET.Tests/PublicApi/NowPlaying/PublicNowPlayingReconnectTests.cs, tests/AzuraCast.NET.Tests/PublicApi/NowPlaying/PublicNowPlayingTimeLimitTests.cs, tests/AzuraCast.NET.Tests/LiveFeedFrames.cs, tests/AzuraCast.NET.Tests/Logging/LoggingLiveEventTests.cs]
last_reviewed: 2026-12-24
status: current
---

# Capture the live feed of now playing from a local AzuraCast

This guide captures the live feed of now playing from a local AzuraCast into the fixture of the feed tests.
It belongs to [Record test fixtures from a local AzuraCast](055-record-fixtures.md).

The live feed is captured with a client that reads the stream for a fixed time, so the recorder only prepares the server.
The tests need publications with empty triggers and a different `elapsed` in each, but station 1 plays six-second tracks, so every publication of the seed carries the trigger `song_changed` and an `elapsed` of 0 to 2.
A track of 180 seconds gives the feed its usual rhythm of one publication every 10 to 15 seconds, so the capture happens during that track, on a server that is otherwise in the state of the seed.

## Before you start

- A server in the state of the seed, as [Seed a local AzuraCast for the recording](095-seed-the-server.md) gives it, with the recordings done.
- The base URL and the key in the user secrets of the recorder, as [Store the base URL and the key](055-record-fixtures.md#store-the-base-url-and-the-key) describes.
- After a recent capture, a track with another title and artist.
  AzuraCast does not repeat a title or an artist within the duplicate prevention time range of the station (`duplicate_prevention_time_range`).

## Steps

### Prepare the server

Send [livefeed-prepare.json](../../tests/AzuraCast.NET.Recorder/livefeed-prepare.json) with `--list`, as the [seed list](095-seed-the-server.md#run-the-seed-list) is sent:

```bash
dotnet run --project tests/AzuraCast.NET.Recorder -c Release -- --list livefeed-prepare.json
```

It uploads [rw88-long.mp3](../../tests/AzuraCast.NET.Recorder/bodies/uploads/rw88-long.mp3) (a 180-second tone at 8 kbps, 180 KB, made like the seed tracks with `-b:a 8k` and the ID3 tags title, artist, album and genre) and puts it into a playlist of its own with weight 25, which the AutoDJ then picks.
The list ends without a skip, because the track starts within seconds and a skip would end it.

### Wait for the track

Wait until now playing of station 1 shows the track:

```bash
curl -A AzuraCast.NET http://127.0.0.1/api/nowplaying/1
```

Then wait another 20 seconds, which is longer than the time between two publications, so that the last publication that the connect message repeats is no `song_changed`.

### Read the live feed

Read the feed for about 60 seconds without a key, and keep the lines that start with `data:` in a file outside the repository, because they hold the real host.
`<short name>` is the `station.shortcode` of the answer in [Wait for the track](#wait-for-the-track):

```bash
curl -sN -A AzuraCast.NET -H "Accept: text/event-stream" --max-time 60 -G --data-urlencode 'cf_connect={"subs":{"station:<short name>":{"recover":true}}}' http://127.0.0.1/api/live/nowplaying/sse | grep '^data:' > ../livefeed-lines.txt
```

### Keep and anonymise the frames

Keep the connect message, three consecutive publications and a ping in the order of the committed fixture: the connect message, two publications, the ping and the third publication, with the offsets in a row.
Write them to `../livefeed-frames/livefeed.json`: an empty line first, then each `data:` line followed by an empty line.
The recorder anonymises each `.json` file of that folder, so that the station is `Station 1` with the short name `station_1` and the host is `azuracast.example`.

```bash
dotnet run --project tests/AzuraCast.NET.Recorder -c Release -- --payloads ../livefeed-frames ../livefeed-anonymised
```

### Write the fixture

Replace the `body` line of [public-nowplaying-live-station-1.json](../../tests/AzuraCast.NET.Tests/Fixtures/public-nowplaying-live-station-1.json) with the `body` line of `../livefeed-anonymised/livefeed.json`.
The other lines of the committed fixture stay, because its path names `station_1` and its content type is `text/event-stream; charset=utf-8`.

### Put the server back

Send [livefeed-restore.json](../../tests/AzuraCast.NET.Recorder/livefeed-restore.json) with `--list`:

```bash
dotnet run --project tests/AzuraCast.NET.Recorder -c Release -- --list livefeed-restore.json
```

It deletes the playlist and the track and skips the song, so that the server is in the state of the seed again.
The playlist uses up an id and the track stays in the song history, so capture the feed after the recordings, whose fixtures would show both.

### Update the tests

The tests name the offsets, the `elapsed` values, the server times and the song of this capture, so a new capture changes them.
Change them in these files:

- [PublicNowPlayingWatchTests](../../tests/AzuraCast.NET.Tests/PublicApi/NowPlaying/PublicNowPlayingWatchTests.cs)
- [PublicNowPlayingReconnectTests](../../tests/AzuraCast.NET.Tests/PublicApi/NowPlaying/PublicNowPlayingReconnectTests.cs)
- [PublicNowPlayingTimeLimitTests](../../tests/AzuraCast.NET.Tests/PublicApi/NowPlaying/PublicNowPlayingTimeLimitTests.cs)
- [LiveFeedFrames](../../tests/AzuraCast.NET.Tests/LiveFeedFrames.cs)
- [LoggingLiveEventTests](../../tests/AzuraCast.NET.Tests/Logging/LoggingLiveEventTests.cs)

## Check the result

```bash
dotnet test --solution AzuraCast.NET.slnx -c Release
```

The tests pass, including [`FixtureLeakTests`](../../tests/AzuraCast.NET.Tests/FixtureLeakTests.cs), which reads the new fixture for a real host or address.

## Related

- [Recorded error and success answers](../400-reference/135-recorded-answers.md#success-answers) lists the success answers that no call of the recorder can cause, the live feed among them.
- [Seed a local AzuraCast for the recording](095-seed-the-server.md) gives the server the state that the capture starts from and ends in.
- [Now playing](../300-guides/watch-now-playing.md) is the guide of the feed that the tests replay.
