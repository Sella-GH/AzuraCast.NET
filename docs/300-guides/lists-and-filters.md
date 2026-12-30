---
title: Lists and filters
type: guide
summary: Read a list whole or page by page, and let the server search, sort and filter it.
audience: [agent, human]
covers: [src/AzuraCast.NET/AzuraCastPage*.cs, src/AzuraCast.NET/AzuraCastSortOrder*.cs, src/AzuraCast.NET/**/AzuraCast*List*Query.cs]
last_reviewed: 2026-12-30
status: current
---

# Lists and filters

Every list has a method that returns all of its rows at once.
Many lists have a second one that returns a single page, and some can also be searched, sorted and filtered by the server.

## Read the whole list

This is the simplest way, and the right one for a list that stays small:

```csharp
using AzuraCast.Api.Stations.Playlists;

foreach (AzuraCastStationPlaylist playlist in await client.Station(1).Playlists.ListAsync(cancellationToken: cancellationToken))
{
    Console.WriteLine(playlist.Name);
}
```

## Read page by page

The song history, the media files and the audit log grow with time, and the whole list can then take longer than a timeout allows.
Read those with the method whose name ends in `PageAsync`:

```csharp
using AzuraCast.Api;
using AzuraCast.Api.Stations.Media;

long number = 1;
AzuraCastPage<AzuraCastStationMedia> page;
do
{
    AzuraCastPageRequest request = new() { Number = number++, Size = 500 };
    page = await client.Station(1).Media.ListPageAsync(request, cancellationToken: cancellationToken);

    foreach (AzuraCastStationMedia file in page.Rows)
    {
        Console.WriteLine($"{file.Artist} - {file.Title}");
    }
}
while (page.Number < page.TotalPages);
```

Always stop at `TotalPages`, because the server may give you smaller pages than you asked for.
Without an API key you get at most 25 rows per page.
When you need every row, large pages are faster than small ones.

A list can change while you read it, so a row can appear twice or be missing.
For the song history you avoid this with an `End` that is at least one minute in the past.

## Search and sort

Pass a query to let the server do the work:

```csharp
using AzuraCast.Api;
using AzuraCast.Api.Stations.Media;

AzuraCastStationMediaListQuery query = new()
{
    SearchPhrase = "harbour",
    SortBy = AzuraCastStationMediaSortField.Title,
    SortOrder = AzuraCastSortOrder.Descending
};

IReadOnlyList<AzuraCastStationMedia> files = await client.Station(1).Media.ListAsync(query, cancellationToken);
```

The search ignores upper and lower case and finds the phrase anywhere in the text.
In most lists, `%` stands for any text and `_` for a single character.
`SortOrder` works only together with `SortBy`, where the query has one.

## Filter by date

The histories and logs take a `Start` and an `End`, and a page takes the same query as the whole list:

```csharp
using AzuraCast.Api;
using AzuraCast.Api.Admin;

AzuraCastAdminListAuditLogQuery october = new()
{
    Start = new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.Zero),
    End = new DateTimeOffset(2026, 10, 31, 23, 59, 59, TimeSpan.Zero)
};

AzuraCastPageRequest first = new() { Size = 100 };
AzuraCastPage<AzuraCastAuditLog> actions = await client.Admin.ListAuditLogPageAsync(first, october, cancellationToken);
```

An `End` always needs a `Start`.
Without either, the server chooses the range, which is the last two weeks for the audit log and the song history.

The [endpoint coverage](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/065-endpoint-coverage.md) shows which lists have pages and which take a query.
