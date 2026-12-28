---
title: Exceptions
type: reference
summary: The exception tree with properties and triggers, how an error answer is classified, what is never wrapped, and the redaction and caps.
audience: [agent, human]
covers: [src/AzuraCast.NET/Errors/**, src/AzuraCast.NET/Http/AzuraCastHttpSender.cs, src/AzuraCast.NET/AzuraCastClientContext.cs, src/AzuraCast.NET/PublicApi/NowPlaying/Live/**, src/AzuraCast.NET/Stations/Webhooks/AzuraCastWebhookPayload.cs]
last_reviewed: 2026-12-24
status: current
---

# Exceptions

This page lists every exception type the library throws for a failed call or an unreadable webhook body, and what triggers each; all facts are read from [Errors/](../../src/AzuraCast.NET/Errors/).
The log events are on [Log events](105-log-events.md).
A failed call also carries the name of its exception type as `error.type` in the [telemetry](115-telemetry.md#error-types).
One tree under [`AzuraCastException`](../../src/AzuraCast.NET/Errors/AzuraCastException.cs) lets a consumer catch what the server or the network caused in one block, or a subtype where it needs to tell the cases apart, and [what is never wrapped](#what-is-never-wrapped) stays outside it.

## The tree

All types are public and live in the namespace `AzuraCast.Api.Errors`.

```text
AzuraCastException
  AzuraCastApiException            an answer with an error status, or success set to false
    AzuraCastValidationException
    AzuraCastAuthenticationException
    AzuraCastPermissionDeniedException
    AzuraCastNotFoundException
    AzuraCastRateLimitException
    AzuraCastStationUnsupportedException
    AzuraCastServerException
  AzuraCastConnectionException     no connection, because the resolver or the options failed
  AzuraCastTransportException      no answer from the server
  AzuraCastLiveDisconnectedException the live feed was disconnected with a final code
  AzuraCastResponseFormatException a success answer that cannot be read
```

Each type has the three standard constructors, and the types below [`AzuraCastApiException`](../../src/AzuraCast.NET/Errors/AzuraCastApiException.cs) have an internal constructor that the mapper uses ([AzuraCastApiExceptionFactory.cs](../../src/AzuraCast.NET/Errors/AzuraCastApiExceptionFactory.cs)).

## Properties

All are `init` properties of [AzuraCastException](../../src/AzuraCast.NET/Errors/AzuraCastException.cs); a type that cannot know a value leaves it `null` (`ExtraData` is empty).

| Property | Type | Holds |
|---|---|---|
| `Method` | `HttpMethod?` | The method of the failed request, `null` when no request was built |
| `RequestPath` | `string?` | The path of the request without host and query, such as `/api/station/1` |
| `StatusCode` | `HttpStatusCode?` | The status of the answer, `null` when the server did not answer, and on a transport or live disconnect exception |
| `ErrorType` | `string?` | AzuraCast's class of the error, such as `NotFoundException` |
| `ErrorCode` | `long?` | AzuraCast's numeric error code |
| `FormattedMessage` | `string?` | AzuraCast's HTML-formatted description |
| `ExtraData` | `IReadOnlyDictionary<string, JsonElement>` | Supplemental data of the error; never part of `Message` |
| `ContentType` | `string?` | The media type of an answer that was not the expected JSON or whose body cannot be decompressed or decoded |
| `ResponseExcerpt` | `string?` | The start of such a body or of a webhook body, redacted for an answer of the server and not for a webhook body, whose sender's host the library does not know; never in a message or a log record |

These properties belong to only some of the types:

| Type | Property | Holds |
|---|---|---|
| [AzuraCastApiException](../../src/AzuraCast.NET/Errors/AzuraCastApiException.cs) and every type below it | `RetryAfter` | The wait of the `Retry-After` header, as seconds or a date, never negative ([AzuraCastRetryAfter.cs](../../src/AzuraCast.NET/Errors/AzuraCastRetryAfter.cs)); `null` without a header |
| [AzuraCastValidationException](../../src/AzuraCast.NET/Errors/AzuraCastValidationException.cs) | `FieldMessages` | Messages per rejected field name, parsed by [AzuraCastValidationMessages.cs](../../src/AzuraCast.NET/Errors/AzuraCastValidationMessages.cs); empty when the server named no field |
| [AzuraCastLiveDisconnectedException](../../src/AzuraCast.NET/Errors/AzuraCastLiveDisconnectedException.cs) | `DisconnectCode` | The code of the disconnect |
| [AzuraCastLiveDisconnectedException](../../src/AzuraCast.NET/Errors/AzuraCastLiveDisconnectedException.cs) | `DisconnectReason` | The reason of the disconnect as the server sent it; `null` when it sent none |

## The text of an exception

`ToString()` gives what the framework gives (the type, the message, the inner exception and the stack trace), followed by one line for each property that has a value, in the form `name: value`.
An entry of `ExtraData` or `FieldMessages` has a line of its own with its key in brackets, such as `ExtraData[class]: Error`.
The messages of a field are joined with spaces, and a value of `ExtraData` that is no string is compact JSON.
Numbers and times are written for the invariant culture.

The text holds what the server sent, so treat it as untrusted.
A value is one line, in which every run of whitespace and control characters is one space, and it is cut ([redaction and caps](#redaction-and-caps)).
For an exception that the library created for an answer, the query, the host, the API key and the cookie value of the request are removed from the server's text, while the properties keep it as it came.
The library removes them while it builds the exception, so the exception keeps none of them for its text.
What an inner exception says is the framework's text and stays as it is.
An exception that you create yourself shows its properties as you set them.

## Which answer becomes which type

[AzuraCastErrorMapper.Classify](../../src/AzuraCast.NET/Errors/AzuraCastErrorMapper.cs) looks at AzuraCast's error type first and then at the status.
Every non-success answer of every send method goes through it (`ThrowIfFailedAsync` in [AzuraCastHttpSender.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpSender.cs)).

| Condition, in order | Type |
|---|---|
| Error type `ValidationException` or `NotNormalizableValueException`, any status | `AzuraCastValidationException` |
| Error type `StationUnsupportedException`, any status | [`AzuraCastStationUnsupportedException`](../../src/AzuraCast.NET/Errors/AzuraCastStationUnsupportedException.cs) |
| Error type `NotLoggedInException` with status 403 | [`AzuraCastAuthenticationException`](../../src/AzuraCast.NET/Errors/AzuraCastAuthenticationException.cs) |
| Status 400 | `AzuraCastValidationException` |
| Status 401 | `AzuraCastAuthenticationException` |
| Status 403 | [`AzuraCastPermissionDeniedException`](../../src/AzuraCast.NET/Errors/AzuraCastPermissionDeniedException.cs) |
| Status 404 | [`AzuraCastNotFoundException`](../../src/AzuraCast.NET/Errors/AzuraCastNotFoundException.cs) |
| Status 429 | `AzuraCastRateLimitException` |
| Status 500 or above | [`AzuraCastServerException`](../../src/AzuraCast.NET/Errors/AzuraCastServerException.cs) |
| Any other status, such as another 4xx or a redirect that is not followed | `AzuraCastApiException` |

The body is parsed only when its media type labels JSON, with a try-parse, so a missing or wrong body never makes the mapper throw ([AzuraCastErrorBodyParser.cs](../../src/AzuraCast.NET/Errors/AzuraCastErrorBodyParser.cs)).
A body that AzuraCast's error JSON does not fit, JSON or not, gives `ContentType` and `ResponseExcerpt`, and none of its text enters the message ([log records and exceptions](../000-handbook/085-api-key-and-logs.md#log-records-and-exceptions)).
The message has the form `<METHOD> <path> answered <status> (<error type>): <server message>.`, where the server message is the redacted `message` field of the error JSON; the parenthesis and the server message are left out when the answer has none.

Other triggers of `AzuraCastApiException`:

| Trigger | Where |
|---|---|
| An answer with status 200 whose status object has `success` set to `false` | `SendStatusAsync` ([AzuraCastHttpSender.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpSender.cs)); `StatusCode` is 200 |
| A batch result with `success` set to `false`, with the reasons it lists: `<METHOD> <path> answered 200 with success set to false: <reasons>.` | [AzuraCastResultFailure.cs](../../src/AzuraCast.NET/Errors/AzuraCastResultFailure.cs), used by the media, playlists, podcasts and streamers areas |

## Failures without an error answer

| Type | Trigger | Message |
|---|---|---|
| [`AzuraCastTransportException`](../../src/AzuraCast.NET/Errors/AzuraCastTransportException.cs) | An `HttpRequestException`, an `IOException` (a failed read of the body of a success answer; a failed read of an error body leaves the exception of the status), an `ExecutionRejectedException` of the resilience pipeline, an `OperationCanceledException` while the caller's token is not cancelled (a timeout), or any exception of the caller's stream while a chunk of an upload is read from it | `<METHOD> <path> got no answer, because <reason>.` with the reason `the request timed out` (a timeout or `TimeoutRejectedException`), `the circuit breaker of the server is open` (`BrokenCircuitException`), `the resilience pipeline rejected the request` (any other rejection) or `the connection failed`; the inner exception is the cause |
| `AzuraCastTransportException` | The body of an answer that the library reads is longer than the [`MaxResponseContentBufferSize`](../100-architecture/025-request-pipeline.md#the-limit-of-an-answer) of the client, or another limit of the HTTP client is passed | `<METHOD> <path> got an answer that passes a limit of the HTTP client, such as MaxResponseContentBufferSize.`; the inner exception is an `HttpRequestException` with `HttpRequestError.ConfigurationLimitExceeded` |
| `AzuraCastTransportException` | The live feed ends, or sends a disconnect message with a code in one of the ranges of the next row or without a code | `<METHOD> <path> got no answer, because the stream ended.` or `... because the stream was disconnected by the server with the code <n> (<reason>).`, without the code or the reason that the server did not send |
| [`AzuraCastLiveDisconnectedException`](../../src/AzuraCast.NET/Errors/AzuraCastLiveDisconnectedException.cs) | The live feed sends a disconnect message with a code outside 3000 to 3499 and 4000 to 4499 ([AzuraCastNowPlayingWatcher.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs)) | `<METHOD> <path> ended, because the stream was disconnected by the server with the code <n> (<reason>), which tells a client not to reconnect.`, with `DisconnectCode` and `DisconnectReason`; the reason is untrusted text of the server, which the message redacts and caps ([redaction and caps](#redaction-and-caps)) and no record at `Debug` or above carries |
| [`AzuraCastConnectionException`](../../src/AzuraCast.NET/Errors/AzuraCastConnectionException.cs) | The [connection resolver](../../src/AzuraCast.NET/IAzuraCastConnectionResolver.cs) threw anything except an `AzuraCastException` or the caller's cancellation, or returned `null` ([AzuraCastClientContext.cs](../../src/AzuraCast.NET/AzuraCastClientContext.cs)); also invalid options of an instance, or of the host for a client of a connection or a resolver whose `Create` options do not set every property | `The connection resolver failed to supply a connection.`; the inner exception is the resolver's, or an `InvalidOperationException` (`The connection resolver supplied no connection.`) for `null` |
| [`AzuraCastResponseFormatException`](../../src/AzuraCast.NET/Errors/AzuraCastResponseFormatException.cs) | A success answer whose media type is not JSON where JSON is expected | `<METHOD> <path> answered <status> with <media type or "no content type"> instead of JSON.`, with `ContentType` and `ResponseExcerpt` |
| `AzuraCastResponseFormatException` | A success answer whose JSON does not fit the model, or is JSON `null` | `<METHOD> <path> answered <status> with a body that does not fit <model>.`, where `<model>` is the operation ID of a call of the client, `AzuraCastStatus` for a status answer and the model type of a live feed message; the `JsonException` is the inner exception |
| `AzuraCastResponseFormatException` | A success answer whose compression is damaged, or whose content type names a charset that the framework does not know | `<METHOD> <path> answered <status> with a body that cannot be decompressed or decoded.`, with `ContentType`; the exception of the read is the inner exception |
| `AzuraCastResponseFormatException` | A success answer to `GetPasskeyRegistrationAsync` without a usable cookie `app_session`, which holds the session of the registration | `<METHOD> <path> answered <status> without a usable cookie app_session.` |
| `AzuraCastResponseFormatException` | A webhook body given to [AzuraCastWebhookPayload.cs](../../src/AzuraCast.NET/Stations/Webhooks/AzuraCastWebhookPayload.cs) that is not the now-playing object; no request is involved | `The body is not the now-playing object of an AzuraCast webhook.`, with `ResponseExcerpt` and the `JsonException`, if any, as the inner exception |
| `AzuraCastResponseFormatException` | A webhook body longer than the limit of `ParseAsync` (1 MiB by default), which the call detects after reading one byte more than the limit, or at once from the length of a stream that can seek | `The body of an AzuraCast webhook is longer than the limit.`, with no `ResponseExcerpt` and no inner exception |
| `AzuraCastResponseFormatException` | The event stream of the live feed answers with another media type than `text/event-stream` | `<METHOD> <path> answered <status> with <media type or "no content type"> instead of an event stream.` |

The model-mismatch failure can also come from the live feed: a message of the stream, or the now-playing data of a publication, that does not fit its model ([AzuraCastLiveStream.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastLiveStream.cs), [AzuraCastNowPlayingWatcher.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs)).
The watch reconnects only after an `AzuraCastTransportException`, an `AzuraCastServerException` or an `AzuraCastRateLimitException`; every other failure ends it.
A disconnect message of the feed with a code outside 3000 to 3499 and 4000 to 4499 ends it at once with an `AzuraCastLiveDisconnectedException`, which a reconnect never follows ([the live feed](../100-architecture/045-live-feed.md)).
The transport message names no host, but the inner exception is the framework's and can name the host and port, so log `Message` and not `ToString()` where the host or the text of the server must stay out of the log.

## What is never wrapped

- The caller's cancellation stays an `OperationCanceledException`, in the resolver step and in every send ([IsTransportFailure and IsResolverFailure](../../src/AzuraCast.NET/Errors/AzuraCastExceptionWrapper.cs)); a timeout that is not the caller's becomes a transport exception in a send and a connection exception in the resolver step.
- An `AzuraCastException` that a resolver throws passes through as it is.
- A failure while the caller reads the stream of a download stays the exception of the stream ([a download that breaks](115-telemetry.md#a-download-that-breaks)).
- An argument that a public method refuses (`ArgumentNullException`, `ArgumentException`, `ArgumentOutOfRangeException`) is a programming error and stays the framework's exception; so is the `ArgumentException` of an invalid options setter ([options](085-options.md#how-an-invalid-value-surfaces)).

## Redaction and caps

| Rule | Value | Where |
|---|---|---|
| Server text quoted in a message, the reason of a live disconnect included | At most 500 UTF-16 code units, whitespace collapsed, followed by `...` when cut; a character is never split | [AzuraCastText.cs](../../src/AzuraCast.NET/Errors/AzuraCastText.cs) |
| `ResponseExcerpt` | At most 300 characters, whitespace collapsed, followed by `...` when cut | [AzuraCastResponseExcerpt.cs](../../src/AzuraCast.NET/Errors/AzuraCastResponseExcerpt.cs), [AzuraCastWebhookPayload.cs](../../src/AzuraCast.NET/Stations/Webhooks/AzuraCastWebhookPayload.cs) |
| Body of an answer that the library reads | `HttpClient.MaxResponseContentBufferSize` of the client, 2 GiB by default ([the limit of an answer](../100-architecture/025-request-pipeline.md#the-limit-of-an-answer)) | [AzuraCastHttpSender.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpSender.cs) |
| Body read for an error or a status | The first 64 KiB | [AzuraCastBodyReader.cs](../../src/AzuraCast.NET/Errors/AzuraCastBodyReader.cs) |
| Each value in `ToString()`, a key of `ExtraData` or `FieldMessages` included | At most 500 UTF-16 code units, followed by `...` when cut | [AzuraCastExceptionText.cs](../../src/AzuraCast.NET/Errors/AzuraCastExceptionText.cs) |
| Error type in a message | At most 500 UTF-16 code units, redacted like the server text | [AzuraCastErrorMapper.cs](../../src/AzuraCast.NET/Errors/AzuraCastErrorMapper.cs) |
| Host, query, API key and the session cookie of a passkey registration | Removed from `Message`, `ResponseExcerpt` and `ToString()`, except from the excerpt of a webhook body, whose sender the library does not know; the query goes also percent-decoded or HTML-escaped, and the key also percent-encoded or HTML-escaped; the host is removed after `//` or `@`, and as a whole word when it is a dotted name, an address or a host with a port; the properties `FormattedMessage`, `ErrorType`, `ContentType`, `ExtraData`, `FieldMessages` and `DisconnectReason` keep the server's text as it came | [AzuraCastRequestRedaction.cs](../../src/AzuraCast.NET/Errors/AzuraCastRequestRedaction.cs) |
| Request in a message | Method and path only, from [AzuraCastRequestPath.cs](../../src/AzuraCast.NET/Errors/AzuraCastRequestPath.cs) | |
| `ExtraData` | Never in `Message` | [AzuraCastException.cs](../../src/AzuraCast.NET/Errors/AzuraCastException.cs) |
