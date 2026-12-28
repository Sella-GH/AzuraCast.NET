---
title: Connect to an AzuraCast installation
type: guide
summary: Install the package, register an installation, learn what the start-up checks, ask for the client, connect at run time or without a host, set its timeouts and run a complete program.
audience: [agent, human]
covers: [src/AzuraCast.NET/AzuraCastServiceCollectionExtensions.cs, src/AzuraCast.NET/AzuraCastClient*.cs, src/AzuraCast.NET/AzuraCastConnection.cs, src/AzuraCast.NET/AzuraCastSharedClientOptions.cs, src/AzuraCast.NET/IAzuraCastConnectionResolver.cs, src/AzuraCast.NET/AzuraCastInstanceRegistry.cs, src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs, src/AzuraCast.NET/AzuraCastCallContext.cs, src/AzuraCast.NET/IAzuraCastClientFactory.cs]
last_reviewed: 2026-12-24
status: current
---

# Connect to an AzuraCast installation

Use this guide to register one or several installations, to know what the host checks when it starts, and to connect at run time or without dependency injection.
A client of the library needs the address of an AzuraCast installation and, for most calls, an API key.

## Before you start

- A .NET 10 or .NET 11 project.
  The steps from registering to asking for the client need a host with dependency injection, such as ASP.NET Core or a worker service.
  Connecting at run time needs a service provider but no configured instance, and only [connecting without a host](#connect-without-a-host) needs neither.
- The address of the installation, such as `https://<azuracast host>/`.
  An installation below a path, such as `https://<azuracast host>/azuracast`, works too, and a missing trailing slash is added.
- An API key for every call that is not public ([Create and store an API key](create-and-store-an-api-key.md)).

## Steps

### Add the package

```bash
dotnet add package AzuraCast.NET
```

### Register an installation

Register an installation under a name, with its options from a configuration section or from code:

# [Configuration](#tab/configuration)

In `Program.cs`:

```csharp
using AzuraCast.Api;

builder.Services.AddAzuraCast("main", builder.Configuration.GetSection("AzuraCast:Main"));
```

In `appsettings.json`:

```json
{
  "AzuraCast": {
    "Main": {
      "BaseAddress": "https://<azuracast host>/"
    }
  }
}
```

# [Code](#tab/code)

In `Program.cs`, for values that come from somewhere else:

```csharp
using AzuraCast.Api;

builder.Services.AddAzuraCast("main", options =>
{
    options.BaseAddress = new Uri("https://<azuracast host>/");
    options.AttemptTimeout = TimeSpan.FromSeconds(5);
});
```

---

- The name is the key of the client.
  It is not empty or white space and holds no colon, and a second registration of the same name throws an `InvalidOperationException`.
- The keys of the section, and the properties that the delegate sets, are those of [`AzuraCastClientOptions`](xref:AzuraCast.Api.AzuraCastClientOptions): `BaseAddress`, `ApiKey`, `AllowInsecureHttp`, `LogSensitiveData`, `UploadChunkSize` and the four timeouts.
  The [options reference](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/085-options.md) lists each with its default and range, and a timeout is written in a file as text such as `00:00:10`.
- Keep the key out of the file: [Create and store an API key](create-and-store-an-api-key.md) shows where it goes instead.
- Edit the file while the host runs and the next call uses the new values, because the client reads the options again when the section changes.

### Know what is checked and when

A wrong value fails when the options are first read, at the latest when the host starts, and never at the first call:

| Where | Failure |
|---|---|
| A setter in the delegate refuses the value on its own: a timeout or the chunk size outside its range, a relative address, an IPv6 zone ID, a key that a header cannot carry | `ArgumentException`, or `ArgumentOutOfRangeException` for a timeout or the chunk size, with the option as `ParamName` and the stack trace through your delegate |
| A value from configuration that a setter or the binder refuses | `OptionsValidationException` with a message that names the instance, the option and its configuration path |
| A rule that needs several options: `BaseAddress` is set, an `http://` address needs `AllowInsecureHttp`, `TotalRequestTimeout` is not shorter than `AttemptTimeout` | `OptionsValidationException` |
| A change at run time that makes the options invalid | The next call throws an [`AzuraCastConnectionException`](xref:AzuraCast.Api.Errors.AzuraCastConnectionException) whose inner exception is the options failure |

> [!WARNING]
> `AllowInsecureHttp` allows an `http://` address, which sends the API key in clear text.
> Set it for a local test server only.

- An address with an IPv6 zone ID such as `http://[fe80::1%25eth0]/` is refused, because the requests would lose the zone.
  Give the address without it, or a host name.
- No message holds the key, and the library logs nothing about invalid options.
- [Troubleshoot the client](troubleshoot-the-client.md#the-host-does-not-start) names the failures and their fixes.

### Ask for the client

In any class that the host builds:

```csharp
using AzuraCast.Api;

public sealed class Radio(IAzuraCastClient client)
{
}
```

- While only one instance is registered, [`IAzuraCastClient`](xref:AzuraCast.Api.IAzuraCastClient) needs no key, and the keyed form works too.
- [`IAzuraCastClientFactory`](xref:AzuraCast.Api.IAzuraCastClientFactory) has `Create("main")` for the same client.

A second instance removes the unkeyed client, because it would be ambiguous.
Ask for each instance by its name:

```csharp
using AzuraCast.Api;
using Microsoft.Extensions.DependencyInjection;

public sealed class Radios([FromKeyedServices("main")] IAzuraCastClient main, [FromKeyedServices("backup")] IAzuraCastClient backup)
{
}
```

The registration changes only the HTTP clients of this library, never one of your application.
To change them, pass a delegate as the last argument of `AddAzuraCast`, such as a handler that adds a header to every request.
In `Program.cs`:

```csharp
using AzuraCast.Api;

builder.Services.AddTransient<TraceIdHandler>();
builder.Services.AddAzuraCast("main", builder.Configuration.GetSection("AzuraCast:Main"), http => http.AddHttpMessageHandler<TraceIdHandler>());
```

The delegate runs for the client of ordinary calls and for the one of uploads and downloads.
The handler of the API key runs after yours, so your handler never sees the key.
Add handlers and do not replace the primary handler, because the library turns off automatic redirects and cookies there.
Set a proxy on the existing one in the delegate, such as with `http.UseSocketsHttpHandler((handler, _) => handler.Proxy = proxy)`.

To limit the size of the answers that the library reads, set `MaxResponseContentBufferSize` there, such as with `http.ConfigureHttpClient(client => client.MaxResponseContentBufferSize = 16 * 1024 * 1024)`.
It counts the decompressed bytes of a text or JSON answer, and a longer one ends the call with an [`AzuraCastTransportException`](xref:AzuraCast.Api.Errors.AzuraCastTransportException).
Downloads and the live feed hand you the stream and have no limit.

### Connect at run time

Connect at run time when you keep servers and keys where you already keep them, such as in a database.
The factory makes the client from a connection or from a resolver:

```csharp
using AzuraCast.Api;
using Microsoft.Extensions.DependencyInjection;

IAzuraCastClientFactory factory = serviceProvider.GetRequiredService<IAzuraCastClientFactory>();

IAzuraCastClient single = factory.Create(new AzuraCastConnection(new Uri("https://<azuracast host>/"), apiKey));
IAzuraCastClient many = factory.Create(resolver);
```

- `AddAzuraCastClientFactory()` registers the factory alone, for an application with no configured instance.
  `AddAzuraCast` registers it too, so the order of the two calls does not matter.
- [`AzuraCastConnection`](xref:AzuraCast.Api.AzuraCastConnection) refuses the same addresses and keys as the options and never shows its key in `ToString`.
  Without a key it sends none, which is enough for the public calls.

A resolver implements [`IAzuraCastConnectionResolver`](xref:AzuraCast.Api.IAzuraCastConnectionResolver) and answers once for each call, so the retries of a call use one answer and the next call sees a changed one.
A watch of the live feed asks once for each station it reads and again for each connection of the feed.
It receives an [`AzuraCastCallContext`](xref:AzuraCast.Api.AzuraCastCallContext) with the scope of the call (`Public`, `Account`, `Admin` or `Station`) and, for a call of a station, the station as the caller wrote it, by ID or short name.
This resolver uses one key for the administration and one key for each station, and never gives a station call the key of the administration:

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

The station arrives as the caller wrote it, so `client.Station(1)` and `client.Station("main")` are two references.
List each station under every form that your code uses, such as `new Dictionary<AzuraCastStationRef, string> { [1] = mainKey, ["main"] = mainKey }`.
A station without a key fails the call instead of falling back to the key of the administration.

- A resolver that throws, or returns no connection, ends the call with an `AzuraCastConnectionException` that holds its exception, and an `AzuraCastException` of the resolver and a cancellation of the caller pass through.
- Clients of connections and resolvers share one HTTP pipeline, whose circuit breaker and other resilience state are kept for each server.
  To change the pipeline, such as with a proxy or a handler, pass a delegate to `AddAzuraCastClientFactory`, which accepts one.
- Their attempt timeout of 10 seconds and their total of 30 seconds until the headers arrive are the defaults of the pipeline, which no option changes.
  Their body and transfer timeouts and the chunk size of their uploads are options: [Set the timeouts of clients made at run time](#set-the-timeouts-of-clients-made-at-run-time).

### Connect without a host

Use the static [`AzuraCastClient`](xref:AzuraCast.Api.AzuraCastClient) for a script or a tool that has no host:

```csharp
using AzuraCast.Api;

IAzuraCastClient client = AzuraCastClient.Create(new AzuraCastConnection(new Uri("https://<azuracast host>/"), apiKey));
```

It builds one pipeline on first use, shares it for the life of the process and logs nothing ([Log the calls](log-the-calls.md)).
Its clients take the default timeouts, or the options that you pass to `Create`, as the next step shows.

### Set the timeouts of clients made at run time

A client of a connection or a resolver takes [`AzuraCastSharedClientOptions`](xref:AzuraCast.Api.AzuraCastSharedClientOptions): `BodyTimeout`, `TransferTimeout`, `UploadChunkSize` and `LogSensitiveData`, with the defaults and ranges of the [options reference](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/085-options.md#azuracastsharedclientoptions).
Raise the timeouts when a server answers slowly, such as for the media list of a large library or for a large upload.
Lower `UploadChunkSize` when the server or a proxy in front of it refuses large requests ([Troubleshoot the client](troubleshoot-the-client.md#an-upload-is-refused-as-too-large)).

Set them for every such client of the host, from a configuration section or from code:

# [Configuration](#tab/configuration)

In `Program.cs`:

```csharp
using AzuraCast.Api;

builder.Services.AddAzuraCastClientFactory(builder.Configuration.GetSection("AzuraCast:Shared"));
```

In `appsettings.json`:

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

In `Program.cs`:

```csharp
using AzuraCast.Api;

builder.Services.AddAzuraCastClientFactory(options =>
{
    options.BodyTimeout = TimeSpan.FromMinutes(2);
    options.TransferTimeout = TimeSpan.FromHours(2);
});
```

---

Give one client values of its own, from the factory or from the static `AzuraCastClient`:

```csharp
using AzuraCast.Api;

AzuraCastSharedClientOptions largeLibrary = new() { BodyTimeout = TimeSpan.FromMinutes(5) };

IAzuraCastClient client = factory.Create(resolver, largeLibrary);
IAzuraCastClient script = AzuraCastClient.Create(new AzuraCastConnection(new Uri("https://<azuracast host>/"), apiKey), largeLibrary);
```

- The options of a `Create` call override those of the host property by property: here `largeLibrary` sets only the body timeout, so the client keeps the transfer timeout, the chunk size and the switch of the host.
- The factory copies the options of a `Create` call when it makes the client, so set them before `Create`.
- The client reads the options of the host again for each call, so an edited section reaches existing clients at their next call.
- The options of the host take one registration: a second `AddAzuraCastClientFactory` with a section or a delegate throws an `InvalidOperationException`.
  The delegate for the HTTP clients goes after the section or the options delegate.
- A setter refuses a value outside its range with an `ArgumentOutOfRangeException` that names the option, a value from the section fails as an `OptionsValidationException` that names the option and its path, and both fail when the host starts.
  Options of the host that a reload makes invalid fail not the reload but the next call with an [`AzuraCastConnectionException`](xref:AzuraCast.Api.Errors.AzuraCastConnectionException), unless the options of the `Create` call set every property.
- `LogSensitiveData` works as for an installation ([Log the calls](log-the-calls.md)), and the static `AzuraCastClient` logs nothing, so there it has no effect.

## Check the result

Run a complete program that registers the installation from configuration, makes one public call and one account call.
The public call needs no key, and the account call shows that the key works.

Make the project, add the packages that the generic host and the library need, and keep the key in user secrets ([Create and store an API key](create-and-store-an-api-key.md)):

```bash
dotnet new console --name RadioCheck
cd RadioCheck
dotnet add package AzuraCast.NET
dotnet add package Microsoft.Extensions.Hosting
dotnet user-secrets init
dotnet user-secrets set "AzuraCast:Main:ApiKey" "<api key>"
```

`Microsoft.Extensions.Hosting` brings `Host.CreateApplicationBuilder`, the configuration, the user secrets, the dependency injection and the logging.
In `appsettings.json`:

```json
{
  "AzuraCast": {
    "Main": {
      "BaseAddress": "https://<azuracast host>/"
    }
  }
}
```

In `Program.cs`:

```csharp
using AzuraCast.Api;
using AzuraCast.Api.Account;
using AzuraCast.Api.Errors;
using AzuraCast.Api.PublicApi.NowPlaying;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
builder.Services.AddAzuraCast("main", builder.Configuration.GetSection("AzuraCast:Main"));

using IHost host = builder.Build();
await host.StartAsync();

IAzuraCastClient client = host.Services.GetRequiredService<IAzuraCastClient>();
using CancellationTokenSource timeout = new(TimeSpan.FromMinutes(1));

try
{
    IReadOnlyList<AzuraCastNowPlayingStation> stations = await client.PublicApi.Stations.ListAsync(timeout.Token);
    AzuraCastAccountMe me = await client.Account.GetMeAsync(timeout.Token);

    Console.WriteLine($"{stations.Count} public station(s), signed in as user {me.Id}");
}
catch (AzuraCastException exception)
{
    Console.WriteLine(exception.Message);
    return 1;
}

return 0;
```

`StartAsync` runs the check of the options, so a wrong value fails there and not at the first call.
The project is a console project, so the usings of the framework (`System`, `System.Threading` and the others) come with the template.
The host reads user secrets in the `Development` environment only, so set it for the run, in the folder of the project:

# [Bash](#tab/bash)

```bash
DOTNET_ENVIRONMENT=Development dotnet run
```

# [PowerShell](#tab/powershell)

```powershell
$env:DOTNET_ENVIRONMENT = 'Development'
dotnet run
```

---

The line shows the number of public stations and the ID of the user that the key belongs to.
When a call fails, the program prints the message of the exception and exits with 1: [Troubleshoot the client](troubleshoot-the-client.md) names the failures and their fixes.

## Related

- [Create and store an API key](create-and-store-an-api-key.md)
- [Call the API](call-the-api.md)
- [Troubleshoot the client](troubleshoot-the-client.md)
- [Run the sample against your own AzuraCast instance](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/200-development/035-run-the-sample.md) is a complete running example.
- [Options](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/085-options.md)
- [Clients and connections](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/100-architecture/015-clients.md)
