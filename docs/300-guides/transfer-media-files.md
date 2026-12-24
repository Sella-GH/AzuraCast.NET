---
title: Transfer media files
type: guide
summary: Upload and download the media files of a station, learn when a file goes to the server in chunks, and report the progress of an upload or a download.
audience: [agent, human]
covers: [src/AzuraCast.NET/Stations/Media/IAzuraCastStationMediaApi.cs, src/AzuraCast.NET/Stations/Playlists/IAzuraCastStationPlaylistsApi.cs, src/AzuraCast.NET/AzuraCastClientOptions.cs, src/AzuraCast.NET/Http/AzuraCastDownload.cs, src/AzuraCast.NET/Http/MediaTypeMap.cs, src/AzuraCast.NET/Http/AzuraCastHttpSender.cs, src/AzuraCast.NET/Http/AzuraCastUpload*.cs]
last_reviewed: 2026-12-24
status: current
---

# Transfer media files

Use this guide to upload and download the media files of a station and to report the progress of a transfer.

## Before you start

- A client ([Connect to an AzuraCast installation](connect-to-an-installation.md)), one of its stations as `byName`, an [`IAzuraCastStation`](xref:AzuraCast.Api.Stations.IAzuraCastStation) ([Name a station](call-the-api.md#name-a-station)), and a `cancellationToken`.
- An API key whose user has the permission `manage station media` ([Create and store an API key](create-and-store-an-api-key.md)).

## Steps

### Upload and download media

Uploading and downloading a media file of a station need the permission `manage station media`:

```csharp
using AzuraCast.Api.Http;
using AzuraCast.Api.Stations.Media;

await using FileStream file = File.OpenRead("<path>/song.mp3");
await byName.Media.UploadAsync(file, "song.mp3", "Jingles", "audio/mpeg", cancellationToken: cancellationToken);

IReadOnlyList<AzuraCastStationMedia> files = await byName.Media.ListAsync(cancellationToken: cancellationToken);
await using AzuraCastDownload download = await byName.Media.DownloadAsync(files[0].Id, cancellationToken);
await using FileStream target = File.Create(download.FileName ?? "download");
await download.Stream.CopyToAsync(target, cancellationToken);
```

- The upload never disposes your stream.
  A file of at most `UploadChunkSize` (10 MiB by default) from a stream that can seek goes in one streamed request.
  A larger file goes in several requests of one chunk each, and the library holds one chunk in memory for it, as it does for a stream that cannot seek.
- A chunk before the last is sent again after a failure that may pass, and the last request never is, because a repeated upload could repeat its effect.
- The third argument is the directory of the media library, and `null` is the root.
  The fourth, `mediaType`, is the media type of the file part, which every upload method takes.
  Without it, both frameworks send the type that `System.Net.Mime.MediaTypeMap` of .NET 11 gives the extension of the file name, or `application/octet-stream` for an extension it does not know, and a value that is not a media type is an `ArgumentException`.
- An [`AzuraCastDownload`](xref:AzuraCast.Api.Http.AzuraCastDownload) owns the response behind its stream, so dispose it.
  `ContentType`, `ContentLength` and `FileName` come from the headers, and `FileName` is `null` when the server sent none or an unsafe one.
- `TransferTimeout` (30 minutes by default) bounds the time until the headers of an upload or download arrive, retries included, and all chunks of an upload together.
  The read of the stream belongs to you, so pass the token to it as above ([options](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/085-options.md)).

### Report the progress of an upload

Every upload method except the two imports of a playlist takes an optional `progress` object before the token, which receives the number of bytes of the file that the server has confirmed:

```csharp
using AzuraCast.Api.Stations.Media;

await using FileStream file = File.OpenRead("<path>/show.mp3");
UploadProgress progress = new(file.Length);
await byName.Media.UploadAsync(file, "show.mp3", "Shows", progress: progress, cancellationToken: cancellationToken);
Console.WriteLine("The upload succeeded.");

public sealed class UploadProgress(long size) : IProgress<long>
{
    public void Report(long value)
        => Console.WriteLine($"{value} of {size} bytes confirmed");
}
```

- A value comes after each chunk, and the last one, the size of the sent file, after the upload has succeeded.
  A file of at most `UploadChunkSize` therefore reports once, at the end.
  A smaller `UploadChunkSize` gives more steps at the cost of more requests.
- Only the return of the method means success, because a call that fails may have reported values before.
  The import of a media CSV also returns when single rows failed, so read its `ImportResults`.
- The upload waits while `Report` runs, so keep it quick: its time counts against `TransferTimeout` while chunks are still to be sent.
  An exception that it throws does not affect the upload, and the library logs the warning 1008.
- `Progress<T>` in a console app or a service, which has no synchronisation context, hands each value to the thread pool, so your handler can get them out of order.
  Keep the highest value there, or implement `IProgress<long>` as above.
  An exception in a handler of `Progress<T>` is raised outside the upload, where the library cannot catch it.

### Count the bytes of a download

A download has no `progress` parameter, because the method returns before you read the stream.
Count the bytes in your own copy loop, and take the total from `ContentLength`, which is `null` when the server sent none:

```csharp
using AzuraCast.Api.Http;

await using AzuraCastDownload download = await byName.Media.DownloadAsync(1, cancellationToken);
await using FileStream target = File.Create("<path>/song.mp3");
byte[] buffer = new byte[81920];
long received = 0;
int read;
while ((read = await download.Stream.ReadAsync(buffer, cancellationToken)) > 0)
{
    await target.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
    received += read;
    Console.WriteLine($"{received} of {download.ContentLength?.ToString() ?? "an unknown number of"} bytes received");
}
```

## Check the result

After the first example, the media library of the station holds `song.mp3` in the directory `Jingles`.
A failure is an exception of the tree under [`AzuraCastException`](xref:AzuraCast.Api.Errors.AzuraCastException) ([Handle errors](handle-errors.md)), and [Troubleshoot the client](troubleshoot-the-client.md) names the causes and fixes.

## Related

- [Call the API](call-the-api.md)
- [Handle errors](handle-errors.md)
- [Troubleshoot the client](troubleshoot-the-client.md)
- [Uploads](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/100-architecture/035-uploads.md)
- [Options](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/085-options.md)
