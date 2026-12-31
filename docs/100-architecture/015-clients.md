---
title: Clients and connections
type: architecture
summary: How the client facade, the area classes, the connection resolvers, the factory and the dependency injection registration fit together, and how an area method builds and sends one request.
audience: [agent, human]
covers: [src/*/*Client*.cs, src/*/*Connection*.cs, src/*/*Instance*.cs, src/*/*CallContext.cs, src/*/*StationRef.cs, src/*/*OptionsResolver.cs, src/*/*ServiceCollection*.cs, src/**/IAzuraCastStation.cs, src/**/AzuraCastStationScope.cs, src/**/AzuraCastStationUrls.cs, src/**/AzuraCastStationQueueApi.cs, src/**/*OverviewQuery.cs, src/**/*WebhookPayload.cs, src/**/AzuraCastJson.cs, src/**/AzuraCastRequestBuilder.cs, src/**/AzuraCastDateRangeArgument.cs]
last_reviewed: 2026-12-24
status: current
---

# Clients and connections

A client is a thin facade: it holds no state except where its connection comes from, so a consumer makes one wherever it needs one.
This page explains the objects between `client.Station(...).Queue.ListAsync(...)` and the HTTP pipeline, and gives the reasons with each of the [parts](#parts).

## Parts

### The client shape

- [IAzuraCastClient](../../src/AzuraCast.NET/IAzuraCastClient.cs) is the root with `PublicApi`, `Account`, `Admin` and `Station(AzuraCastStationRef)` ([AzuraCastStationRef](../../src/AzuraCast.NET/AzuraCastStationRef.cs)).
- Every area is a public interface, such as [IAzuraCastAccountApi](../../src/AzuraCast.NET/Account/IAzuraCastAccountApi.cs), [IAzuraCastAdminUsersApi](../../src/AzuraCast.NET/Admin/Users/IAzuraCastAdminUsersApi.cs) or [IAzuraCastStationQueueApi](../../src/AzuraCast.NET/Stations/Queue/IAzuraCastStationQueueApi.cs), so a test fakes only the areas that the code under test uses.
  The interface sits in the area's folder, and `IAzuraCastStation` has one property per station area ([IAzuraCastStation.cs](../../src/AzuraCast.NET/Stations/IAzuraCastStation.cs)).
- Each interface has a sealed internal implementation that takes an [AzuraCastClientContext](../../src/AzuraCast.NET/AzuraCastClientContext.cs).
  [AzuraCastApiClient.cs](../../src/AzuraCast.NET/AzuraCastApiClient.cs) makes the `PublicApi`, `Account` and `Admin` objects once, and `Station(...)` makes an [AzuraCastStationScope](../../src/AzuraCast.NET/Stations/AzuraCastStationScope.cs) on each call, which is cheap and holds the station reference.
- [AzuraCastStationRef](../../src/AzuraCast.NET/AzuraCastStationRef.cs) names a station by its ID or its short name, converts implicitly from `long` and `string`, and rejects an ID below one and a name that is empty or a dot segment (`.` or `..`).
  The same record reaches the resolver, so a resolver may keep one key per station.
- [AzuraCastClientContext](../../src/AzuraCast.NET/AzuraCastClientContext.cs) is what every area class holds: the source of the connections, the sender of the requests and the telemetry, which its send methods join for one call ([How an area method is built](#how-an-area-method-is-built)).

### Connections

- [AzuraCastConnection](../../src/AzuraCast.NET/AzuraCastConnection.cs) is an immutable record of the base address, an optional API key and `AllowInsecureHttp`.
  The constructor rejects an address that is not absolute http or https, one with user information, query, fragment or an IPv6 zone ID such as `%25eth0`, an http address unless insecure HTTP is allowed, and a key that a header cannot carry.
  `ToString()` never shows the key.
- [IAzuraCastConnectionResolver](../../src/AzuraCast.NET/IAzuraCastConnectionResolver.cs) supplies the connection of each call, so a consumer keeps its servers and keys where it already has them.
  A consumer that reads many servers, admin keys and station keys from its own database, and changes them while it runs, cannot register a client for each of them at start, so it supplies the connection of each call.
  It receives an [AzuraCastCallContext](../../src/AzuraCast.NET/AzuraCastCallContext.cs) with the scope of the call (public, account, admin or station) and the station, if any.
- Two internal resolvers serve the library's own clients:
  - [AzuraCastFixedConnectionResolver](../../src/AzuraCast.NET/AzuraCastFixedConnectionResolver.cs) returns the same connection for every call.
  - [AzuraCastInstanceConnectionResolver](../../src/AzuraCast.NET/AzuraCastInstanceConnectionResolver.cs) reads the named options of an instance through `IOptionsMonitor`, and builds a new connection only when the monitor returns a different options object.
    A changed configuration therefore applies to the next call of a client that already exists.
- When a resolver throws, or returns no connection, the client throws [AzuraCastConnectionException](../../src/AzuraCast.NET/Errors/AzuraCastConnectionException.cs) with the resolver's exception inside.
  A cancellation by the caller and an [AzuraCastException](../../src/AzuraCast.NET/Errors/AzuraCastException.cs) that the resolver throws pass through as they are.

### The factory and the registration

- [IAzuraCastClientFactory](../../src/AzuraCast.NET/IAzuraCastClientFactory.cs) has five `Create` overloads: for a connection and for a resolver, each with or without [AzuraCastSharedClientOptions](../../src/AzuraCast.NET/AzuraCastSharedClientOptions.cs), and for the name of a registered instance.
  The internal [AzuraCastClientFactory](../../src/AzuraCast.NET/AzuraCastClientFactory.cs) makes each client from a named `HttpClient` of the library, a sender and a context.
  A client of a connection or a resolver uses the shared named client, with the properties that the options of its `Create` call assign and, for the others, the options of the host, read again for each call.
  A client of a name uses the named client of that instance, and `Create(name)` throws `InvalidOperationException` when no such instance is registered.
- [AzuraCastClient](../../src/AzuraCast.NET/AzuraCastClient.cs) is the static entry without dependency injection.
  It builds one private service provider on first use and shares one pipeline for the life of the process, and its `Create` overloads match those of the factory for a connection and a resolver.
- [AzuraCastServiceCollectionExtensions](../../src/AzuraCast.NET/AzuraCastServiceCollectionExtensions.cs) has the registration:
  - `AddAzuraCastClientFactory(configureHttpClients)` registers the factory and the shared HTTP clients.
    `AddAzuraCastClientFactory(configure, configureHttpClients)` and `AddAzuraCastClientFactory(IConfigurationSection, configureHttpClients)` do the same and set the unnamed `AzuraCastSharedClientOptions` of the host, validated on start; the section overload also registers the change token source.
  - `AddAzuraCast(name, Action<AzuraCastClientOptions>)` ([AzuraCastClientOptions](../../src/AzuraCast.NET/AzuraCastClientOptions.cs)) and `AddAzuraCast(name, IConfigurationSection)` register an instance.
    Both register the options validator, validate on start, and register the instance's HTTP clients; the configuration overload also registers the change token source so that a changed section reaches the monitor.
    The validator is registered with `TryAddEnumerable`, because `AddAzuraCast` runs once per instance and the validator must be registered once.
- [AzuraCastInstanceRegistry](../../src/AzuraCast.NET/AzuraCastInstanceRegistry.cs) lives in the service collection while the host is built.
  It records the names, and registers the keyed `IAzuraCastClient` of each name, which asks the factory for `Create(name)`.

## How they work together

### Keyed and unkeyed clients

1. Each instance registers a keyed singleton `IAzuraCastClient` under its name.
2. The first instance also registers an unkeyed `IAzuraCastClient` that forwards to the keyed one, so a host with one server injects the interface without a key.
3. A second instance removes that unkeyed registration again, because an unkeyed client would then be ambiguous; a consumer of several instances must ask for a key.
4. A name that is empty, white space or contains a colon fails with `ArgumentException` ([AzuraCastInstanceName.cs](../../src/AzuraCast.NET/AzuraCastInstanceName.cs)), because the colon separates the name in the names of the HTTP clients.
5. A second registration of the same name fails with `InvalidOperationException`.

### The factory registered twice or after an instance

- An instance registers the factory when it is missing, so `AddAzuraCastClientFactory()` may come before or after the first `AddAzuraCast`.
- The shared HTTP clients take one configuration: a second call with `configureHttpClients` fails with `InvalidOperationException`, and so does one when another `IAzuraCastClientFactory` is registered, because the library does not own its clients then.
  A call without `configureHttpClients` and without options is always allowed.
- The options of the shared clients take one registration too: a second `AddAzuraCastClientFactory` with a delegate or a section for them fails with `InvalidOperationException`, and so does one when another `IAzuraCastClientFactory` is registered.
- The delegate runs on both the client for ordinary calls and its twin for uploads and downloads, as does the delegate of `AddAzuraCast`.
- The registration changes only the HTTP clients of the library, never a client of the host.

### How an area method is built

[AzuraCastStationQueueApi.cs](../../src/AzuraCast.NET/Stations/Queue/AzuraCastStationQueueApi.cs) shows the pattern that every area follows:

1. The method carries `[AzuraCastOperation("operationId")]` ([AzuraCastOperationAttribute.cs](../../src/AzuraCast.NET/Operations/AzuraCastOperationAttribute.cs)), which the contract tests read to compare the methods with the operations of the OpenAPI snapshot ([endpoint coverage](../400-reference/065-endpoint-coverage.md)).
2. It checks a station reference that it takes as a parameter, its bodies and streams, its text path values and that a range with an end has a start ([AzuraCastDateRangeArgument.cs](../../src/AzuraCast.NET/Http/AzuraCastDateRangeArgument.cs)).
3. It makes an [AzuraCastRequestBuilder](../../src/AzuraCast.NET/Http/AzuraCastRequestBuilder.cs) from the generated description of the operation, such as [`StationsQueueOperations.GetQueue`](../../src/AzuraCast.NET/Stations/Queue/StationsQueueOperations.g.cs), and sets the path, query, body or file parts with `With`, `WithBody`, `WithFile`, `WithChunkedFile` and `WithText`.
   Endpoint paths come from the description and nowhere else, and `With` refuses an ID of zero or less.
   A list that the server pages has a second method, marked with `IsPage = true`, which takes the description whose name ends in `Page` and passes its [AzuraCastPageRequest](../../src/AzuraCast.NET/AzuraCastPageRequest.cs) to `WithPage`.
   A list with optional parameters takes them as one query record, `null` for none, and both of its methods take the same record.
   Only the query of the media entries is required, because it names the directory.
   The directories of the media library, which the server does not page, take their one optional parameter directly.
   The overview reports of a station share one query record ([AzuraCastStationReportsOverviewQuery.cs](../../src/AzuraCast.NET/Stations/Reports/AzuraCastStationReportsOverviewQuery.cs)).
4. It passes the station and the finished builder to a send method of the context: `SendAsync` for a typed answer, `SendCheckedAsync` for a batch answer that reports its own success, `SendStatusAsync` for the status envelope, `SendTextAsync`, `SendNoContentAsync` or `SendDownloadAsync`, or `BuildUriAsync` for an address that is not sent.

The send method of the context resolves the connection only then, once, with the scope of the description, and passes it with the builder to the sender, so the whole call, retries included, uses that connection.
No area method resolves a connection itself, so an argument that the method or the builder refuses throws its argument exception before the resolver runs, and a resolver that fails or is slow never hides it ([PathArgumentTests.cs](../../tests/AzuraCast.NET.Tests/Contract/PathArgumentTests.cs)).
Only the live feed resolves with `ResolveAsync` of the context, because its address is not built from a description.
Each send method also gives the call its span and its duration ([telemetry](../400-reference/115-telemetry.md)), from before the resolver runs until the caller gets the answer, because only the context sees the resolver, the sending and the check of a batch answer.
The context resolves, not the sender, so the sender stays the transport of one request to one connection, which its tests drive with a connection of their own and no resolver.
[Request pipeline](025-request-pipeline.md) describes what the sender does with the request.
A few public methods have no mark because they compose other calls or build an address, such as the start and stop wrappers of broadcasting and the album art addresses.

### Helpers without API calls

- [AzuraCastStationUrls](../../src/AzuraCast.NET/Stations/AzuraCastStationUrls.cs) is a static class that builds the public addresses of a station (listen address of a mount point, HLS playlists, public player) from the base address and the short name.
  It sends no request and does not check that an address exists.
- [AzuraCastWebhookPayload](../../src/AzuraCast.NET/Stations/Webhooks/AzuraCastWebhookPayload.cs) parses the body of a call of the generic webhook into the now-playing model, from bytes or a stream.
  The library hosts no endpoint, and the [webhook guide](../300-guides/receive-webhooks.md) shows the consumer's side.
- [AzuraCastJson](../../src/AzuraCast.NET/Serialization/AzuraCastJson.cs) hands an application the read-only JSON options of the library, with which it serialises a model itself ([Serialisation](055-serialisation.md#serialisation-by-an-application)).

## Constraints

- A client keeps no cache and no per-server state, so a consumer needs no client cache and a resolver may change its answer at any time.
- A key reaches a request only through its connection, and the pipeline withholds it from another origin ([request pipeline](025-request-pipeline.md)).
- The library does not wait for a long-running change such as a station start or an update: the consumer waits and asks again.
- The area interfaces are public and fakeable, and their implementations stay internal and sealed.
- A new operation changes one interface, one class and one generated description, or two methods and two descriptions for a paged list ([add an endpoint](../200-development/155-add-an-endpoint.md)).

## Related

- [Architecture overview](005-overview.md)
- [Request pipeline](025-request-pipeline.md)
- [Serialisation](055-serialisation.md)
- [Options](../400-reference/085-options.md)
- [Exceptions](../400-reference/095-exceptions.md)
- [Log events](../400-reference/105-log-events.md)
- [Telemetry](../400-reference/115-telemetry.md)
