---
title: Native AOT and trimming
type: guide
summary: Publish an application that uses the library as native code or trimmed, and serialise the models of the library without reflection.
audience: [agent, human]
covers: [src/AzuraCast.NET/AzuraCast.NET.csproj, src/AzuraCast.NET/Serialization/**, tests/AzuraCast.NET.AotCheck/**]
last_reviewed: 2026-12-30
status: current
---

# Native AOT and trimming

The library works with native AOT and with trimming, and needs no extra setting for either.

## Publish the application

Choose one in the project file of your application:

# [Native AOT](#tab/aot)

```xml
<PropertyGroup>
  <PublishAot>true</PublishAot>
</PropertyGroup>
```

# [Trimming](#tab/trimming)

```xml
<PropertyGroup>
  <PublishTrimmed>true</PublishTrimmed>
</PropertyGroup>
```

---

Then publish for the system that your application runs on:

```bash
dotnet publish -c Release -r <runtime identifier>
```

Native AOT also needs a C++ toolchain on the machine that publishes, which Microsoft lists in its [prerequisites](https://learn.microsoft.com/dotnet/core/deploying/native-aot/#prerequisites).
If the build shows a warning that starts with `IL2` or `IL3`, it comes from your own code or from another package.

## Serialise the models yourself

You may want to store a model of the library as JSON, for example in a cache.
Reflection does not work here, so `JsonSerializer` needs the type information, and there are three ways to give it.

**With the options of the library,** which is the shortest way for a single model:

```csharp
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.Serialization;

JsonTypeInfo<AzuraCastNowPlaying> info = AzuraCastJson.Options.GetTypeInfo<AzuraCastNowPlaying>();
string json = JsonSerializer.Serialize(nowPlaying, info);
AzuraCastNowPlaying? cached = JsonSerializer.Deserialize(json, info);
```

**With a JSON context of your own,** when a type of yours holds the model:

```csharp
using System.Text.Json.Serialization;

using AzuraCast.Api.PublicApi.NowPlaying;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower, UseStringEnumConverter = true)]
[JsonSerializable(typeof(CacheEntry))]
internal sealed partial class CacheContext : JsonSerializerContext;

internal sealed record class CacheEntry(DateTimeOffset StoredAt, AzuraCastNowPlaying NowPlaying);
```

Keep both options of the first attribute, because the models of AzuraCast use names such as `is_online`.

**With a record of your own,** when you need only a few values:

```csharp
using System.Text.Json.Serialization;

[JsonSerializable(typeof(CachedSong))]
internal sealed partial class SongContext : JsonSerializerContext;

internal sealed record class CachedSong(string Station, string? Song, DateTimeOffset StoredAt);
```

This is the best choice for data that you keep for long, because the models can change with a new version of AzuraCast.
