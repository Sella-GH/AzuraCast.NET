---
title: Build, pack and test
type: guide
summary: Restore, build, pack and test the solution from the command line, run every check at once with the local check, measure the coverage of the library, and list what to check before a pull request.
audience: [agent, human]
covers: [AzuraCast.NET.slnx, Shared.Build.props, Shared.Build.targets, Directory.Build.props, Directory.Build.targets, Directory.Packages.props, src/AzuraCast.NET/AzuraCast.NET.csproj, .github/workflows/pull-request.yml, scripts/LocalCheckProject.psm1, scripts/LocalCheckCoverage.psm1, scripts/Test-Documentation.ps1, global.json, tests/*/*.csproj, tests/code-coverage.xml, tests/AzuraCast.NET.Tests/ErrorMatrixTests.cs, tests/AzuraCast.NET.Tests/Errors/ErrorsMapperMatrixTests.cs, tests/Documentation.Tests/**, tests/CodeRules.Analyzers.Tests/AnalyzerRunner.cs]
last_reviewed: 2026-12-25
status: current
---

# Build, pack and test

Use this guide for the everyday commands and for the checks that a change passes before its pull request.
Run every command from the repository root.

## Before you start

- Finish the [setup](005-setup.md).

## Steps

### Restore the packages

Restore the packages of [AzuraCast.NET.slnx](../../AzuraCast.NET.slnx):

```bash
dotnet restore AzuraCast.NET.slnx
```

### Build both configurations

Build in both configurations; a warning is a defect, so both must end with `0 Warning(s)` and `0 Error(s)`:

```bash
dotnet build AzuraCast.NET.slnx -c Release
dotnet build AzuraCast.NET.slnx -c Debug
```

### Pack the library

Pack the library.
Only the library is packable: every other project sets `IsPackable` to `false`, and the library packs only on `dotnet pack`, never on a build.

```bash
dotnet pack AzuraCast.NET.slnx -c Release
```

The pack also runs the [package validation](https://learn.microsoft.com/dotnet/fundamentals/apicompat/package-validation/overview) of the SDK in its strict mode, which [AzuraCast.NET.csproj](../../src/AzuraCast.NET/AzuraCast.NET.csproj) turns on.
It fails the pack with a `CP` error when the public API of the net10.0 and the net11.0 assembly differs, for example `CP0001` for a public type that only one of them has.
Give both frameworks the same API.
It also fails when the API breaks a caller of the last release ([the API baseline](#the-api-baseline)).

The pack writes an SBOM, the list of the packages that the library depends on, and puts it into the `.nupkg` as `sbom/AzuraCast.NET.cdx.json` ([what it holds](../300-guides/verify-the-package.md#read-the-sbom)).
The target `WriteSbom` of the project restores the tools of [.config/dotnet-tools.json](../../.config/dotnet-tools.json) and runs CycloneDX, which reads the index of nuget.org, so a pack without a network fails with `MSB3073`.
The SBOM carries the time of the pack and a new serial number, so two packs of one commit differ in it.

The `.snupkg` holds the symbols, with which a debugger steps into the library.
Source Link gives each source file its address on GitHub at the packed commit, and a generated file is embedded.
[The check of the symbols](../500-operations/005-ci.md#the-check-of-the-symbols) fails when a file has neither, for example because a `PathMap` renames the files.

The `.nupkg` and the `.snupkg` symbol package land in `artifacts/package/release/`.
A pack of the Debug configuration writes to `artifacts/package/debug/`.
All build output goes below `artifacts/` (`UseArtifactsOutput`), which Git ignores.

### Run the tests

Run the tests of [tests/AzuraCast.NET.Tests/](../../tests/AzuraCast.NET.Tests/) (the library, on net10.0 and net11.0), [tests/CodeRules.Analyzers.Tests/](../../tests/CodeRules.Analyzers.Tests/), [tests/AzuraCast.NET.ModelGenerator.Tests/](../../tests/AzuraCast.NET.ModelGenerator.Tests/) and [tests/AzuraCast.NET.Recorder.Tests/](../../tests/AzuraCast.NET.Recorder.Tests/).
[tests/Documentation.Tests/](../../tests/Documentation.Tests/) compiles the C# blocks of the guides, of the [pages about breaking changes](../site/breaking-changes/index.md) and of the package readme against the library on net10.0 and net11.0, and [tests/CodeRules.GuideBlocks.Tests/](../../tests/CodeRules.GuideBlocks.Tests/) tests the compiler of the blocks.
They run on xunit v3 on Microsoft.Testing.Platform ([global.json](../../global.json) selects the runner):

```bash
dotnet test --solution AzuraCast.NET.slnx -c Release
```

The local check runs them with [the hang limit](../500-operations/040-dotnet-local-check.md#the-hang-limit), so a test that waits for ever ends the run with a dump.
The first run downloads the .NET reference assemblies that the tests compile against from nuget.org, so it needs network access once.
The library tests replay responses recorded from a local AzuraCast and call no server; [Record test fixtures](055-record-fixtures.md) explains the recording.
Error handling is tested from the table in [ErrorsMapperMatrixTests.cs](../../tests/AzuraCast.NET.Tests/Errors/ErrorsMapperMatrixTests.cs), which runs through [ErrorMatrixTests.cs](../../tests/AzuraCast.NET.Tests/ErrorMatrixTests.cs): each row serves one response, and the call must throw the exception of the row.

## The API baseline

`PackageValidationBaselineVersion` in the project file names a release on nuget.org, and every pack [compares the public API with it](https://learn.microsoft.com/dotnet/fundamentals/apicompat/package-validation/baseline-version-validator), in both configurations.
The [compatibility rules](../000-handbook/135-library-api.md#compatibility) say which breaks are allowed, and the [releases runbook](../500-operations/025-releases.md#the-api-baseline) which release is the baseline.

| Error | Cause |
|---|---|
| `CP0002` | A public member is gone, or its signature changed |
| `CP0006` | A public interface has a new member without a default implementation |
| `CP0011` | The value of an enum member changed |
| `CP0017` | A parameter has another name, which breaks a call with a named argument |
| `PKV006` | A target framework is gone |
| `Unnecessary suppressions found` | An entry of `CompatibilitySuppressions.xml` hides nothing any more |

Microsoft lists [every error](https://learn.microsoft.com/dotnet/fundamentals/apicompat/diagnostic-ids).

To record a break that the rules allow, or to drop the entries that hide nothing any more, write the file `src/AzuraCast.NET/CompatibilitySuppressions.xml` anew and commit it:

```bash
dotnet pack src/AzuraCast.NET/AzuraCast.NET.csproj -c Release -p:ApiCompatGenerateSuppressionFile=true
```

The command accepts every break that it finds, so read each entry of the diff.
Delete the file when it holds no `<Suppression>`.

The rule for attributes, `ApiCompatEnableRuleAttributesMustMatch`, stays off.
On 2026-12-24 it did not report a property that changed from `Uri` to `Uri?`, and it failed on a model that only got new optional properties, because the compiler then stores the nullability of the other members in another way.

### When nuget.org does not answer

The restore downloads the baseline like any other package and keeps it in the package folder of the machine.
A machine that has it restores and compares without a network, although the pack still needs nuget.org for the SBOM.
Without it the restore fails with `NU1301`, or with `NU1102` for a version that nuget.org does not list yet, and a pack without a restore fails with `MSB4018`.
No pack passes without the comparison.
A runner of GitHub starts with an empty package folder, so there an outage fails the restore of every package: run the job again later.

## Run every check at once

The local check runs the [general steps](../500-operations/030-local-check.md#the-general-steps) and the [steps of this repository](../500-operations/005-ci.md#the-steps-of-this-repository), from the secret scan to the check of a clean working tree, for the parts that the change needs.
It is the CI of this repository, so GitHub runs it for every pull request, and the full run on your machine is optional:

```bash
pwsh scripts/Invoke-LocalCheck.ps1
```

It needs PowerShell besides the SDK ([setup](005-setup.md#before-you-start)), and downloads its pinned tools once ([tools](../500-operations/005-ci.md#tools)).
A change of documents under [docs/](../) runs only the steps that run every time, such as the documentation check, except for the guides and the site, which bring parts of their own ([the rules for the paths](../500-operations/065-local-check-parts.md#the-rules-for-the-paths)).
`-Part all` runs every part but `coverage` and `codeql` ([the parts](../500-operations/065-local-check-parts.md)).
The documentation check also runs alone:

```bash
pwsh scripts/Test-Documentation.ps1
```

The [runbook](../500-operations/055-run-the-local-check.md#steps) also shows how to run the Pester tests of the scripts alone.

[The local check](../500-operations/030-local-check.md) describes the table at the end of a run and the log of a failed step.

## Measure the coverage

The part `coverage` of the local check measures which lines of the library the tests run:

```bash
pwsh scripts/Invoke-LocalCheck.ps1 -Part coverage
```

The part brings the part `build`, and after its tests the step Coverage runs the library tests once more with [Microsoft.Testing.Extensions.CodeCoverage](https://github.com/microsoft/codecoverage) and writes `artifacts/coverage/coverage.cobertura.xml`.
[The coverage](../500-operations/040-dotnet-local-check.md#the-coverage) says what the report holds and when the step fails.
The [pull request workflow](../../.github/workflows/pull-request.yml) measures the coverage of every pull request and keeps the report as the artifact `coverage` of its run for 7 days.

| Subject | Fact |
|---|---|
| What counts | The files of [src/AzuraCast.NET/](../../src/AzuraCast.NET/), those that the [model generator](135-model-generator.md) writes included; [code-coverage.xml](../../tests/code-coverage.xml) leaves out every other assembly and the output of the source generators of .NET |
| Which tests run | Those of [tests/AzuraCast.NET.Tests/](../../tests/AzuraCast.NET.Tests/), because the other test projects run no code of the library |
| Allocation tests | A test that compares the allocated bytes of two calls carries `[Trait("Category", "Allocation")]`, and [LocalCheckProject.psm1](../../scripts/LocalCheckProject.psm1) leaves it out of this step with `--filter-not-trait`, because the measured code allocates more than the code that ships. The step Test Release runs it |

To read the report as a web page, open it with [ReportGenerator](https://github.com/danielpalme/ReportGenerator), which the repository does not install:

```bash
dotnet tool install --global dotnet-reportgenerator-globaltool
reportgenerator -reports:artifacts/coverage/coverage.cobertura.xml -targetdir:artifacts/coverage/html
```

## Reproducible builds

Two builds of one commit produce byte-identical assemblies, as the rules for [reproducible builds](../000-handbook/120-csharp-json-aot-and-analysers.md#reproducible-builds) ask.
`ContinuousIntegrationBuild` ([Shared.Build.props](../../Shared.Build.props)) is switched on when `GITHUB_ACTIONS` or `CI` is `true`.
To check it, run this block twice and compare the two hashes:

```bash
rm -rf artifacts src/*/obj src/*/bin tests/*/obj tests/*/bin
dotnet build AzuraCast.NET.slnx -c Release
pwsh -NoProfile -Command "(Get-FileHash artifacts/bin/AzuraCast.NET/release_net10.0/AzuraCast.NET.dll).Hash"
```

## Before a pull request

- `pwsh scripts/Invoke-LocalCheck.ps1` ends with `Local check OK.`
  Nullable warnings and the NuGet audit warnings `NU1901` to `NU1904` are errors by design ([Shared.Build.props](../../Shared.Build.props)).
- The documents that describe the change are updated, and [docs/README.md](../README.md) lists every added, renamed or removed document.
- No secret, API key or real host name is in the change ([security](../000-handbook/080-security.md)); the secret scan of the local check reads the history.

## Check the result

```bash
dotnet build AzuraCast.NET.slnx -c Release
dotnet test --solution AzuraCast.NET.slnx -c Release --no-build
dotnet pack AzuraCast.NET.slnx -c Release --no-build
ls artifacts/package/release
```

The build ends with `0 Warning(s)` and `0 Error(s)`, every test passes, and the folder holds one `.nupkg` and one `.snupkg` of the library and none of another project.

## Related

- [Run the sample](035-run-the-sample.md)
- [Build the documentation site](010-documentation-site.md)
