---
title: Dependencies
type: reference
summary: Every NuGet package of the repository with its version, the projects that use it and why, and the per-framework versions of the library and of the test projects.
audience: [agent, human]
covers: [Directory.Packages.props, Shared.Build.targets, global.json, src/AzuraCast.NET/AzuraCast.NET.csproj, samples/**/*.csproj, src/CodeRules.Analyzers/CodeRules.Analyzers.csproj, tools/AzuraCast.NET.ModelGenerator/AzuraCast.NET.ModelGenerator.csproj, tests/**/*.csproj]
last_reviewed: 2026-12-25
status: current
---

# Dependencies

This page lists the packages that the projects reference and what each is used for, read from [Directory.Packages.props](../../Directory.Packages.props) and the project files.
Placement and review scope of a bump are in [dependency review](055-dependency-review.md), and its steps are in the [runbook](../500-operations/035-review-a-dependency-bump.md); why the library's packages per framework have no central entry is in the first paragraph of [Library packages per framework](#library-packages-per-framework).

The .NET tools of [.config/dotnet-tools.json](../../.config/dotnet-tools.json) and the pinned tools of this repository are listed in [Tools of the local check](../500-operations/005-ci.md#tools), and the general pinned tools in [tool-pins.json](../../scripts/tool-pins.json).

Some reasons stand in comments of [Directory.Packages.props](../../Directory.Packages.props) and of the project files.
The others are derived from how the code uses the package.

## Central packages

[Directory.Packages.props](../../Directory.Packages.props) turns on central package management.
Its `PackageVersion` entries are referenced by name in the project files:

| Package | Version | Used by | Why |
|---|---|---|---|
| `BinkyLabs.OpenApi.Overlays` | 3.0.1 | [model generator](../../tools/AzuraCast.NET.ModelGenerator/), [library tests](../../tests/AzuraCast.NET.Tests/) | Applies the OpenAPI Overlay [openapi/patches.yml](../../openapi/patches.yml) to the snapshot ([OpenApiDocumentLoader.cs](../../tools/AzuraCast.NET.ModelGenerator/OpenApiDocumentLoader.cs)); the contract tests read the patched document the same way |
| `Microsoft.Extensions.Hosting` | 11.0.1 | [console sample](../../samples/AzuraCast.NET.Samples.Console/), [now-playing sample](../../samples/AzuraCast.NET.Samples.NowPlaying/), [recorder](../../tests/AzuraCast.NET.Recorder/) | The generic host: configuration, user secrets, dependency injection and the hosted service of the samples, and the host of the recorder |
| `Microsoft.Extensions.TimeProvider.Testing` | 11.1.0 | library tests, [recorder tests](../../tests/AzuraCast.NET.Recorder.Tests/) | `FakeTimeProvider`, which makes timeouts and `Retry-After` waits testable without waiting and gives the recorder tests a fixed clock |
| `Microsoft.OpenApi` | 3.11.1 | model generator, library tests, [generator tests](../../tests/AzuraCast.NET.ModelGenerator.Tests/) | The object model of the OpenAPI document that the generator and the contract tests read |
| `Microsoft.OpenApi.YamlReader` | 3.11.1 | model generator, library tests | Reads the YAML of the snapshot and of the patches |
| `Microsoft.Testing.Extensions.CodeCoverage` | 18.12.0 | library tests | Measures the [coverage](../200-development/025-build-and-test.md#measure-the-coverage) of the library and does nothing without the option `--coverage`; it needs Microsoft.Testing.Platform 2.5.0 or newer, which `xunit.v3` brings; its licence is that of the Microsoft .NET libraries, which allows the use for development and tests, and no package of this repository holds it |
| `Microsoft.Testing.Extensions.CrashDump`, `Microsoft.Testing.Extensions.HangDump` | 2.5.3 | library, generator, recorder and [documentation tests](../../tests/Documentation.Tests/) | Leave a dump of a test run that crashes or hangs, which [the hang limit](../500-operations/040-dotnet-local-check.md#the-hang-limit) asks of every test project |
| `PolySharp` | 1.17.1 | [library](../../src/AzuraCast.NET/AzuraCast.NET.csproj) on net10.0 | Source-generated polyfills: only `UnionAttribute` and `IUnion` (`PolySharpIncludeGeneratedTypes`), which the `union` keyword of the generated models needs and only .NET 11 has; internal types in the assembly, private to the project (`PrivateAssets="all"`), so no consumer references it; MIT licence, no dependencies |
| `xunit.v3` | 4.0.4 | library, generator, recorder and documentation tests | The test framework; the runner is the one set in [global.json](../../global.json) |

The [webhook sample](../../samples/AzuraCast.NET.Samples.Webhooks/) references no package: its SDK `Microsoft.NET.Sdk.Web` brings the ASP.NET Core shared framework.
The central versions apply to every target framework of the project that uses them, so the library tests on net10.0 also use `Microsoft.Extensions.TimeProvider.Testing` 11.1.0.
`PolySharp` moves by hand, because the [RUL analysers](#packages-of-the-rul-analysers) use it too and the library takes their version (comment in [dependabot.yml](../../.github/dependabot.yml)).

## Analysers

`GlobalPackageReference` entries reach every project except the two of the [RUL analysers](#packages-of-the-rul-analysers) and the two of the [guide blocks](#packages-of-the-guide-blocks), with the rules that [analysers and warnings](../000-handbook/125-json-and-build-rules.md#analysers-and-warnings) lists:

| Package | Version | Why |
|---|---|---|
| `Meziantou.Analyzer` | 3.0.365 | Correctness, performance and API design (MA rules) |
| `Microsoft.CodeAnalysis.BannedApiAnalyzers` | 5.6.0 | Reports the symbols of [BannedSymbols.txt](../../BannedSymbols.txt) and [BannedSymbols.Aot.txt](../../BannedSymbols.Aot.txt) (RS0030) |
| `Roslynator.Analyzers` | 5.1.1 | Style and simplification (RCS rules) |
| `Roslynator.CodeAnalysis.Analyzers` | 5.1.1 | Roslynator rules for Roslyn analyser code |
| `Roslynator.CodeFixes` | 5.1.1 | Code fixes in the editor; reports nothing in the build |
| `Roslynator.Formatting.Analyzers` | 5.1.1 | Formatting rules |
| `Roslynator.Refactorings` | 5.1.1 | Refactorings in the editor; reports nothing in the build |
| `SonarAnalyzer.CSharp` | 10.38.0.16364 | Bugs and code smells (S rules) |

The [RUL analysers](../000-handbook/240-rul-analysers.md) are a project reference of [Shared.Build.targets](../../Shared.Build.targets), not a package.

## Packages of the RUL analysers

[CodeRules.Analyzers.csproj](../../src/CodeRules.Analyzers/CodeRules.Analyzers.csproj) and [CodeRules.Analyzers.Tests.csproj](../../tests/CodeRules.Analyzers.Tests/CodeRules.Analyzers.Tests.csproj) hold their versions themselves, and Dependabot leaves both projects out:

| Package | Version | Project | Why |
|---|---|---|---|
| `Microsoft.CodeAnalysis.CSharp` | 5.12.0 | analysers | The Roslyn compiler API, in the version of the compiler of SDK 11.0.1xx, because an SDK with an older compiler than that version refuses the analysers |
| `Microsoft.CodeAnalysis.CSharp.Analyzer.Testing` | 1.1.4 | tests | The test harness that runs an analyser on source text |
| `Microsoft.CodeAnalysis.CSharp.Workspaces` | 5.12.0 | tests | The workspace API that the harness needs |
| `Microsoft.Testing.Extensions.CrashDump`, `Microsoft.Testing.Extensions.HangDump` | 2.5.3 | tests | Leave a dump of a test run that crashes or hangs |
| `PolySharp` | 1.17.1 | analysers | `IsExternalInit` and the required-member attributes, which netstandard2.0 lacks |
| `System.Security.Cryptography.Pkcs` | 11.0.1 | tests | A direct reference that lifts the vulnerable version that the testing package brings, until that package brings a fixed one |
| `xunit.v3` | 4.0.4 | tests | The test framework |

## Packages of the guide blocks

[CodeRules.GuideBlocks.csproj](../../tests/CodeRules.GuideBlocks/CodeRules.GuideBlocks.csproj) and [CodeRules.GuideBlocks.Tests.csproj](../../tests/CodeRules.GuideBlocks.Tests/CodeRules.GuideBlocks.Tests.csproj) hold their versions themselves too, and Dependabot leaves both projects out:

| Package | Version | Project | Why |
|---|---|---|---|
| `Microsoft.CodeAnalysis.CSharp` | 5.12.0 | guide blocks | The Roslyn compiler API, which compiles the code blocks of the guides; it runs the source generator of the SDK, so it is the compiler of the SDK that [global.json](../../global.json) pins |
| `Microsoft.Testing.Extensions.CrashDump`, `Microsoft.Testing.Extensions.HangDump` | 2.5.3 | tests | Leave a dump of a test run that crashes or hangs |
| `xunit.v3` | 4.0.4 | tests | The test framework |

## Library packages per framework

[AzuraCast.NET.csproj](../../src/AzuraCast.NET/AzuraCast.NET.csproj) has no central entry for the packages of this table; it defines one MSBuild property per package and framework and passes it as `VersionOverride`.
A central entry would never be used, because every framework overrides it, and Dependabot would still propose bumps for it.
Conditional central entries are not used, because it is not verified that Dependabot updates each one.
`PackageValidationBaselineVersion` in the same file names a release of the library itself and is no dependency ([the API baseline](../500-operations/025-releases.md#the-api-baseline)).

| Package | net10.0 | net11.0 | Why |
|---|---|---|---|
| `Microsoft.Extensions.Configuration.Abstractions` | 10.0.16 | 11.0.1 | `IConfigurationSection` of `AddAzuraCast(name, section)` and `ConfigurationPath` of the option failures |
| `Microsoft.Extensions.Configuration.Binder` | 10.0.16 | 11.0.1 | `Bind` of a section, with the source generator that `EnableConfigurationBindingGenerator` switches on, so the binding needs no reflection |
| `Microsoft.Extensions.DependencyInjection.Abstractions` | 10.0.16 | 11.0.1 | `IServiceCollection`, keyed services and the registration extensions |
| `Microsoft.Extensions.Http` | 10.0.16 | 11.0.1 | Named `HttpClient`s of `IHttpClientFactory` and the message handler filter that appends the key handler |
| `Microsoft.Extensions.Http.Resilience` | 10.11.1 | 11.1.0 | The standard resilience handler and the pipeline of the transfer client; own version train, brings Polly 8 |
| `Microsoft.Extensions.Logging.Abstractions` | 10.0.16 | 11.0.1 | `ILogger` and the `LoggerMessage` source generator of [AzuraCastLog.cs](../../src/AzuraCast.NET/Logging/AzuraCastLog.cs) |
| `Microsoft.Extensions.Options` | 10.0.16 | 11.0.1 | Named options, `IOptionsMonitor`, `IValidateOptions`, `ValidateOnStart` and the options validator generator |
| `Microsoft.Extensions.Options.ConfigurationExtensions` | 10.0.16 | 11.0.1 | `ConfigurationChangeTokenSource`, so a reloaded configuration section reaches the options of an instance |
| `System.Text.Json` | 11.0.1 | in the framework | The source generator of System.Text.Json 10 cannot read or write a `union` (it throws), the one of 11 does, and its generic `JsonSerializerOptions.GetTypeInfo<T>()` then exists on both frameworks; a consumer on net10.0 gets it as a dependency of the package; MIT licence |

## Per-framework packages of the test projects

The test projects pass the versions the same way, from properties in their own project files:

| Package | Project | net10.0 | net11.0 | Why |
|---|---|---|---|---|
| `Microsoft.Extensions.Configuration` | [AzuraCast.NET.Tests.csproj](../../tests/AzuraCast.NET.Tests/AzuraCast.NET.Tests.csproj) | 10.0.16 | 11.0.1 | Builds a configuration in memory for the registration tests |
| `Microsoft.Extensions.Diagnostics.Testing` | AzuraCast.NET.Tests.csproj | 10.11.1 | 11.1.0 | `FakeLogger`, which the log tests read; on both frameworks the version equals that of `Microsoft.Extensions.Http.Resilience` |
| `Microsoft.Extensions.Diagnostics.Testing` | [AzuraCast.NET.Recorder.Tests.csproj](../../tests/AzuraCast.NET.Recorder.Tests/AzuraCast.NET.Recorder.Tests.csproj) | | 11.1.0 | `FakeLogger`, which the recorder tests read; the project targets only net11.0 |
| `Microsoft.Extensions.Configuration` | [AzuraCast.NET.AotCheck.csproj](../../tests/AzuraCast.NET.AotCheck/AzuraCast.NET.AotCheck.csproj) | 10.0.16 | 11.0.1 | Builds a configuration in memory, as a host does from its files, so the AOT publish covers the binding |

[AzuraCast.NET.TestSupport](../../tests/AzuraCast.NET.TestSupport/) references only the library, and the other test projects reference only the packages of the first table and of this one.
