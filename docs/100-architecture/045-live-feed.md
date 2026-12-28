---
title: The live now-playing feed
type: architecture
summary: How WatchAsync follows the now-playing data of stations over the server-sent event stream of Centrifugo, outside the request descriptions, with its silence limits, deduplication and reconnects.
audience: [agent, human]
covers: [src/AzuraCast.NET/PublicApi/NowPlaying/Live/**, src/AzuraCast.NET/PublicApi/NowPlaying/AzuraCastNowPlayingWatchOptions.cs, src/AzuraCast.NET/PublicApi/NowPlaying/AzuraCastPublicNowPlayingApi.cs, src/AzuraCast.NET/Http/AzuraCastHttpSender.cs, src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs]
last_reviewed: 2026-12-24
status: current
---

# The live now-playing feed

This page explains how `WatchAsync` follows the live now-playing feed, and how it notices silence, drops repeats and reconnects.
`WatchAsync` of [AzuraCastPublicNowPlayingApi.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/AzuraCastPublicNowPlayingApi.cs) returns an `IAsyncEnumerable` that runs [AzuraCastNowPlayingWatcher.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs), and the [watch guide](../300-guides/watch-now-playing.md) shows how to use it.
The watcher is the one place that does not use the request description, because the feed is Centrifugo's server-sent event stream and the OpenAPI document does not describe it.

## Parts

- [AzuraCastNowPlayingWatcher.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs) subscribes to the stations, reconnects and turns publications into the items of the sequence.
- [AzuraCastLiveStream.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastLiveStream.cs) is one open connection with a watchdog for silence.
- [AzuraCastLiveJsonContext.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastLiveJsonContext.cs) reads the messages of the stream ([serialisation](055-serialisation.md#the-two-contexts)).
- [AzuraCastNowPlayingWatchOptions.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/AzuraCastNowPlayingWatchOptions.cs) holds the timeout and the limits of the reconnects.

## How they work together

1. The watcher asks the ordinary API for the now-playing data of each station, to learn its short name, and subscribes to the channel `station:<shortcode>`, with the recovery of missed publications on.
2. `SendEventStreamAsync` opens `api/live/nowplaying/sse` with the subscription in the `cf_connect` query value.
   The request is a GET without a key, asks for HTTP/2 and accepts HTTP/1.1, and goes through the transfer twin whose pipeline has no short timeout and no retry for this request.
   `ConnectTimeout` bounds the wait for the headers of one attempt, and a response without the `text/event-stream` content type is an `AzuraCastResponseFormatException`.
   A stream whose compression is damaged is one too, and it ends the sequence.
   Each attempt is one span and one duration named `connectLiveNowPlaying`, which end when the stream is open, because a span over a whole watch would last for days ([telemetry](../400-reference/115-telemetry.md#what-one-call-covers)).
3. [AzuraCastLiveStream.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastLiveStream.cs) parses the events with `SseParser` and the live JSON context ([serialisation](055-serialisation.md#the-two-contexts)).
   Until the first message, the silence limit is `ConnectTimeout`.
   After the first message, the limit is three times the ping interval that the server announced in its connect message, or 75 seconds before it has announced one.
   An announced interval longer than an hour counts as an hour.
   A stream that stays silent past the limit ends as a transport failure.
4. A publication whose data and triggers equal the last one of its channel is dropped, so a recovery does not repeat an update.
5. A failure of kind `AzuraCastTransportException`, [`AzuraCastServerException`](../../src/AzuraCast.NET/Errors/AzuraCastServerException.cs) or [`AzuraCastRateLimitException`](../../src/AzuraCast.NET/Errors/AzuraCastRateLimitException.cs), a stream that ends and a disconnect message of the server without a code or with a reconnect code all lead to a reconnect.
   Every other failure ends the sequence.
   A disconnect message carries a code, and the watcher follows Centrifugo's rule for it: a client reconnects after the codes 3000 to 3499 and 4000 to 4499 and stops after every other code ([client API](https://centrifugal.dev/docs/transports/client_api), [code list](https://centrifugal.dev/docs/server/codes)).
   A disconnect with another code ends the sequence at once with an [`AzuraCastLiveDisconnectedException`](../../src/AzuraCast.NET/Errors/AzuraCastLiveDisconnectedException.cs) that holds the code and the reason, whether or not the connection was healthy, and without a count against `MaxReconnectAttempts`.
   It logs event 2505 and not 1005, and no record at `Debug` or above carries the reason, which is untrusted text of the server.
6. The wait before the next attempt starts at 1 second, doubles with each failure up to `MaxReconnectDelay`, and is then multiplied by a random share of 50 to 100 percent.
   A rate limit or a server error with a `RetryAfter` raises the wait to it when longer, without the random share, capped by `MaxReconnectDelay`.
   The watcher computes the delay itself instead of taking it from Polly, because Polly.Core keeps its backoff calculator internal and its retry state inside one execution, and the watcher yields messages between two failures, which a callback of a pipeline cannot.
   Each wait logs event 1005.
   A connection that delivered a message other than a connect or disconnect message counts as healthy and sets the failure count back to 1, so a feed that works for a while gets its attempts again.
   More than `MaxReconnectAttempts` failures in a row throw the last failure.

`ConnectTimeout`, `MaxReconnectAttempts` and `MaxReconnectDelay` are the properties of [AzuraCastNowPlayingWatchOptions.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/AzuraCastNowPlayingWatchOptions.cs); their defaults are in the [options reference](../400-reference/085-options.md).

## Constraints

- The live connect has no retry in the pipeline, so the watcher alone owns the reconnects and their waits, and `ConnectTimeout` bounds the wait for the headers of an attempt, and then anew the wait for its first message.
  With a retry in both layers, a `Retry-After` of 10 seconds or more would end as a transport timeout before the watcher saw the rate limit, and a shorter one would be waited up to four times.
- The path `api/live/nowplaying/sse` and the query key `cf_connect` are the one exception to the rule that paths and keys come from the request descriptions, because the OpenAPI document does not describe the stream ([constants](../000-handbook/115-coding-rules-and-analysers.md#constants)).
- The code of a disconnect decides on its own whether the watcher reconnects; the pages of Centrifugo do not say whether the rule differs for the unidirectional transports that AzuraCast uses, so applying it there is an inference.
- Every wait of the feed has a bound: `ConnectTimeout` for the headers and then anew for the first message, the silence limit after it, and `MaxReconnectAttempts` for the failures in a row.

## Related

- [The request pipeline](025-request-pipeline.md) for the transfer twin and the error mapping that the feed uses.
- [Serialisation](055-serialisation.md) for the live JSON context.
- [Watch now playing](../300-guides/watch-now-playing.md) for the use of the live feed.
- [Options](../400-reference/085-options.md) for the defaults of the watch options.
- [Telemetry](../400-reference/115-telemetry.md) for the span of a connection attempt.
