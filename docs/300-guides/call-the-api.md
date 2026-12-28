---
title: Call the API
type: guide
summary: Find a method in the client, make the common calls (stations, now playing, the queue, the reports, broadcasting, administration), build station addresses and fake an area in a test.
audience: [agent, human]
covers: [src/AzuraCast.NET/IAzuraCastClient.cs, src/AzuraCast.NET/AzuraCastPage*.cs, src/AzuraCast.NET/AzuraCastStationRef.cs, src/AzuraCast.NET/AzuraCastClientOptions.cs, src/AzuraCast.NET/Stations/*.cs, src/AzuraCast.NET/Stations/Broadcasting/**, src/AzuraCast.NET/Stations/Queue/**, src/AzuraCast.NET/Stations/Reports/**, src/AzuraCast.NET/PublicApi/**, src/AzuraCast.NET/**/I*Api.cs, src/AzuraCast.NET/Admin/AzuraCastAdminListAuditLogQuery.cs, src/AzuraCast.NET/Stations/Media/AzuraCastStationMediaListEntriesQuery.cs]
last_reviewed: 2026-12-24
status: current
---

# Call the API

Every call of the AzuraCast API is a method of the client, with the typed models of the API as its arguments and results.
Use this guide to find a method, to make the calls that most applications need and to test code that makes them.

## Before you start

- A client ([Connect to an AzuraCast installation](connect-to-an-installation.md)), named `client` below, and a `cancellationToken`.
- An API key for every call except the public ones ([Create and store an API key](create-and-store-an-api-key.md)), whose user has the permission that the method names in its documentation.
- Some properties are C# 15 unions on both frameworks: the section [Frameworks](https://github.com/Sella-GH/AzuraCast.NET/blob/main/src/AzuraCast.NET/README.md#frameworks) of the package readme lists them.

## Steps

### Find the method

The shape of [`IAzuraCastClient`](xref:AzuraCast.Api.IAzuraCastClient) tells where a method is:

