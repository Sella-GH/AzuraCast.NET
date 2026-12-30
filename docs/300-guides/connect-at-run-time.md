---
title: Connect at run time
type: guide
summary: Make a client from a connection or a resolver, for servers and keys that you keep in a database, and set the options of such clients for the whole host or for one client.
audience: [agent, human]
covers: [src/AzuraCast.NET/IAzuraCastClientFactory.cs, src/AzuraCast.NET/IAzuraCastConnectionResolver.cs, src/AzuraCast.NET/AzuraCastConnection.cs, src/AzuraCast.NET/AzuraCastCallContext.cs, src/AzuraCast.NET/AzuraCastSharedClientOptions.cs, src/AzuraCast.NET/AzuraCastServiceCollectionExtensions.cs]
last_reviewed: 2026-12-30
status: current
---

# Connect at run time

Some applications do not know their servers when they start, for example because the users add them and they live in a database.
The factory then makes a client from an address and a key, without any registration by name.

Register the factory in `Program.cs`:

```csharp
using AzuraCast.Api;

builder.Services.AddAzuraCastClientFactory();
```

If you call `AddAzuraCast` already, the factory is there and you can leave this out.

## One server per client

Give the factory a connection where you need a client:

```csharp
using AzuraCast.Api;

public sealed class Servers(IAzuraCastClientFactory factory)
{
    public IAzuraCastClient Open(Uri address, string? apiKey)
        => factory.Create(new AzuraCastConnection(address, apiKey));
}
```

A client is cheap, so make one whenever you need it and do not cache it.
Without a key it can make the public calls.

## Another key per call

A resolver supplies the connection of each call.
Use one when the address or the key depends on the call, or can change while your application runs.
This resolver has one key for the administration and one for each station:

```csharp
using AzuraCast.Api;
using AzuraCast.Api.Operations;

public sealed class KeyResolver(Uri baseAddress, string adminKey, IReadOnlyDictionary<AzuraCastStationRef, string> stationKeys) : IAzuraCastConnectionResolver
{
    public ValueTask<AzuraCastConnection> ResolveAsync(AzuraCastCallContext context, CancellationToken cancellationToken = default)
    {
        if (context.Scope is not AzuraCastOperationScope.Station)
        {
            return ValueTask.FromResult(new AzuraCastConnection(baseAddress, adminKey));
        }

        if (context.Station is null || !stationKeys.TryGetValue(context.Station, out string? stationKey))
        {
            throw new InvalidOperationException("The resolver has no key for this station.");
        }

        return ValueTask.FromResult(new AzuraCastConnection(baseAddress, stationKey));
    }
}
```

Pass it to `factory.Create(resolver)`.
The library asks it once for each call, and calls that run at the same time ask at the same time.
The station arrives as you wrote it, so `client.Station(1)` and `client.Station("main")` are two different keys of this dictionary.

## Without a host

The static [`AzuraCastClient`](xref:AzuraCast.Api.AzuraCastClient) takes a connection or a resolver as well, and needs no dependency injection:

```csharp
using AzuraCast.Api;

IAzuraCastClient client = AzuraCastClient.Create(resolver);
```

## Set the options

[`AzuraCastSharedClientOptions`](xref:AzuraCast.Api.AzuraCastSharedClientOptions) holds the timeouts and the size of an upload chunk for all of these clients.
Set them once for your whole host:

# [Configuration](#tab/configuration)

```csharp
using AzuraCast.Api;

builder.Services.AddAzuraCastClientFactory(builder.Configuration.GetSection("AzuraCast:Shared"));
```

```json
{
  "AzuraCast": {
    "Shared": {
      "BodyTimeout": "00:02:00",
      "TransferTimeout": "02:00:00"
    }
  }
}
```

# [Code](#tab/code)

```csharp
using AzuraCast.Api;

builder.Services.AddAzuraCastClientFactory(options =>
{
    options.BodyTimeout = TimeSpan.FromMinutes(2);
    options.TransferTimeout = TimeSpan.FromHours(2);
});
```

---

A single client can have its own values, which win over those of the host:

```csharp
using AzuraCast.Api;

AzuraCastSharedClientOptions options = new() { BodyTimeout = TimeSpan.FromMinutes(5) };
IAzuraCastClient client = factory.Create(resolver, options);
```

To add a message handler or a proxy, pass a delegate for the [HTTP client](connect-to-an-installation.md#change-the-http-client) as the last argument of `AddAzuraCastClientFactory`.
