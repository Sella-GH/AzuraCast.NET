---
title: Connect to AzuraCast
type: guide
summary: Install the package, register an installation from configuration, the environment or code, get the client in every way, use several installations and change the HTTP client.
audience: [agent, human]
covers: [src/AzuraCast.NET/AzuraCastServiceCollectionExtensions.cs, src/AzuraCast.NET/AzuraCastClient.cs, src/AzuraCast.NET/AzuraCastClientOptions*.cs, src/AzuraCast.NET/AzuraCastInstanceRegistry.cs, src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs]
last_reviewed: 2026-12-30
status: current
---

# Connect to AzuraCast

The library talks to AzuraCast through one object, the [`IAzuraCastClient`](xref:AzuraCast.Api.IAzuraCastClient).
You register your installation once when your application starts, and then ask for the client wherever you need it.

Start with the package:

```bash
dotnet add package AzuraCast.NET
```

## Register the client

Call `AddAzuraCast` in `Program.cs` with a name for the installation.
Its options come from the configuration or from your code:

# [Configuration](#tab/configuration)

```csharp
using AzuraCast.Api;

builder.Services.AddAzuraCast("main", builder.Configuration.GetSection("AzuraCast:Main"));
```

Then add the section to `appsettings.json`, or set the environment variable `AzuraCast__Main__BaseAddress`:

```json
{
  "AzuraCast": {
    "Main": {
      "BaseAddress": "https://<azuracast host>/",
      "AttemptTimeout": "00:00:05"
    }
  }
}
```

# [Code](#tab/code)

```csharp
using AzuraCast.Api;

builder.Services.AddAzuraCast("main", options =>
{
    options.BaseAddress = new Uri("https://<azuracast host>/");
    options.AttemptTimeout = TimeSpan.FromSeconds(5);
});
```

---

Only `BaseAddress` is required, and [`AzuraCastClientOptions`](xref:AzuraCast.Api.AzuraCastClientOptions) lists every other option with its default.
A wrong value stops your host when it starts, with a message that names the option.
Most calls also need an [API key](create-and-store-an-api-key.md), which does not belong in `appsettings.json`.

> [!WARNING]
> `AllowInsecureHttp` allows an `http://` address, which sends the API key in clear text.
> Use it for a local test server only.

## Get the client

Take the client as a constructor parameter, as you do with every other service:

```csharp
using AzuraCast.Api;
using AzuraCast.Api.PublicApi.NowPlaying;

public sealed class Radio(IAzuraCastClient client)
{
    public async Task PrintStationsAsync(CancellationToken cancellationToken)
    {
        foreach (AzuraCastNowPlayingStation station in await client.PublicApi.Stations.ListAsync(cancellationToken))
        {
            Console.WriteLine(station.Name);
        }
    }
}
```

When you know the name only at run time, ask the [`IAzuraCastClientFactory`](xref:AzuraCast.Api.IAzuraCastClientFactory) instead:

```csharp
using AzuraCast.Api;

IAzuraCastClient client = factory.Create("main");
```

## Use several installations

Call `AddAzuraCast` once for each installation, and ask for each client by its name:

```csharp
using AzuraCast.Api;
using Microsoft.Extensions.DependencyInjection;

public sealed class Radios(
    [FromKeyedServices("main")] IAzuraCastClient main,
    [FromKeyedServices("backup")] IAzuraCastClient backup)
{
}
```

`factory.Create("backup")` works here too.
From the second installation on, a plain `IAzuraCastClient` is no longer registered, because nobody could tell which one it means.

## Connect without a host

A script or a small tool has no dependency injection, so it creates its client directly:

```csharp
using AzuraCast.Api;

IAzuraCastClient client = AzuraCastClient.Create(new AzuraCastConnection(new Uri("https://<azuracast host>/"), apiKey));
```

Such a client writes no logs.
If your application keeps its servers and keys in a database, read [Connect at run time](connect-at-run-time.md) instead.

## Change the HTTP client

The last argument of `AddAzuraCast` gives you the HTTP client of the library.
You can add a message handler, set a proxy or limit the size of an answer:

```csharp
using System.Net;

using AzuraCast.Api;

builder.Services.AddTransient<TraceIdHandler>();
builder.Services.AddAzuraCast("main", builder.Configuration.GetSection("AzuraCast:Main"), http =>
{
    http.AddHttpMessageHandler<TraceIdHandler>();
    http.UseSocketsHttpHandler((handler, _) => handler.Proxy = new WebProxy("http://<proxy host>:8080"));
    http.ConfigureHttpClient(client => client.MaxResponseContentBufferSize = 16 * 1024 * 1024);
});
```

Your handler runs before the library adds the API key, so it never sees the key.
Do not replace the primary handler, because the library turns off redirects and cookies there.
