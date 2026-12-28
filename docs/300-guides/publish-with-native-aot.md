---
title: Publish with native AOT and trimming
type: guide
summary: Publish an application that uses the library with native AOT or trimming, know that the library needs no extra setting, and serialise its models with its options or a JSON context of your own.
audience: [agent, human]
covers: [src/AzuraCast.NET/AzuraCast.NET.csproj, src/AzuraCast.NET/Serialization/**, tests/AzuraCast.NET.AotCheck/**, Directory.Build.props]
last_reviewed: 2026-12-25
status: current
---

# Publish with native AOT and trimming

The library is AOT-compatible and trimmable, so an application that uses it can publish as native code or as a trimmed assembly set.
Use this guide to set that up, to know what the library does for you and to serialise its models with its options or a JSON context of your own.

## Before you start

- A project that targets net10.0 or net11.0 and a client from it ([Connect to an AzuraCast installation](connect-to-an-installation.md)).
- The linker of native AOT for the machine that publishes: the C++ build tools of Visual Studio on Windows, `clang` and `zlib1g-dev` on Linux, Xcode on macOS.
  A trimmed publish needs none of them.

## Steps

### Set the property

In the project file of your application:

```xml
<PropertyGroup>
  <PublishAot>true</PublishAot>
</PropertyGroup>
```

Use `PublishTrimmed` instead for a self-contained trimmed publish that stays managed code.
The library needs nothing else: no trimmer roots, no descriptor file and no reflection settings.

### Register and call as usual

The library reads every answer and writes every request with source-generated JSON, `AddAzuraCast(name, section)` binds the options with a generated binder and not with reflection, and [`AzuraCastWebhookPayload`](xref:AzuraCast.Api.Stations.Webhooks.AzuraCastWebhookPayload) reads a webhook body with the same JSON.
Your own code stays your own concern: it must not use reflection-based JSON or binding for your types.

### Serialise the models yourself

To serialise a model yourself, for example to cache a now-playing object or to return it from an endpoint of your own, use the options of the library or a JSON context of your own.
A record of your own with the few fields that you keep is the more stable thing to cache, because a model of the library may change with the API.

[`AzuraCastJson.Options`](xref:AzuraCast.Api.Serialization.AzuraCastJson.Options) are the read-only options with which the library reads and writes its models, so they need no context of yours.
Ask them for the type information of the model and pass it to `JsonSerializer`, because its overloads that take options use reflection:

```csharp
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.Serialization;

JsonTypeInfo<AzuraCastNowPlaying> info = AzuraCastJson.Options.GetTypeInfo<AzuraCastNowPlaying>();
string json = JsonSerializer.Serialize(nowPlaying, info);
AzuraCastNowPlaying? cached = JsonSerializer.Deserialize(json, info);
```

The generic `GetTypeInfo<T>` is part of System.Text.Json 11, which the package of the library brings on net10.0, so the call is the same on both frameworks.

The options know the types of the library and no other, so a record of yours that holds a model needs a context of your own.

A context of your own lists the model, or the record of yours that holds it, and sets the naming and the enums of the API:

```csharp
using System.Text.Json.Serialization;

using AzuraCast.Api.PublicApi.NowPlaying;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower, UseStringEnumConverter = true)]
[JsonSerializable(typeof(NowPlayingCacheEntry))]
internal sealed partial class NowPlayingCacheContext : JsonSerializerContext;

internal sealed record class NowPlayingCacheEntry(DateTimeOffset StoredAt, AzuraCastNowPlaying NowPlaying);
```

The converters that the models name in their attributes, such as [`AzuraCastUnixSecondsConverter`](xref:AzuraCast.Api.Serialization.AzuraCastUnixSecondsConverter) for the dates, are public, so the generator of your project uses them and needs no converter of yours.
Without the naming policy the context fails to read the JSON of AzuraCast ([Troubleshoot the client](troubleshoot-the-client.md#a-model-of-the-library-in-a-json-context-of-your-own-fails-to-read)).

A trial on 2026-12-20 published a console app with native AOT on net11.0 and net10.0.
Both ways read and wrote [`AzuraCastNowPlaying`](xref:AzuraCast.Api.PublicApi.NowPlaying.AzuraCastNowPlaying), [`AzuraCastStationMedia`](xref:AzuraCast.Api.Stations.Media.AzuraCastStationMedia) and [`AzuraCastNowPlayingWithLinks`](xref:AzuraCast.Api.PublicApi.NowPlaying.AzuraCastNowPlayingWithLinks), whose links the server may send as an empty list, without a warning.

### Publish and read the result

Publish for the machine that runs the program:

```bash
dotnet publish -c Release -r <runtime identifier>
```

A clean publish shows no warning IL2xxx or IL3xxx, and `IsAotCompatible` in your project shows them in the build too.

## Check the result

Run the published program and make a call.
The repository proves the same for the library: [tests/AzuraCast.NET.AotCheck/](https://github.com/Sella-GH/AzuraCast.NET/blob/main/tests/AzuraCast.NET.AotCheck/) publishes a consumer with native AOT for both frameworks and fails on any IL2xxx or IL3xxx warning from any member of the library.
It reads, writes JSON, uploads, downloads and watches now playing through the client, registers an instance from configuration and reads the models and the unions ([the check](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/500-operations/005-ci.md#the-aot-check)).

## Related

- [Serialisation](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/100-architecture/055-serialisation.md) explains the two contexts and the converters.
- [Native AOT and trimming](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/000-handbook/120-csharp-json-aot-and-analysers.md#native-aot-and-trimming) lists the rules that keep the library compatible, and [the rules of this repository](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/000-handbook/125-json-and-build-rules.md#native-aot-and-trimming) add to them.
- [Troubleshoot the client](troubleshoot-the-client.md)
- [Receive AzuraCast webhooks](receive-webhooks.md)
