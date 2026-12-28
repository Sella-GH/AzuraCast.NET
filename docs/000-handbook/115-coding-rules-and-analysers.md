---
title: Coding rules of the library
type: rules
summary: The C# coding rules that come from the library itself - what a client returns, where endpoint paths and query keys come from, which clock the library reads, and how the log events are kept.
audience: [agent, human]
covers: [src/AzuraCast.NET/Logging/AzuraCastLog.cs, src/AzuraCast.NET/Http/AzuraCastRequestBuilder.cs, src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs, src/AzuraCast.NET/AzuraCastClientFactory.cs, tools/AzuraCast.NET.ModelGenerator/TypeResolver.cs]
last_reviewed: 2026-12-25
status: current
---

# Coding rules of the library

This page completes the [C# coding rules](110-csharp-coding.md) with the rules that come from the library itself: what a client returns, where endpoint paths and query keys come from, which clock it reads and how its log events are kept.
What the analysers RUL0001 to RUL0027 report and skip is in [The RUL analysers for C#](240-rul-analysers.md).

## Collections, expressions and blocks

1. **A public client method that returns a list returns `Task<IReadOnlyList<T>>`** (RUL0003), so every client reads alike.
2. **An explicit `Dispose()` that builds a disposed object on purpose, as the input of a test, is allowed,** because a block could not make one.
3. **The review looks for `Path.Combine`,** because no analyser of the build reports it, and the CodeQL rule `cs/path-combine` does so only in the part [codeql](../500-operations/085-run-codeql-locally.md) ([the rule for paths](110-csharp-coding.md#expressions-and-blocks)).

## Constants

1. **Endpoint paths come from the generated request descriptions,** which take them from the OpenAPI document, never from a literal in a client, because one spelling for each segment keeps a typo from becoming a wrong request.
   The one exception is the path of the live feed, `api/live/nowplaying/sse`.
   It belongs to Centrifugo and is not in the OpenAPI document, so it stays a constant of [AzuraCastNowPlayingWatcher.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs).
2. **The names of parameters, query keys and form parts are constants of the generated [AzuraCastParameterNames.g.cs](../../src/AzuraCast.NET/Operations/AzuraCastParameterNames.g.cs),** never string literals.
   The request builder checks the name against the description of the operation at run time and escapes the key and its value ([AzuraCastRequestBuilder.cs](../../src/AzuraCast.NET/Http/AzuraCastRequestBuilder.cs)).
   The key `cf_connect` of the live feed is the same exception as its path.

## Points in time

1. **RS0030 reports `System.DateTime` and the static clocks in every project that is not a test project,** which are the library, the samples, the AOT check, the model generator, the recorder and the shared test library ([the banned symbols](125-json-and-build-rules.md#the-banned-symbols)).
   It does not bind the `*.Tests` projects and the analysers, so the review checks the [two rules](110-csharp-coding.md#points-in-time) there.
   A source text in a string of a test is no code.
2. **The library reads the `TimeProvider` that the client factory takes from the service container,** or `TimeProvider.System` without one, so an application can replace the clock.
3. **The [model generator](../200-development/135-model-generator.md) maps the format `date-time` to `DateTimeOffset` and stops with an error on a schema that resolves to `DateTime`,** so a new AzuraCast version cannot bring one into the models.

## Argument validation

**A [throw helper](110-csharp-coding.md#argument-validation) is used for a nullable value after a test for a value as well,** for example `ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(timeout, TimeSpan.Zero)`, so every guard reads alike.

## Log events

1. **The log methods of the library are extension methods of the one internal class [AzuraCastLog.cs](../../src/AzuraCast.NET/Logging/AzuraCastLog.cs),** and each sample has its own, for example [Logging.cs](../../samples/AzuraCast.NET.Samples.Console/Logging.cs), because the events of a sample are not those of the library.
2. **Every event of the library has the category `AzuraCast.Api`, an event ID and an event name.**
   The category is the constant `AzuraCastLog.CategoryName` and never the name of a type, so a consumer filters the library by one category and finds an event by its ID.
   Until the next AzuraCast version this departs from the rule for [the category of a log](280-csharp-services.md#the-category-of-a-log) and for the [public API](130-csharp-libraries.md#public-api), because another category breaks the filters of callers.
   The ranges of the IDs and all events with their messages are in the [log events](../400-reference/105-log-events.md), which own the table.
3. **At `Debug` and above a request appears as its method and its path only,** never with its host, its query or its headers ([log records](085-api-key-and-logs.md#log-records-and-exceptions)).
4. **The text of a `Trace` event is built only after `IsEnabled(LogLevel.Trace)` is true,** with `SkipEnabledCheck = true` on the method, because building it is expensive.
