---
title: Dependency review
type: reference
summary: This repository's facts for the dependency release review, namely what the review covers, where versions are pinned, what the repository lacks and the known workarounds.
audience: [agent, human]
covers: [.devcontainer/Dockerfile, tests/CodeRules.Analyzers.Tests/CodeRules.Analyzers.Tests.csproj, Directory.Packages.props, Shared.Build.props, Directory.Build.props, src/AzuraCast.NET/AzuraCast.NET.csproj, tests/AzuraCast.NET.Tests/AzuraCast.NET.Tests.csproj, tests/AzuraCast.NET.Recorder.Tests/AzuraCast.NET.Recorder.Tests.csproj, tests/AzuraCast.NET.AotCheck/AzuraCast.NET.AotCheck.csproj, global.json, scripts/tool-pins.json, scripts/tool-pins-project.json, scripts/Update-ToolPin.ps1, .config/dotnet-tools.json, .github/codeql/codeql-config.yml, .github/workflows/**, .github/dependabot.yml, scripts/Test-PowerShell.ps1, scripts/LocalCheckSteps.psm1]
last_reviewed: 2026-12-25
status: current
---

# Dependency review

This is the profile of this repository for the skill [review-dependency-release](../../.agents/skills/review-dependency-release/SKILL.md).
It holds the facts, the skill holds the method, and the commands and steps are in the [runbook](../500-operations/035-review-a-dependency-bump.md).
Claude Code finds the skill through the stub [.claude/skills/review-dependency-release/SKILL.md](../../.claude/skills/review-dependency-release/SKILL.md), which points to it; other assistants read [.agents/skills/](../../.agents/skills/) directly.
All paths are relative to the repository root.

## Scope

The skill covers every dependency whose version is pinned in the repository, wherever [Placement](#placement) says it is pinned.

What goes through another flow:

| Dependency | Flow |
|---|---|
| A new .NET major | [The move to the next .NET major](../000-handbook/155-dotnet-major-move-of-the-library.md) |
| A new minor or major of a package | A task of its own ([dependencies](../000-handbook/010-working-rules.md#dependencies)); for a NuGet package Dependabot proposes patches only, and actions and the SDK follow [Dependabot](../500-operations/015-workflows-and-dependabot.md#dependabot) |
| The packages of the [RUL analysers](045-dependencies.md#packages-of-the-rul-analysers) and of the [guide blocks](045-dependencies.md#packages-of-the-guide-blocks) | They come with the next version of those projects |
| `PolySharp` of the library | It takes the version of the RUL analysers, by hand |

Read [AGENTS.md](../../AGENTS.md) first, then [CI and the local check](../500-operations/005-ci.md) and [native AOT and trimming](../000-handbook/120-csharp-json-aot-and-analysers.md#native-aot-and-trimming) with [the rules of this repository](../000-handbook/125-json-and-build-rules.md#native-aot-and-trimming); the rules of the handbook apply to every step.
The library is released, so a raised dependency of the package raises it for every consumer, and within one AzuraCast version the public API does not break ([compatibility](../000-handbook/135-library-api.md#compatibility)).

## Placement

Where each kind of version is pinned; the packages, their versions and their reasons are in [the dependencies page](045-dependencies.md).

| Kind | Where | Moves together with |
|---|---|---|
| Central package | The `PackageVersion` entries of [Directory.Packages.props](../../Directory.Packages.props), and its `GlobalPackageReference` analysers (Meziantou, BannedApiAnalyzers, Roslynator, Sonar) | Nothing, except `PolySharp`, which moves with the RUL analysers |
| `Microsoft.Extensions.*` of the library, and `System.Text.Json` on net10.0 | One property per target framework in [AzuraCast.NET.csproj](../../src/AzuraCast.NET/AzuraCast.NET.csproj), passed as `VersionOverride` | The packages of one framework; net10.0 stays on the 10.0 line and net11.0 on the 11.0 line, except `System.Text.Json`, which net10.0 takes from the 11.0 line, and `Microsoft.Extensions.Http.Resilience` has a version train of its own; check by hand that each Dependabot pull request moved these properties as well, because it is not verified that Dependabot rewrites a property of a per-framework `PropertyGroup` |
| `Microsoft.Extensions.Diagnostics.Testing` and `Microsoft.Extensions.Configuration` | `VersionOverride` per target framework in [AzuraCast.NET.Tests.csproj](../../tests/AzuraCast.NET.Tests/AzuraCast.NET.Tests.csproj), in [AzuraCast.NET.Recorder.Tests.csproj](../../tests/AzuraCast.NET.Recorder.Tests/AzuraCast.NET.Recorder.Tests.csproj) for the first and in [AzuraCast.NET.AotCheck.csproj](../../tests/AzuraCast.NET.AotCheck/AzuraCast.NET.AotCheck.csproj) for the second | The `Microsoft.Extensions` line of the library |
| The SDK | `sdk.version` of [global.json](../../global.json), with `rollForward` set to `latestFeature` | `Microsoft.CodeAnalysis.CSharp` of the [guide blocks](045-dependencies.md#packages-of-the-guide-blocks) |
| A tool | [scripts/tool-pins.json](../../scripts/tool-pins.json), [scripts/tool-pins-project.json](../../scripts/tool-pins-project.json) and [.config/dotnet-tools.json](../../.config/dotnet-tools.json) | The version and the hash of every platform in the two pin files, which [Update-ToolPin.ps1](../../scripts/Update-ToolPin.ps1) writes together, while `.config/dotnet-tools.json` holds versions only and is not written by the script; CodeQL moves with the pinned `github/codeql-action`, and Pester and PSScriptAnalyzer have one SHA-256 each, that of their package |
| The base image of the dev container | The `FROM` line of the [Dockerfile](../../.devcontainer/Dockerfile), with its digest | Nothing, and [Dependabot](../500-operations/015-workflows-and-dependabot.md#dependabot) proposes it |
| The CodeQL query packs | The `packs` entries of [codeql-config.yml](../../.github/codeql/codeql-config.yml) | Each other |
| An action | A full commit SHA in the workflow with its version as a comment | Nothing, except `github/codeql-action`, with which the CodeQL pin moves; a new action also goes into the list in [Workflows and Dependabot](../500-operations/015-workflows-and-dependabot.md#pinned-actions) |

The advisories: NuGet audit runs on every restore with `NuGetAuditMode` `all`, and NU1901 to NU1904 are errors in [Shared.Build.props](../../Shared.Build.props), so a vulnerable package fails the build until it is bumped.

## What this repository does not have

An item that needs one of these does not apply, however convenient.

| Not here | Because |
|---|---|
| Reflection | The library is AOT-compatible and trimmable, so an API that needs reflection or runtime code generation does not apply ([AOT hard rule](../../AGENTS.md#hard-rules)) |
| Reflection-based JSON | Every serialised type is in a source-generated context ([JSON hard rule](../../AGENTS.md#hard-rules)) |
| A new trigger of a workflow | A workflow starts only on the events that the local check allows it, so a feature that adds a trigger does not apply ([workflows](../000-handbook/015-gate-and-upstream.md#workflows)) |
| Other frameworks | The library targets net10.0 and net11.0 only |
| A database, a user interface or a server | The library is an HTTP client, and the samples only show its use |

## Workarounds

The workarounds that comments name; the commands that find the rest are in the [runbook](../500-operations/035-review-a-dependency-bump.md#workarounds).

| Workaround | Where | Removal condition |
|---|---|---|
| The pin of `System.Security.Cryptography.Pkcs` | [CodeRules.Analyzers.Tests.csproj](../../tests/CodeRules.Analyzers.Tests/CodeRules.Analyzers.Tests.csproj) | See [the packages of the RUL analysers](045-dependencies.md#packages-of-the-rul-analysers) |
| PSScriptAnalyzer in a child process with one processor, repeated after a crash or a hang | [Test-PowerShell.ps1](../../scripts/Test-PowerShell.ps1) | A PSScriptAnalyzer release after 1.25 whose rules no longer fail or hang on parallel tasks |
| actionlint without ShellCheck for a workflow with a long `run` script | [LocalCheckActionlint.psm1](../../scripts/LocalCheckActionlint.psm1) | An actionlint release that fixes [actionlint#763](https://github.com/rhysd/actionlint/issues/763) |
| The copy of the workflows without the keys that actionlint takes for mistakes, such as `queue` and `cache-mode` | [LocalCheckActionlint.psm1](../../scripts/LocalCheckActionlint.psm1) | An actionlint release that knows a key, which a test reports |
| `GenerateDocumentationFile`, without which the compiler reports no unnecessary `using` | [Shared.Build.props](../../Shared.Build.props) | [dotnet/roslyn#41640](https://github.com/dotnet/roslyn/issues/41640) is fixed |
| The patches of the AzuraCast document | [openapi/patches.yml](../../openapi/patches.yml) | They fix defects of the AzuraCast document, not of a dependency; a newer `Microsoft.OpenApi` can still make one obsolete or break one |
