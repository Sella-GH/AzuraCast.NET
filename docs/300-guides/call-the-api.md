---
title: Call the API
type: guide
summary: Find a method in the client, name a station, read public and station data, control the services, build public addresses and send a value that can have two types.
audience: [agent, human]
covers: [src/AzuraCast.NET/IAzuraCastClient.cs, src/AzuraCast.NET/AzuraCastStationRef.cs, src/AzuraCast.NET/Stations/IAzuraCastStation.cs, src/AzuraCast.NET/Stations/AzuraCastStationUrls.cs, src/AzuraCast.NET/Stations/Broadcasting/IAzuraCastStationBroadcastingApi.cs, src/AzuraCast.NET/Stations/Queue/IAzuraCastStationQueueApi.cs, src/AzuraCast.NET/PublicApi/**/I*Api.cs, src/AzuraCast.NET/Admin/AzuraCastInt64OrString.g.cs]
last_reviewed: 2026-12-30
status: current
---

# Call the API

Every operation of AzuraCast is a method of the client, and its name tells you what it does.
You find it in one of four areas:

| Area | What it holds |
|---|---|
| `client.PublicApi` | What everyone may see: stations, what they play, schedules and podcasts |
| `client.Station(...)` | One station: its queue, media, playlists, streamers, reports and more |
| `client.Account` | The user of your API key |
| `client.Admin` | The server: users, roles, stations, backups and settings |

Only the public area works without an [API key](create-and-store-an-api-key.md).
The [endpoint coverage](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/065-endpoint-coverage.md) lists every method with the operation of AzuraCast that it calls.

## Read public data

This lists the stations and shows what one of them plays:

```csharp
using AzuraCast.Api.PublicApi.NowPlaying;

IReadOnlyList<AzuraCastNowPlayingStation> stations = await client.PublicApi.Stations.ListAsync(cancellationToken);
AzuraCastNowPlaying current = await client.PublicApi.NowPlaying.GetAsync("<station short name>", cancellationToken);

Console.WriteLine($"{current.Station.Name} plays {current.NowPlaying?.Song.Text}");
```

`NowPlaying` is `null` while a station plays nothing.
To follow the songs as they change, read [Now playing](watch-now-playing.md).

## Work with a station

You can name a station by its ID or by its short name, whichever you have:

```csharp
using AzuraCast.Api.Stations;
using AzuraCast.Api.Stations.Queue;

IAzuraCastStation byId = client.Station(1);
IAzuraCastStation byName = client.Station("<station short name>");

foreach (AzuraCastStationQueueItem item in await byName.Queue.ListAsync(cancellationToken: cancellationToken))
{
    Console.WriteLine($"{item.PlayedAt:t} {item.Song.Text}");
}
```

`Station(...)` sends nothing, so you can call it as often as you like.

AzuraCast sends no ID for an entry of the queue.
When you want to delete one, take the ID from the end of its link:

```csharp
using System.Globalization;

using AzuraCast.Api.Stations.Queue;

IReadOnlyList<AzuraCastStationQueueItem> queue = await client.Station(1).Queue.ListAsync(cancellationToken: cancellationToken);

string self = queue[^1].Links["self"];
long id = long.Parse(self[(self.LastIndexOf('/') + 1)..], CultureInfo.InvariantCulture);
await client.Station(1).Queue.DeleteAsync(id, cancellationToken);
```

## Control the broadcast

`Broadcasting` starts, stops and restarts the services of a station.
A restart interrupts the broadcast, so restart only the part that needs it:

| Method | What it restarts |
|---|---|
| `RestartServicesAsync` | Everything |
| `RestartBackendAsync` | Liquidsoap, which mixes the audio |
| `RestartFrontendAsync` | Icecast or Shoutcast, which serves the listeners |

The call returns as soon as the server has answered.
Ask for the status when you need to know that the services run again:

```csharp
using AzuraCast.Api.Stations;

IAzuraCastStation station = client.Station(1);
await station.Broadcasting.RestartServicesAsync(cancellationToken);

AzuraCastStationServiceStatus status;
do
{
    await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
    status = await station.Broadcasting.GetServiceStatusAsync(cancellationToken);
}
while (!status.BackendRunning || !status.FrontendRunning);
```

## Build public addresses

[`AzuraCastStationUrls`](xref:AzuraCast.Api.Stations.AzuraCastStationUrls) builds the addresses that you give to your listeners, without a request:

```csharp
using AzuraCast.Api.Stations;
using AzuraCast.Api.Stations.MountPoints;

Uri server = new("https://<azuracast host>/");
IReadOnlyList<AzuraCastStationMount> mounts = await client.Station(1).MountPoints.ListAsync(cancellationToken: cancellationToken);

Uri stream = AzuraCastStationUrls.GetListenUri(server, "<station short name>", mounts[0]);
Uri hls = AzuraCastStationUrls.GetHlsMasterPlaylistUri(server, "<station short name>");
Uri player = AzuraCastStationUrls.GetPublicPlayerUri(server, "<station short name>");
```

## Send one of two types

A few properties take one of two types, such as a user by ID or by e-mail address.
They are C# unions, so what you write depends on your compiler:

# [C# 15](#tab/net11)

```csharp
using AzuraCast.Api.Admin;

AzuraCastAdminApiKeyCreateRequest byId = new() { User = 5 };
AzuraCastAdminApiKeyCreateRequest byEmail = new() { User = "<e-mail address>" };
```

# [C# 14](#tab/net10)

```csharp
using AzuraCast.Api.Admin;

AzuraCastAdminApiKeyCreateRequest byId = new() { User = new AzuraCastInt64OrString(5) };
AzuraCastAdminApiKeyCreateRequest byEmail = new() { User = new AzuraCastInt64OrString("<e-mail address>") };
```

---

The constructor works with both compilers.
To read such a value, look at its `Value`, for example with `is long id`.
