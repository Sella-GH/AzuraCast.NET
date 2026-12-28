---
title: Layout of the library
type: rules
summary: The prefix of the public types, the area folders of the library and what goes into each, the root namespace, and how the samples are laid out.
audience: [agent, human]
covers: [Directory.Build.props, .editorconfig, src/AzuraCast.NET/AzuraCastClientContext.cs, src/AzuraCast.NET/Stations/IAzuraCastStation.cs, samples/*/*.csproj]
last_reviewed: 2026-12-25
status: current
---

# Layout of the library

These rules complete the [code layout](070-code-layout.md) and the [folders and namespaces](130-csharp-libraries.md#folders-and-namespaces) of a published library.
The prefix, the area folders and the root namespace bind only the library in [src/AzuraCast.NET/](../../src/AzuraCast.NET/).
Unlike the [general rule](130-csharp-libraries.md#tests-tools-and-samples), the tests, tools and samples need not repeat the area folders, because most of them serve no single area.
For the same reason the tests need not have the folders that [projects and names](270-csharp-tests.md#projects-and-names) and the [tests of the code layout](070-code-layout.md#tests) ask of them.
In every project a namespace follows its folder.

## Names

**Every public type of the library carries the `AzuraCast` prefix.**
The library is used next to many others, and a bare name such as `NotFoundException` collides with theirs.

## Folders

The names of the area folders follow the tags of the API's operations:

- `Account/`
- `Admin/` with one subfolder for each area of the administration
- `PublicApi/` with `NowPlaying/` and `Stations/`
- `Stations/` with one subfolder for each area of a station

Six folders hold the machinery of the library and no kind of model:

- `Serialization/` for the JSON context and the converters
- `Errors/` for the exception tree and the error mapper
- `Http/` for the request builder, the sender and the client registration
- `Logging/` for the log events
- `Telemetry/` for the spans and the duration metric
- `Operations/` for the types of the generated request descriptions

1. **An area has three parts, all in its folder,** so a reader finds the whole area in one place ([code map of the areas](../400-reference/025-code-map-areas.md)):

   - a public interface `IAzuraCast<Area>Api`
   - an internal implementation `AzuraCast<Area>Api` that takes the [`AzuraCastClientContext`](../../src/AzuraCast.NET/AzuraCastClientContext.cs)
   - an internal generated `<Area>Operations.g.cs` with the request descriptions

   The one exception is the root of `Stations/`, where [`IAzuraCastStation`](../../src/AzuraCast.NET/Stations/IAzuraCastStation.cs) and `AzuraCastStationScope` stand in place of the interface and the implementation.

2. **A generated model lives in the folder of the operations that use it.**
   One that several top-level areas use lives in the root folder, and so does one that no operation reaches ([where the output goes](../200-development/135-model-generator.md#where-the-output-goes)).
3. **The root folder holds the entry types of the public API as well:** the client and its factory, the connection, the options and the registration, because a consumer starts there.
4. **An endpoint path comes from the generated request descriptions,** with the one exception that [constants](115-coding-rules-and-analysers.md#constants) names.

## Namespaces

1. **The root namespace is `AzuraCast.Api` and not the name of the project.**
   The name of the package would put a `NET` segment into every `using` directive of a consumer.
   `RootNamespace` in [Directory.Build.props](../../Directory.Build.props) sets it, so the types of the root folder are in `AzuraCast.Api` and those of [Stations/Media/](../../src/AzuraCast.NET/Stations/Media/) in `AzuraCast.Api.Stations.Media`.
2. **The build checks it.**
   `dotnet_style_namespace_match_folder` is `true` and IDE0130 is a warning in the [.editorconfig](../../.editorconfig), so a type in the wrong namespace breaks the build.

## Samples

1. **A sample is one project for each topic in [samples/](../../samples/),** named `AzuraCast.NET.Samples.<Topic>`, without folders and with its project name as the namespace.
   The guide of the topic links its sample.
2. **A sample is never packed or tested,** because it shows a use and is no product.
   It is built, and the [AOT check](../500-operations/005-ci.md#the-aot-check) publishes the console sample with Native AOT too.
3. **A sample reads its settings from user secrets or environment variables under a `UserSecretsId` of its own,** so two samples never share a key by accident.
