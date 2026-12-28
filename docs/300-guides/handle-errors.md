---
title: Handle errors
type: guide
summary: Catch the exceptions of a call in the right order, read their properties, know what the library retries before one reaches you, and keep the host and the key out of your logs.
audience: [agent, human]
covers: [src/AzuraCast.NET/Errors/**, src/AzuraCast.NET/Http/AzuraCastHttpSender.cs, src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs, src/AzuraCast.NET/AzuraCastClientContext.cs, src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs]
last_reviewed: 2026-12-24
status: current
---

# Handle errors

Every failure of a call that the server or the network causes is an exception of one tree, so one `catch` covers all of them and a subtype tells the cases apart.
Use this guide to catch them in the right order, to know what the library has tried before an exception reaches you and to log one safely.

## Before you start

- A client that makes a call ([Call the API](call-the-api.md)).
- The [exceptions reference](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/095-exceptions.md) lists the trigger of each type, which this guide does not repeat.

## Steps

### Know the tree of exceptions

All types derive from [`AzuraCastException`](xref:AzuraCast.Api.Errors.AzuraCastException), are public and live in the namespace `AzuraCast.Api.Errors`:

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

Apart from the exceptions for [a bad argument](#leave-the-bugs-of-your-code-alone), the caller's own cancellation is the only exception of a call that is not in the tree, and it stays an `OperationCanceledException`.
A read of the stream of a download is your own: its failures are the framework's exceptions, such as an `IOException`, and no timeout of the library bounds it.

### Catch the subtypes before their base type

The first matching `catch` runs, so list the subtypes before their base type:

```csharp
using AzuraCast.Api.Errors;

try
{
    await client.Station(1).Broadcasting.RestartServicesAsync(cancellationToken);
}
catch (AzuraCastAuthenticationException)
{
    // The key is missing, wrong or revoked.
}
catch (AzuraCastPermissionDeniedException)
{
    // The key is valid and its user lacks the permission.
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
catch (AzuraCastApiException exception)
{
    Console.WriteLine($"{exception.StatusCode}: {exception.ErrorType}: {exception.Message}");
}
catch (AzuraCastTransportException)
{
    // The server was not reached, or the call timed out.
}
catch (AzuraCastException exception)
{
    Console.WriteLine(exception.Message);
}
catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
{
    // You cancelled the call.
}
```

### Read what the exception carries

These are properties of `AzuraCastException`, except the last two, whose rows name their type.
A value that a type cannot know is `null`, and `ExtraData` is then empty.

| Property | Holds |
|---|---|
| `Method` and `RequestPath` | The method and the path without host and query, such as `/api/station/1/queue` |
| `StatusCode` | The status of the answer, `null` without an answer and on a transport or live disconnect exception, and 200 for an answer whose `success` is `false` |
| `ErrorType` and `ErrorCode` | The class and the number that AzuraCast gives the error, such as `NotFoundException` and 404 |
| `FormattedMessage` | The description of AzuraCast as HTML |
| `ExtraData` | Supplemental data of the error, never part of the message |
| `ContentType` and `ResponseExcerpt` | Of an answer that was not the expected JSON: its media type and its first 300 characters, with the host and the query removed. A body that cannot be decompressed or decoded has the media type only |
| `FieldMessages` | Of an [`AzuraCastValidationException`](xref:AzuraCast.Api.Errors.AzuraCastValidationException): the messages for each rejected field, empty when the server named no field |
| `RetryAfter` | Of every [`AzuraCastApiException`](xref:AzuraCast.Api.Errors.AzuraCastApiException), such as a rate limit or a server error: the wait of the `Retry-After` header, `null` without one |

The message has the form `GET /api/station/99999/queue answered 404 (NotFoundException): Station not found.`

`ToString()` of an exception adds every property that has a value to that message, one line each.
These lines hold text of the server, which is untrusted, such as the stack trace in `ExtraData`.
The library removes the host, the query, the key and the cookie of your request from them, and the properties keep the text as the server sent it ([the text of an exception](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/095-exceptions.md#the-text-of-an-exception)).

### Know what the library has tried

A call that fails for a reason that may pass is repeated, and you see an exception only when the last try failed or the time ran out:

- A GET is tried again up to three times after a status of 500 or more, 408 or 429, after a failed connection and after an attempt that exceeded `AttemptTimeout`.
  The wait starts at about 2 seconds and grows with each try, with some jitter, and a `Retry-After` header of the server is honoured.
- A POST, PUT, PATCH or DELETE is never repeated, because a repeated change could repeat its effect.
  An upload is such a call, and a download is a GET and is repeated.
  The one exception is a large upload: each chunk before the last is tried again as a GET is, because the server stores it a second time without a second effect.
- Any other status is final at once: a wrong key, a missing permission, a missing station or a rejected value would fail again.
  AzuraCast answers some refusals with status 500, which the documentation of the method names, and a GET with such an answer is tried again like after any server error.
- For an ordinary call, `AttemptTimeout` bounds one try, `TotalRequestTimeout` all tries together until the headers arrive, and `BodyTimeout` the read of the body after them.
  For an upload or a download, `TransferTimeout` alone bounds the time until the headers arrive, retries included, with no attempt timeout, and a wait between tries, a `Retry-After` too, is at most 30 seconds.
  How long a refused connection takes to fail is in [Troubleshoot the client](troubleshoot-the-client.md#the-call-fails-with-a-transport-exception).
- The pipeline of ordinary calls keeps a circuit breaker for each server, and uploads and downloads have none.
  While it is open, an ordinary call fails at once with an [`AzuraCastTransportException`](xref:AzuraCast.Api.Errors.AzuraCastTransportException) that says the circuit breaker is open.
- A watch of the live feed reconnects by itself after a transport, server or rate-limit failure.
  It ends when its attempts are used up, or at once on any other failure ([Watch now playing](watch-now-playing.md#tune-the-reconnects)).

Retry a change yourself only when repeating it is safe, and wait as long as `RetryAfter` says.

### Tell a timeout from a cancellation

A timeout of the library, such as the attempt, the total or the body timeout, is an `AzuraCastTransportException` whose message says `the request timed out`.
Only a body timeout while the body of an error answer is read leaves the exception of the status.
Your own token ends the call with an `OperationCanceledException`, which is a `TaskCanceledException` in practice, as the last `catch` above shows.

### Check the server after a lost upload

When the answer of an upload is lost, with a transport error or a timeout, the file may be on the server already.
This holds for an upload in one request and for the last chunk of a larger one, so look for the file on the server before you upload it again.

### Leave the bugs of your code alone

A method refuses a bad argument with an `ArgumentNullException`, `ArgumentException` or `ArgumentOutOfRangeException` before it sends anything, and these stay the framework's exceptions.
So does the setter of an invalid option ([Connect to an AzuraCast installation](connect-to-an-installation.md)).

### Keep the host out of your log

Where the host or the text of the server must stay out of the log, log the message and not the whole exception.
`Message` is the short form: it names the method, the path, the status and the server's message, and never the host, the query or the key.
`ToString()` adds the inner exception, which is the framework's and can name the host and the port, such as the failed connection of a transport exception.
It adds the properties too, which hold text of the server, and most log providers print it for an exception that you pass to them.

## Check the result

Call a station that does not exist and read the exception:

```csharp
using AzuraCast.Api.Errors;

try
{
    _ = await client.PublicApi.NowPlaying.GetAsync("<unknown short name>", cancellationToken);
}
catch (AzuraCastNotFoundException exception)
{
    Console.WriteLine($"{exception.StatusCode}: {exception.Message}");
}
```

It prints `NotFound: GET /api/nowplaying/<unknown short name> answered 404 (NotFoundException): Station not found.`
For a failure of another kind see [Troubleshoot the client](troubleshoot-the-client.md).

## Related

- [Exceptions](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/095-exceptions.md) lists every trigger, the redaction and the caps.
- [The handler chain](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/100-architecture/065-handler-chain.md#standard-resilience-per-origin) describes the retries and the circuit breaker.
- [Troubleshoot the client](troubleshoot-the-client.md)
- [Log the calls](log-the-calls.md)
- [Trace and measure the calls](trace-and-measure-the-calls.md) counts the failed calls by exception type.
- [Create and store an API key](create-and-store-an-api-key.md)
