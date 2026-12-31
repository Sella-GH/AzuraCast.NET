---
title: Move the library to a new .NET major version
type: guide
summary: What each phase of a move to a new .NET major version changes in this repository, which release branches stay as they are, and how to check the package afterwards.
audience: [agent, human]
covers: [global.json, scripts/contributor-box/dotnet.sh, src/AzuraCast.NET/AzuraCast.NET.csproj, .github/workflows/ci.yml, .github/workflows/pull-request.yml, .github/workflows/openapi-snapshot.yml, docs/site/docfx.json, .github/dependabot.yml]
last_reviewed: 2026-12-25
status: current
---

# Move the library to a new .NET major version

This guide adds the files and the checks of this repository to the general [move to a new .NET major version](150-dotnet-major-move.md).
Follow both each November, when a new major version ships: the library takes the new one and drops those that have left support ([target frameworks](135-library-api.md#target-frameworks)).

In the commands `<old>` is a version that drops out, for example `10`, `<next>` is the oldest version that stays and `<new>` the one that joins.
A move may drop no version, and then what names `<old>` does not apply.

## Before you start

- The SDK of the new version and the runtimes of every target version are installed ([setup](../200-development/005-setup.md)).
- [What the general guide asks for](150-dotnet-major-move.md#before-you-start) holds, and the build of the baseline is `dotnet build AzuraCast.NET.slnx -c Release` on `main`.
- The [support dates](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) are read on the day of the move.

[Dependabot](../../.github/dependabot.yml) leaves a new major version of the SDK to this guide.

## Steps

### Check the readiness

1. Check that the analysers of [Directory.Packages.props](../../Directory.Packages.props) (.NET SDK, Meziantou, Roslynator, SonarAnalyzer), DocFX and the test packages run on the new SDK and the new target framework.
2. Check which packages follow the version: the `Microsoft.Extensions.*` packages of the library and `Microsoft.Extensions.Hosting` of the samples.
3. Check that the [AOT check](../500-operations/005-ci.md#the-aot-check) publishes every target framework with the new SDK without a new warning.
4. Repeat the proof of [Runtime Async](125-json-and-build-rules.md#runtime-async):

   - the compiler accepts `runtime-async=on` for the new target in the build with several targets
   - a build with `-v:d` shows the switch on the targets that can run it and on no other
   - [RuntimeAsyncTests.cs](../../tests/AzuraCast.NET.Tests/RuntimeAsyncTests.cs) passes on every target

### Phase 1: move the SDK and the target frameworks

1. Set `sdk.version` in [global.json](../../global.json) to `<new>.0.100` and keep `rollForward` at `latestFeature`, because the SDK of the newest version builds every older target.
2. List every supported version in `TargetFrameworks` of [AzuraCast.NET.csproj](../../src/AzuraCast.NET/AzuraCast.NET.csproj), with one `PropertyGroup` of `Microsoft.Extensions.*` versions for each.
3. Set `TargetFramework` of each project in [samples/](../../samples/) and in [docfx.json](../site/docfx.json) to the newest version, also in the folder of the assembly that `docfx.json` names.
   In [tests/](../../tests/) and [tools/](../../tools/), set each project with one framework to the newest version and each with several to the frameworks of the library.
4. Find the code of the dropped version, which is also behind a condition that names `<next>`:

   ```bash
   git grep -nE "NET<old>_0|NET<next>_0_OR_GREATER" -- "*.cs"
   ```

   Keep the branch of the remaining frameworks in each `#if`, delete the other one and the directives, and keep the byte order mark and the CRLF line endings of each file.
5. When net10.0 drops out, remove what exists only for its unions: the references to `PolySharp` and `System.Text.Json` and the property `PolySharpIncludeGeneratedTypes` in the net10.0 groups of the library project.
   Remove the row `System.Text.Json` of [the packages per framework](../400-reference/045-dependencies.md#library-packages-per-framework) and the library from the row `PolySharp` of the central packages.
6. Set every target version except the newest as `dotnet-version` in [ci.yml](../../.github/workflows/ci.yml) and [pull-request.yml](../../.github/workflows/pull-request.yml), which take the newest runtime from the SDK, and as a runtime channel in [dotnet.sh](../../scripts/contributor-box/dotnet.sh), which the dev container and the contributor box run.
   [openapi-snapshot.yml](../../.github/workflows/openapi-snapshot.yml) takes the version that the overlay tool runs on, which may stay older.

### Phase 2: move the packages

Set every package to the latest stable patch of its line: the packages of the library for each remaining version, `Microsoft.Extensions.Hosting` of the samples for the newest one, and the packages of [Directory.Packages.props](../../Directory.Packages.props) within their minor line.
The test projects need the same for their [per-framework packages](../400-reference/045-dependencies.md#per-framework-packages-of-the-test-projects), with one `PropertyGroup` for each target framework.
The projects `CodeRules.*` are the exception, because their [packages](../400-reference/045-dependencies.md#packages-of-the-rul-analysers) come with the next version of those projects.
`System.Text.Json` is among the packages of the library only for net10.0, where it stays on the 11.0 line.
Read the versions from NuGet:

```bash
curl -s https://api.nuget.org/v3-flatcontainer/microsoft.extensions.http/index.json
```

### Phases 3 and 4: take the language and the new APIs

`LangVersion` stays `latest`.
Fix a feature that does not compile for the older framework, or put it behind `#if NET<new>_0_OR_GREATER` ([two frameworks with one compiler](105-language-features.md#two-frameworks-with-one-compiler)).

### Update the documents

Search for each version that drops out and correct every hit outside the changelog, and name the new one where the documents list the versions.
The usual places are [README.md](../../README.md), the [package readme](../../src/AzuraCast.NET/README.md), [AGENTS.md](../../AGENTS.md), the [setup](../200-development/005-setup.md), the [sample guide](../200-development/035-run-the-sample.md), the [target frameworks](135-library-api.md#target-frameworks) and the .NET list of the bug report form.

Add an entry under `## [Unreleased]` in [CHANGELOG.md](../../CHANGELOG.md), for example "Adds net12.0."

### Keep the release branches

1. The general [rules of every phase](150-dotnet-major-move.md#keep-the-rules-of-every-phase) hold, and this repository releases from release branches.
2. A release branch keeps the SDK, the target frameworks and the package versions with which it was cut.
   The move reaches it only when the owner decides so, as a change of its own.
3. A [backport](../500-operations/025-releases.md#backport-a-fix) that conflicts with the moved `#if` blocks or package versions is resolved by hand on the release branch.
4. Cut the next release branch from the moved `main`, and name the new target frameworks in its changelog.
   A move that drops a framework is breaking, so it follows the [compatibility rules](135-library-api.md#compatibility) and waits for the next AzuraCast version, under `### Breaking`.
   The pack reports it as `PKV006` until the [suppressions](../200-development/025-build-and-test.md#the-api-baseline) record it.
   A move that only adds one raises the fourth number ([the version scheme](../500-operations/025-releases.md#the-version-scheme)).

## Check the result

```bash
dotnet build AzuraCast.NET.slnx -c Release
dotnet build AzuraCast.NET.slnx -c Debug
dotnet pack src/AzuraCast.NET/AzuraCast.NET.csproj -c Release
unzip -l artifacts/package/release/AzuraCast.NET.<version>.nupkg
git grep -nE "NET<old>_0|NET<next>_0_OR_GREATER|net<old>\.0|\.NET <old>" -- ":!docs/800-plans/**" ":!CHANGELOG.md"
```

- Both builds end with 0 warnings and 0 errors, and the last command prints nothing.
- The package holds one folder `lib/net<version>.0/` with its XML documentation for each target framework, and its dependency groups name those only.
- The console sample without configuration stops at its start with a message that names the missing option, and its exit code is not 0 ([run the sample](../200-development/035-run-the-sample.md)).
- The [local check](../500-operations/005-ci.md#the-local-check) passes, with the tests and the AOT check on every target framework.

## Related

- [Library packages per framework](../400-reference/045-dependencies.md#library-packages-per-framework)
- [Releases runbook](../500-operations/025-releases.md)
