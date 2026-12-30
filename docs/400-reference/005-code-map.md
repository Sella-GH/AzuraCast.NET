---
title: Code map
type: reference
summary: Where to look first for every concern of the library, from the projects, the entry point and the request descriptions to the HTTP core, errors, serialisation and the live feed.
audience: [agent, human]
covers: [src/AzuraCast.NET/*.cs, src/AzuraCast.NET/Operations/**, src/AzuraCast.NET/Http/**, src/AzuraCast.NET/Errors/**, src/AzuraCast.NET/Logging/**, src/AzuraCast.NET/Telemetry/**, src/AzuraCast.NET/Serialization/**, src/AzuraCast.NET/PublicApi/NowPlaying/**, samples/*/*.csproj, src/AzuraCast.NET/AzuraCast.NET.csproj, src/CodeRules.Analyzers/*.csproj, tools/AzuraCast.NET.ModelGenerator/*.csproj, Directory.Build.props]
last_reviewed: 2026-12-24
status: current
---

# Code map

This page tells you which file to open first for a concern; it lists locations only, and the reasons are in the [architecture pages](../100-architecture/005-overview.md).
Paths in the library tables are relative to [src/AzuraCast.NET/](../../src/AzuraCast.NET/) (`LIB`), which has the assembly and package name `AzuraCast.NET` and the root namespace `AzuraCast.Api` ([Directory.Build.props](../../Directory.Build.props)).
The rules for files are in [code layout](../000-handbook/070-code-layout.md), and those for folders and namespaces in the [layout of the library](../000-handbook/075-library-layout.md).
The client and area interfaces are in the [code map of the areas](025-code-map-areas.md), and the generated models, the OpenAPI snapshot, the generator, the tests and the scripts in the [code map of the generator, tests and scripts](015-code-map-tooling.md).

## Projects

| Project | Target | What it is |
|---|---|---|
| [src/AzuraCast.NET/](../../src/AzuraCast.NET/) | net10.0, net11.0 | The library and the NuGet package; AOT-compatible and trimmable |
| [samples/AzuraCast.NET.Samples.Console/](../../samples/AzuraCast.NET.Samples.Console/) | net11.0 | The console sample that reads each area once; the only sample that the AOT check publishes ([run it](../200-development/035-run-the-sample.md)) |
| [samples/AzuraCast.NET.Samples.Webhooks/](../../samples/AzuraCast.NET.Samples.Webhooks/) | net11.0 | The ASP.NET Core sample that receives the webhook calls of a station ([guide](../300-guides/receive-webhooks.md#run-the-sample)) |
| [samples/AzuraCast.NET.Samples.NowPlaying/](../../samples/AzuraCast.NET.Samples.NowPlaying/) | net11.0 | The console sample that follows the live feed with `WatchAsync` ([guide](../300-guides/watch-now-playing.md#run-the-sample)) |
| [src/CodeRules.Analyzers/](../../src/CodeRules.Analyzers/) | netstandard2.0 | The Roslyn analysers of the C# rules ([RUL rules](../000-handbook/240-rul-analysers.md)); never part of the package |
| [tools/AzuraCast.NET.ModelGenerator/](../../tools/AzuraCast.NET.ModelGenerator/) | net11.0 | Writes the models, enums, request descriptions and JSON context from the OpenAPI snapshot |

## Entry point and registration

| Concern | File |
|---|---|
| Registration in a host: `AddAzuraCastClientFactory`, with or without `Action<AzuraCastSharedClientOptions>` or an `IConfigurationSection`, `AddAzuraCast(name, Action<AzuraCastClientOptions>)` ([AzuraCastClientOptions](../../src/AzuraCast.NET/AzuraCastClientOptions.cs)), `AddAzuraCast(name, IConfigurationSection)` | [AzuraCastServiceCollectionExtensions.cs](../../src/AzuraCast.NET/AzuraCastServiceCollectionExtensions.cs) |
| Names of the registered instances, the keyed client of each, and the unkeyed client while exactly one instance exists | [AzuraCastInstanceRegistry.cs](../../src/AzuraCast.NET/AzuraCastInstanceRegistry.cs), [AzuraCastInstanceName.cs](../../src/AzuraCast.NET/AzuraCastInstanceName.cs) |
| Clients without a host | [AzuraCastClient.cs](../../src/AzuraCast.NET/AzuraCastClient.cs), a static class whose `Create` takes a connection or a resolver, with or without options |
| The client factory: `Create(AzuraCastConnection)` ([AzuraCastConnection](../../src/AzuraCast.NET/AzuraCastConnection.cs)), `Create(IAzuraCastConnectionResolver)` ([IAzuraCastConnectionResolver](../../src/AzuraCast.NET/IAzuraCastConnectionResolver.cs)), both with or without `AzuraCastSharedClientOptions`, and `Create(string name)` | [IAzuraCastClientFactory.cs](../../src/AzuraCast.NET/IAzuraCastClientFactory.cs), [AzuraCastClientFactory.cs](../../src/AzuraCast.NET/AzuraCastClientFactory.cs) |
| The client: `PublicApi`, `Account`, `Admin` and `Station(AzuraCastStationRef)` ([AzuraCastStationRef](../../src/AzuraCast.NET/AzuraCastStationRef.cs)) | [IAzuraCastClient.cs](../../src/AzuraCast.NET/IAzuraCastClient.cs), [AzuraCastApiClient.cs](../../src/AzuraCast.NET/AzuraCastApiClient.cs) |
| What every area class holds: the connection resolver, the sender and the telemetry, which its send methods join for one call | [AzuraCastClientContext.cs](../../src/AzuraCast.NET/AzuraCastClientContext.cs) |
| Naming a station by ID or short name | [AzuraCastStationRef.cs](../../src/AzuraCast.NET/AzuraCastStationRef.cs) |

## Options

| Concern | File |
|---|---|
| Per-instance options, with their setters | [AzuraCastClientOptions.cs](../../src/AzuraCast.NET/AzuraCastClientOptions.cs) |
| Options of the clients of connections and resolvers, with their setters, and the check of the host's options at each call | [AzuraCastSharedClientOptions.cs](../../src/AzuraCast.NET/AzuraCastSharedClientOptions.cs), [AzuraCastSharedOptionsResolver.cs](../../src/AzuraCast.NET/AzuraCastSharedOptionsResolver.cs) |
| The rules that need several properties, and the generated annotation check | [AzuraCastClientOptionsValidator.cs](../../src/AzuraCast.NET/AzuraCastClientOptionsValidator.cs), [AzuraCastClientOptionsAttributeValidator.cs](../../src/AzuraCast.NET/AzuraCastClientOptionsAttributeValidator.cs) |
| Binding a section and turning a refusal into an `OptionsValidationException` | [AzuraCastOptionFailure.cs](../../src/AzuraCast.NET/AzuraCastOptionFailure.cs) |
| Reporting a reloaded section to the options monitor without throwing out of the reload | [AzuraCastConfigurationChangeTokenSource.cs](../../src/AzuraCast.NET/AzuraCastConfigurationChangeTokenSource.cs), with the token [AzuraCastGuardedChangeToken.cs](../../src/AzuraCast.NET/AzuraCastGuardedChangeToken.cs) |
| Options of the live watch | [AzuraCastNowPlayingWatchOptions.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/AzuraCastNowPlayingWatchOptions.cs) |

Every property, default and rule is in [options](085-options.md).

## Connections and resolvers

| Concern | File |
|---|---|
| The address, key and insecure flag of one installation, as an immutable value | [AzuraCastConnection.cs](../../src/AzuraCast.NET/AzuraCastConnection.cs) |
| The consumer's source of connections, and what a call tells it (area and station) | [IAzuraCastConnectionResolver.cs](../../src/AzuraCast.NET/IAzuraCastConnectionResolver.cs), [AzuraCastCallContext.cs](../../src/AzuraCast.NET/AzuraCastCallContext.cs) |
| The resolver of a fixed connection, and the resolver of a registered instance | [AzuraCastFixedConnectionResolver.cs](../../src/AzuraCast.NET/AzuraCastFixedConnectionResolver.cs), [AzuraCastInstanceConnectionResolver.cs](../../src/AzuraCast.NET/AzuraCastInstanceConnectionResolver.cs) |
| The connection of a registered instance with the options that it was built from | [AzuraCastInstanceConnection.cs](../../src/AzuraCast.NET/AzuraCastInstanceConnection.cs) |

## Request descriptions

The facts of one operation (method, path template, parameters, body kind, answer kind, scope) are generated into the `<Area>Operations.g.cs` files and read through the types of [LIB/Operations/](../../src/AzuraCast.NET/Operations/).

| File | Holds |
|---|---|
| [AzuraCastRequestDescription.cs](../../src/AzuraCast.NET/Operations/AzuraCastRequestDescription.cs), [AzuraCastTypedRequestDescription.cs](../../src/AzuraCast.NET/Operations/AzuraCastTypedRequestDescription.cs) | The description of an operation, and the form typed by its body and answer |
| [AzuraCastRequestParameter.cs](../../src/AzuraCast.NET/Operations/AzuraCastRequestParameter.cs), [AzuraCastParameterLocation.cs](../../src/AzuraCast.NET/Operations/AzuraCastParameterLocation.cs), [AzuraCastParameterType.cs](../../src/AzuraCast.NET/Operations/AzuraCastParameterType.cs) | One path or query parameter, where it goes and how it is written |
| [AzuraCastBodyKind.cs](../../src/AzuraCast.NET/Operations/AzuraCastBodyKind.cs), [AzuraCastResponseKind.cs](../../src/AzuraCast.NET/Operations/AzuraCastResponseKind.cs), [AzuraCastOperationScope.cs](../../src/AzuraCast.NET/Operations/AzuraCastOperationScope.cs) | The kind of body and answer, and who may call (`Public`, `Account`, `Admin`, `Station`) |
| [AzuraCastMultipartContent.cs](../../src/AzuraCast.NET/Operations/AzuraCastMultipartContent.cs), [AzuraCastFormPart.cs](../../src/AzuraCast.NET/Operations/AzuraCastFormPart.cs), [AzuraCastBinaryContent.cs](../../src/AzuraCast.NET/Operations/AzuraCastBinaryContent.cs), [AzuraCastNoContent.cs](../../src/AzuraCast.NET/Operations/AzuraCastNoContent.cs) | The marker types of a multipart body, a binary answer and an empty answer, and one named part of a multipart body with whether it is a file and whether it is required |
| [AzuraCastParameterNames.g.cs](../../src/AzuraCast.NET/Operations/AzuraCastParameterNames.g.cs) | One constant per parameter name of the descriptions, which the clients pass to the request builder instead of a literal |
| [AzuraCastPageRequest.cs](../../src/AzuraCast.NET/AzuraCastPageRequest.cs), [AzuraCastPage.cs](../../src/AzuraCast.NET/AzuraCastPage.cs), [AzuraCastPageLinks.cs](../../src/AzuraCast.NET/AzuraCastPageLinks.cs) | The page that a paged method asks for, the page that it returns and its links |
| [AzuraCastSortOrder.g.cs](../../src/AzuraCast.NET/AzuraCastSortOrder.g.cs) | The direction of a sorted list; the query records of the lists (`*Query.cs`) and the enums of their sort fields (`*SortField.g.cs`) are beside their area or in the nearest common folder |

## HTTP

[LIB/Http/](../../src/AzuraCast.NET/Http/) holds the internal HTTP core:

| File | What it does |
|---|---|
| [AzuraCastHttpClientRegistration.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs) | Registers the named clients and their pipelines: standard resilience for ordinary calls, a timeout and retry pipeline for transfers, the primary handler, the user agent |
| [AzuraCastHttpClientNames.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpClientNames.cs), [AzuraCastHttpClientBuilders.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpClientBuilders.cs) | The fixed client names ([request pipeline](../100-architecture/025-request-pipeline.md)) and the pair of builders a consumer's configuration reaches |
| [AzuraCastStandardPipelineChangeTokenSource.cs](../../src/AzuraCast.NET/Http/AzuraCastStandardPipelineChangeTokenSource.cs) | Makes the pipeline of an instance read its timeouts again |
| [AzuraCastPipelineKeys.cs](../../src/AzuraCast.NET/Http/AzuraCastPipelineKeys.cs), [AzuraCastOrigin.cs](../../src/AzuraCast.NET/Http/AzuraCastOrigin.cs) | The pipeline key of a request (one per origin, never the host), and the one rule for "same origin" (`IsSame`, and `GetKey` for its text) |
| [AzuraCastResilienceLogging.cs](../../src/AzuraCast.NET/Http/AzuraCastResilienceLogging.cs), [AzuraCastTimeoutNames.cs](../../src/AzuraCast.NET/Http/AzuraCastTimeoutNames.cs) | Chains the `Debug` records of retries, the circuit and timeouts onto the callbacks of the pipelines, and names the timeouts |
| [AzuraCastHttpSender.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpSender.cs) | Sends a request and returns a model, a status, text, nothing, a download or an event stream; reads bodies; maps errors |
| [AzuraCastSentRequest.cs](../../src/AzuraCast.NET/Http/AzuraCastSentRequest.cs), [AzuraCastSendTimer.cs](../../src/AzuraCast.NET/Http/AzuraCastSendTimer.cs) | A sent request with its response, disposed together, and the timer that limits a part of a call |
| [AzuraCastRedirectFollower.cs](../../src/AzuraCast.NET/Http/AzuraCastRedirectFollower.cs) | Follows the redirects of a download on the same origin, up to five, with a request that carries no key |
| [AzuraCastRequestBuilder.cs](../../src/AzuraCast.NET/Http/AzuraCastRequestBuilder.cs), [AzuraCastPathArgument.cs](../../src/AzuraCast.NET/Http/AzuraCastPathArgument.cs) | Builds the request of a description with every path and query value escaped; checks a value before it goes into a path |
| [AzuraCastDateRangeArgument.cs](../../src/AzuraCast.NET/Http/AzuraCastDateRangeArgument.cs), [AzuraCastSortFields.cs](../../src/AzuraCast.NET/Http/AzuraCastSortFields.cs) | Refuses a range with an end and no start; the fields of the lists that sort by one field alone |
| [AzuraCastRequestOptions.cs](../../src/AzuraCast.NET/Http/AzuraCastRequestOptions.cs) | The keys under which a request carries its connection, its kind, whether it sends the key, its cookie, its transfer timeout and the switch for sensitive data |
| [AzuraCastApiKeyHandler.cs](../../src/AzuraCast.NET/Http/AzuraCastApiKeyHandler.cs), [AzuraCastKeyHandlerFilter.cs](../../src/AzuraCast.NET/Http/AzuraCastKeyHandlerFilter.cs) | Adds the `X-API-Key` header only to a request on the origin of its connection, behind every handler of a consumer, and removes it after the send; the trace handler [AzuraCastTraceHandler.cs](../../src/AzuraCast.NET/Http/AzuraCastTraceHandler.cs) stands behind it and writes the `Trace` records of each attempt |
| [AzuraCastCookieHandler.cs](../../src/AzuraCast.NET/Http/AzuraCastCookieHandler.cs), [AzuraCastAnswerCookie.cs](../../src/AzuraCast.NET/Http/AzuraCastAnswerCookie.cs), [AzuraCastCookieArgument.cs](../../src/AzuraCast.NET/Http/AzuraCastCookieArgument.cs) | Carry the session cookie of a passkey registration, which the library never keeps: read it from the answer, check the value that the caller hands back and add the `Cookie` header only on the origin of the connection |
| [AzuraCastUploadContent.cs](../../src/AzuraCast.NET/Http/AzuraCastUploadContent.cs), [AzuraCastDownload.cs](../../src/AzuraCast.NET/Http/AzuraCastDownload.cs) | The streamed file part of an upload that leaves the caller's stream open, and the download the caller disposes |
| [AzuraCastBufferedContent.cs](../../src/AzuraCast.NET/Http/AzuraCastBufferedContent.cs), [AzuraCastFileContent.cs](../../src/AzuraCast.NET/Http/AzuraCastFileContent.cs) | The file part whose bytes are in memory, so its request can be sent again, and the base of both file parts with their media type and report of sent bytes |
| [AzuraCastFilePart.cs](../../src/AzuraCast.NET/Http/AzuraCastFilePart.cs) | The file that the request builder gets for an upload, before it becomes one of the two file parts |
| [AzuraCastUploadChunkReader.cs](../../src/AzuraCast.NET/Http/AzuraCastUploadChunkReader.cs), [AzuraCastUploadChunk.cs](../../src/AzuraCast.NET/Http/AzuraCastUploadChunk.cs) | Reads a stream as the chunks of an upload, and one chunk with the fields of the Flow protocol ([uploads](../100-architecture/035-uploads.md)) |
| [AzuraCastUploadProgress.cs](../../src/AzuraCast.NET/Http/AzuraCastUploadProgress.cs) | Reports the confirmed bytes of an upload to the `IProgress<long>` of the caller, whose failure it logs once and drops |
| [MediaTypeMap.cs](../../src/AzuraCast.NET/Http/MediaTypeMap.cs) | The net10.0 copy of the table of `System.Net.Mime.MediaTypeMap` of .NET 11, which gives an upload without a media type the type of its extension |
| [AzuraCastCountingStream.cs](../../src/AzuraCast.NET/Http/AzuraCastCountingStream.cs) | The read-only view that counts the bytes of a download or an upload while `Debug` is on |
| [AzuraCastUserAgent.cs](../../src/AzuraCast.NET/Http/AzuraCastUserAgent.cs) | The `AzuraCast.NET/<version>` user agent; the version is written at build by the target `WriteAzuraCastVersion` in [AzuraCast.NET.csproj](../../src/AzuraCast.NET/AzuraCast.NET.csproj) |

## Errors

[LIB/Errors/](../../src/AzuraCast.NET/Errors/) holds the public exception types, one file each ([`AzuraCastException`](../../src/AzuraCast.NET/Errors/AzuraCastException.cs) and the types below it), and the internal machinery:

| File | What it does |
|---|---|
| [AzuraCastErrorMapper.cs](../../src/AzuraCast.NET/Errors/AzuraCastErrorMapper.cs), [AzuraCastApiExceptionFactory.cs](../../src/AzuraCast.NET/Errors/AzuraCastApiExceptionFactory.cs) | Map an error answer to its exception subtype |
| [AzuraCastExceptionWrapper.cs](../../src/AzuraCast.NET/Errors/AzuraCastExceptionWrapper.cs) | Decides what is a transport or resolver failure and creates the transport, connection and response format exceptions |
| [AzuraCastErrorKind.cs](../../src/AzuraCast.NET/Errors/AzuraCastErrorKind.cs), [AzuraCastErrorDetails.cs](../../src/AzuraCast.NET/Errors/AzuraCastErrorDetails.cs) | The subtype that an error answer maps to, and what the mapper found out about the answer |
| [AzuraCastRetryAfter.cs](../../src/AzuraCast.NET/Errors/AzuraCastRetryAfter.cs), [AzuraCastMediaType.cs](../../src/AzuraCast.NET/Errors/AzuraCastMediaType.cs), [AzuraCastStatusCodes.cs](../../src/AzuraCast.NET/Errors/AzuraCastStatusCodes.cs) | Read the `Retry-After` header, tell a JSON content type and convert a status to its number |
| [AzuraCastResultFailure.cs](../../src/AzuraCast.NET/Errors/AzuraCastResultFailure.cs) | The exception for a result whose `success` is `false` |
| `AzuraCastErrorBody*.cs`, [AzuraCastValidationMessages.cs](../../src/AzuraCast.NET/Errors/AzuraCastValidationMessages.cs) | Parse the error body and the field messages of a validation error |
| [AzuraCastExceptionText.cs](../../src/AzuraCast.NET/Errors/AzuraCastExceptionText.cs), [AzuraCastShownValues.cs](../../src/AzuraCast.NET/Errors/AzuraCastShownValues.cs), [AzuraCastExtraDataText.cs](../../src/AzuraCast.NET/Errors/AzuraCastExtraDataText.cs) | Write the properties into the text of an exception, with the server's text without the secrets of the request |
| [AzuraCastRequestPath.cs](../../src/AzuraCast.NET/Errors/AzuraCastRequestPath.cs), [AzuraCastRequestRedaction.cs](../../src/AzuraCast.NET/Errors/AzuraCastRequestRedaction.cs), [AzuraCastResponseExcerpt.cs](../../src/AzuraCast.NET/Errors/AzuraCastResponseExcerpt.cs), [AzuraCastText.cs](../../src/AzuraCast.NET/Errors/AzuraCastText.cs), [AzuraCastBodyReader.cs](../../src/AzuraCast.NET/Errors/AzuraCastBodyReader.cs) | Keep host, query, API key and cookie value out of messages, cap their length and read the start of a body |

The tree, triggers and caps are in [exceptions](095-exceptions.md).

## Logging

[AzuraCastLog.cs](../../src/AzuraCast.NET/Logging/AzuraCastLog.cs) declares the log events, each under the category of its class, and [AzuraCastTraceFormat.cs](../../src/AzuraCast.NET/Logging/AzuraCastTraceFormat.cs) writes the URL, the headers and the bodies of the `Trace` events, masked or raw; they are listed in [log events](105-log-events.md).

## Telemetry

[AzuraCastTelemetry.cs](../../src/AzuraCast.NET/Telemetry/AzuraCastTelemetry.cs) holds the activity source, the meter and the histogram, and measures a call; the names and tags are in [telemetry](115-telemetry.md).
Its callers are the send methods of [AzuraCastClientContext.cs](../../src/AzuraCast.NET/AzuraCastClientContext.cs) and the connection attempt of [AzuraCastNowPlayingWatcher.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs).

## Serialisation

[LIB/Serialization/](../../src/AzuraCast.NET/Serialization/) (the folder keeps the API's spelling):

| File | What it does |
|---|---|
| [AzuraCastJsonContext.cs](../../src/AzuraCast.NET/Serialization/AzuraCastJsonContext.cs) | The hand-written half of the source-generated context of the models: its options, and the options that write only the properties of a request record that were set |
| [AzuraCastJson.cs](../../src/AzuraCast.NET/Serialization/AzuraCastJson.cs) | The public read-only options of the context, with which an application serialises a model |
| [AzuraCastJsonContext.g.cs](../../src/AzuraCast.NET/Serialization/AzuraCastJsonContext.g.cs) | The generated half: the `[JsonSerializable]` registrations and the type-info properties of the request types |
| [IAzuraCastRequestBody.cs](../../src/AzuraCast.NET/Serialization/IAzuraCastRequestBody.cs), [RequestPropertySet.cs](../../src/AzuraCast.NET/Serialization/RequestPropertySet.cs) | Mark a request record and track which of its properties were set |
| [AzuraCastUnixSecondsConverter.cs](../../src/AzuraCast.NET/Serialization/AzuraCastUnixSecondsConverter.cs) | Unix seconds as `DateTimeOffset` |
| [AzuraCastPhpEmptyArrayDictionaryConverter.cs](../../src/AzuraCast.NET/Serialization/AzuraCastPhpEmptyArrayDictionaryConverter.cs), [AzuraCastPhpEmptyArrayObjectConverter.cs](../../src/AzuraCast.NET/Serialization/AzuraCastPhpEmptyArrayObjectConverter.cs), [AzuraCastLenientEnumListConverter.cs](../../src/AzuraCast.NET/Serialization/AzuraCastLenientEnumListConverter.cs) | PHP's `[]` for an empty map or object, and a list of enum values with entries that the enum does not have, such as `[""]` for an empty list |
| [AzuraCastLenientEnumConverter.cs](../../src/AzuraCast.NET/Serialization/AzuraCastLenientEnumConverter.cs) | A setting with a value that the enum does not have, read as the default of the enum |
| [EnumText.cs](../../src/AzuraCast.NET/Serialization/EnumText.cs) | Whether an enum writes a text, for the two lenient enum converters |
| [AzuraCastLenientStringListConverter.cs](../../src/AzuraCast.NET/Serialization/AzuraCastLenientStringListConverter.cs) | The labels of a chart, among which PHP turns one of digits into a number |
| [AzuraCastLenientStringConverter.cs](../../src/AzuraCast.NET/Serialization/AzuraCastLenientStringConverter.cs), [AzuraCastLenientBooleanConverter.cs](../../src/AzuraCast.NET/Serialization/AzuraCastLenientBooleanConverter.cs) | The texts and switches of a webhook configuration, which the server answers as a client saved them, the label of a chart value, and the custom field of a bulk preview |

## Live feed

| File | What it does |
|---|---|
| [AzuraCastNowPlayingWatcher.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs) | Opens the live feed for a set of stations, reconnects and turns publications into updates |
| [AzuraCastLiveStream.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastLiveStream.cs) | One open connection with a watchdog for silence |
| [AzuraCastLiveSession.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastLiveSession.cs), [AzuraCastLastPublication.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastLastPublication.cs), [AzuraCastLiveEnding.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastLiveEnding.cs) | The state of a subscription that outlives a reconnect, the last publication of a channel, which tells a repeated one, and how a connection ended |
| [AzuraCastLiveJsonContext.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastLiveJsonContext.cs) and the remaining `AzuraCastLive*.cs` files | The JSON context and the message types of the feed, which the OpenAPI document does not describe |
| [AzuraCastNowPlayingUpdate.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/AzuraCastNowPlayingUpdate.cs) | What `WatchAsync` yields |

The consumer guide is [watch now playing](../300-guides/watch-now-playing.md).
