# AzuraCast.NET

A .NET client for the web radio API of [AzuraCast](https://github.com/AzuraCast/AzuraCast).
It covers the whole API with typed methods, runs on .NET 10 and .NET 11, and works with native AOT and trimming.

## Install

```bash
dotnet add package AzuraCast.NET
```

Take the version that fits your server, because the package has the version number of the AzuraCast version that it covers.

## First call

Register your installation in `Program.cs`:

```csharp
using AzuraCast.Api;

builder.Services.AddAzuraCast("main", builder.Configuration.GetSection("AzuraCast:Main"));
```

Add its address to `appsettings.json`:

```json
{
  "AzuraCast": {
    "Main": {
      "BaseAddress": "https://<azuracast host>/"
    }
  }
}
```

Then ask for the client where you need it:

```csharp
using AzuraCast.Api;
using AzuraCast.Api.PublicApi.NowPlaying;

public sealed class Radio(IAzuraCastClient client)
{
    public async Task PrintStationsAsync(CancellationToken cancellationToken)
    {
        foreach (AzuraCastNowPlaying station in await client.PublicApi.NowPlaying.ListAsync(cancellationToken))
        {
            Console.WriteLine($"{station.Station.Name} plays {station.NowPlaying?.Song.Text}");
        }
    }
}
```

This works without an API key.
For everything that is not public, [create a key](https://azuracast-dotnet.github.sellara.dev/guides/create-and-store-an-api-key.html) and keep it out of your repository.

## Guides

**Get started**

- [Connect to AzuraCast](https://azuracast-dotnet.github.sellara.dev/guides/connect-to-an-installation.html)
- [API keys](https://azuracast-dotnet.github.sellara.dev/guides/create-and-store-an-api-key.html)
- [Call the API](https://azuracast-dotnet.github.sellara.dev/guides/call-the-api.html)
- [Errors](https://azuracast-dotnet.github.sellara.dev/guides/handle-errors.html)

**Using the API**

- [Lists and filters](https://azuracast-dotnet.github.sellara.dev/guides/lists-and-filters.html)
- [Media files](https://azuracast-dotnet.github.sellara.dev/guides/transfer-media-files.html)
- [Station reports](https://azuracast-dotnet.github.sellara.dev/guides/station-reports.html)
- [Passkeys](https://azuracast-dotnet.github.sellara.dev/guides/passkeys.html)
- [Now playing](https://azuracast-dotnet.github.sellara.dev/guides/watch-now-playing.html)
- [Webhooks](https://azuracast-dotnet.github.sellara.dev/guides/receive-webhooks.html)

**Your application**

- [Connect at run time](https://azuracast-dotnet.github.sellara.dev/guides/connect-at-run-time.html)
- [Logging](https://azuracast-dotnet.github.sellara.dev/guides/log-the-calls.html)
- [Telemetry](https://azuracast-dotnet.github.sellara.dev/guides/trace-and-measure-the-calls.html)
- [Health checks](https://azuracast-dotnet.github.sellara.dev/guides/check-the-health.html)
- [Testing](https://azuracast-dotnet.github.sellara.dev/guides/test-your-code.html)
- [Native AOT and trimming](https://azuracast-dotnet.github.sellara.dev/guides/publish-with-native-aot.html)

**Help**

- [Troubleshooting](https://azuracast-dotnet.github.sellara.dev/guides/troubleshoot-the-client.html)
- [Verify the package](https://azuracast-dotnet.github.sellara.dev/guides/verify-the-package.html)
- [Breaking changes](https://azuracast-dotnet.github.sellara.dev/breaking-changes/)

## More

- [API reference](https://azuracast-dotnet.github.sellara.dev/api/)
- [Changelog](https://github.com/Sella-GH/AzuraCast.NET/blob/main/CHANGELOG.md)
- [Report a bug or request a feature](https://github.com/Sella-GH/AzuraCast.NET/issues/new/choose)

## Licence

AGPL-3.0-or-later, see the [licence text](https://github.com/Sella-GH/AzuraCast.NET/blob/main/LICENSE).
