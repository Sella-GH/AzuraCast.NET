---
title: Telemetry
type: reference
summary: The span and the duration measurement that every call gives, with their names, tags, error types and buckets, what is not measured, and how both differ from those of the HTTP client.
audience: [agent, human]
covers: [src/AzuraCast.NET/Telemetry/**, src/AzuraCast.NET/AzuraCastClientContext.cs, src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs]
last_reviewed: 2026-12-24
status: current
---

# Telemetry

This page lists what the library reports to a trace or metric listener; all facts are read from [AzuraCastTelemetry.cs](../../src/AzuraCast.NET/Telemetry/AzuraCastTelemetry.cs) and its callers.
[Trace and measure the calls](../300-guides/trace-and-measure-the-calls.md) shows how a host collects it.

## Names

| Item | Value |
|---|---|
| `ActivitySource` | `AzuraCast.Api` |
| `Meter` | `AzuraCast.Api`, made by the `IMeterFactory` of the service provider |
| Version of both | The version of the package |
| Span | Named after the operation, kind `Internal` |
| Histogram | `azuracast.client.operation.duration`, a `double` in seconds (`s`) |
| Advised bucket boundaries | 0.005, 0.01, 0.025, 0.05, 0.075, 0.1, 0.25, 0.5, 0.75, 1, 2.5, 5, 7.5, 10, 30, 60, 120, 300 |

No public constant holds these names, so a host writes them as text.
The boundaries up to 10 are those of `http.client.request.duration`, and the rest covers retries and transfers.
The kind is `Internal`, because the HTTP client below already gives a `Client` span for each request.

## Tags

The span and the measurement carry the same tags, and nothing else describes the call:

| Tag | Value | Example |
|---|---|---|
| `azuracast.operation.name` | The operation ID of the OpenAPI document, or `connectLiveNowPlaying` | `getFiles` |
| `http.request.method` | The HTTP method | `GET` |
| `url.template` | The path below the API address, with its placeholders not filled in | `/station/{station_id}/files` |
| `error.type` | Only on a failure: the full name of the exception type that the caller gets | `AzuraCast.Api.Errors.AzuraCastNotFoundException` |

A span or a measurement never carries a host, a key, a query, a filled-in path value or an exception message ([spans and metrics](../000-handbook/085-api-key-and-logs.md#spans-and-metrics)).
The status of a span is `Unset` after a success and `Error` after a failure, without a description, and a span has no events.

## Error types

| Outcome | `error.type` |
|---|---|
| A failure of the [exception tree](095-exceptions.md) | The name of that exception, such as `AzuraCast.Api.Errors.AzuraCastTransportException` for a timeout of the library |
| A cancellation by the caller | `System.OperationCanceledException`, also when the exception is a type below it |
| Any other exception | The name of its type |

A cancellation counts as an error, as it does for the spans of `System.Net.Http`, so a host that cancels slow calls itself sees them in its error rate.
This departs from the [OpenTelemetry conventions for HTTP spans](https://opentelemetry.io/docs/specs/semconv/http/http-spans/), which leave the status of a call that its caller cancelled unset.
The fixed name lets a dashboard leave the cancellations out.

## What one call covers

| Call | Spans and measurements |
|---|---|
| A method that sends one operation | One, from before the connection resolver runs until the caller gets the value or the exception |
| A page of a list (`ListPageAsync` and the like) | One for each page, named after the operation of the whole list |
| A call with retries | One, which includes every attempt and every wait |
| An upload in chunks | One for all chunks |
| A download | One, which ends when the caller gets the stream, so neither the time of the transfer nor a [failure during it](#a-download-that-breaks) is in it |
| A batch call whose answer reports a failure | One, with the exception that the caller gets |
| `WatchAsync` | One for the now-playing call of each station at the start, and one `connectLiveNowPlaying` for each connection attempt, which ends when the stream is open or the attempt failed |
| A method that only builds an address | None |
| An argument that the method refuses | None, because the call never starts |

The clients of the static [AzuraCastClient](../../src/AzuraCast.NET/AzuraCastClient.cs) report like those of a host.
A drop of an open live feed ends no span; where a reconnect follows, it is the event 1005 of the [log events](105-log-events.md).

### A download that breaks

A download whose connection drops, or that the caller cancels, while the caller reads the stream stays a success, with the short time until the stream was open.
The caller gets the exception of the stream, and no span, measurement or log event of the library reports the failure; the `Debug` event 2401 of the [log events](105-log-events.md) only counts the bytes that were read.
The span ends that early because the caller owns the stream: it may read it slowly, late or never, and a span that waits for the end would measure the caller.
The spans of `System.Net.Http` end when the headers arrive, so they do not show it either.
A host that needs the transfer measures it itself, as the [guide](../300-guides/trace-and-measure-the-calls.md#measure-the-transfer-of-a-download-yourself) shows.

## Compared with the HTTP client

.NET reports each request of the library itself, as a span of the source `System.Net.Http` and as `http.client.request.duration` of the meter of that name.
The table is measured with both frameworks on 2026-12-23:

| Situation | `System.Net.Http` | `AzuraCast.Api` |
|---|---|---|
| Name of the span | The method, such as `GET` | The operation, such as `getFiles` |
| Address | The host, the port and the filled-in path on the span, the host and the port on the metric | The path template on both |
| A retry | One span for each attempt, in a trace of its own when nothing encloses the call | One span that encloses the attempts |
| An answer that does not fit the model, or a body that stalls | A success | The failure that the caller gets |
| A resolver that fails | Nothing | The failure that the caller gets |

## Cost without a listener

A call asks first whether anyone listens and otherwise runs the same steps as without the telemetry, so it allocates nothing for it ([TelemetryAllocationTests.cs](../../tests/AzuraCast.NET.Tests/Telemetry/TelemetryAllocationTests.cs)).
