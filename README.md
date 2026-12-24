<br/>
<p align="center">
  <h3 align="center">AzuraCast.NET</h3>

  <p align="center">
    A .NET client for the web radio API of <a href="https://github.com/AzuraCast/AzuraCast">AzuraCast</a>, ready for Native AOT and trimming.
    <br/>
    <br/>
    <a href="https://azuracast-dotnet.github.sellara.dev/"><strong>Explore the docs »</strong></a>
    <br/>
    <br/>
    <a href="https://github.com/Sella-GH/AzuraCast.NET/issues/new?template=10-bug-report.yml">Report a bug</a>
    ·
    <a href="https://github.com/Sella-GH/AzuraCast.NET/issues/new?template=20-feature-request.yml">Request a feature</a>
    ·
    <a href="https://discord.gg/8j6kRAJ5AY">Join the Discord community</a>
  </p>
</p>

[![Contributors](https://img.shields.io/github/contributors/Sella-GH/AzuraCast.NET?color=dark-green)](https://github.com/Sella-GH/AzuraCast.NET/graphs/contributors)
[![Issues](https://img.shields.io/github/issues/Sella-GH/AzuraCast.NET)](https://github.com/Sella-GH/AzuraCast.NET/issues)
[![Pull requests](https://img.shields.io/github/issues-pr/Sella-GH/AzuraCast.NET)](https://github.com/Sella-GH/AzuraCast.NET/pulls)
[![Licence](https://img.shields.io/badge/licence-AGPL--3.0--or--later-blue)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-10%20%7C%2011-512BD4)](docs/000-handbook/135-library-api.md#target-frameworks)

## About

AzuraCast.NET lets a .NET app manage and read an AzuraCast installation: stations, media, playlists, podcasts, listeners, users and the server itself.
It follows the public API of AzuraCast closely, so each operation of its OpenAPI document that the server answers has a typed method here.

### Features

- **The whole API:** every operation that the AzuraCast version of the library answers has a client method, as the [endpoint coverage](docs/400-reference/065-endpoint-coverage.md) lists.
- **A version you can match:** the package version is the AzuraCast version it covers, so you pick the package that fits your server ([the version scheme](docs/500-operations/025-releases.md#the-version-scheme)).
- **Native AOT and trimming:** every answer is read through source-generated JSON, without reflection ([serialisation](docs/100-architecture/055-serialisation.md)).
- **net10.0 and net11.0:** one package carries both, and both get C# 15 unions where the API sends one of two shapes ([target frameworks](docs/000-handbook/135-library-api.md#target-frameworks)).
- **Fits your host:** register named installations with dependency injection, or create clients at run time from connections you keep yourself ([clients and connections](docs/100-architecture/015-clients.md)).
- **One error type to catch:** every failure is an [`AzuraCastException`](src/AzuraCast.NET/Errors/AzuraCastException.cs), with a subclass for each kind of server answer ([exceptions](docs/400-reference/095-exceptions.md)).
- **Safe by default:** every call has timeouts, set per installation ([options](docs/400-reference/085-options.md)), and the API key never shows up in a URL, an exception message or a log record at `Debug` and above ([log events](docs/400-reference/105-log-events.md)).
- **Built-in telemetry:** every call gives one span and one duration named after its operation, without a host or a key ([telemetry](docs/400-reference/115-telemetry.md)).
- **Live data:** read webhook payloads and watch the now-playing feed with the guides to [receive webhooks](https://azuracast-dotnet.github.sellara.dev/guides/receive-webhooks.html) and [watch now playing](https://azuracast-dotnet.github.sellara.dev/guides/watch-now-playing.html).

### State

No package is published yet, so until the first release you install the library from a build of your own, as [Get started](#get-started) shows.

## Get started

Install the .NET SDK that [global.json](global.json) asks for ([setup](docs/200-development/005-setup.md)), and pack the library from the repository root into `artifacts/package/release/` ([build and test](docs/200-development/025-build-and-test.md)):

```bash
dotnet pack AzuraCast.NET.slnx -c Release
```

In the folder of your app, create a `nuget.config` that adds that folder as a package source beside nuget.org, and install the package from there.
The file keeps the source to your app; without it, NuGet writes the source into the nearest configuration file above the folder.
Give the path in full, on Windows with backslashes, because NuGet refuses forward slashes there:

```bash
dotnet new nugetconfig
dotnet nuget add source <full path of the package folder> --name AzuraCast.NET-local
dotnet add package AzuraCast.NET
```

The [first call](https://azuracast-dotnet.github.sellara.dev/#first-call) on the site then registers an installation, injects the client and lists the stations.
Once the package is on nuget.org, remove the source with `dotnet nuget remove source AzuraCast.NET-local`.
Delete the folder `azuracast.net/<version>` in the folder that `dotnet nuget locals global-packages --list` names as well, because NuGet takes a version that lies there before it asks a source, and your own build would stand in for the published package.

The guides go on from the first call: [connect to an installation](https://azuracast-dotnet.github.sellara.dev/guides/connect-to-an-installation.html), [create and store an API key](https://azuracast-dotnet.github.sellara.dev/guides/create-and-store-an-api-key.html) and [call the API](https://azuracast-dotnet.github.sellara.dev/guides/call-the-api.html).
The [list of the guides](https://azuracast-dotnet.github.sellara.dev/#guides) has the rest, from errors and logging to the live feed, webhooks and native AOT, and the [sample](docs/200-development/035-run-the-sample.md) calls your own AzuraCast installation.

## Contribute

Contributions of every size are welcome, from a typo to a new feature.
[CONTRIBUTING.md](CONTRIBUTING.md) takes you from the first idea to a merged pull request, the [documentation index](docs/README.md) lists every document, and the [code of conduct](CODE_OF_CONDUCT.md) applies to everyone who takes part.

## Get help

- Get support on the [Discord server](https://discord.gg/8j6kRAJ5AY), where the community and the maintainer answer questions about the library.
- Talk an idea through in the [discussions](https://github.com/Sella-GH/AzuraCast.NET/discussions).
- Report a bug, suggest a feature or point out a gap in the API or the documents with the [issue forms](https://github.com/Sella-GH/AzuraCast.NET/issues/new/choose).
- Report a vulnerability privately, as the [security policy](SECURITY.md) describes.

## Built with

- [AzuraCast](https://github.com/AzuraCast/AzuraCast), whose OpenAPI document the models are generated from ([model generator](docs/200-development/135-model-generator.md)).
- [.NET 10 and .NET 11](https://github.com/dotnet/runtime), built with the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) of [global.json](global.json).
- The packages on the [dependencies page](docs/400-reference/045-dependencies.md), each with what it is used for.

## Licence

Distributed under the AGPL-3.0-or-later licence.
See [LICENSE](LICENSE) for the full text.

## Credits

AzuraCast.NET is written and maintained by [Sella-GH](https://github.com/Sella-GH).
[CONTRIBUTORS.md](CONTRIBUTORS.md) lists everyone who contributed and everyone the project thanks.
