---
title: Architecture overview
type: architecture
summary: The projects of the solution, the package and its namespace, how the code is split into area folders, what is generated and what is hand-written, and how a consumer calls the API end to end.
audience: [agent, human]
covers: [AzuraCast.NET.slnx, Directory.Build.props, src/AzuraCast.NET/AzuraCast.NET.csproj, src/AzuraCast.NET/AzuraCastServiceCollectionExtensions.cs, src/AzuraCast.NET/AzuraCastClient.cs, src/AzuraCast.NET/IAzuraCastClient.cs, samples/AzuraCast.NET.Samples.Console/Program.cs, samples/AzuraCast.NET.Samples.Console/SampleService.cs]
last_reviewed: 2026-12-24
status: current
---

# Architecture overview

AzuraCast.NET is one NuGet package that calls the web radio API of [AzuraCast](https://github.com/AzuraCast/AzuraCast) with typed models, one exception tree and an HTTP pipeline that keeps every server apart.
This page is the map: which projects exist, where the library's code lives, what a tool writes, and how a consumer reaches an endpoint.
The other architecture pages and the references go deeper; the links are at the end.

## Parts

### Projects

The [code map](../400-reference/005-code-map.md#projects) owns the list of projects with their targets and jobs (the library, the samples, the analysers and the model generator), and the [code map of the tests](../400-reference/015-code-map-tooling.md#tests) lists the test projects.

The projects are listed in [AzuraCast.NET.slnx](../../AzuraCast.NET.slnx).
The library's [project file](../../src/AzuraCast.NET/AzuraCast.NET.csproj) targets both frameworks, net10.0 gets polyfills for the APIs that only .NET 11 offers, and only a behaviour of the runtime sits behind `NET11_0_OR_GREATER` ([two frameworks with one compiler](../000-handbook/105-language-features.md#two-frameworks-with-one-compiler)).

### Package, assembly and namespace

The package ID and the assembly are `AzuraCast.NET`, and the root namespace is `AzuraCast.Api`, which [Directory.Build.props](../../Directory.Build.props) sets as `RootNamespace`.
A consumer therefore installs `AzuraCast.NET` and writes `using AzuraCast.Api;`.
The root is not the package name, so a consumer's `using` directives carry no `NET` segment ([namespaces](../000-handbook/075-library-layout.md#namespaces)).
The version of the package follows the AzuraCast version that the OpenAPI snapshot describes ([the version scheme](../500-operations/025-releases.md#the-version-scheme)).

### Area folders

The area folders follow the tags of the API, the other folders hold the machinery, and every namespace equals its folder.
The [code layout](../000-handbook/075-library-layout.md#folders) owns the folder rules and the contents of an area folder, so this page lists only the namespaces.

| Folder | Namespace |
|---|---|
| [Account/](../../src/AzuraCast.NET/Account/) | `AzuraCast.Api.Account` |
| [Admin/](../../src/AzuraCast.NET/Admin/) | `AzuraCast.Api.Admin` |
| [PublicApi/](../../src/AzuraCast.NET/PublicApi/) | `AzuraCast.Api.PublicApi` |
| [Stations/](../../src/AzuraCast.NET/Stations/) | `AzuraCast.Api.Stations` |
| [Operations/](../../src/AzuraCast.NET/Operations/) | `AzuraCast.Api.Operations` |
| [Http/](../../src/AzuraCast.NET/Http/) | `AzuraCast.Api.Http` |
| [Errors/](../../src/AzuraCast.NET/Errors/) | `AzuraCast.Api.Errors` |
| [Serialization/](../../src/AzuraCast.NET/Serialization/) | `AzuraCast.Api.Serialization` |
| [Logging/](../../src/AzuraCast.NET/Logging/) | `AzuraCast.Api.Logging` |
| [Telemetry/](../../src/AzuraCast.NET/Telemetry/) | `AzuraCast.Api.Telemetry` |

The now-playing area is in [PublicApi/NowPlaying/](../../src/AzuraCast.NET/PublicApi/NowPlaying/), and the live feed with its own JSON context is in [PublicApi/NowPlaying/Live/](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/).
The helpers [AzuraCastStationUrls.cs](../../src/AzuraCast.NET/Stations/AzuraCastStationUrls.cs) and [AzuraCastWebhookPayload.cs](../../src/AzuraCast.NET/Stations/Webhooks/AzuraCastWebhookPayload.cs) are in `Stations/`.

### Generated and hand-written code

- **Generated** files end in `.g.cs` and are committed: the models, the request records, the enums, the request descriptions of every operation, and the JSON context's list of types.
  The generator reads the OpenAPI snapshot and its patch file, so a defect of the document is fixed in the patch file and never in a generated file ([guide](../200-development/135-model-generator.md#fix-a-document-defect-with-a-patch)).
  The models are generated because hand-typed schemas drift from the document, and the output of general OpenAPI generators does not fit: its models are mutable and all-nullable, and its serialiser replaces the source-generated context that Native AOT needs.
- **Hand-written** are the area interfaces and classes, the client root, the factory and the registration, the HTTP core, the errors, the converters and the helpers.
  A hand-written area method names its operation and uses the generated description of it instead of a path of its own.
  The public methods stay hand-written, because their names, overloads and documentation need judgement that the OpenAPI document does not carry.

## How they work together

A consumer reaches an endpoint in three steps: get a client, pick an area, call a method.

1. **Get a client.**
   - With dependency injection, [AddAzuraCast](../../src/AzuraCast.NET/AzuraCastServiceCollectionExtensions.cs) registers an instance by name with its options and a keyed [`IAzuraCastClient`](../../src/AzuraCast.NET/IAzuraCastClient.cs) of that name.
   - [AddAzuraCastClientFactory](../../src/AzuraCast.NET/AzuraCastServiceCollectionExtensions.cs) registers only [IAzuraCastClientFactory](../../src/AzuraCast.NET/IAzuraCastClientFactory.cs), which makes a client for a connection or a resolver that the consumer supplies at run time.
   - Without a service collection, the static [AzuraCastClient](../../src/AzuraCast.NET/AzuraCastClient.cs) makes clients from a connection or a resolver.
2. **Pick an area.** [IAzuraCastClient](../../src/AzuraCast.NET/IAzuraCastClient.cs) has `PublicApi`, `Account`, `Admin` and `Station(station)`: every root area has methods, and `PublicApi`, `Admin` and `Station(station)` also have one property per area.
3. **Call a method.** An area method builds the request from its generated description, and the client context resolves the connection and sends the request through the HTTP pipeline ([clients](015-clients.md), [request pipeline](025-request-pipeline.md)).

The console sample [Program.cs](../../samples/AzuraCast.NET.Samples.Console/Program.cs) registers one named instance from the configuration section `AzuraCast`, and [SampleService.cs](../../samples/AzuraCast.NET.Samples.Console/SampleService.cs) takes the keyed client:

```csharp
// Registration (the options come from user secrets or configuration, never from code that is committed).
builder.Services.AddAzuraCast("sample", builder.Configuration.GetSection("AzuraCast"));

// Use: inject the keyed client, then call area.Method.
public sealed class Reader([FromKeyedServices("sample")] IAzuraCastClient client)
{
    public async Task ReadAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<AzuraCastNowPlaying> nowPlaying = await client.PublicApi.NowPlaying.ListAsync(cancellationToken);
        AzuraCastAccountMe me = await client.Account.GetMeAsync(cancellationToken);
        IReadOnlyList<AzuraCastStationMedia> media = await client.Station("my_radio").Media.ListAsync(cancellationToken: cancellationToken);
    }
}
```

A host that reads its servers from a database injects `IAzuraCastClientFactory` and calls `Create` with a connection or a resolver.
A script without dependency injection writes `AzuraCastClient.Create(new AzuraCastConnection(new Uri("https://<azuracast host>/"), "<api key>"))` ([AzuraCastConnection](../../src/AzuraCast.NET/AzuraCastConnection.cs)).
A failure of any call is an exception of the [tree in Errors/](../../src/AzuraCast.NET/Errors/), and the [watch guide](../300-guides/watch-now-playing.md) covers the live feed.

## Constraints

- The library stays AOT-compatible and trimmable, so every serialised type is registered in a source-generated JSON context ([serialisation](055-serialisation.md), [AOT and trimming](../000-handbook/120-csharp-json-aot-and-analysers.md#native-aot-and-trimming)).
- Every public type carries the `AzuraCast` prefix ([names](../000-handbook/075-library-layout.md#names)) and lives in the file named after it ([types and names](../000-handbook/110-csharp-coding.md#types-and-names)).
- A type of the API goes into the folder of the area that uses it ([folders](../000-handbook/075-library-layout.md#folders)), never into a folder of its kind ([folders and namespaces](../000-handbook/130-csharp-libraries.md#folders-and-namespaces)).
- Within one AzuraCast version no change of the public API breaks a caller ([compatibility](../000-handbook/135-library-api.md#compatibility)).

## Related

- [Clients and connections](015-clients.md)
- [Request pipeline](025-request-pipeline.md)
- [The handler chain](065-handler-chain.md)
- [The live now-playing feed](045-live-feed.md)
- [Serialisation](055-serialisation.md)
- [Code map](../400-reference/005-code-map.md)
- [Code map of the areas](../400-reference/025-code-map-areas.md)
- [Endpoint coverage](../400-reference/065-endpoint-coverage.md)
- [Options](../400-reference/085-options.md)
- [Exceptions](../400-reference/095-exceptions.md)
- [Log events](../400-reference/105-log-events.md)
- [Telemetry](../400-reference/115-telemetry.md)
- [Dependencies](../400-reference/045-dependencies.md)
