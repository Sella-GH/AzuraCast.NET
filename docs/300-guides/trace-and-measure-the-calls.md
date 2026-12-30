---
title: Telemetry
type: guide
summary: Collect a trace and a duration for every call with OpenTelemetry, look at them without a collector, trace a whole download and add the HTTP requests.
audience: [agent, human]
covers: [src/AzuraCast.NET/Telemetry/**, src/AzuraCast.NET/AzuraCastClientContext.cs, src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs]
last_reviewed: 2026-12-30
status: current
---

# Telemetry

The library reports a trace span and a duration for every call, under the name of the operation, such as `getFiles`.
It costs nothing until you collect them.

## Collect with OpenTelemetry

Add the packages `OpenTelemetry.Extensions.Hosting` and `OpenTelemetry.Exporter.OpenTelemetryProtocol`.
The source and the meter of the library are both named `AzuraCast.Api`:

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

The library reports through `System.Diagnostics`, so any other collector for .NET works too.
Neither the spans nor the durations hold your host or your API key.

## Look without a collector

For a quick look at a running application, use `dotnet-counters`:

```bash
dnx dotnet-counters monitor --process-id <process id> --counters AzuraCast.Api
```

Make a call, and `azuracast.client.operation.duration` appears with its tags.

## What you can see

| Tag | Example |
|---|---|
| `azuracast.operation.name` | `getFiles` |
| `http.request.method` | `GET` |
| `url.template` | `/station/{station_id}/files` |
| `error.type` | `AzuraCast.Api.Errors.AzuraCastPermissionDeniedException`, only after a failure |

Group the durations by `azuracast.operation.name` to find the slow operations, and by `error.type` to find the failing ones.
A span covers the whole call with all of its retries.

A call that you cancel yourself has the `error.type` `System.OperationCanceledException`.
Leave it out of your error rate if cancelling is normal in your application.

The [telemetry reference](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/115-telemetry.md) lists every name and value.

## Trace a whole download

The span of a download ends when you get the stream, and not when you have read it.
To see the whole transfer, put a span of your own around it:

```csharp
using System.Diagnostics;

using AzuraCast.Api.Http;

using (Activity? activity = Tracing.Source.StartActivity("download media"))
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

internal static class Tracing
{
    public static readonly ActivitySource Source = new("<your app>");
}
```

Collect it with `AddSource("<your app>")`, and the span of the library appears below yours.

## Add the HTTP requests

.NET reports every single HTTP request itself, which shows you each retry and each chunk of an upload.
Add `AddSource("System.Net.Http")` to the traces, or `AddMeter("System.Net.Http")` to the metrics.

> [!WARNING]
> These spans and metrics name the host of your installation, and the spans also hold the full path.
> Add them only where your traces may hold that.
