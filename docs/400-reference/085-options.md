---
title: Options
type: reference
summary: Every property of the three options classes with its default, range, meaning and the code that reads it, the configuration keys and how an invalid value surfaces.
audience: [agent, human]
covers: [src/AzuraCast.NET/AzuraCast*Option*.cs, src/AzuraCast.NET/AzuraCastClient*.cs, src/AzuraCast.NET/AzuraCast*Connection*.cs, src/AzuraCast.NET/AzuraCastServiceCollectionExtensions.cs, src/AzuraCast.NET/Http/AzuraCastHttp*.cs, src/AzuraCast.NET/PublicApi/NowPlaying/**/*Watch*.cs, src/AzuraCast.NET/PublicApi/NowPlaying/Live/*Stream.cs, samples/AzuraCast.NET.Samples.Console/Program.cs, src/AzuraCast.NET/AzuraCastConfigurationChangeTokenSource.cs, Shared.Build.props]
last_reviewed: 2026-12-24
status: current
---

# Options

This page lists the three options classes of the library, [AzuraCastClientOptions](../../src/AzuraCast.NET/AzuraCastClientOptions.cs), [AzuraCastSharedClientOptions](../../src/AzuraCast.NET/AzuraCastSharedClientOptions.cs) and [AzuraCastNowPlayingWatchOptions](../../src/AzuraCast.NET/PublicApi/NowPlaying/AzuraCastNowPlayingWatchOptions.cs), and how a value is checked.
The facts come from the code, and the registration is in [the code map](005-code-map.md#entry-point-and-registration).

There is no option for compression: the primary handler always accepts every encoding that .NET decompresses, and the library compresses no request ([AzuraCastHttpClientRegistration.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs) `CreatePrimaryHandler`).

## AzuraCastClientOptions

The options of one instance registered by name with `AddAzuraCast`.
A client made from a connection or a resolver by [IAzuraCastClientFactory](../../src/AzuraCast.NET/IAzuraCastClientFactory.cs) takes [AzuraCastSharedClientOptions](#azuracastsharedclientoptions) instead.

| Property | Type | Default | Rule | Meaning |
|---|---|---|---|---|
| `BaseAddress` | `Uri?` | `null` | Required; absolute `http://` or `https://`; no user information, query, fragment or IPv6 zone ID (`[fe80::1%25eth0]`, because the requests lose the zone); an `http://` address needs `AllowInsecureHttp` | The address of the installation, such as `https://<azuracast host>/`; a missing trailing slash is added when the connection is built |
| `ApiKey` | `string?` | `null` | Not empty or white space; printable ASCII without a space (`!` to `~`) only | The API key, or `null` to call without one |
| `AllowInsecureHttp` | `bool` | `false` | none | Allows an `http://` address, which sends the key in clear text |
| `LogSensitiveData` | `bool` | `false` | none | Makes the `Trace` records of the category `AzuraCast.Api` carry the raw data ([the switch](#the-switch-for-sensitive-data)) |
| `AttemptTimeout` | `TimeSpan` | 10 seconds | 1 second to 1 hour | Time one attempt may take until the headers of the answer arrive |
| `TotalRequestTimeout` | `TimeSpan` | 30 seconds | 1 second to 1 hour; not shorter than `AttemptTimeout` | Time all attempts of one call may take together until the headers arrive |
| `BodyTimeout` | `TimeSpan` | 30 seconds | 1 second to 1 hour | Time the body of an answer may take after its headers, for a JSON, text or error body |
| `TransferTimeout` | `TimeSpan` | 30 minutes | 1 second to 1 day | Time one upload or download may take until its headers arrive, retries included; a download that follows redirects has this time for the whole chain, and an upload in chunks for all of its requests |
| `UploadChunkSize` | `int` | 10485760 (10 MiB) | 65536 (64 KiB) to 104857600 (100 MiB) | Most bytes of a file that one request of an upload carries, except for the two imports of a playlist ([Uploads](../100-architecture/035-uploads.md)); the library holds one chunk in memory for each running upload of a larger file or of unknown length. Keep the size below the request limit of the server and of a proxy in front |

Where each value is read:

| Property | Read by |
|---|---|
| `BaseAddress`, `ApiKey`, `AllowInsecureHttp` | `ToConnection()` in [AzuraCastClientOptions.cs](../../src/AzuraCast.NET/AzuraCastClientOptions.cs), called by [AzuraCastInstanceConnectionResolver.cs](../../src/AzuraCast.NET/AzuraCastInstanceConnectionResolver.cs) for each call (rebuilt when the options object changes), by `GetApiAddress` in [AzuraCastHttpClientRegistration.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs) for the base address of the HTTP clients, and by [AzuraCastClientOptionsValidator.cs](../../src/AzuraCast.NET/AzuraCastClientOptionsValidator.cs) when it checks the options |
| `LogSensitiveData` | `GetLogSensitiveData` in [AzuraCastClientFactory.cs](../../src/AzuraCast.NET/AzuraCastClientFactory.cs), which the sender in [AzuraCastHttpSender.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpSender.cs) asks for each message it sends and sets as a request option for the [trace handler](../../src/AzuraCast.NET/Http/AzuraCastTraceHandler.cs); options that cannot be read count as `false`, and the first read as `true` of an instance logs the warning 1006 |
| `AttemptTimeout`, `TotalRequestTimeout` | `ConfigureInstanceResilience` in [AzuraCastHttpClientRegistration.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs): the attempt and total timeouts of the standard pipeline of the ordinary client; the circuit breaker sampling duration is raised to at least twice `AttemptTimeout` |
| `BodyTimeout` | `GetBodyTimeout` in [AzuraCastClientFactory.cs](../../src/AzuraCast.NET/AzuraCastClientFactory.cs), which the sender in [AzuraCastHttpSender.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpSender.cs) asks for each body read and each error body read |
| `TransferTimeout` | `GetTransferTimeout` in [AzuraCastClientFactory.cs](../../src/AzuraCast.NET/AzuraCastClientFactory.cs), which the sender asks once for each upload and download, uses for the timers of `SendDownloadAsync` and of an upload in chunks (`SendChunksAsync`), and carries as the request option `TransferTimeout` of [AzuraCastRequestOptions.cs](../../src/AzuraCast.NET/Http/AzuraCastRequestOptions.cs) on each of its requests, redirects included; `GetClientTimeout` in [AzuraCastHttpClientRegistration.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs) gives that value to the timeout strategy of the transfer pipeline, and `GetTransferTimeout` there gives the pipeline's own value for a request without it; an event stream has no transfer timeout |
| `UploadChunkSize` | `GetUploadChunkSize` in [AzuraCastClientFactory.cs](../../src/AzuraCast.NET/AzuraCastClientFactory.cs), which the sender asks once for each upload of a file that may go in chunks |

An instance whose options are invalid falls back to these defaults, so that the start-up check reports the failure once:
- `LogSensitiveData` off, so its `Trace` records are masked;
- body timeout 30 seconds ([AzuraCastHttpSender.DefaultBodyTimeout](../../src/AzuraCast.NET/Http/AzuraCastHttpSender.cs));
- transfer timeout 30 minutes ([AzuraCastHttpClientRegistration.DefaultTransferTimeout](../../src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs));
- upload chunk size 10 MiB ([AzuraCastHttpSender.DefaultUploadChunkSize](../../src/AzuraCast.NET/Http/AzuraCastHttpSender.cs));
- the standard resilience defaults of the framework package for the attempt and total timeouts ([the code map](005-code-map.md#http) lists the pipeline).

A change that the options monitor reports applies to the next call; the pipelines of the instance are built again at the next call, so the timeouts of a pipeline apply to the first call after the change.

### The switch for sensitive data

`LogSensitiveData` is for development.
With it `true` and the category `AzuraCast.Api` at `Trace`, the log holds the API key, the host and the query of every request, every request and answer header and the bodies, unredacted, so keep such a log out of production logs, documents, issues and bug reports.
With it `false`, the `Trace` records mask the key, show the path with masked query items and write a body as its content type and length, and `Debug` and above never carry that data whatever the value is.
[Log events](105-log-events.md#the-switch-for-sensitive-data) says when the library warns (event 1006) and lists the records and the masking, and the [sample guide](../200-development/035-run-the-sample.md#trace-logging) shows how to turn it on.

## AzuraCastSharedClientOptions

The options of the clients that [IAzuraCastClientFactory](../../src/AzuraCast.NET/IAzuraCastClientFactory.cs) and the static [AzuraCastClient](../../src/AzuraCast.NET/AzuraCastClient.cs) make from a connection or a resolver ([guide](../300-guides/connect-to-an-installation.md#set-the-timeouts-of-clients-made-at-run-time)).
The setters check the ranges as those of `AzuraCastClientOptions` do, and the defaults are the constants named above.

| Property | Type | Default | Rule | Meaning |
|---|---|---|---|---|
| `LogSensitiveData` | `bool` | `false` | none | As for an instance ([the switch](#the-switch-for-sensitive-data)); no effect on a client of the static `AzuraCastClient`, which logs nothing |
| `BodyTimeout` | `TimeSpan` | 30 seconds | 1 second to 1 hour | As for an instance |
| `TransferTimeout` | `TimeSpan` | 30 minutes | 1 second to 1 day | As for an instance, for the uploads too, although every such client shares one transfer pipeline |
| `UploadChunkSize` | `int` | 10485760 (10 MiB) | 65536 (64 KiB) to 104857600 (100 MiB) | As for an instance |

Where a client takes them from:

| Source | Applies to | Read |
|---|---|---|
| `AddAzuraCastClientFactory(Action<AzuraCastSharedClientOptions>, Action<IHttpClientBuilder>?)` or `AddAzuraCastClientFactory(IConfigurationSection, Action<IHttpClientBuilder>?)` in [AzuraCastServiceCollectionExtensions.cs](../../src/AzuraCast.NET/AzuraCastServiceCollectionExtensions.cs) | Every client of a connection or a resolver of the factory, for each property that the options of its `Create` call do not set | The unnamed options of the host, which take one registration, a second one throwing `InvalidOperationException`; `ValidateOnStart()` checks them at host start, and the section overload binds with `AzuraCastOptionFailure.Bind` and registers a change token source |
| `Create(connection, options)` and `Create(resolver, options)` of the factory or of the static `AzuraCastClient` | The client it makes | That object, copied by `Copy()` in [AzuraCastSharedClientOptions.cs](../../src/AzuraCast.NET/AzuraCastSharedClientOptions.cs) with the record of which properties were assigned; an assigned property overrides the one of the host, and a property initialiser does not count as assigned |
| Neither | Every client of the static `AzuraCastClient` and of a host that sets no options | The defaults |

`CreateShared` in [AzuraCastClientFactory.cs](../../src/AzuraCast.NET/AzuraCastClientFactory.cs) gives the sender one function for each value, which takes the property of the `Create` options when it was assigned and else reads `CurrentValue` of the host's options, so a reload of the section applies to the next call of an existing client.
Options of the host that cannot be read count as the defaults in the sender, and [AzuraCastSharedOptionsResolver.cs](../../src/AzuraCast.NET/AzuraCastSharedOptionsResolver.cs) reads them before the resolver of the caller, so the call fails with an `AzuraCastConnectionException`; a client whose `Create` options assign all four properties skips that resolver.
The first read of `LogSensitiveData` as on in a factory, at `Create` or at a call, logs the warning 1007 ([Log events](105-log-events.md#the-switch-for-sensitive-data)).

## AzuraCastNowPlayingWatchOptions

How `WatchAsync` of the public now-playing area connects, waits and gives up ([guide](../300-guides/watch-now-playing.md)).
It is passed to the overload `WatchAsync(stations, options, cancellationToken)`; the overload without options uses a new object with the defaults.
The watch copies the options when it starts, so a later change does not reach it.

| Property | Type | Default | Rule | Meaning | Read by |
|---|---|---|---|---|---|
| `ConnectTimeout` | `TimeSpan` | 30 seconds | 1 second to 1 hour | Time the headers and then the first message of the stream may take | `OpenCoreAsync` in [AzuraCastNowPlayingWatcher.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs), passed to [AzuraCastLiveStream.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastLiveStream.cs) |
| `MaxReconnectAttempts` | `int` | 10 | 0 to 1000; 0 never reconnects | Reconnects in a row after a dropped connection before the last failure is thrown; a connection that receives a ping or an update after its connect reply starts the count again | `WatchAsync` in [AzuraCastNowPlayingWatcher.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs) |
| `MaxReconnectDelay` | `TimeSpan` | 60 seconds | 1 second to 1 hour | Longest wait before a reconnect; the wait starts at about one second, doubles with each attempt and is a random share between half and all of that delay; a longer `Retry-After` of the server replaces the wait, up to this value | `GetDelay`, and `WatchAsync` for a `Retry-After`, in [AzuraCastNowPlayingWatcher.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs) |

`JitterSeed` is internal and makes the delays repeatable in tests.
An open stream has no timeout of its own; the silence limit is three ping intervals of about 25 seconds ([AzuraCastLiveStream.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastLiveStream.cs)).

## Configuration section

`AddAzuraCast(name, IConfigurationSection)` binds the section to the options of the instance with `AzuraCastOptionFailure.Bind` ([AzuraCastOptionFailure.cs](../../src/AzuraCast.NET/AzuraCastOptionFailure.cs)).
The keys are the property names of `AzuraCastClientOptions`, and the section path is the caller's choice; the sample [Program.cs](../../samples/AzuraCast.NET.Samples.Console/Program.cs) binds the section `AzuraCast` and reads `AzuraCast:BaseAddress` and `AzuraCast:ApiKey` from the user secrets that the reader sets ([run the sample](../200-development/035-run-the-sample.md)).
A `TimeSpan` is written as text, such as `00:00:10`, and `1.00:00:00` is one day.
The binding code comes from the configuration binding generator that [Shared.Build.props](../../Shared.Build.props) switches on, so it needs no reflection.
A reloaded section reports its change through a change token source registered with the instance ([AzuraCastConfigurationChangeTokenSource.cs](../../src/AzuraCast.NET/AzuraCastConfigurationChangeTokenSource.cs)).
The options monitor builds the options again inside the reload, so the source keeps a failure of the reloaded options there: `IConfigurationRoot.Reload` returns, and the next call reports the failure.
`AddAzuraCastClientFactory(IConfigurationSection)` binds a section to the options of the shared clients in the same way, with the keys `LogSensitiveData`, `BodyTimeout`, `TransferTimeout` and `UploadChunkSize`, and registers a change token source of its own.

```json
{
  "AzuraCast": {
    "BaseAddress": "https://<azuracast host>/",
    "ApiKey": "<api key>",
    "AllowInsecureHttp": false,
    "LogSensitiveData": false,
    "AttemptTimeout": "00:00:10",
    "TotalRequestTimeout": "00:00:30",
    "BodyTimeout": "00:00:30",
    "TransferTimeout": "00:30:00",
    "UploadChunkSize": 10485760
  }
}
```

The key belongs in user secrets or another secret store, never in a committed file ([security](../000-handbook/080-security.md)).

## How an invalid value surfaces

| Where | Failure |
|---|---|
| A setter in a delegate of `AddAzuraCast(name, Action<AzuraCastClientOptions>)` | `ArgumentException` (`ArgumentOutOfRangeException` for a timeout or the chunk size) that names the property, thrown when the options are first built, which `ValidateOnStart` does at host start |
| A setter in a delegate of `AddAzuraCastClientFactory(Action<AzuraCastSharedClientOptions>, ...)` | `ArgumentOutOfRangeException` that names the property, thrown when the options are first built, which `ValidateOnStart` does at host start |
| A value of the section of `AddAzuraCastClientFactory(IConfigurationSection, ...)` that a setter or the binder refuses | `OptionsValidationException` that names the shared clients, the option and the configuration path and never repeats a value that the binder cannot convert, thrown when the options are first built, which `ValidateOnStart` does at host start |
| A setter of an `AzuraCastSharedClientOptions` passed to `Create` | `ArgumentOutOfRangeException` that names the property, thrown at the assignment |
| A change after start-up that makes the options of the shared clients invalid | The next call of a client that reads them throws `AzuraCastConnectionException` whose inner exception is the options failure, and the reload itself does not throw |
| A value from configuration that a setter or the binder refuses | `OptionsValidationException` that names the instance, the option and the configuration path and never repeats a value that the binder cannot convert |
| The rules that need several properties | `OptionsValidationException` from `AzuraCastClientOptionsValidator` ([AzuraCastClientOptionsValidator.cs](../../src/AzuraCast.NET/AzuraCastClientOptionsValidator.cs)) |
| A change after start-up that makes the options invalid | The next call throws [`AzuraCastConnectionException`](../../src/AzuraCast.NET/Errors/AzuraCastConnectionException.cs) whose inner exception is the options failure, and the reload itself does not throw |

The checks of the validator are the `[Required]` annotation of `BaseAddress` (checked by the generated [AzuraCastClientOptionsAttributeValidator.cs](../../src/AzuraCast.NET/AzuraCastClientOptionsAttributeValidator.cs)), an `http://` address without `AllowInsecureHttp`, and the cross-property rule `TotalRequestTimeout` not shorter than `AttemptTimeout`.
`AddAzuraCast` calls `ValidateOnStart()`, so the host reports a failure when it starts.
The library logs nothing about invalid options, and no message holds the value of the key.
