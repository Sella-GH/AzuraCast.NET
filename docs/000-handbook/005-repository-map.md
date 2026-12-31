---
title: Repository map
type: reference
summary: What each folder of the repository holds, what to read for the tasks that only this project has, and which file or document owns each fact of the project.
audience: [agent, human]
covers: [AzuraCast.NET.slnx]
last_reviewed: 2026-12-25
status: current
---

# Repository map

This page lists what the folders of this repository hold and where the facts of the project live, and it completes the [handbook overview](000-overview.md).

## What the repository holds

| Path | What it is |
|---|---|
| [src/AzuraCast.NET/](../../src/AzuraCast.NET/) | The library: a .NET client for the web radio API of [AzuraCast](https://github.com/AzuraCast/AzuraCast), packed as a NuGet package, AOT-compatible and trimmable |
| [src/CodeRules.Analyzers/](../../src/CodeRules.Analyzers/) | The Roslyn analysers of the C# rules ([the RUL analysers](240-rul-analysers.md)), netstandard2.0, run in every build and never packed |
| [samples/AzuraCast.NET.Samples.Console/](../../samples/AzuraCast.NET.Samples.Console/) | A console sample that calls a real AzuraCast instance ([guide](../200-development/035-run-the-sample.md)) |
| [samples/AzuraCast.NET.Samples.Webhooks/](../../samples/AzuraCast.NET.Samples.Webhooks/) | An ASP.NET Core sample that receives the webhook calls of a station ([guide](../300-guides/receive-webhooks.md)) |
| [samples/AzuraCast.NET.Samples.NowPlaying/](../../samples/AzuraCast.NET.Samples.NowPlaying/) | A console sample that follows the live feed of stations ([guide](../300-guides/watch-now-playing.md)) |
| [tools/AzuraCast.NET.ModelGenerator/](../../tools/AzuraCast.NET.ModelGenerator/) | The model generator, which writes the `*.g.cs` files of the library from the OpenAPI document ([guide](../200-development/135-model-generator.md)) |
| [openapi/](../../openapi/) | The OpenAPI snapshot of AzuraCast and its patches, which the model generator reads |
| [tests/AzuraCast.NET.Tests/](../../tests/AzuraCast.NET.Tests/) | The tests of the library, which replay recorded responses ([recording](../200-development/055-record-fixtures.md)) |
| [tests/CodeRules.Analyzers.Tests/](../../tests/CodeRules.Analyzers.Tests/) and [tests/AzuraCast.NET.ModelGenerator.Tests/](../../tests/AzuraCast.NET.ModelGenerator.Tests/) | The tests of the analysers and of the model generator |
| [tests/Documentation.Tests/](../../tests/Documentation.Tests/) | The tests that compile the C# blocks of the guides, of the pages about breaking changes and of the package readme ([the code in a guide](520-guides-of-a-library.md#c-code-in-a-guide)) |
| [tests/CodeRules.GuideBlocks/](../../tests/CodeRules.GuideBlocks/) and [tests/CodeRules.GuideBlocks.Tests/](../../tests/CodeRules.GuideBlocks.Tests/) | The compiler of those blocks and its tests |
| [tests/AzuraCast.NET.AotCheck/](../../tests/AzuraCast.NET.AotCheck/) | The consumer that the local check publishes with Native AOT ([the AOT check](../500-operations/005-ci.md#the-aot-check)) |
| [tests/AzuraCast.NET.Recorder/](../../tests/AzuraCast.NET.Recorder/) and [tests/AzuraCast.NET.Recorder.Tests/](../../tests/AzuraCast.NET.Recorder.Tests/) | The recorder of the fixtures and its tests |
| [tests/AzuraCast.NET.TestSupport/](../../tests/AzuraCast.NET.TestSupport/) | The test helpers that the test projects share |
| [tests/scripts/](../../tests/scripts/) and [tests/githooks/](../../tests/githooks/) | The Pester tests of the scripts and the tests of the hooks |
| [docs/](../README.md) | The documentation, and in [docs/site/](../site/) the DocFX site with the package readme, the guides, the pages about breaking changes and the generated API reference |
| [scripts/](../../scripts/) | The local check, which is the CI, the text checks, the release conditions, the snapshot update, the contributor box, the tool pins, and the scripts that add history to a local AzuraCast and capture its webhook payloads ([code map of the scripts](../400-reference/015-code-map-tooling.md#scripts-and-automation), [CI](../500-operations/005-ci.md)) |
| [.github/](../../.github/) | The workflows, the configurations of Dependabot and CodeQL, the instructions for Copilot, the issue forms and the pull request template |
| [.githooks/](../../.githooks/) | The Git hooks that guard a commit and its message ([the hooks](../500-operations/050-hooks.md)) |
| [.claude/hooks/](../../.claude/hooks/) | The hook of Claude Code that refuses a way around the checks, registered in [.claude/settings.json](../../.claude/settings.json) ([the hook of a coding agent](../500-operations/050-hooks.md#the-hook-of-a-coding-agent)) |
| [.devcontainer/](../../.devcontainer/) | The dev container with the tools of the setup ([guide](../200-development/015-dev-container.md)) |
| [.agents/skills/](../../.agents/skills/README.md) | The skills for coding agents, listed in their index |
| [.claude/skills/](../../.claude/skills/) | The stubs that lead Claude Code to those skills |
| [.config/](../../.config/) | The manifest of the local .NET tools |
| [.vscode/](../../.vscode/) | The workspace settings of Visual Studio Code |

## What to read for the tasks of this project

| Task | Read |
|---|---|
| Change the library | [Layout of the library](075-library-layout.md), [coding rules and analysers](115-coding-rules-and-analysers.md), [JSON and build rules](125-json-and-build-rules.md) and [the API of the library](135-library-api.md), next to the C# pages in the [documentation index](../README.md) |
| Write the XML documentation of a client method | [XML documentation](055-xml-documentation.md) |
| Write or change a guide | [Guides and the site](510-guides-and-the-site.md), [Guides of a library](520-guides-of-a-library.md) and [the readmes](095-community-files-of-the-project.md#the-readmes) |
| Change a workflow, the local check or a release | [CI and the local check](../500-operations/005-ci.md), [Workflows and Dependabot](../500-operations/015-workflows-and-dependabot.md) and the [releases runbook](../500-operations/025-releases.md) |
| Move to a new AzuraCast version | [Update the OpenAPI snapshot](../500-operations/095-update-the-openapi-snapshot.md) |
| Plan larger work | The open [issues](https://github.com/Sella-GH/AzuraCast.NET/issues), and an open plan in `docs/800-plans/` |

## Where the facts of this project live

| Fact | Home |
|---|---|
| Target frameworks and language version | [Target frameworks](135-library-api.md#target-frameworks), with the values in [AzuraCast.NET.csproj](../../src/AzuraCast.NET/AzuraCast.NET.csproj) and [Shared.Build.props](../../Shared.Build.props) |
| Build policy | [Shared.Build.props](../../Shared.Build.props) and [Shared.Build.targets](../../Shared.Build.targets), and what depends on the library in [Directory.Build.props](../../Directory.Build.props) and [Directory.Build.targets](../../Directory.Build.targets) |
| Package metadata | [Directory.Build.props](../../Directory.Build.props) |
| Package versions | [Directory.Packages.props](../../Directory.Packages.props), and for the library [AzuraCast.NET.csproj](../../src/AzuraCast.NET/AzuraCast.NET.csproj) ([the packages per framework](../400-reference/045-dependencies.md#library-packages-per-framework)) |
| The version of the package and the release process | [The version scheme](../500-operations/025-releases.md#the-version-scheme), with the value `VersionPrefix` in [Directory.Build.props](../../Directory.Build.props) |
| Code style and analyser severities | [.editorconfig](../../.editorconfig) |
| Which JSON types are registered | [AzuraCastJsonContext.g.cs](../../src/AzuraCast.NET/Serialization/AzuraCastJsonContext.g.cs), and for the live feed [AzuraCastLiveJsonContext.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastLiveJsonContext.cs) |
| Endpoint paths | The `*Operations.g.cs` files, for example [AccountOperations.g.cs](../../src/AzuraCast.NET/Account/AccountOperations.g.cs), and for the live feed [AzuraCastNowPlayingWatcher.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs) |
| Where a concern lives in the code | The [code map](../400-reference/005-code-map.md) |
| How the library works and why | The [architecture overview](../100-architecture/005-overview.md) |
| The documentation site | [The documentation site](../500-operations/180-documentation-site.md), with its [address](095-community-files-of-the-project.md#links) |
| How a vulnerability is reported | [SECURITY.md](../../SECURITY.md) |
| How a new contributor gets to a merged pull request | [CONTRIBUTING.md](../../CONTRIBUTING.md) |
| Who is credited for the project | [CONTRIBUTORS.md](../../CONTRIBUTORS.md) |
| Which issue forms exist and which type each sets | [The issue forms](095-community-files-of-the-project.md#the-issue-forms) |
