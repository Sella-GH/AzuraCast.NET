---
title: The request pipeline
type: architecture
summary: How a call travels from an area method through the request builder, sender and named clients to the answer, with timeouts, redirects, transfers and error mapping.
audience: [agent, human]
covers: [src/AzuraCast.NET/Http/**, src/AzuraCast.NET/Operations/**, src/AzuraCast.NET/Errors/**, src/AzuraCast.NET/AzuraCastClientOptions.cs, src/AzuraCast.NET/AzuraCastSharedClientOptions.cs, src/AzuraCast.NET/AzuraCastClientContext.cs, src/AzuraCast.NET/Telemetry/AzuraCastTelemetry.cs, src/AzuraCast.NET/Logging/AzuraCastLog.cs]
last_reviewed: 2026-12-24
status: current
---

# The request pipeline

This page explains how one call of the library reaches the server and how the answer comes back: which type does which step, which setting drives which wait, and where a failure turns into an exception.
Every area method of the client ([Clients and connections](015-clients.md)) runs through this pipeline, and the reasons for its shape are given with each part.

## Parts

- [Operations/](../../src/AzuraCast.NET/Operations/) holds the shared types of a request description: [AzuraCastRequestDescription.cs](../../src/AzuraCast.NET/Operations/AzuraCastRequestDescription.cs) (operation ID, method, path template, scope, whether the key is sent, parameters, kind of body, form parts, kind of answer).
  The typed form is [AzuraCastTypedRequestDescription.cs](../../src/AzuraCast.NET/Operations/AzuraCastTypedRequestDescription.cs), and it adds the `JsonTypeInfo<T>` of the body and the answer.
  The descriptions themselves are generated, one `internal static class` per area in `*Operations.g.cs`, and hold data only.
- [AzuraCastRequestBuilder.cs](../../src/AzuraCast.NET/Http/AzuraCastRequestBuilder.cs) turns a description and the typed values of an area method into an `HttpRequestMessage`.
- [AzuraCastHttpSender.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpSender.cs) sends it through a named client and turns the answer into a value or an exception.
- [AzuraCastHttpClientRegistration.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs) registers the named clients, their primary handler and their resilience pipelines.
  The names come from [AzuraCastHttpClientNames.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpClientNames.cs) and the per-origin pipeline key from [AzuraCastPipelineKeys.cs](../../src/AzuraCast.NET/Http/AzuraCastPipelineKeys.cs).
- [AzuraCastKeyHandlerFilter.cs](../../src/AzuraCast.NET/Http/AzuraCastKeyHandlerFilter.cs) appends [AzuraCastApiKeyHandler.cs](../../src/AzuraCast.NET/Http/AzuraCastApiKeyHandler.cs), [AzuraCastCookieHandler.cs](../../src/AzuraCast.NET/Http/AzuraCastCookieHandler.cs) and [AzuraCastTraceHandler.cs](../../src/AzuraCast.NET/Http/AzuraCastTraceHandler.cs) to every client of the library.
  [AzuraCastOrigin.cs](../../src/AzuraCast.NET/Http/AzuraCastOrigin.cs) is the one origin comparison that the key handler, the cookie handler and the redirect rule share.
- [AzuraCastDownload.cs](../../src/AzuraCast.NET/Http/AzuraCastDownload.cs) and [AzuraCastUploadContent.cs](../../src/AzuraCast.NET/Http/AzuraCastUploadContent.cs) carry binary answers and uploaded files ([Uploads](035-uploads.md)).
- [Errors/](../../src/AzuraCast.NET/Errors/) holds the exception tree and the code that fills it, and [AzuraCastLog.cs](../../src/AzuraCast.NET/Logging/AzuraCastLog.cs) holds the log events.
- [AzuraCastNowPlayingWatcher.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs) and [AzuraCastLiveStream.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastLiveStream.cs) are the live now-playing feed, the one call that does not end with an answer ([the live feed](045-live-feed.md)).

## How they work together

### The request builder

An area method checks its arguments and creates an `AzuraCastRequestBuilder<TBody, TResponse>` from the generated description, for example [`StationsQueueOperations.GetQueue`](../../src/AzuraCast.NET/Stations/Queue/StationsQueueOperations.g.cs) in [AzuraCastStationQueueApi.cs](../../src/AzuraCast.NET/Stations/Queue/AzuraCastStationQueueApi.cs).
It then calls `With`, `WithBody`, `WithFile`, `WithChunkedFile` or `WithText` on it.
A method that reads one page of a list calls `WithPage`, which sets `per_page` and `page` from an [AzuraCastPageRequest](../../src/AzuraCast.NET/AzuraCastPageRequest.cs).
A method of a list that sorts by one field alone calls `WithSortOrder`, which sends that field ([AzuraCastSortFields.cs](../../src/AzuraCast.NET/Http/AzuraCastSortFields.cs)) with the direction, because the server reads the direction only with a field.

- A value goes where the description puts the parameter of that name, so the method never says whether it is a path or a query value.
- Every path segment, query key and query value is escaped with `Uri.EscapeDataString`, and a path value that is empty or a dot segment is refused ([AzuraCastPathArgument.cs](../../src/AzuraCast.NET/Http/AzuraCastPathArgument.cs)).
- A whole number in the path is an ID, so `With` refuses one of zero or less with an `ArgumentOutOfRangeException` whose `ParamName` is the argument of the area method, which `[CallerArgumentExpression]` fills in, and no area method checks an ID itself.
  The connection is resolved only after the builder holds every value, so an ID of zero or less wins over a resolver that fails; a number in the query is sent as it is.
  Its exception comes at the `await` and not at the call, because one check in the builder covers every method.
  This departs from the rule for [an argument check](../000-handbook/250-csharp-async.md#waiting-for-a-task).
- A point in time is written as UTC in the ISO 8601 round-trip form with a trailing `Z` (`2026-12-21T10:00:00.0000000Z`), so the server reads the same instant whatever the caller's offset.
- A date without a time is written as `yyyy-MM-dd`.
- An enum is written as the API spells it, by the JSON context, so its `[JsonStringEnumMemberName]` is the one place that holds the text ([enums](055-serialisation.md#enums)).
- A parameter that the description types as text takes a value of any type, and any other parameter takes only its own type (a number parameter also takes an integer), so a wrong call fails with an `InvalidOperationException` that names the operation and the parameter.
- `Build(connection)` creates the absolute URL from the base address of the connection plus `api` and the path, the JSON or multipart content, the `Accept: application/json` header for a JSON or status answer, and the request options: the connection and whether the description sends the key ([AzuraCastRequestOptions.cs](../../src/AzuraCast.NET/Http/AzuraCastRequestOptions.cs)).
  The registration of a passkey adds its cookie as an option ([the cookie of one request](065-handler-chain.md#the-cookie-of-one-request)).
  The sender also sets whether `LogSensitiveData` is on, on every message, and marks the request of the live feed as the event stream.
- A JSON body is written with the `JsonTypeInfo<TBody>` of the description, so a request record writes only the properties that were set ([serialisation](055-serialisation.md#request-property-tracking)).

### The connection

The area method passes its station and the finished builder to the send method of [AzuraCastClientContext.cs](../../src/AzuraCast.NET/AzuraCastClientContext.cs) that has the name of the method of [the sender](#the-sender), or to `BuildUriAsync` for an address that is not sent.
That method resolves the connection, as [how an area method is built](015-clients.md#how-an-area-method-is-built) describes.
`SendCheckedAsync` sends a batch request with `SendAsync` and throws an `AzuraCastApiException` when the answer reports `success: false`, because only the context knows the connection whose host and API key it removes from the reasons of the server ([AzuraCastResultFailure.cs](../../src/AzuraCast.NET/Errors/AzuraCastResultFailure.cs)).
The send method hands these steps to [AzuraCastTelemetry.cs](../../src/AzuraCast.NET/Telemetry/AzuraCastTelemetry.cs) when someone listens, which wraps them in one span and one duration ([telemetry](../400-reference/115-telemetry.md)); `BuildUriAsync` sends nothing and is not measured.
Without a listener the send method calls them directly and not through a delegate, because on net11.0 a delegate that returns a task makes runtime async allocate one.

### The sender

The context passes the connection and the builder to one send method of [AzuraCastHttpSender.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpSender.cs).
The method must match the answer kind of the description, or the sender throws an `ArgumentException` before it sends anything.

| Method | Answer kind | What it returns |
|---|---|---|
| `SendAsync` | JSON | The value, read with the type information of the description |
| `SendStatusAsync` | status | An [AzuraCastStatus](../../src/AzuraCast.NET/AzuraCastStatus.g.cs), where `success: false` is an error |
| `SendTextAsync` | text | The body as a string |
| `SendNoContentAsync` | none | Nothing, and the body is never read |
| `SendDownloadAsync` | binary | An `AzuraCastDownload` as soon as the headers arrive |
| `SendEventStreamAsync` | not described | The event stream of the live feed, also an `AzuraCastDownload` |

All of them ask the factory for a named client, send with `HttpCompletionOption.ResponseHeadersRead`, check the status, and only then read the body.
The sender uses the transfer twin of the client when the description has a multipart body or a binary answer, and the event stream always uses it; every other call uses the client for ordinary calls.
A status that is not a success becomes an exception before the success path reads anything ([Error mapping](#error-mapping)).

### The named clients and their twins

The library registers its own named clients with `IHttpClientFactory` and touches no client of the host.
The names are fixed strings, never built from a URL ([AzuraCastHttpClientNames.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpClientNames.cs)):

| Client | Name | Base address |
|---|---|---|
| Shared, for connections made at run time | `AzuraCast.Api.Http` | none, because every request URL is absolute |
| One configured instance | `AzuraCast.Api.Http.Instance:<name>` | the instance's base address plus `api/` |
| The transfer twin of either | the name plus `:transfer` | the same as its client |

Both clients of a name are registered together by `AddAzuraCastHttpClient` and `AddAzuraCastInstanceHttpClient`, which the [service collection extensions](../../src/AzuraCast.NET/AzuraCastServiceCollectionExtensions.cs) call.
Both are configured alike: `HttpClient.Timeout` is infinite, because the resilience pipeline and the sender own the timeouts, the user agent is `AzuraCast.NET/<version>` with the version written at build time, and the logging handlers of the factory are removed, because their trace records carry every request header and their categories name the client.
A consumer's configuration of the library's clients reaches both clients of a name.
Run-time connections share one client, because the names of `IHttpClientFactory` clients are fixed at start and a client for every run-time server would grow without bound.
An instance has a client of its own so that its handlers, timeouts and circuit breaker never affect another server.
Each client selects its resilience pipeline by the origin of the request, with `SelectPipelineBy` and a key such as `origin-1`, so one server's circuit breaker never affects another server and the resilience logs never carry a host.
The map from origin to key has one entry for each origin and is never trimmed, which matches the growth of the pipelines that the resilience package keeps for each key.
[The handler chain](065-handler-chain.md) describes the handlers that a request passes, the resilience pipeline of each client and the primary handler.

### Timeouts

Four options of `AzuraCastClientOptions` bound a call, and each drives one stretch of it (a client of a connection or a resolver has only `BodyTimeout` and `TransferTimeout`, from `AzuraCastSharedClientOptions`); their defaults and ranges are in the [options reference](../400-reference/085-options.md).

| Option | Bounds | Applies to |
|---|---|---|
| `AttemptTimeout` | One attempt until the headers arrive | Ordinary calls |
| `TotalRequestTimeout` | All attempts and their waits until the headers arrive | Ordinary calls |
| `BodyTimeout` | The read of a body after its headers, as one budget and not for each chunk | The JSON, status and text answers, and the body of an error answer |
| `TransferTimeout` | The headers of an upload or download with its retries, of every chunk of an upload, and of a download with every redirect it follows | Uploads and downloads |

The reading of a download's stream belongs to the caller, so no timeout bounds it.
The live feed has its own `ConnectTimeout` ([The live now-playing feed](045-live-feed.md)).
The sender reads `BodyTimeout`, `TransferTimeout` and `UploadChunkSize` again for every call, so a changed value applies to the next call.
A timeout that expires becomes an [`AzuraCastTransportException`](../../src/AzuraCast.NET/Errors/AzuraCastTransportException.cs), except while the body of an error answer is read, which leaves the exception of its status.
The caller's own cancellation never becomes one.

### The limit of an answer

The sender asks for the headers only (`HttpCompletionOption.ResponseHeadersRead`), so `HttpClient` does not apply its `MaxResponseContentBufferSize` to a body.
The sender applies it instead: when the client has a limit below the default of `int.MaxValue`, it buffers the body with `LoadIntoBufferAsync` and that limit, within the body timeout, before anything reads it.
This covers text, JSON and status answers, the answers of uploads and error answers, and it counts the bytes after decompression.
A longer body of a success answer ends as an `AzuraCastTransportException` whose inner `HttpRequestException` has `HttpRequestError.ConfigurationLimitExceeded`, and a longer error answer keeps the exception of its status without a server message.
A download and the event stream of the live feed go to the caller and have no limit.
Without a limit nothing is buffered for it, so a JSON answer is read from the stream without a second copy of it.

The sender buffers, and does not count a stream, because `ReadFromJsonAsync` and `ReadAsStringAsync` then keep their handling of the charset.

### Redirects for downloads

The primary handler follows no redirect, because a redirect would send a request the library has not checked.
`SendDownloadAsync` follows one kind itself, because AzuraCast answers the art of a song, a station or a podcast with a redirect to the file.
A GET or HEAD download follows a redirect with status 301, 302, 303, 307 or 308 to an address on the origin of the connection, up to five times.
Every followed request carries no key and the same method.
A redirect to another origin (logged as event 1004, without the location), a redirect of another method, a redirect without a location and a sixth redirect are not followed, and the answer ends as an error of the tree.
Every error and every failure to get an answer names the request that the caller made, never a redirect of it.

### Downloads

`SendDownloadAsync` returns an `AzuraCastDownload` as soon as the headers of a successful answer arrive.
The download owns the stream and the `HttpResponseMessage` behind it, so the caller must dispose it: `Dispose` releases the response, and `DisposeAsync` also disposes the stream first.
It exposes the content type, the content length, and a file name from the `Content-Disposition` header that is reduced to the part after its last `/` or `\` and dropped when that part is empty, `.` or `..`, or holds a character that is invalid in a file name on Windows or Unix or a control character (U+0000 to U+001F and U+007F to U+009F).
AzuraCast writes the file name of a playlist export without quotation marks and in UTF-8, so the download reads such a name from the raw header.
It gives no file name when the bytes of such a name are no valid UTF-8.
The sender disposes the response itself on every path that does not hand the download over.

### Uploads

A description with a multipart body gets its parts from `WithFile`, `WithChunkedFile` and `WithText`, and the sender sends it through the transfer twin.
[Uploads](035-uploads.md) describes which files go in several requests.

### Error mapping

A status that is not a success, and a `success: false` status body, becomes an exception of the tree under [`AzuraCastException`](../../src/AzuraCast.NET/Errors/AzuraCastException.cs); the tree and its properties are in [exceptions](../400-reference/095-exceptions.md).
[AzuraCastErrorMapper.cs](../../src/AzuraCast.NET/Errors/AzuraCastErrorMapper.cs) reads at most the first 64 KiB of the body, parses AzuraCast's error JSON when the content type says JSON, and picks the subtype from AzuraCast's error type first and from the status second.
When the body does not fit AzuraCast's error JSON, it keeps the content type and a short excerpt of the body, and logs event 1001 when that body is not empty and not labelled JSON; no text of such a body enters the message of the exception.
Messages are capped, name the request only by its method and path, and carry the server's message without host, query, API key and the value of a request's cookie ([AzuraCastRequestRedaction.cs](../../src/AzuraCast.NET/Errors/AzuraCastRequestRedaction.cs)).
A failure to get any answer (a refused connection, a timeout, an open circuit breaker) or to read the body of a success answer becomes an `AzuraCastTransportException`.
A failed read of the body of an error answer leaves the exception of its status, without a server message.
A successful answer whose compression is damaged or whose charset is unknown becomes an `AzuraCastResponseFormatException`.
A successful answer that is not JSON where JSON is expected becomes an [`AzuraCastResponseFormatException`](../../src/AzuraCast.NET/Errors/AzuraCastResponseFormatException.cs) after event 1001, and a body that does not fit the model becomes one after event 1002 ([AzuraCastExceptionWrapper.cs](../../src/AzuraCast.NET/Errors/AzuraCastExceptionWrapper.cs)).
The cancellation of the caller's token always passes through unwrapped.

## Constraints

- Nothing in the pipeline uses reflection or reflection-based JSON; every body is read and written with a `JsonTypeInfo<T>` ([rules](../000-handbook/120-csharp-json-aot-and-analysers.md#json-and-serialisation)).
- The key goes only to the origin of its connection, in the header `X-API-Key`, on a handler behind every handler of a consumer, and never into a URL, an exception message or a log record, except the `Trace` records while [LogSensitiveData](../400-reference/085-options.md#the-switch-for-sensitive-data) is on ([the API key](../000-handbook/085-api-key-and-logs.md#the-api-key)).
- The messages of the library's exceptions, its logs at `Debug` and above, and its `Trace` records while the switch is off never carry a host, a query or a key (an inner exception and the server's own fields can, as [exceptions](../400-reference/095-exceptions.md) describes), so the pipeline key is a number and the log events at `Debug` and above carry the method and the path only.
- An unsafe method is retried only for a chunk of an upload before the last, because any other repeated POST could repeat its effect.
- Every wait has a bound, and the body of an error answer is read through a size cap and a timeout, so a hostile server cannot hold a call open.
  Only a client with [a limit for answers](#the-limit-of-an-answer) and the `Trace` record with `LogSensitiveData` on buffer the whole body first, inside the same timeout.
  A successful JSON or text body has the time limit of `BodyTimeout`, and a size limit only when the client has one.
- A caller's cancellation is never wrapped, so `OperationCanceledException` always means the caller asked for it.
- [RootConnectionTests.cs](../../tests/AzuraCast.NET.Tests/Root/RootConnectionTests.cs) and [HttpKeyHandlerTests.cs](../../tests/AzuraCast.NET.Tests/Http/HttpKeyHandlerTests.cs) prove that each server sees only its own key.

## Related

- [The client](015-clients.md) for the entry points that create the sender.
- [The handler chain](065-handler-chain.md) for the handlers, the resilience pipelines and the primary handler.
- [Serialisation](055-serialisation.md) for the contexts that read and write the bodies.
- [Exceptions](../400-reference/095-exceptions.md) for the exception tree, [Log events](../400-reference/105-log-events.md) for the log events and [Telemetry](../400-reference/115-telemetry.md) for the spans and the durations.
- [The live now-playing feed](045-live-feed.md) for the watcher, and [Now playing](../300-guides/watch-now-playing.md) for its use.
