---
title: Watch now playing
type: guide
summary: Follow what stations play as the server pushes it with WatchAsync, set the reverse proxy so the live feed is not buffered, tune the reconnects and fall back to polling.
audience: [agent, human]
covers: [src/AzuraCast.NET/PublicApi/NowPlaying/**, samples/AzuraCast.NET.Samples.NowPlaying/**, tests/AzuraCast.NET.Tests/PublicApi/NowPlaying/**]
last_reviewed: 2026-12-24
status: current
---

# Watch now playing

AzuraCast pushes what every station plays over a live feed, about every 10 to 15 seconds, so a consumer need not ask for it.
Use this guide to read that feed with `WatchAsync`, to make a reverse proxy pass it through and to poll instead where the feed is not available.

## Before you start

- A client of the library ([connect guide](connect-to-an-installation.md)); the feed needs no API key.
- The stations to watch, by their IDs or their short names.
- If a reverse proxy such as nginx stands in front of AzuraCast, access to its configuration; [the proxy step](#let-the-reverse-proxy-pass-the-feed-through) explains why.

## Steps

### Enumerate the updates

Enumerate the updates of the stations with `client.PublicApi.NowPlaying.WatchAsync`:

```csharp
using AzuraCast.Api;
using AzuraCast.Api.PublicApi.NowPlaying;

await foreach (AzuraCastNowPlayingUpdate update in client.PublicApi.NowPlaying.WatchAsync(["main", 2], cancellationToken))
{
    Console.WriteLine($"{update.NowPlaying.Station.Shortcode}: {update.NowPlaying.NowPlaying?.Song.Text} ({string.Join(", ", update.Triggers)})");
}
```

- One connection carries all stations, and the first update of each station is its current state.
- `Triggers` is empty for a routine update and names the webhook triggers (`song_changed`, `live_connect`, `station_offline` and so on) otherwise.
- A station is read once through the API before the stream opens, so a station that does not exist fails at once with an [`AzuraCastNotFoundException`](xref:AzuraCast.Api.Errors.AzuraCastNotFoundException) instead of staying silent.
- An update that repeats the last one of its station, as the replay after a reconnect does, is not passed on.
- Cancelling the token ends the enumeration with an `OperationCanceledException`, which a `BackgroundService` treats as a normal stop.

### Run the sample

The project [AzuraCast.NET.Samples.NowPlaying](https://github.com/Sella-GH/AzuraCast.NET/tree/main/samples/AzuraCast.NET.Samples.NowPlaying) runs the code above as a `BackgroundService` that logs one line per update until you press Ctrl+C.
It reads the `AzuraCast` section for the client and `Watch:Stations` for the stations, IDs or short names separated by commas.
The feed needs no API key.
Store the settings in its user secrets, which live in your user profile, outside the repository, and run it:

```bash
dotnet user-secrets set "AzuraCast:BaseAddress" "https://<azuracast host>" --project samples/AzuraCast.NET.Samples.NowPlaying
dotnet user-secrets set "Watch:Stations" "<station>,<station>" --project samples/AzuraCast.NET.Samples.NowPlaying
dotnet run --project samples/AzuraCast.NET.Samples.NowPlaying -c Release
```

As an alternative, set the environment variables `AzuraCast__BaseAddress` and `Watch__Stations`.
An `http://` base address also needs `AzuraCast:AllowInsecureHttp` set to `true` ([options](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/085-options.md)).
A station list that is missing, empty or holds an entry such as `0` stops the host at its start with a message that names the setting, and a failed watch ends with the exit code 1.

### Let the reverse proxy pass the feed through

A proxy that buffers or compresses the stream, or that talks HTTP/1.0 to AzuraCast, holds the events back, so the feed stays silent although the server sends it.
In the nginx that serves AzuraCast, give `/api/live/` its own location:

```nginx
location /api/live/ {
    proxy_pass http://<azuracast web container>;
    proxy_http_version 1.1;
    proxy_buffering off;
    proxy_cache off;
    gzip off;
    proxy_read_timeout 1h;
}
```

- `proxy_http_version 1.1` lets nginx stream a chunked body to the container.
- `proxy_buffering off`, `proxy_cache off` and `gzip off` stop nginx holding events back.
- A long `proxy_read_timeout` keeps nginx from closing a stream that is quiet between two pings.
- Pass the usual `Host` and `X-Forwarded-*` headers like the other locations of the proxy do.

### Tune the reconnects

Where the defaults do not fit, tune the reconnects with the overload that takes [`AzuraCastNowPlayingWatchOptions`](xref:AzuraCast.Api.PublicApi.NowPlaying.AzuraCastNowPlayingWatchOptions).

```csharp
using AzuraCast.Api.PublicApi.NowPlaying;

AzuraCastNowPlayingWatchOptions options = new()
{
    ConnectTimeout = TimeSpan.FromSeconds(15),
    MaxReconnectAttempts = 20,
    MaxReconnectDelay = TimeSpan.FromMinutes(2)
};

await foreach (AzuraCastNowPlayingUpdate update in client.PublicApi.NowPlaying.WatchAsync(["main"], options, cancellationToken))
{
    // Handle the update.
}
```

- Each option refuses a value outside its range where it is assigned, with an `ArgumentOutOfRangeException` that carries the option as `ParamName`: `ConnectTimeout` and `MaxReconnectDelay` from one second to one hour, `MaxReconnectAttempts` from 0 to 1000.
- A dropped connection, the end of the stream, a disconnect message of the server without a code or with a code from 3000 to 3499 or from 4000 to 4499 and a silence of more than three pings reconnect after about 1 second, which doubles with each drop in a row up to `MaxReconnectDelay`.
  Each wait is a random share between half and all of that delay, so many watches do not reconnect at the same moment.
  A rate limit (429) or a server error that names a `Retry-After` wait makes the watch wait at least that long, without the random share, and never longer than `MaxReconnectDelay`.
  The connection has no retry of its own, so only the watch reconnects, and `ConnectTimeout` bounds the wait for the headers of an attempt, and then the wait for its first message ([how it works](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/100-architecture/045-live-feed.md)).
- Each drop that leads to a reconnect is logged as event 1005 ([log events](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/105-log-events.md)).
  A trace shows each connection attempt as a span named `connectLiveNowPlaying` ([Trace and measure the calls](trace-and-measure-the-calls.md)).
  At `Debug` the stream shows its steps (events 2500 to 2505: connecting, connected, each publication, ping, dropped duplicate and the end), and at `Trace` every frame, masked unless `LogSensitiveData` is on.
- `MaxReconnectAttempts` counts the drops in a row; a connection that received a ping or an update after its connect reply resets it, while one that drops right after the reply counts as a drop, and the failure beyond the limit ends the enumeration with its exception.
  `0` never reconnects.
- Only transport, server (5xx) and rate-limit (429) failures reconnect; any other 4xx answer, a missing station or a message that does not fit the model ends the enumeration at once.
  The reconnects are for the stream only: a failed read of a station at the start ends the enumeration, after the retries of an ordinary call.
- A disconnect message with any other code ends the enumeration at once with an [`AzuraCastLiveDisconnectedException`](xref:AzuraCast.Api.Errors.AzuraCastLiveDisconnectedException), which holds the code and the reason, because Centrifugo tells a client to stop after such a code ([code list](https://centrifugal.dev/docs/server/codes)).
  It does not count against `MaxReconnectAttempts`, even with `0`, and the reason is text of the server, so treat it as untrusted.

### Poll where the feed is not available

Where the feed is not available, for example behind a proxy you cannot change, poll:

```csharp
using AzuraCast.Api.PublicApi.NowPlaying;

while (!cancellationToken.IsCancellationRequested)
{
    AzuraCastNowPlaying nowPlaying = await client.PublicApi.NowPlaying.GetAsync("main", cancellationToken);
    Console.WriteLine(nowPlaying.NowPlaying?.Song.Text);
    await Task.Delay(TimeSpan.FromSeconds(15), cancellationToken);
}
```

`ListAsync` returns every public station in one call.
AzuraCast refreshes the data about every 10 seconds, so polling more often gains nothing.

## Check the result

Run [the sample](#run-the-sample) or your code against the station and change the song, or wait for the next routine update.
An update arrives every 10 to 15 seconds.
When none arrives although the station plays, see [Troubleshoot the client](troubleshoot-the-client.md#the-live-feed-stays-silent).

The library tests replay a feed recorded on AzuraCast 0.24.3 and anonymised, and script the drops, the disconnect message and the silence with a fake clock ([how the feed is captured](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/200-development/125-capture-the-live-feed.md)):

```bash
dotnet test --project tests/AzuraCast.NET.Tests/AzuraCast.NET.Tests.csproj -c Release --filter "FullyQualifiedName~PublicNowPlayingWatch"
```

## Related

- [Troubleshoot the client](troubleshoot-the-client.md)
- [Receive AzuraCast webhooks](receive-webhooks.md) pushes the same object to an endpoint of yours.
