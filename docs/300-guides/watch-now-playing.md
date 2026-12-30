---
title: Now playing
type: guide
summary: Follow what the stations play with the live feed, ask for it once or at an interval, tune the reconnects and let a reverse proxy pass the feed through.
audience: [agent, human]
covers: [src/AzuraCast.NET/PublicApi/NowPlaying/**, samples/AzuraCast.NET.Samples.NowPlaying/**]
last_reviewed: 2026-12-30
status: current
---

# Now playing

There are three ways to learn what a station plays, and none of them needs an API key.
The live feed tells you about every change, a single call tells you about this moment, and a [webhook](receive-webhooks.md) calls your own web application.

## Follow the live feed

`WatchAsync` keeps a connection open and gives you an update whenever something changes:

```csharp
using AzuraCast.Api.PublicApi.NowPlaying;

await foreach (AzuraCastNowPlayingUpdate update in client.PublicApi.NowPlaying.WatchAsync(["main", 2], cancellationToken))
{
    Console.WriteLine($"{update.NowPlaying.Station.Name}: {update.NowPlaying.NowPlaying?.Song.Text}");
}
```

Name the stations by ID or short name, and one connection carries them all.
The first update of each station is its current state, and after that one arrives about every 10 to 15 seconds.
`update.Triggers` tells you what happened, such as `song_changed` or `live_connect`, and is empty for a routine update.

The loop runs until you cancel the token.
In a `BackgroundService`, pass the `stoppingToken` and the watch ends with your host.

## Ask once

When you only need to know what plays now, for example for a page that somebody opens, make a normal call:

```csharp
using AzuraCast.Api.PublicApi.NowPlaying;

AzuraCastNowPlaying one = await client.PublicApi.NowPlaying.GetAsync("main", cancellationToken);
IReadOnlyList<AzuraCastNowPlaying> all = await client.PublicApi.NowPlaying.ListAsync(cancellationToken);
```

`ListAsync` returns every public station in one call.

## Poll at an interval

If the live feed cannot reach you, for example because of a proxy that you cannot change, repeat that call:

```csharp
using AzuraCast.Api.PublicApi.NowPlaying;

using PeriodicTimer timer = new(TimeSpan.FromSeconds(15));
do
{
    AzuraCastNowPlaying current = await client.PublicApi.NowPlaying.GetAsync("main", cancellationToken);
    Console.WriteLine(current.NowPlaying?.Song.Text);
}
while (await timer.WaitForNextTickAsync(cancellationToken));
```

AzuraCast refreshes the data about every 10 seconds, so a shorter interval gains nothing.

## Tune the reconnects

A connection that drops comes back by itself, with a longer wait after each failure.
Pass [`AzuraCastNowPlayingWatchOptions`](xref:AzuraCast.Api.PublicApi.NowPlaying.AzuraCastNowPlayingWatchOptions) to change how patient the watch is:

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
    Console.WriteLine(update.NowPlaying.NowPlaying?.Song.Text);
}
```

When the attempts are used up, the loop ends with the exception of the last failure.
A station that does not exist ends it at once, and so does a server that tells the client to stay away.

## Set up a reverse proxy

A proxy that buffers the answers holds the feed back, and your loop then waits although the station plays.
If your own nginx stands in front of AzuraCast, give the feed a location of its own:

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

Add the `Host` and `X-Forwarded-*` headers that your other locations set.

## Run the sample

The [sample project](https://github.com/Sella-GH/AzuraCast.NET/tree/main/samples/AzuraCast.NET.Samples.NowPlaying) runs the live feed as a `BackgroundService` and prints each update.
Clone the repository, store your address and your stations, and start it:

```bash
dotnet user-secrets set "AzuraCast:BaseAddress" "https://<azuracast host>" --project samples/AzuraCast.NET.Samples.NowPlaying
dotnet user-secrets set "Watch:Stations" "<station>,<station>" --project samples/AzuraCast.NET.Samples.NowPlaying
dotnet run --project samples/AzuraCast.NET.Samples.NowPlaying -c Release
```

The environment variables `AzuraCast__BaseAddress` and `Watch__Stations` work as well.
Stop it with Ctrl+C.
