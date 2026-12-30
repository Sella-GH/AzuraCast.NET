---
title: Adapt to breaking changes
type: guide
summary: Find in one table which breaking changes lie between your version of the library and the new one, see how each one shows, and change your code for it.
audience: [agent, human]
covers: [CHANGELOG.md]
last_reviewed: 2026-12-30
status: current
---

# Adapt to breaking changes

A new version of the library can ask you to change your code.
Use this guide before you update, to find every breaking change between your version and the new one and to adapt to it.

## Before you start

- The version that your project uses now, such as the one in your project file.
- The version that you update to.
  Its first three numbers are the AzuraCast version that it covers, so they say nothing about breaking changes ([the version scheme](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/500-operations/025-releases.md#the-version-scheme)).

## Steps

### Find the changes that affect you

Read every row whose version is newer than yours, up to the one that you update to.
A version without a row has no breaking change.

| Version | Breaking change | Affects you when | How it shows |
|---|---|---|---|
| 0.24.4 | [A backup needs a storage location](#a-backup-needs-a-storage-location) | You start a backup without `StorageLocation`, or set it from a `long?` | The build fails |
| 0.24.4 | [Three station permissions have a new number](#three-station-permissions-have-a-new-number) | You store or send a permission as a number, or use an assembly that was built against an older version | **No error:** the number stands for another permission |
| 0.24.4 | [The token comes before the progress](#the-token-comes-before-the-progress) | You pass the progress of an upload by position, or implement one of the interfaces | The build fails |
| 0.24.4 | [Each class logs under its own category](#each-class-logs-under-its-own-category) | You compare a log category with `AzuraCast.Api` exactly | **No error:** the records no longer match |
| 0.24.4 | [The default limit of a webhook body is a property](#the-default-limit-of-a-webhook-body-is-a-property) | You use `DefaultMaxBytes` as a constant, or assign `ParseAsync` to a delegate | The build fails |
| 0.24.3.2 | [The public area has a new name](#the-public-area-has-a-new-name) | You use `client.Public` or its namespace | The build fails |

A change without an error needs a search in your code, because neither the build nor an exception points to it.

### Build every assembly again

Build your application and every library of your own that uses AzuraCast.NET against the new version.
An assembly that was built against an older version looks for the old members, so it fails only at run time, for example with a `MissingMethodException`, where a build would have shown the error.

### Adapt to version 0.24.4

#### A backup needs a storage location

AzuraCast 0.24.4 refuses a backup over the API without a storage location.
`StorageLocation` of [`AzuraCastAdminBackupRunCreateRequest`](xref:AzuraCast.Api.Admin.Backups.AzuraCastAdminBackupRunCreateRequest) is therefore a required `long` and no longer a `long?`.

- Set it to the ID of a storage location of the type backup, which `client.Admin.StorageLocations.ListAsync` lists:

```csharp
using AzuraCast.Api.Admin.Backups;

long storageLocationId = 3;
AzuraCastAdminBackupRunCreateRequest request = new()
{
    StorageLocation = storageLocationId
};

await client.Admin.Backups.RunAsync(request, cancellationToken);
```

#### Three station permissions have a new number

The new permission `Sftp` stands before three members of [`AzuraCastStationPermission`](xref:AzuraCast.Api.Admin.Roles.AzuraCastStationPermission), in the order of AzuraCast, so their numbers are one higher:

| Number | Up to 0.24.3.2 | From 0.24.4 on |
|---|---|---|
| 11 | `Automation` | `Sftp` |
| 12 | `WebHooks` | `Automation` |
| 13 | `Podcasts` | `WebHooks` |
| 14 | None | `Podcasts` |

- Store a permission by its name and not by its number.
- Convert the numbers that you have stored, such as in a database, before the new version reads them.
- The JSON of the library holds the names, so it needs no change.

#### The token comes before the progress

Every method that sends a file and reports its progress now ends with `cancellationToken` and `progress`, in this order.
These methods changed:

| Area | Methods |
|---|---|
| `client.Admin` | `UploadCustomAssetAsync`, `UploadRsasAsync`, `UploadRsasLicenseAsync`, `UploadShoutcastAsync`, `UploadStereoToolAsync` |
| `client.Station(...)` | `UploadCustomAssetAsync`, `UploadFallbackAsync` |
| `client.Station(...).Broadcasting` | `ImportLiquidsoapConfigAsync`, `UploadStereoToolConfigAsync` |
| `client.Station(...).Media` | `ImportBulkAsync`, `PreviewBulkImportAsync`, `UploadArtAsync`, `UploadAsync` |
| `client.Station(...).MountPoints` | `UploadIntroAsync` |
| `client.Station(...).Podcasts` | `UploadArtAsync`, `UploadEpisodeArtAsync`, `UploadEpisodeMediaAsync` |
| `client.Station(...).Streamers` | `UploadArtAsync` |

- Name both arguments, because a named argument does not depend on the order:

```csharp
await using FileStream file = File.OpenRead("<path>/show.mp3");
Progress<long> progress = new(bytes => Console.WriteLine($"{bytes} bytes confirmed"));
await byName.Media.UploadAsync(file, "show.mp3", "Shows", cancellationToken: cancellationToken, progress: progress);
```

- Or put the token in front of the progress where you pass them by position, also where you pass `null` for no progress.
- Take the new order in a class of your own that implements one of these interfaces, such as a test double.
- A call that names both arguments, or passes neither, needs no change.

#### Each class logs under its own category

The category of a record is now the full name of the class that writes it, such as `AzuraCast.Api.Http.AzuraCastHttpSender`, and no longer `AzuraCast.Api` for all of them.

- Check for the prefix `AzuraCast.Api.` in a filter function, a logger provider of your own or a query on stored logs:

```csharp
using Microsoft.Extensions.Logging;

builder.Logging.AddFilter((category, level) =>
    category?.StartsWith("AzuraCast.Api.", StringComparison.Ordinal) != true || level >= LogLevel.Warning);
```

- A level in the configuration, such as `Logging:LogLevel:AzuraCast.Api`, needs no change, because it covers every category below it ([Log the calls](log-the-calls.md#set-the-level-of-the-category)).
- The IDs and the names of the events, the activity source and the meter stay as they are.

#### The default limit of a webhook body is a property

`DefaultMaxBytes` of [`AzuraCastWebhookPayload`](xref:AzuraCast.Api.Stations.Webhooks.AzuraCastWebhookPayload) is a property and no longer a constant.
`ParseAsync` takes `long? maxBytes = null`, where `null` stands for that limit.

- Use a value of your own, or read the property at run time, where C# asks for a constant: a `const`, the default value of a parameter, an attribute or a `case` label.
- Declare the limit as `long?` in a delegate that you assign `ParseAsync` to.
- A call of `ParseAsync`, with a limit or without one, needs no change.

### Adapt to version 0.24.3.2

#### The public area has a new name

`client.Public` is now `client.PublicApi`, and the namespace `AzuraCast.Api.Public` is now `AzuraCast.Api.PublicApi`, with `NowPlaying` and `Stations` below it.

- Replace both names in your code.
  The types and the methods keep their names:

```csharp
using AzuraCast.Api.PublicApi.NowPlaying;

AzuraCastNowPlaying current = await client.PublicApi.NowPlaying.GetAsync(1, cancellationToken);
```

## Check the result

Build your solution against the new version:

```bash
dotnet build
```

The build passes without an error of a changed member.
Then go through the rows that show no error once more, and search your code for the names in them.

## Related

- [The changelog](https://github.com/Sella-GH/AzuraCast.NET/blob/main/CHANGELOG.md) lists everything that is new, changed or fixed in each version.
- [Verify the package and read its SBOM](verify-the-package.md)
- [Troubleshoot the client](troubleshoot-the-client.md)
