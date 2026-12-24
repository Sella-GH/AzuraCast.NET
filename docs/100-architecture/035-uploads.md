---
title: Uploads
type: architecture
summary: How a file of an upload reaches the server, as one streamed request or in chunks of the Flow protocol, with the retries, the time budget and the errors of each way.
audience: [agent, human]
covers: [src/AzuraCast.NET/Http/AzuraCastRequestBuilder.cs, src/AzuraCast.NET/Http/AzuraCastHttpSender.cs, src/AzuraCast.NET/Http/AzuraCastUpload*.cs, src/AzuraCast.NET/Http/AzuraCast*Content.cs, src/AzuraCast.NET/Http/MediaTypeMap.cs, src/AzuraCast.NET/Http/AzuraCastRequestOptions.cs, src/AzuraCast.NET/Stations/Media/AzuraCastStationMediaApi.cs, src/AzuraCast.NET/Stations/Playlists/AzuraCastStationPlaylistsApi.cs]
last_reviewed: 2026-12-24
status: current
---

# Uploads

This page explains how the file of an upload reaches the server: as one streamed request, or in chunks when it is larger than one chunk.
The path of the request through the pipeline is in [The request pipeline](025-request-pipeline.md), and an upload goes through the [transfer pipeline](065-handler-chain.md#the-transfer-pipeline).

## Parts

- [AzuraCastRequestBuilder.cs](../../src/AzuraCast.NET/Http/AzuraCastRequestBuilder.cs) builds the multipart body, with `WithFile` for a file that always goes in one request and `WithChunkedFile` for one that may go in chunks.
- [AzuraCastHttpSender.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpSender.cs) decides how a file goes out and sends one request after the other.
- [AzuraCastUploadChunkReader.cs](../../src/AzuraCast.NET/Http/AzuraCastUploadChunkReader.cs) reads the stream as chunks, and [AzuraCastUploadChunk.cs](../../src/AzuraCast.NET/Http/AzuraCastUploadChunk.cs) describes one.
- [AzuraCastUploadContent.cs](../../src/AzuraCast.NET/Http/AzuraCastUploadContent.cs) is the file part that streams the caller's stream, and [AzuraCastBufferedContent.cs](../../src/AzuraCast.NET/Http/AzuraCastBufferedContent.cs) the one that sends bytes from memory.
  Both derive from [AzuraCastFileContent.cs](../../src/AzuraCast.NET/Http/AzuraCastFileContent.cs).
- [AzuraCastUploadProgress.cs](../../src/AzuraCast.NET/Http/AzuraCastUploadProgress.cs) reports the progress of an upload to the object of the caller.

## How they work together

### The multipart body

A description with a multipart body gets one part for each file and text call of the builder, and the sender sends it through the transfer twin of the client.
A stream that goes out as it is copies from its current position to the request without buffering, reports its length when the stream can seek, and is never disposed, because it stays the caller's.
The file name goes into the `Content-Disposition` header of the part in plain UTF-8, with a backslash before a quotation mark or a backslash and `%0D` and `%0A` for a line break.
The builder does not use the encoded form that `MultipartFormDataContent` writes for a name outside ASCII, because AzuraCast stores the encoded text as the name.
The media type of a file is the `mediaType` parameter of the upload method.
When the caller passes none, the builder asks `System.Net.Mime.MediaTypeMap` for the type of the file name, and the content is `application/octet-stream` when the map knows none.
net10.0 has no `MediaTypeMap`, so there the builder calls the copy of its table in [MediaTypeMap.cs](../../src/AzuraCast.NET/Http/MediaTypeMap.cs), which a net11.0 test compares with the framework's.

### Which uploads go in chunks

Every upload of the client uses `WithChunkedFile` except the two imports of a playlist, the playlist file and the configuration, because the server reads no chunk fields there.
The size of a chunk is the option `UploadChunkSize` ([options](../400-reference/085-options.md)), which the sender reads once for each upload.

| The stream | What goes out |
|---|---|
| It can seek, and its rest is at most one chunk | One streamed request without chunk fields |
| Any other stream whose rest fits into one chunk | One request from memory without chunk fields |
| Its rest is larger than one chunk | One request for each chunk, from memory |

The reader holds one buffer for each upload, of the chunk size and two bytes of look-ahead, so it finds the last chunk of a stream without a known length.
The buffer is not rented from a pool, because `HttpClient` may still read a request body after its send has ended.
A chunk has the full size, except the last one and one that is followed by a single byte, which is one byte shorter.
The last chunk therefore never holds one byte alone, because AzuraCast 0.24.3 refuses a chunk that PHP calls empty, which the single byte `0` is.

### The fields of a chunk

The server takes these text parts, in the Flow protocol, beside the file part and the other parts of the operation, which every chunk repeats:

| Field | Value |
|---|---|
| `flowChunkNumber` | The number of the chunk, from one |
| `flowTotalChunks` | The number of chunks on the last one, and the number of the chunk plus one before it |
| `flowIdentifier` | A random identifier of the upload, the same for all of its chunks |
| `flowCurrentChunkSize` | The size of the file part |
| `flowTotalSize` | The size of the file on the last chunk, and before it the bytes up to the end of this chunk |
| `flowFilename` | The name of the file |

The server stores a chunk under its identifier and number and answers 200 with an empty body.
It reads the total values only when the number equals the total, then builds the file and gives the normal answer of the operation.
When parts are missing it answers 204 without a body and creates no file, which the library reports as an [`AzuraCastResponseFormatException`](../../src/AzuraCast.NET/Errors/AzuraCastResponseFormatException.cs).

### Retries and errors

A chunk before the last is sent again like a safe request, because the server stores it under its number again: the sender marks it with the request option `IsRepeatable` of [AzuraCastRequestOptions.cs](../../src/AzuraCast.NET/Http/AzuraCastRequestOptions.cs).
The last chunk and every upload in one request are never sent again.
A chunk that fails throws the exception of a failed upload, and no later chunk goes out.
A caller's stream that fails while the sender reads it ends as an [`AzuraCastTransportException`](../../src/AzuraCast.NET/Errors/AzuraCastTransportException.cs), as it does while `HttpClient` sends it.

### Progress

Every upload that may go in chunks takes an optional `IProgress<long>`, and a value is the number of bytes of the file that the server has confirmed.

- After each chunk before the last that the server answers with success, the value is the number of bytes up to the end of that chunk.
- The last value is the size of the sent file, and it comes only when the method is about to return: after the answer was read, and never when the call throws.
  A file that goes in one request therefore reports once, and an empty one reports 0.
  The preview and the import of a media CSV return their answer without a check of its `success`, which AzuraCast 0.24.3 always sends as `true`, so a row that failed shows in the result and not in the progress.
- A stream that starts in the middle counts only its rest.
- A chunk that is sent again counts once, because the value follows the answer that the retries end with.
- The sender reports one value after the other, while the upload waits, so a slow object delays the next chunk and its time counts against `TransferTimeout`.
- An object that throws, a cancellation exception included, does not affect the upload, and later values are still reported.
  The library logs the warning 1008 once for each such upload.
- Without a progress object nothing changes, and no additional object is created.

### Time

`TransferTimeout` is one budget for a whole upload that the sender reads into memory: the reading of the stream, every chunk and every retry, until the headers of the last answer.
The sender measures it with a timer of its own, as for a download with redirects, and its expiry ends as a transport timeout.
The body of the last answer has `BodyTimeout`.

## Constraints

- The library holds one chunk in memory for each running upload of a file that is larger than a chunk or whose length is unknown.
- A chunk must stay below the largest request that the server and a proxy in front of it accept, which is 50 MB in a default AzuraCast and 1 MB in a default nginx.
- Every chunk is an ordinary request, so it has its own `Debug` and `Trace` records ([log events](../400-reference/105-log-events.md)).

## Related

- [The request pipeline](025-request-pipeline.md) for the path of a request and the timeouts.
- [The handler chain](065-handler-chain.md) for the transfer pipeline.
- [Transfer media files](../300-guides/transfer-media-files.md#upload-and-download-media) for the use of an upload.
- [Options](../400-reference/085-options.md) for `UploadChunkSize`.
