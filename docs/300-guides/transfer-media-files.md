---
title: Media files
type: guide
summary: Upload media files from a stream or as base64, download them by ID, unique ID or path, and show the progress of a transfer.
audience: [agent, human]
covers: [src/AzuraCast.NET/Stations/Media/IAzuraCastStationMediaApi.cs, src/AzuraCast.NET/AzuraCastClientOptions.cs, src/AzuraCast.NET/Http/AzuraCastDownload.cs, src/AzuraCast.NET/Http/MediaTypeMap.cs, src/AzuraCast.NET/Http/AzuraCastHttpSender.cs, src/AzuraCast.NET/Http/AzuraCastUpload*.cs]
last_reviewed: 2026-12-30
status: current
---

# Media files

`client.Station(...).Media` reads and changes the media library of a station.
All of its methods need the station permission `manage station media`.

## Upload a file

Open the file and pass the stream, with its name and the folder it goes to:

```csharp
await using FileStream file = File.OpenRead("<path>/song.mp3");
await client.Station(1).Media.UploadAsync(file, "song.mp3", "Jingles", cancellationToken: cancellationToken);
```

Leave the folder out to upload to the root of the library.
A large file goes to the server in chunks of 10 MiB, so its size does not matter for your memory.
If a proxy refuses that much, lower [`UploadChunkSize`](xref:AzuraCast.Api.AzuraCastClientOptions.UploadChunkSize).

The library takes the media type from the extension of the name.
You can set your own with the parameter `mediaType`.

## Upload a small file as base64

`CreateAsync` sends the whole file in one request and gives you the new media file back, so you know its ID at once:

```csharp
using AzuraCast.Api.Stations.Media;

AzuraCastStationMediaCreateRequest request = new()
{
    Path = "Jingles/jingle.mp3",
    File = Convert.ToBase64String(await File.ReadAllBytesAsync("<path>/jingle.mp3", cancellationToken))
};

AzuraCastStationMedia created = await client.Station(1).Media.CreateAsync(request, cancellationToken);
```

The file stays in memory, so use `UploadAsync` for anything but a small one.

## Download a file

A download gives you a stream that you copy to where you need it:

```csharp
using AzuraCast.Api.Http;

await using AzuraCastDownload download = await client.Station(1).Media.DownloadAsync(42, cancellationToken);
await using FileStream target = File.Create("<path>/song.mp3");
await download.Stream.CopyToAsync(target, cancellationToken);
```

Always dispose the [`AzuraCastDownload`](xref:AzuraCast.Api.Http.AzuraCastDownload), because it holds the connection.
It also tells you the `FileName`, the `ContentType` and the `ContentLength` when the server sends them.

You can name the file in three ways:

| Method | What it takes |
|---|---|
| `DownloadAsync` | The ID, such as `42` |
| `DownloadByUniqueIdAsync` | The unique ID, which is the `UniqueId` of a media file |
| `DownloadByPathAsync` | The path in the media library, such as `Jingles/song.mp3` |

## Show the upload progress

Pass an `IProgress<long>`, and you get the number of bytes that the server has confirmed after each chunk:

```csharp
await using FileStream file = File.OpenRead("<path>/show.mp3");
UploadProgress progress = new(file.Length);
await client.Station(1).Media.UploadAsync(file, "show.mp3", "Shows", cancellationToken: cancellationToken, progress: progress);

public sealed class UploadProgress(long size) : IProgress<long>
{
    public void Report(long value)
        => Console.WriteLine($"{value} of {size} bytes");
}
```

In an app with a user interface, the `Progress<T>` of .NET is simpler, because it calls you back on the thread that created it:

```csharp
await using FileStream file = File.OpenRead("<path>/show.mp3");
Progress<long> progress = new(value => Console.WriteLine($"{value} bytes"));
await client.Station(1).Media.UploadAsync(file, "show.mp3", cancellationToken: cancellationToken, progress: progress);
```

Do not use that one in a console app or a service, where the values can arrive out of order.
A file that fits into one chunk reports only once, at the end.
The upload has succeeded when the method returns, and not when the last value arrives.

## Show the download progress

You read the stream of a download yourself, so you can count the bytes as you go:

```csharp
using AzuraCast.Api.Http;

await using AzuraCastDownload download = await client.Station(1).Media.DownloadAsync(42, cancellationToken);
await using FileStream target = File.Create("<path>/song.mp3");

byte[] buffer = new byte[81920];
long received = 0;
int read;
while ((read = await download.Stream.ReadAsync(buffer, cancellationToken)) > 0)
{
    await target.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
    received += read;
    Console.WriteLine($"{received} of {download.ContentLength} bytes");
}
```

`ContentLength` is `null` when the server does not send the size.
