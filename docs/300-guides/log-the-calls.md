---
title: Logging
type: guide
summary: Set the log level of the library in the configuration or in code, see what each level writes, hide the host that the retries log and turn on the sensitive data in development.
audience: [agent, human]
covers: [src/AzuraCast.NET/Logging/**, src/AzuraCast.NET/Http/AzuraCastTraceHandler.cs, src/AzuraCast.NET/Http/AzuraCastResilienceLogging.cs, src/AzuraCast.NET/AzuraCastClientOptions.cs, src/AzuraCast.NET/AzuraCastClient.cs, src/AzuraCast.NET/AzuraCastClientFactory.cs, src/AzuraCast.NET/AzuraCastSharedClientOptions.cs]
last_reviewed: 2026-12-30
status: current
---

# Logging

The library writes its logs through `Microsoft.Extensions.Logging`, so they appear wherever the other logs of your application go.
You only choose how much you want to see:

# [Configuration](#tab/configuration)

In `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "AzuraCast.Api": "Debug"
    }
  }
}
```

# [Code](#tab/code)

In `Program.cs`:

```csharp
using Microsoft.Extensions.Logging;

builder.Logging.AddFilter("AzuraCast.Api", LogLevel.Debug);
```

---

`AzuraCast.Api` covers the whole library.
Each class logs under its own full name, such as `AzuraCast.Api.Http.AzuraCastHttpSender`, so you can also set the level of a single class.
A filter function of your own should therefore check whether the category starts with `AzuraCast.Api.`.

## Log levels

The library uses three levels:

| Level | What you see |
|---|---|
| `Warning` | Problems that you should know about, such as an answer that is not JSON or a live feed that dropped |
| `Debug` | Every call with its path, its status and its time, and what happened on the way, such as a retry or a timeout |
| `Trace` | The URL and the headers of every request, and the type and length of its body, with the API key and the query values masked |

`Warning` is enough for normal operation, and `Debug` is the level to choose when a call does not do what you expect.
At both levels the records of the library never hold the API key or the host of your installation.
Every record has an ID that stays the same, and the [log events](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/105-log-events.md) list all of them.

## Example output

This is one call for the queue of a station at `Debug`:

```text
dbug: AzuraCast.Api.AzuraCastClientContext[2100]
      The resolver gave the connection for the scope Station and station 1
dbug: AzuraCast.Api.Http.AzuraCastHttpSender[2000]
      getQueue sends GET /api/station/1/queue on the client AzuraCast.Api.Http.Instance:main
dbug: AzuraCast.Api.Http.AzuraCastApiKeyHandler[2300]
      GET /api/station/1/queue goes with the API key
dbug: AzuraCast.Api.Http.AzuraCastHttpSender[2001]
      GET /api/station/1/queue answered 200 after 00:00:00.0205288
```

## Hide the host

The library repeats a failed read with the help of Polly, which writes logs of its own under the category `Polly`.
Those can name the host and the port of your installation, so turn them off where a log leaves your machine:

# [Configuration](#tab/configuration)

```json
{
  "Logging": {
    "LogLevel": {
      "Polly": "None"
    }
  }
}
```

# [Code](#tab/code)

```csharp
using Microsoft.Extensions.Logging;

builder.Logging.AddFilter("Polly", LogLevel.None);
```

---

You do not lose the retries, because the library reports them at `Debug` as well, without the host.

## Log the sensitive data

Sometimes you need to see exactly what goes over the wire.
Set `AzuraCast.Api` to `Trace`, and turn on `LogSensitiveData` for the installation:

# [Configuration](#tab/configuration)

```json
{
  "AzuraCast": {
    "Main": {
      "LogSensitiveData": true
    }
  }
}
```

# [Code](#tab/code)

```csharp
using AzuraCast.Api;

builder.Services.AddAzuraCast("main", options =>
{
    options.BaseAddress = new Uri("https://<azuracast host>/");
    options.LogSensitiveData = true;
});
```

---

> [!WARNING]
> `LogSensitiveData` writes the API key, the host, every header and the bodies to the log.
> Use it in development only, and never share such a log.

If you see no records at all, [Troubleshooting](troubleshoot-the-client.md#no-log-records) lists the reasons.