- `client.PublicApi` holds what needs no key: the stations, what they play now, their schedules, podcasts and art, and the status and the time of the server.
- `client.Account` holds the account of the key: the user, the API keys, the passkeys, the dashboard and the notifications.
- `client.Admin` holds the administration: users, roles, stations, storage locations, backups, settings and the logs of the server.
- `client.Station(...)` holds one station, with one property for each part of it: `Broadcasting`, `Queue`, `Media`, `Playlists`, `Podcasts`, `Streamers`, `MountPoints` and more.
- Every area is an interface, every method of an area returns a task, except `WatchAsync`, which returns an asynchronous stream, and the last argument of each is a `CancellationToken` that you may leave out.
- A list that the server pages also has a method that reads one page ([Read a large list page by page](#read-a-large-list-page-by-page)).
- A list that the server can search, sort or filter takes a query record ([Search, sort and filter a list](#search-sort-and-filter-a-list)).
- The [endpoint coverage](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/065-endpoint-coverage.md) lists each method of the public, account and administration scopes with the operation of AzuraCast that it calls, and links the pages that do the same for the station scope.

### Name a station

A station is named by its ID or its short name.
[`AzuraCastStationRef`](xref:AzuraCast.Api.AzuraCastStationRef) converts from a `long` and from a `string`, so both forms work wherever a station is asked for:

```csharp
using AzuraCast.Api;
using AzuraCast.Api.Stations;

IAzuraCastStation byId = client.Station(1);
IAzuraCastStation byName = client.Station("<station short name>");
```

An ID below one and a name that is empty or a dot segment (`.` or `..`) are refused at once with an `ArgumentOutOfRangeException` or an `ArgumentException`.
Every other numeric ID, such as that of a media file or a playlist, is refused the same way at the `await`, before the request is sent.
`Station(...)` sends nothing and makes a cheap object, so call it where you need it.

### Read the public data

The public data of the stations needs no key:

```csharp
using AzuraCast.Api.PublicApi.NowPlaying;

IReadOnlyList<AzuraCastNowPlayingStation> stations = await client.PublicApi.Stations.ListAsync(cancellationToken);
AzuraCastNowPlaying nowPlaying = await client.PublicApi.NowPlaying.GetAsync("<station short name>", cancellationToken);

Console.WriteLine($"{nowPlaying.Station.Name} plays {nowPlaying.NowPlaying?.Song.Text} for {nowPlaying.Listeners.Current} listener(s).");
```

`NowPlaying` is `null` while the station plays nothing.
[Watch now playing](watch-now-playing.md) follows the same object as the server pushes it.

### Read the queue and the services

The queue and the services of a station need a key with the permission `manage station broadcasting`, and `view station management` for the status:

```csharp
using AzuraCast.Api.Stations;
using AzuraCast.Api.Stations.Queue;

IReadOnlyList<AzuraCastStationQueueItem> queue = await byName.Queue.ListAsync(cancellationToken: cancellationToken);
AzuraCastStationServiceStatus status = await byName.Broadcasting.GetServiceStatusAsync(cancellationToken);

foreach (AzuraCastStationQueueItem item in queue)
{
    Console.WriteLine($"{item.PlayedAt:t} {item.Song.Text} from {item.Playlist}");
}

Console.WriteLine($"{queue.Count} queued, backend running: {status.BackendRunning}, frontend running: {status.FrontendRunning}.");
```

- An [`AzuraCastStationQueueItem`](xref:AzuraCast.Api.Stations.Queue.AzuraCastStationQueueItem) holds the song, its playlist, when the AutoDJ cues it and when it is expected to play, whether it is a request, and whether it is sent to the AutoDJ and played.

AzuraCast sends no ID of a queue item, only the link to it, so the ID for `DeleteAsync` is the last segment of `Links["self"]`:

```csharp
using System.Globalization;

string self = queue[^1].Links["self"];
await byName.Queue.DeleteAsync(long.Parse(self[(self.LastIndexOf('/') + 1)..], CultureInfo.InvariantCulture), cancellationToken);
```

### Read a large list page by page

Where the server pages a list, the area has a second method beside the one for the whole list, named `List...PageAsync`.
It takes an [`AzuraCastPageRequest`](xref:AzuraCast.Api.AzuraCastPageRequest) with the number of the page, where the first is 1, and its size, and returns an [`AzuraCastPage<T>`](xref:AzuraCast.Api.AzuraCastPage%601) with the rows, the totals and the links of the server.
The [endpoint coverage](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/065-endpoint-coverage.md) and the pages of the station scope that it links name both methods of each such list.

Prefer the pages when a list can grow without limit, such as the song history, the media files or the audit log, and the whole list when it stays small.
On a local AzuraCast 0.24.2 (measured on 2026-12-23), the server took 8.6 to 9.7 s to send the first header of the whole song history of about 35,400 rows (19 MB), close to the default `AttemptTimeout` of 10 s.
A page of 1,000 rows took 0.25 to 0.4 s.
Reading all rows took 9 s in pages of 1,000 and 24 s in pages of 100, so prefer large pages when you need every row.

This loop reads the song history of the last 30 days, which needs the station permission `view station reports`:

```csharp
using AzuraCast.Api;
using AzuraCast.Api.Stations.Reports;

DateTimeOffset end = DateTimeOffset.UtcNow.AddMinutes(-1);
AzuraCastStationReportsListHistoryQuery range = new() { Start = end.AddDays(-30), End = end };

long number = 1;
AzuraCastPage<AzuraCastDetailedSongHistory> page;

do
{
    AzuraCastPageRequest request = new() { Number = number++, Size = 1000 };
    page = await byName.Reports.ListHistoryPageAsync(request, range, cancellationToken);

    foreach (AzuraCastDetailedSongHistory row in page.Rows)
    {
        Console.WriteLine($"{row.PlayedAt:g} {row.Song.Text}");
    }
}
while (page.Number < page.TotalPages);
```

- Stop at the `TotalPages` of the answer, and do not calculate the number of pages from the size that you asked for.
  The server gives a call without a key at most 25 rows per page, and the public lists (requestable songs, on-demand tracks, public podcasts and their episodes) never send the key.
- A page after the last one has no rows and is no error, and an empty list has a `TotalPages` of 1.
- A `Number` or a `Size` below 1 is an `ArgumentOutOfRangeException`.
- Rows can appear twice or be missed when the list changes between two calls, as the history of a playing station does.
  An `End` at least one minute in the past fixes the range of the history, because the server extends it to the last second of its minute: with such an end, the pages gave exactly the rows of the whole list.
- For the directory entries of the media library (`ListEntriesPageAsync`) and the queue of a playlist (`ListQueuePageAsync`), a page saves transfer but no work on the server.
  The server builds the whole list for each page, or takes the directory entries from its cache of five minutes.

### Search, sort and filter a list

A list that the server can search, sort or filter takes a query record, and its page method takes the same record.
Every property may be left out, except the directory of `ListEntriesAsync`, and the documentation of each property says what the server does without it.

This example reads the played song requests by title, which needs the station permissions `view station reports` and `manage station broadcasting`, and then a page of the audit log for a month that is long past, which needs a key with the permission `view system logs`:

```csharp
using AzuraCast.Api;
using AzuraCast.Api.Admin;
using AzuraCast.Api.Stations.Reports;

AzuraCastStationReportsListRequestsQuery played = new()
{
    Type = AzuraCastStationReportSongRequestType.History,
    SearchPhrase = "harbour",
    SortBy = AzuraCastSongSortField.Title,
    SortOrder = AzuraCastSortOrder.Ascending
};
IReadOnlyList<AzuraCastStationReportSongRequest> requests = await byName.Reports.ListRequestsAsync(played, cancellationToken);

AzuraCastAdminListAuditLogQuery october = new()
{
    Start = new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.Zero),
    End = new DateTimeOffset(2026, 10, 31, 23, 59, 59, TimeSpan.Zero),
    SearchPhrase = "playlist"
};
AzuraCastPageRequest firstPage = new() { Size = 100 };
AzuraCastPage<AzuraCastAuditLog> actions = await client.Admin.ListAuditLogPageAsync(firstPage, october, cancellationToken);

Console.WriteLine($"{requests.Count} played request(s), {actions.TotalCount} action(s) in October.");
```

- `SearchPhrase` finds the phrase anywhere in the fields that the property names, without regard to case.
  Except in the list of the dashboard stations, `%` stands for any text and `_` for any one character.
  The server trims the phrase, and one that is then empty or `0` does not narrow the list.
- `SortBy` offers the fields that the server sorts the list by, and the server reads `SortOrder` only together with it.
  A list with one such field has only `SortOrder`, and the library sends the field along.
- For the directory entries of the media library (`ListEntriesAsync`), `SortBy` is the property path of an entry as the API spells it, such as `size`, `media.title` or `media.custom_fields[mood]` for a custom field.
- Without a range, the audit log and the song history hold the last two weeks, and without a `Type` the song requests hold only those that are not played yet.
- An `End` without a `Start` is an `ArgumentException` before a request is sent, because the server would swap the end with the start of today and answer the entries after it.

### Read the listeners and the reports of a period

`ListListenersAsync` lists the listeners who are connected now, and with a `Start` every visit that overlaps the range.
The seven overview reports (the charts, the best and worst songs, and the listeners by browser, client, country, listening time and stream) cover the last two weeks, or the range of the query that all of them take.
All of them need the station permission `view station reports`.

This example reads each visit of the last seven days, the average listeners by day and the countries of the same period:

```csharp
using AzuraCast.Api.Stations.Reports;

DateTimeOffset now = DateTimeOffset.UtcNow;
AzuraCastStationReportsListListenersQuery lastWeek = new() { Start = now.AddDays(-7), End = now, Unique = false };
IReadOnlyList<AzuraCastListener> visits = await byName.Reports.ListListenersAsync(lastWeek, cancellationToken);

AzuraCastStationReportsOverviewQuery period = new()
{
    Start = now.AddDays(-7),
    End = now,
    Type = AzuraCastStationReportChartType.Average
};
AzuraCastStationReportCharts charts = await byName.Reports.GetChartsAsync(period, cancellationToken);
AzuraCastStationReportByCountry countries = await byName.Reports.GetByCountryAsync(period, cancellationToken);

foreach (AzuraCastStationReportPoint day in charts.Daily.Metrics[0].Data)
{
    Console.WriteLine($"{DateTimeOffset.FromUnixTimeMilliseconds(day.X):d}: {day.Y} listener(s) on average");
}

Console.WriteLine($"{visits.Count} visit(s) from {countries.All.Count} country(ies).");
```

- Without `Unique = false`, the visits of one listener are one row, from the start of the first visit to the end of the last.
- A visit that began before the range or ended after it shows only its part inside the range.
  A listener who is still connected counts as connected until the `End`, so do not set an `End` in the future.
- Only the charts read `Type`, and the other six reports ignore it.
- On a station outside UTC, the charts are shifted by the offset of its time zone, because the server reads the local time of the station as if it were UTC when it picks the days and the hours.
- The server keeps the numbers by hour for 14 days, so the charts by hour are zero for an older range, while the charts by day are filled.
- The connected seconds of the overview reports are too high on AzuraCast 0.24.3, which adds 40 seconds for each minute boundary that a visit crosses, 4,040 for the boundary of an hour and 764,040 for midnight.
  The times of `ListListenersAsync` are right.
- An `End` without a `Start` is an `ArgumentException` here too.

### Start, stop or restart the services

`RestartServicesAsync` restarts all services of a station.

It interrupts the broadcast.
Restart only the part that needs it, with `RestartBackendAsync` for Liquidsoap or `RestartFrontendAsync` for Icecast or Shoutcast.

`StartBackendAsync`, `StopBackendAsync` and `RestartBackendAsync` act on Liquidsoap, and the same three with `Frontend` act on Icecast or Shoutcast.
This example restarts everything and waits until the services run:

```csharp
using AzuraCast.Api.Stations;

await byName.Broadcasting.RestartServicesAsync(cancellationToken);

for (int attempt = 0; attempt < 30; attempt++)
{
    AzuraCastStationServiceStatus current = await byName.Broadcasting.GetServiceStatusAsync(cancellationToken);

    if (current.BackendRunning && current.FrontendRunning)
    {
        break;
    }

    await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
}
```

The library does not wait for a long-running change.
The call returns when the server has answered it, so ask again, as the loop does, until the services run.

### Make an administration call

This call of the administration needs a key with the permission `administer all`:

```csharp
using AzuraCast.Api.Admin.Users;

IReadOnlyList<AzuraCastAdminUserWithDetails> users = await client.Admin.Users.ListAsync(cancellationToken: cancellationToken);
```

### Register a passkey

A passkey of the account takes two calls, and AzuraCast ties them together with a session of its server.
The library keeps no cookies, so the first call hands you the session and the second one takes it back.

`GetPasskeyRegistrationAsync` returns an [`AzuraCastPasskeyRegistration`](xref:AzuraCast.Api.Account.AzuraCastPasskeyRegistration) with `Options` for the authenticator and the `Session` that holds their challenge.
Send the options to the page or the app that asks the authenticator, and keep the session until its answer arrives.
The session is a plain string, so a web application can store it between two requests of its own.
This example starts a registration and finishes it with the two values of the answer:

```csharp
using AzuraCast.Api.Account;

public static class Passkeys
{
    public static async Task<AzuraCastPasskeyRegistration> StartAsync(IAzuraCastAccountApi account, CancellationToken cancellationToken)
        => await account.GetPasskeyRegistrationAsync(cancellationToken);

    public static async Task FinishAsync(IAzuraCastAccountApi account, string session, byte[] clientDataJson, byte[] attestationObject, CancellationToken cancellationToken)
    {
        AzuraCastAccountWebAuthnAttestationRequest answer = new()
        {
            ClientDataJSON = Convert.ToBase64String(clientDataJson),
            AttestationObject = Convert.ToBase64String(attestationObject)
        };
        AzuraCastAccountWebAuthnRegistrationUpdateRequest request = new() { Name = "My passkey", CreateResponse = answer };

        await account.RegisterPasskeyAsync(session, request, cancellationToken);
    }
}
```

- The binary values of the options, such as `challenge` and `user.id`, arrive as `=?BINARY?B?<base64>?=`.
  Decode the base64 between the markers into bytes before you pass the options to the authenticator.
- Send the two values of the answer as standard base64, as `Convert.ToBase64String` writes it.
- A passkey is bound to the host name of the AzuraCast server, so only a page on that host or a subdomain of it, or a native app that is linked to it, can create one.
- The session is a secret, so keep it out of your logs and store it for the user who started the registration alone.
  AzuraCast 0.24.3 keeps it for 12 hours by default.
- The library's `Trace` records carry the session while [`LogSensitiveData`](log-the-calls.md) is on, and mask it otherwise.
- A message handler that you add to the client sees the session in the `Set-Cookie` header of the answer, but never in a request.

### Build the public addresses of a station

The public addresses of a station are, for example, the stream that listeners tune in to and the public player.
[`AzuraCastStationUrls`](xref:AzuraCast.Api.Stations.AzuraCastStationUrls) takes the address that you connect through, so the result is right when the server knows itself by another address (`baseAddress` is the `Uri` of your connection):

```csharp
using AzuraCast.Api.Stations;
using AzuraCast.Api.Stations.MountPoints;

IReadOnlyList<AzuraCastStationMount> mounts = await byName.MountPoints.ListAsync(cancellationToken: cancellationToken);

Uri listen = AzuraCastStationUrls.GetListenUri(baseAddress, "<station short name>", mounts[0]);
Uri player = AzuraCastStationUrls.GetPublicPlayerUri(baseAddress, "<station short name>");
```

It sends no request and does not check that the address exists, and it needs the short name of the station.

### Test the code that calls the API

Test the code with a fake of the narrowest area it uses.
Each area is a public interface, so the code takes [`IAzuraCastStationQueueApi`](xref:AzuraCast.Api.Stations.Queue.IAzuraCastStationQueueApi) instead of the root, and the test implements only that:

```csharp
using AzuraCast.Api;
using AzuraCast.Api.Stations.Queue;

public sealed class QueueCounter(IAzuraCastStationQueueApi queue)
{
    public async Task<int> CountAsync(CancellationToken cancellationToken)
        => (await queue.ListAsync(cancellationToken: cancellationToken)).Count;
}

public sealed class FakeQueue : IAzuraCastStationQueueApi
{
    public Task<IReadOnlyList<AzuraCastStationQueueItem>> ListAsync(AzuraCastStationQueueListQuery? query = null, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<AzuraCastStationQueueItem>>([]);

    public Task<AzuraCastPage<AzuraCastStationQueueItem>> ListPageAsync(AzuraCastPageRequest page, AzuraCastStationQueueListQuery? query = null, CancellationToken cancellationToken = default)
        => throw new NotSupportedException();

    public Task DeleteAsync(long queueItemId, CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}
```

Pass `client.Station(1).Queue` to `QueueCounter` in production, and a `FakeQueue` in the test.

Every release can add methods to an area, also one for the same AzuraCast version, and a fake compiles again once it has them.
The [changelog](https://github.com/Sella-GH/AzuraCast.NET/blob/main/CHANGELOG.md) names each interface that gained one.

## Check the result

The calls of [Read the public data](#read-the-public-data) and [Read the queue and the services](#read-the-queue-and-the-services) print the song of a station, its queue and the state of its services.
A failure is an exception of the tree under [`AzuraCastException`](xref:AzuraCast.Api.Errors.AzuraCastException) ([Handle errors](handle-errors.md)), and [Troubleshoot the client](troubleshoot-the-client.md) names the causes and fixes.

## Related

- [Transfer media files](transfer-media-files.md)
- [Handle errors](handle-errors.md)
- [Troubleshoot the client](troubleshoot-the-client.md)
- [Watch now playing](watch-now-playing.md)
- [Receive AzuraCast webhooks](receive-webhooks.md)
- [Publish with native AOT and trimming](publish-with-native-aot.md)
- [Clients and connections](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/100-architecture/015-clients.md)
