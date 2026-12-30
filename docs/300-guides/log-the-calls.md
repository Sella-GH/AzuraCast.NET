---
title: Log the calls
type: guide
summary: Set the level for AzuraCast.Api, read what each level carries, find the events that matter, quieten the resilience records of Polly and know when the sensitive data switch is safe.
audience: [agent, human]
covers: [src/AzuraCast.NET/Logging/**, src/AzuraCast.NET/Http/AzuraCastTraceHandler.cs, src/AzuraCast.NET/Http/AzuraCastResilienceLogging.cs, src/AzuraCast.NET/AzuraCastClientOptions.cs, src/AzuraCast.NET/AzuraCastClient.cs, src/AzuraCast.NET/AzuraCastClientFactory.cs, src/AzuraCast.NET/AzuraCastSharedClientOptions.cs]
last_reviewed: 2026-12-24
status: current
---

# Log the calls

The library logs through the `ILoggerFactory` of your host, so its records go wherever your other logs go.
Use this guide to set how much it writes, to read the records and to keep the key and the host out of a log.

## Before you start

- A client from a host with dependency injection ([Connect to an AzuraCast installation](connect-to-an-installation.md)).
  The static [`AzuraCastClient`](xref:AzuraCast.Api.AzuraCastClient) has a service provider of its own and logs nothing.
- The ID of an event stays with its name, and the [log events reference](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/105-log-events.md) lists every one with its template.

## Steps

### Set the level of the category

Each class of the library logs under its own category, the full name of the class, such as `AzuraCast.Api.Http.AzuraCastHttpSender`.
Set the level for `AzuraCast.Api`, which covers all of them, because Microsoft.Extensions.Logging matches a category by its prefix.
In `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "AzuraCast.Api": "Debug"
    }
  }
}
```

The categories are the same for every instance and every client of the library.
No record has the category `AzuraCast.Api` itself, so code of your own that compares a category, such as a filter function or a logger provider, has to check for the prefix `AzuraCast.Api.` and not for the exact name.

### Choose the level

A level carries what its row says:

| Level | Event IDs | What you get |
|---|---|---|
| `Warning` | 1001 to 1008 | What you should see in a default log: an answer that is not JSON or does not fit the model, a key that was withheld from another origin, a redirect that was not followed, a dropped live feed, the switch for sensitive data and a progress object of an upload that threw |
| `Debug` | 1000 and 2000 to 2999 | The flow of each call: the request as method and path only, the answer with its status and time, retries, timeouts, the decision about the key, downloads and uploads, and the steps of the live feed |
| `Trace` | 3000 to 3999 | The raw data of each attempt: the URL, the headers and the body, masked unless [the switch for sensitive data](#turn-on-the-sensitive-data-only-in-development) is on |

`Debug` and above never carry a key, a host, a query, a header or a body, whatever the switch says.

### Read the records

At `Debug`, a call of the queue writes these (from the console provider, with the instance `main`):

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

An error answer adds the event 1000 with the status and the error type of AzuraCast.
These events help most:

| ID | Level | Says |
|---|---|---|
| 1000 | Debug | An error answer of the server, with its status and error type |
| 1001 | Warning | A body that is not JSON where JSON was expected |
| 1002 | Warning | A body that does not fit the model, with a message that names the problem and no value |
| 1003 | Warning | The key was withheld from a request to another origin than its connection |
| 1004 | Warning | A redirect to another origin was not followed |
| 1005 | Warning | The live feed dropped and reconnects |
| 1008 | Warning | The progress object of an upload threw, and the upload was not affected |
| 2001 | Debug | The status and the time of each answer |
| 2200 | Debug | A retry, with its delay and its cause |
| 2201 | Debug | The circuit breaker of a server opened |
| 2204 | Debug | A timeout ran out, with its name |
| 2300 | Debug | Whether the call goes with the key |

### Quieten the resilience records of Polly

Polly, which runs the retries, writes to the category `Polly`, and on 2026-12-20 that category wrote two `Information` records for every call (`Execution attempt` and `Resilience pipeline executed`) and a `Warning` with the exception for every retry.
Such a message and its exception can name the host and the port, so where a log leaves the machine, turn the category off.
In `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Polly": "None"
    }
  }
}
```

`Warning` keeps the retries and hides the routine records, and the records of the library at `Debug` (events 2200 to 2204) report the same retries, circuit changes and timeouts without a host.

### Turn on the sensitive data only in development

> [!WARNING]
> `LogSensitiveData` writes the API key, the host, the query of every request, every header and the bodies to the log, unredacted.
> Turn it on only to find a problem in development, and never put such a log into production logs, an issue or a bug report.

With `LogSensitiveData` set to `true` in the options of the instance and `AzuraCast.Api` at `Trace`, the log holds that data.
In `appsettings.json`:

```json
{
  "AzuraCast": {
    "Main": {
      "LogSensitiveData": true
    }
  }
}
```

- The library logs the warning 1006 the first time a client reads the switch as on, once for each instance.
- With the switch off, `Trace` masks the key, shows the path with masked query items and writes a body as its content type and length, such as `application/json, length unknown`.
- A client made by the factory from a connection or a resolver takes the switch from [`AzuraCastSharedClientOptions`](xref:AzuraCast.Api.AzuraCastSharedClientOptions), of the host or of its `Create` call ([Set the timeouts of clients made at run time](connect-to-an-installation.md#set-the-timeouts-of-clients-made-at-run-time)).
  The library logs the warning 1007 the first time such a client reads the switch as on, at `Create` or at a call after a reload.

## Check the result

Set `AzuraCast.Api` to `Debug`, make a call and look for the records of [Read the records](#read-the-records) in your log.
Set it to `Trace` and look for the events 3000 to 3002, whose URL shows the path with `***` in place of each query value.
With no record of the library at all, see [Troubleshoot the client](troubleshoot-the-client.md#no-record-of-the-library-appears-in-the-log).

## Related

- [Log events](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/105-log-events.md) lists every event, what each level may carry and how `Trace` masks.
- [Options](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/085-options.md#the-switch-for-sensitive-data) describes the switch.
- [Handle errors](handle-errors.md)
- [Trace and measure the calls](trace-and-measure-the-calls.md) gives one span and one duration for each call.
- [Troubleshoot the client](troubleshoot-the-client.md)
