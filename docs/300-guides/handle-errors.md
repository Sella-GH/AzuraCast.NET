---
title: Errors
type: guide
summary: Catch every failure of a call at once, by its type or by its status, tell a timeout from a cancellation, know what the library retries and log an exception safely.
audience: [agent, human]
covers: [src/AzuraCast.NET/Errors/**, src/AzuraCast.NET/Http/AzuraCastHttpSender.cs, src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs]
last_reviewed: 2026-12-30
status: current
---

# Errors

When a call fails, the library throws an [`AzuraCastException`](xref:AzuraCast.Api.Errors.AzuraCastException).
It does so for every answer with an error and for every problem of the network, so one `catch` is enough:

```csharp
using AzuraCast.Api.Errors;

try
{
    await client.Station(1).Broadcasting.RestartServicesAsync(cancellationToken);
}
catch (AzuraCastException exception)
{
    Console.WriteLine(exception.Message);
}
```

The message tells you what happened, for example `GET /api/station/99999/queue answered 404 (NotFoundException): Station not found.`

## Catch a certain error

Each kind of failure has a type of its own below `AzuraCastException`:

| Exception | When you get it |
|---|---|
| `AzuraCastAuthenticationException` | The API key is missing or wrong |
| `AzuraCastPermissionDeniedException` | The user of the key lacks the permission |
| `AzuraCastNotFoundException` | The station or the item does not exist |
| `AzuraCastValidationException` | AzuraCast rejects a value, and `FieldMessages` says which |
| `AzuraCastRateLimitException` | You sent too many requests, and `RetryAfter` says how long to wait |
| `AzuraCastServerException` | AzuraCast failed with a status of 500 or above |
| `AzuraCastTransportException` | The server did not answer, or a timeout ran out |

Catch these before the base type:

```csharp
using AzuraCast.Api.Errors;

try
{
    await client.Station(1).Broadcasting.RestartServicesAsync(cancellationToken);
}
catch (AzuraCastValidationException exception)
{
    foreach ((string field, IReadOnlyList<string> messages) in exception.FieldMessages)
    {
        Console.WriteLine($"{field}: {string.Join(" ", messages)}");
    }
}
catch (AzuraCastRateLimitException exception)
{
    await Task.Delay(exception.RetryAfter ?? TimeSpan.FromSeconds(30), cancellationToken);
}
```

You can also filter by the status, or by the name that AzuraCast gives the error:

```csharp
using System.Net;

using AzuraCast.Api.Errors;

try
{
    await client.Station(1).Broadcasting.RestartServicesAsync(cancellationToken);
}
catch (AzuraCastException exception) when (exception.StatusCode is HttpStatusCode.NotFound || exception.ErrorType is "NotFoundException")
{
    Console.WriteLine("There is no such station.");
}
```

The [exceptions reference](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/095-exceptions.md) lists every type and every property.

## Timeout or cancellation

When you cancel a call with your own token, you get an `OperationCanceledException`, as everywhere in .NET.
When a timeout of the library runs out, you get an `AzuraCastTransportException` that says `the request timed out`.
The timeouts are [options](xref:AzuraCast.Api.AzuraCastClientOptions) of the client, and you can raise them for a slow server.

## What the library retries

A read is tried again up to three times when the server fails, does not answer or asks you to wait.
So by the time you see an exception, another attempt would rarely help.

A change is never sent twice, because it could take effect twice.
Repeat one yourself only where that does no harm.
When the answer of an upload is lost, look for the file first, because it may have arrived.

## Log an exception

`exception.Message` never holds the host, the query or the API key, so it is safe in every log.
`exception.ToString()` tells you more, but it can name the host and it repeats text that the server sent.
Log only the message where a log leaves your machine.
