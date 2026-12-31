---
title: Parts of the local check
type: reference
summary: The parts that this repository adds to the local check, and the rules from a changed path to the parts that it needs.
audience: [agent, human]
covers: [scripts/LocalCheckProject.psm1]
last_reviewed: 2026-12-25
status: current
---

# Parts of the local check

[LocalCheckProject.psm1](../../scripts/LocalCheckProject.psm1) adds these parts to the [general ones](030-local-check.md#the-parts), and the [steps](005-ci.md#the-steps-of-this-repository) are on the page of the CI:

| Part | Steps | Brings |
|---|---|---|
| `restore` | Restore | Nothing |
| `debug` | Build Debug | `restore` |
| `build` | Build Release, Test Release | `restore` |
| `package` | Pack Release, Package | `build`, because it packs the Release build |
| `aot` | AOT check | Nothing, because its publish restores and compiles what it needs |
| `site` | Site tools, Site reference, Site | Nothing |
| `coverage` | Coverage | `build`, because it tests the Release build |
| `codeql` | CodeQL | Nothing |

The Debug build is a part of its own, because nothing uses its result, so `package` does not wait for it.
`coverage` and `codeql` run only when they are named, and `all` leaves them out.
`coverage` only measures, because the step Test Release runs every test without it, and `codeql` takes several minutes and builds the solution once more.
`-Part auto,coverage` runs what the change needs and the coverage, and `-Part all,coverage,codeql` runs every part.

## The rules for the paths

With `auto` a changed path needs the parts of every [general rule](030-local-check.md#which-parts-run) and of every rule of this table that matches it, and the change needs the parts of all its paths:

| Paths | Parts | Why |
|---|---|---|
| `src/AzuraCast.NET/*`, `src/CodeRules.Analyzers/*` | `debug`, `build`, `package`, `aot`, `site` | The library is packed, published with native AOT and documented, and [Shared.Build.targets](../../Shared.Build.targets) runs the analysers over it |
| `samples/AzuraCast.NET.Samples.Console/*`, `tests/AzuraCast.NET.AotCheck/*` | `debug`, `build`, `aot` | The AOT check publishes the console sample and the consumer |
| `samples/*`, `src/*`, `tests/*` except `tests/scripts/*` and `tests/githooks/*`, `tools/*`, `openapi/*`, `docs/300-guides/*`, `docs/site/breaking-changes/*` | `debug`, `build` | The builds compile them (the samples are only built), the tests read the OpenAPI snapshot and compare the committed `*.g.cs` files with the generator output, and the [documentation tests](180-documentation-site.md#the-tests-of-the-c-blocks) compile the code blocks of the guides and of the pages about breaking changes |
| `*.csproj` | `package` | A project file can make a project packable, which the step Package refuses |
| `Directory.*.props`, `Directory.*.targets`, `*.Build.props`, `*.Build.targets`, [global.json](../../global.json) | `debug`, `build`, `package`, `aot`, `site` | They change what every project compiles and the SDK that the tools run on |
| `*.slnx`, [NuGet.Config](../../NuGet.Config), `BannedSymbols*.txt`, `*.editorconfig` | `debug`, `build`, `package`, `aot` | They change the projects of the solution, the package sources and the findings of the analysers |
| [.config/dotnet-tools.json](../../.config/dotnet-tools.json) | `package`, `site` | It pins CycloneDX, which writes the SBOM of the package, the tool that checks its symbols, and DocFX |
| `LICENSE` | `package` | The package holds it |
| `docs/site/*`, `docs/300-guides/*` | `site` | DocFX builds them |
| [scripts/PackageSbom.psm1](../../scripts/PackageSbom.psm1), [scripts/PackageSuppression.psm1](../../scripts/PackageSuppression.psm1), [scripts/PackageSymbol.psm1](../../scripts/PackageSymbol.psm1) | `package` | The step Package reads the SBOM, the suppressed breaks and the symbols with them |
| [scripts/DotnetCommand.psm1](../../scripts/DotnetCommand.psm1) | `package`, `aot` | The steps Package and AOT check read the properties of a project with it |
| [.github/workflows/ci.yml](../../.github/workflows/ci.yml) | `pester`, for the folder [tests/scripts/LocalCheckProject](../../tests/scripts/LocalCheckProject/) | A test compares the parts of its jobs with those of `all` |
| [.github/workflows/pull-request.yml](../../.github/workflows/pull-request.yml) | `pester`, for the folder [tests/scripts/LocalCheckJob](../../tests/scripts/LocalCheckJob/) | A test compares what its jobs run with what the change needs |
| `.github/codeql/*` | `pester`, for the folder [tests/scripts/ProjectFiles](../../tests/scripts/ProjectFiles/) | A test reads the lines of the filter |

A rule that names test folders brings the part `linux` too, as [every set of test folders](030-local-check.md#which-parts-run) does.
