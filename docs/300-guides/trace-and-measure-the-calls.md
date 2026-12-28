---
title: Trace and measure the calls
type: guide
summary: Collect one span and one duration for every call with OpenTelemetry, read the tags, count the errors with or without your own cancellations, and know what the spans of the HTTP client add.
audience: [agent, human]
covers: [src/AzuraCast.NET/Telemetry/**, src/AzuraCast.NET/AzuraCastClientContext.cs, src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs]
last_reviewed: 2026-12-24
status: current
---

# Trace and measure the calls

The library reports one span and one duration for every call, named after the operation of AzuraCast, such as `getFiles`.
Use this guide to collect them, to chart the time and the errors of each operation and to keep the host out of your traces.

## Before you start

- A client ([Connect to an AzuraCast installation](connect-to-an-installation.md)).
  The clients of the static [`AzuraCastClient`](xref:AzuraCast.Api.AzuraCastClient) report as well.
- A collector for .NET traces and metrics; the steps use the packages `OpenTelemetry.Extensions.Hosting` and `OpenTelemetry.Exporter.OpenTelemetryProtocol`.
  The library itself needs no package for this, because it reports through `System.Diagnostics`.

## Steps

### Collect the spans and the durations

Add the source and the meter, which are both named `AzuraCast.Api`:

<!-- not compiled: the documentation tests reference no OpenTelemetry package -->
```csharp
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

builder.Services.AddOpenTelemetry()
    .UseOtlpExporter()
    .WithTracing(static tracing => tracing.AddSource("AzuraCast.Api"))
    .WithMetrics(static metrics => metrics.AddMeter("AzuraCast.Api"));
```

Without them the library reports nothing, and a call allocates nothing for it.

### Read a span

A call of the media list of a station gives a span with these values:

| Field | Value |
|---|---|
| Name | `getFiles` |
| `azuracast.operation.name` | `getFiles` |
| `http.request.method` | `GET` |
| `url.template` | `/station/{station_id}/files` |
| `error.type` | Only after a failure, such as `AzuraCast.Api.Errors.AzuraCastPermissionDeniedException` |

The span covers the whole call: the connection resolver, every retry, every chunk of an upload and the reading of the answer.
A download ends its span when you get the stream, so its transfer is [yours to measure](#measure-the-transfer-of-a-download-yourself).
[`WatchAsync`](watch-now-playing.md) gives a span named `connectLiveNowPlaying` for each connection attempt.

### Chart the time and the errors

The histogram `azuracast.client.operation.duration` holds the duration in seconds with the same tags.

- Group it by `azuracast.operation.name` for the time of each operation.
- Its count is the number of calls, and the part of it with an `error.type` is the number of failed calls.
- Group the failed calls by `error.type` to tell a missing right from a server that does not answer ([Handle errors](handle-errors.md)).

### Decide whether your cancellations are errors

A call that your own token cancels counts as failed, with the `error.type` `System.OperationCanceledException`.
Keep these calls in the error rate when you cancel calls that take too long, because an outage shows only there.
Leave that one value out of the query when your users cancel calls on purpose, for example by leaving a page.
A timeout of the library is an `AzuraCast.Api.Errors.AzuraCastTransportException`, except while the body of an error answer is read, which leaves the exception of the status.

### Measure the transfer of a download yourself

A download counts as a success as soon as you get its stream.
When the connection drops while you read, you get the exception of the stream, but the span and the duration already say success, and a slow transfer looks fast.
Where that matters, for example for backups, put a span of your own around the whole download:

```csharp
using System.Diagnostics;

using AzuraCast.Api.Http;

using (Activity? activity = DownloadTracing.Source.StartActivity("download media"))
{
    try
    {
        await using AzuraCastDownload download = await client.Station(1).Media.DownloadAsync(42, cancellationToken);
        await using FileStream target = File.Create("<file>");
        await download.Stream.CopyToAsync(target, cancellationToken);
    }
    catch (Exception exception)
    {
        activity?.SetTag("error.type", exception.GetType().FullName).SetStatus(ActivityStatusCode.Error);
        throw;
    }
}

internal static class DownloadTracing
{
    public static readonly ActivitySource Source = new("<your app>");
}
```

Keep the source in a static field of your class, and collect it with an `AddSource` of its name.
The span of the library then sits below yours.

### Add the requests below a call

> [!WARNING]
> The spans and the metrics of `System.Net.Http` name the host of your installation, and the spans also hold the whole path with its values.
> Add them only where the traces may hold that.

To see each attempt of a retried call and each chunk of an upload, add `AddSource("System.Net.Http")` to the tracing.
These spans then sit below the span of the library.
`AddMeter("System.Net.Http")` adds the same requests to the metrics.

## Check the result

Start your host, watch the meter from outside, which needs no collector, and then make a call:

```bash
dnx dotnet-counters monitor --process-id <process id> --counters AzuraCast.Api
```

It lists `azuracast.client.operation.duration` with the tags of your call.
In your collector, look for a span named after the operation.

## Related

- [Telemetry](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/115-telemetry.md) lists every name, tag, error type and bucket boundary.
- [Log the calls](log-the-calls.md) shows the steps inside a call.
- [Handle errors](handle-errors.md)
