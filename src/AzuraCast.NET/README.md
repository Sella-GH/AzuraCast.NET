# AzuraCast.NET

A .NET client for the web radio API of [AzuraCast](https://github.com/AzuraCast/AzuraCast).
It targets net10.0 and net11.0, is compatible with native AOT and trimming, and reads every answer through source-generated JSON, so it needs no reflection.

## Install

```bash
dotnet add package AzuraCast.NET
```

## First call

Register an installation under a name, with its options from configuration, and the client is ready to inject:

```csharp
using AzuraCast.Api;

builder.Services.AddAzuraCast("main", builder.Configuration.GetSection("AzuraCast:Main"));
```

```json
{
  "AzuraCast": {
    "Main": {
      "BaseAddress": "https://<azuracast host>/",
      "ApiKey": "<api key>"
    }
  }
}
```

Ask for the client where you need it, and call the API:

```csharp
using AzuraCast.Api;
using AzuraCast.Api.PublicApi.NowPlaying;

public sealed class Radio(IAzuraCastClient client)
{
    public async Task PrintStationsAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<AzuraCastNowPlayingStation> stations = await client.PublicApi.Stations.ListAsync(cancellationToken);

        foreach (AzuraCastNowPlayingStation station in stations)
        {
            Console.WriteLine($"{station.Shortcode}: {station.Name}");
        }
    }
}
```

Keep the key out of source control, in user secrets, environment variables or a vault.
While only one installation is registered, `IAzuraCastClient` needs no key to inject, and a second one needs its name ([connect guide](https://azuracast-dotnet.github.sellara.dev/guides/connect-to-an-installation.html)).

## Guides

- [Connect to an AzuraCast installation](https://azuracast-dotnet.github.sellara.dev/guides/connect-to-an-installation.html): register installations, know what the host checks at start and connect at run time.
- [Create and store an API key](https://azuracast-dotnet.github.sellara.dev/guides/create-and-store-an-api-key.html): make a key, keep it secret and know what it may do.
- [Call the API](https://azuracast-dotnet.github.sellara.dev/guides/call-the-api.html): the shape of the client and the common calls.
- [Transfer media files](https://azuracast-dotnet.github.sellara.dev/guides/transfer-media-files.html): upload and download the media of a station and report the progress.
- [Handle errors](https://azuracast-dotnet.github.sellara.dev/guides/handle-errors.html): the exception tree, what is retried and what to log.
- [Log the calls](https://azuracast-dotnet.github.sellara.dev/guides/log-the-calls.html): the levels, the events and the switch for sensitive data.
- [Trace and measure the calls](https://azuracast-dotnet.github.sellara.dev/guides/trace-and-measure-the-calls.html): one span and one duration for every call, for OpenTelemetry or another collector.
- [Receive AzuraCast webhooks](https://azuracast-dotnet.github.sellara.dev/guides/receive-webhooks.html): read the body of a generic webhook in an endpoint of yours.
- [Watch now playing](https://azuracast-dotnet.github.sellara.dev/guides/watch-now-playing.html): follow what the stations play as the server pushes it.
- [Check the health of an installation](https://azuracast-dotnet.github.sellara.dev/guides/check-the-health.html): a health check to copy, with a timeout of its own, and what it does not prove.
- [Publish with native AOT and trimming](https://azuracast-dotnet.github.sellara.dev/guides/publish-with-native-aot.html): what to set and how to serialise the models yourself.
- [Verify the package and read its SBOM](https://azuracast-dotnet.github.sellara.dev/guides/verify-the-package.html): prove where the package was built and list what it depends on.
- [Troubleshoot the client](https://azuracast-dotnet.github.sellara.dev/guides/troubleshoot-the-client.html): find the symptom of a failing call, learn its causes and apply the fix.
- [Adapt to breaking changes](https://azuracast-dotnet.github.sellara.dev/guides/breaking-changes.html): the table of every breaking change by version, and what to change in your code.

## Frameworks

The package holds an assembly for net10.0 and one for net11.0, and NuGet gives each app the one for its framework.
The properties in the list below are C# 15 unions on both frameworks, which System.Text.Json reads and writes by the kind of the JSON token.
On net10.0 the library polyfills the two types that the `union` keyword needs and references System.Text.Json 11.
A C# 14 compiler reports CS9327 for the implicit conversion of a case, so there use the constructors and `Value`:

- [`AzuraCastStationMedia.Playlists`](https://github.com/Sella-GH/AzuraCast.NET/blob/main/src/AzuraCast.NET/Stations/Media/AzuraCastStationMedia.g.cs) and [`AzuraCastStationMediaUpdateRequest.Playlists`](https://github.com/Sella-GH/AzuraCast.NET/blob/main/src/AzuraCast.NET/Stations/Media/AzuraCastStationMediaUpdateRequest.g.cs) hold a playlist or its ID.
- [`AzuraCastStationWaveform.Data`](https://github.com/Sella-GH/AzuraCast.NET/blob/main/src/AzuraCast.NET/Stations/Media/AzuraCastStationWaveform.g.cs) and [`AzuraCastStationWaveformCreateRequest.Data`](https://github.com/Sella-GH/AzuraCast.NET/blob/main/src/AzuraCast.NET/Stations/Media/AzuraCastStationWaveformCreateRequest.g.cs) hold a peak or the peaks of a channel.
- [`AzuraCastAdminApiKeyCreateRequest.User`](https://github.com/Sella-GH/AzuraCast.NET/blob/main/src/AzuraCast.NET/Admin/AzuraCastAdminApiKeyCreateRequest.g.cs) and [`AzuraCastLoginTokenCreateRequest.User`](https://github.com/Sella-GH/AzuraCast.NET/blob/main/src/AzuraCast.NET/Admin/Users/AzuraCastLoginTokenCreateRequest.g.cs) hold a user ID or an e-mail address.

## Documentation

- [Documentation index](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/README.md)
- [Changelog](https://github.com/Sella-GH/AzuraCast.NET/blob/main/CHANGELOG.md)
- [Report a bug or request a feature](https://github.com/Sella-GH/AzuraCast.NET/issues/new/choose)

## Licence

AGPL-3.0-or-later, see the [licence text](https://github.com/Sella-GH/AzuraCast.NET/blob/main/LICENSE).
