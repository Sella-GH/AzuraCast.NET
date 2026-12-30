---
title: Station reports
type: guide
summary: Read the song history, the listeners of now or of a period, the overview charts, the song requests and the SoundExchange report of a station.
audience: [agent, human]
covers: [src/AzuraCast.NET/Stations/Reports/IAzuraCastStationReportsApi.cs, src/AzuraCast.NET/Stations/Reports/AzuraCastStationReports*Query.cs]
last_reviewed: 2026-12-30
status: current
---

# Station reports

`client.Station(...).Reports` tells you what a station played and who listened.
All reports need an API key with the station permission `view station reports`.

## Song history

This lists what the station played during the last day, with the listeners at the start of each song:

```csharp
using AzuraCast.Api.Stations.Reports;

AzuraCastStationReportsListHistoryQuery lastDay = new() { Start = DateTimeOffset.UtcNow.AddDays(-1) };

foreach (AzuraCastDetailedSongHistory row in await client.Station(1).Reports.ListHistoryAsync(lastDay, cancellationToken))
{
    Console.WriteLine($"{row.PlayedAt:g} {row.Song.Text}: {row.ListenersStart} listener(s)");
}
```

A longer period is better read [page by page](lists-and-filters.md#read-page-by-page), with `ListHistoryPageAsync`.

## Listeners

Without a query you get everyone who listens now:

```csharp
using AzuraCast.Api.Stations.Reports;

IReadOnlyList<AzuraCastListener> now = await client.Station(1).Reports.ListListenersAsync(cancellationToken: cancellationToken);
```

With a `Start` you get the visits of a period:

```csharp
using AzuraCast.Api.Stations.Reports;

DateTimeOffset end = DateTimeOffset.UtcNow;
AzuraCastStationReportsListListenersQuery lastWeek = new() { Start = end.AddDays(-7), End = end, Unique = false };
IReadOnlyList<AzuraCastListener> visits = await client.Station(1).Reports.ListListenersAsync(lastWeek, cancellationToken);
```

`Unique = false` gives one row for each visit.
Without it, all visits of the same listener become one row, from the first start to the last end.
The rows hold IP addresses, so treat them as personal data.

## Charts and rankings

These methods prepare the numbers of a period for you:

| Method | What you get |
|---|---|
| `GetChartsAsync` | The listeners by day, by day of the week and by hour |
| `GetBestAndWorstAsync` | The songs that won and lost the most listeners, and the most played ones |
| `GetByCountryAsync`, `GetByBrowserAsync`, `GetByClientAsync`, `GetByStreamAsync` | The listeners in groups |
| `GetByListeningTimeAsync` | How long the listeners stayed |

They all take the same query, and cover the last two weeks without one:

```csharp
using AzuraCast.Api.Stations.Reports;

DateTimeOffset end = DateTimeOffset.UtcNow;
AzuraCastStationReportsOverviewQuery month = new() { Start = end.AddDays(-30), End = end };

AzuraCastStationReportByCountry countries = await client.Station(1).Reports.GetByCountryAsync(month, cancellationToken);
foreach (AzuraCastStationReportCountryRow row in countries.All)
{
    Console.WriteLine($"{row.Country}: {row.Listeners} listener(s)");
}
```

The charts can show the average or the number of unique listeners, which you choose with `Type`.
The numbers by hour go back 14 days.

> [!WARNING]
> Do not use the listening times of these reports, such as `ConnectedSeconds` and the result of `GetByListeningTimeAsync`, because they are higher than the real ones.
> Add up the `ConnectedTime` of `ListListenersAsync` instead.

## Song requests

`ListRequestsAsync` lists the requests that are still waiting, or the ones that were played:

```csharp
using AzuraCast.Api.Stations.Reports;

AzuraCastStationReportsListRequestsQuery played = new() { Type = AzuraCastStationReportSongRequestType.History };
IReadOnlyList<AzuraCastStationReportSongRequest> requests = await client.Station(1).Reports.ListRequestsAsync(played, cancellationToken);
```

The requests also need the permission `manage station broadcasting`.
`DeleteRequestAsync` removes one waiting request, and `ClearRequestsAsync` removes all of them.

## SoundExchange report

This report is a finished text, so you only save it:

```csharp
using AzuraCast.Api.Stations.Reports;

AzuraCastStationReportsSoundExchangeQuery november = new()
{
    StartDate = new DateOnly(2026, 11, 1),
    EndDate = new DateOnly(2026, 11, 30)
};

string report = await client.Station(1).Reports.GetSoundExchangeAsync(november, cancellationToken);
await File.WriteAllTextAsync("soundexchange.txt", report, cancellationToken);
```

With [`FetchIsrc`](xref:AzuraCast.Api.Stations.Reports.AzuraCastStationReportsSoundExchangeQuery.FetchIsrc) the server looks up missing ISRC codes, which can take minutes and needs higher timeouts.
