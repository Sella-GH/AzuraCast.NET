---
title: The handler chain
type: architecture
summary: The handlers that a request passes, how the key handler checks the origin, what the two resilience pipelines do and how the primary handler is set.
audience: [agent, human]
covers: [src/AzuraCast.NET/Http/AzuraCastHttp*.cs, src/AzuraCast.NET/Http/*Handler*.cs, src/AzuraCast.NET/Http/AzuraCastOrigin.cs, src/AzuraCast.NET/Http/*ChangeTokenSource.cs, src/AzuraCast.NET/Http/*Logging.cs, src/AzuraCast.NET/Http/*RequestOptions.cs, src/AzuraCast.NET/AzuraCastClientOptions.cs, src/AzuraCast.NET/Logging/AzuraCastLog.cs]
last_reviewed: 2026-12-24
status: current
---

# The handler chain

This page explains what a request of [the request pipeline](025-request-pipeline.md) passes between its named client and the server, and why.

From the outside in, a request passes:

1. The resilience handler of the client: the standard pipeline for ordinary calls, the transfer pipeline for the twin.
2. Any handler that a consumer added through the configuration of the library's clients, in the order of registration.
3. [AzuraCastApiKeyHandler.cs](../../src/AzuraCast.NET/Http/AzuraCastApiKeyHandler.cs), so the pipeline runs it again for every attempt and no handler of a consumer sees the key.
4. [AzuraCastCookieHandler.cs](../../src/AzuraCast.NET/Http/AzuraCastCookieHandler.cs), which puts the one [cookie of a request](#the-cookie-of-one-request) on it.
5. [AzuraCastTraceHandler.cs](../../src/AzuraCast.NET/Http/AzuraCastTraceHandler.cs), the innermost handler, which writes the `Trace` record 3000 for every attempt and 3001 for every attempt that gets headers, and does nothing while `Trace` is off ([log events](../400-reference/105-log-events.md)).
6. The `SocketsHttpHandler`.

## The key handler and the origin check

[`AzuraCastKeyHandlerFilter`](../../src/AzuraCast.NET/Http/AzuraCastKeyHandlerFilter.cs) adds the key handler to a client only when its name is one of the library's, and it adds it after every handler of the consumer.
The handler first removes any `X-API-Key` header, then adds the key of the connection only when three things hold: the connection has a key, the request options say the description sends the key, and [`AzuraCastOrigin.IsSame`](../../src/AzuraCast.NET/Http/AzuraCastOrigin.cs) finds the request URL on the origin of the connection (scheme, host in its IDN form, and port).
A request that would send the key to another origin goes without it and logs event 1003.
The header is removed again after the send, so a retry or a later reader of the request never sees it.
No other path puts a key on a request: a redirect request and the event stream both set the option to `false`.

## The cookie of one request

The library keeps no cookies, and one operation needs one: AzuraCast finds the challenge of a passkey registration in a session, whose cookie `app_session` the client sends back.
`GetPasskeyRegistrationAsync` reads the cookie from the `Set-Cookie` header of its answer with [AzuraCastAnswerCookie.cs](../../src/AzuraCast.NET/Http/AzuraCastAnswerCookie.cs) and hands the value to the caller.
`RegisterPasskeyAsync` puts it on its request as a request option, and [`AzuraCastCookieHandler`](../../src/AzuraCast.NET/Http/AzuraCastCookieHandler.cs) adds the `Cookie` header only on the origin of the connection.
It removes the header after the send and leaves a `Cookie` header of a consumer's handler as it was.
No other request carries the option, so no other call and no other connection gets the cookie.

## Standard resilience per origin

The client for ordinary calls uses `AddStandardResilienceHandler` of `Microsoft.Extensions.Http.Resilience` and then changes two things for every client and three more for a configured instance.
Retry is switched off for unsafe methods with `DisableForUnsafeHttpMethods()` (POST, PUT, PATCH, DELETE and CONNECT are not retried), and the pipeline is selected per origin ([the named clients and their twins](025-request-pipeline.md#the-named-clients-and-their-twins)).
The timeouts of a configured instance come from its [AzuraCastClientOptions.cs](../../src/AzuraCast.NET/AzuraCastClientOptions.cs): `AttemptTimeout` becomes the attempt timeout, and `TotalRequestTimeout` becomes the total timeout.
The third change is that the circuit breaker's sampling duration is raised to at least twice the attempt timeout, because the framework refuses a sampling duration shorter than that.
Both pipelines write a `Debug` record for each retry and each timeout, the standard pipeline also for each change of its circuit, and the sender does so for its own body, transfer and connect timers ([log events](../400-reference/105-log-events.md)).

Everything else is the default of the framework, which the library does not set, so the library inherits it.
The numbers in the table of this section come from [Microsoft's page on resilience for HTTP clients](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience), and on 2026-12-13 they were compared with the values of a new `HttpStandardResilienceOptions` in `Microsoft.Extensions.Http.Resilience` 10.11.1 (net10.0) and 11.1.0 (net11.0), which agree.
11.1.0 also has an experimental retry budget, which is off by default and which the library does not set:

| Strategy (outermost first) | Default | Set by the library |
|---|---|---|
| Rate limiter | 1000 permits, queue of 0 | no |
| Total request timeout | 30 s | for a configured instance, from `TotalRequestTimeout` |
| Retry | 3 retries, exponential backoff from a 2 s delay with jitter, a `Retry-After` header is honoured | only unsafe methods are excluded |
| Circuit breaker | failure ratio 0.1, minimum throughput 100, sampling duration 30 s, break of 5 s | for a configured instance, sampling duration raised to at least twice the attempt timeout |
| Attempt timeout | 10 s | for a configured instance, from `AttemptTimeout` |

Retry handles a status of 500 or more, 408 and 429, an `HttpRequestException` and a `TimeoutRejectedException`.
Both timeouts end when the response headers arrive, which is why the sender bounds the body read separately.
The standard pipeline of the shared client keeps all the defaults, because its options hold no attempt or total timeout.
A configured instance builds its pipeline again at its next call when its options change ([AzuraCastStandardPipelineChangeTokenSource.cs](../../src/AzuraCast.NET/Http/AzuraCastStandardPipelineChangeTokenSource.cs)), and an instance whose options are invalid keeps the defaults while the start-up check reports the failure.

## The transfer pipeline

The transfer twin has a pipeline named `transfer`, built by hand, with two strategies:

- A timeout of `TransferTimeout` ([options](../400-reference/085-options.md)), which covers the headers of an upload or a download including its retries.
  The sender carries the value of its client as the request option `TransferTimeout` on each upload and download request, redirects included, and the timeout generator takes it before the pipeline's own value, because every client of a connection or a resolver shares one pipeline but has its own options.
  The pipeline sets no attempt timeout.
  For the event stream, a timeout generator returns an infinite timeout instead.
- A retry strategy with the defaults of `HttpRetryStrategyOptions` (the same retried outcomes, backoff and `Retry-After` handling as in the [standard pipeline](#standard-resilience-per-origin)), switched off for unsafe methods, so an upload in one request and the last chunk of an upload are never repeated, and with a longest delay of 30 seconds that also caps a long `Retry-After`.
  A request with the option `IsRepeatable`, a chunk of an upload before the last, is retried like a safe one ([Uploads](035-uploads.md#retries-and-errors)).
  The strategy also skips the event stream of the live feed, whose reconnects belong to the watcher ([the live feed](045-live-feed.md)).

It has no circuit breaker and no rate limiter.

## The primary handler

Both clients use a `SocketsHttpHandler` with these settings:

| Setting | Value | Why |
|---|---|---|
| `AutomaticDecompression` | all methods | The library reads compressed answers; it compresses no request |
| `PooledConnectionLifetime` | 5 minutes | Follows a changed DNS record of the server |
| `AllowAutoRedirect` | `false` | The sender follows redirects itself, for downloads only |
| `UseCookies` | `false` | The shared client serves every connection to a host, so a cookie of one must never travel with another ([the cookie of one request](#the-cookie-of-one-request)) |

## Related

- [The request pipeline](025-request-pipeline.md) for the sender, the named clients, the timeouts and the error mapping.
- [Uploads](035-uploads.md) for the chunks that the transfer pipeline repeats.
- [The live now-playing feed](045-live-feed.md) for the event stream, which goes through the transfer pipeline.
- [Log events](../400-reference/105-log-events.md) for the records of the pipelines and the handlers.
