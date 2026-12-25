---
title: Review a dependency bump
type: runbook
summary: The commands and steps of this repository for the review of a release of a dependency, from the release notes to the validation beyond the local check.
audience: [agent, human]
covers: [Directory.Packages.props, src/AzuraCast.NET/AzuraCast.NET.csproj, global.json, scripts/tool-pins.json, scripts/tool-pins-project.json, scripts/Update-ToolPin.ps1, scripts/ToolPin.psm1, .config/dotnet-tools.json, .github/codeql/codeql-config.yml, .github/workflows/**, .github/dependabot.yml]
last_reviewed: 2026-12-25
status: current
---

# Review a dependency bump

Use this runbook for the commands of the skill [review-dependency-release](../../.agents/skills/review-dependency-release/SKILL.md) in this repository, whenever a dependency has a new release or Dependabot opens a pull request for one.
Follow it from the top; do not skip a check.
The facts it relies on (what is covered, where versions are pinned, what the repository lacks) are in the [dependency review reference](../400-reference/055-dependency-review.md).

**Last run:** 2026-12-18 on Windows, for every pinned dependency by hand: the patches of Meziantou and CodeQL and the minors of Roslynator, the `dotnet/extensions` test packages, oasdiff and Pester.

## Before you start

- Read [AGENTS.md](../../AGENTS.md), [CI and the local check](005-ci.md) and the [dependency review reference](../400-reference/055-dependency-review.md).
- Run every command from the repository root.

## Where the release notes are

1. Find the notes of every version in the range:
   - The `Microsoft.Extensions.*` packages, `System.Security.Cryptography.Pkcs` and the SDK have no release page of their own: read the release notes of the matching servicing release of .NET at [dotnet/core](https://github.com/dotnet/core/tree/main/release-notes), which list the packages, and the GitHub releases of `dotnet/runtime`.
     `dotnet/sdk` publishes no GitHub release for an 11.0 SDK, and the compare of two of its tags counts its merge history and lists only 250 commits, so take the changes of the SDK itself from the commit list of the Dependabot pull request.
   - The other packages publish GitHub releases or a changelog in their repository.
   - The release of an action or a tool is a GitHub release of its repository; for CodeQL, take the bundle version from `src/defaults.json` of the pinned `github/codeql-action` commit.

   **Expect:** notes for every version in the range, not only for the newest one.
   **Otherwise:** list the versions with step 2 and compare the tags of the repository for a version without notes.
2. List the versions of a package on NuGet:

   ```bash
   curl -s https://api.nuget.org/v3-flatcontainer/<id in lower case>/index.json
   ```

   **Expect:** a JSON list of every version.
   **Otherwise:** the id is not in lower case or is not on nuget.org.

## Move a pin of a tool

The pins of CodeQL and oasdiff are in [scripts/tool-pins-project.json](../../scripts/tool-pins-project.json) and those of actionlint, gitleaks, ShellCheck, shfmt, zizmor, PSScriptAnalyzer and Pester in [scripts/tool-pins.json](../../scripts/tool-pins.json), and [the pinned tools](030-local-check.md#the-pinned-tools) describes both files.
A pin of the second file moves only with `-General`, which its maintainer uses.

[scripts/Update-ToolPin.ps1](../../scripts/Update-ToolPin.ps1) reads the releases with `gh api` and writes the pins; never copy a hash by hand.
It does not move the .NET tools, which are pinned in [.config/dotnet-tools.json](../../.config/dotnet-tools.json).

1. List the pins that are out of date:

   ```bash
   pwsh scripts/Update-ToolPin.ps1 -Check
   ```

   **Expect:** one line for each pin that is out of date, with the page of the release and `(general)` for one of `tool-pins.json`, and the count.
   For CodeQL the version that is due is the default of the `github/codeql-action` commit that [codeql.yml](../../.github/workflows/codeql.yml) pins, so bump the action first.
   **Otherwise:** `Failed:` names the repository or the request that gave no answer; sign in with `gh auth login` when the limit of anonymous requests is reached.
2. Read the notes of the versions in between, then move the pin, with `-Version <version>` for another version than the one that `-Check` names:

   ```bash
   pwsh scripts/Update-ToolPin.ps1 -Tool <tool>
   ```

   The script downloads the archive of every platform, compares it with the SHA-256 digest that GitHub publishes for it, and writes the version and all hashes only when every archive matches.
   For CodeQL it downloads about 3.3 GB (2026-12-22), one archive at a time.
   For Pester and PSScriptAnalyzer it writes the SHA-256 of their package, as [the pinned tools](030-local-check.md#the-pinned-tools) says.

   **Expect:** `<tool>: <old version> to <new version> in scripts/<file>.`
   **Otherwise:** nothing is written.
   A checksum mismatch is a broken download or a replaced archive: run it again, and leave the pin alone when it stays.
   An old release for which GitHub has no digest, such as actionlint 1.7.7 of January 2025, cannot be pinned with the script.
   An archive that the release does not have was renamed: correct its `name` in the file of the pins.
3. For the CodeQL packs, change the version of all three entries of `packs` in [codeql-config.yml](../../.github/codeql/codeql-config.yml), which the workflow and the part `codeql` both read.

   **Expect:** all three entries name the new version.
   **Otherwise:** the part `codeql` fails on a pack without a version.
4. Run the step that uses the tool ([Validation](#validation)).

   **Expect:** the step passes with the new pin.
   **Otherwise:** a skipped step says that the download or the install failed; a failed one names the finding of the new version.

## Placement

1. Restore and find where the package sits:

   ```bash
   dotnet restore AzuraCast.NET.slnx
   git grep -n "<package>" -- Directory.Packages.props Directory.Build.props '*.csproj'
   ```

   **Expect:** the lines that pin and reference the package.
   **Otherwise:** the package is transitive or not used; say so.
2. List every resolved version per project, and the direct reference behind a transitive one:

   ```bash
   dotnet package list --project AzuraCast.NET.slnx --include-transitive --format json
   dotnet nuget why AzuraCast.NET.slnx <package>
   ```

   **Expect:** the version and the chain that brings it.
   **Otherwise:** no project resolves the package, so nothing here uses it; say so.
3. List the advisories:

   ```bash
   dotnet package list --project AzuraCast.NET.slnx --vulnerable --include-transitive
   ```

   **Expect:** no vulnerable package.
   **Otherwise:** the package must be bumped before the change merges.

## Inventory

1. Find what the repository uses of the dependency:

   ```bash
   git grep -n -E "^using <Namespace>(\.|;)" -- '*.cs'
   git grep -n -E "<Type>|<ExtensionMethod>\(" -- 'src/**/*.cs' 'tests/**/*.cs' 'tools/**/*.cs'
   git grep -n "<package or option name>" -- '*.props' '*.targets' '*.csproj' '*.json' .editorconfig
   ```

   **Expect:** the files, options and members that use it.
   **Otherwise:** nothing uses it; say so and stop.
2. Then read the surface of the package where it is used:
   - **`Microsoft.Extensions.*`:** the registration and options code of the library ([Http/](../../src/AzuraCast.NET/Http/) holds the clients and the resilience pipelines, [Serialization/](../../src/AzuraCast.NET/Serialization/) the JSON side) and the samples in [samples/](../../samples/); the AOT check registers the library too.
   - **`Microsoft.OpenApi`, `Microsoft.OpenApi.YamlReader` and `BinkyLabs.OpenApi.Overlays`:** the model generator in [tools/AzuraCast.NET.ModelGenerator/](../../tools/AzuraCast.NET.ModelGenerator/) and the contract tests in [tests/AzuraCast.NET.Tests/Contract/](../../tests/AzuraCast.NET.Tests/Contract/).
     A new reader version can change what the patched document yields, so regenerate the models and read the diff.
   - **`Microsoft.CodeAnalysis.*`:** [tests/AzuraCast.NET.Documentation.Tests/](../../tests/AzuraCast.NET.Documentation.Tests/), which compiles the code of the guides, and the analysers in [src/CodeRules.Analyzers/](../../src/CodeRules.Analyzers/) with their tests; an SDK with an older compiler than their Roslyn version refuses the analysers.
   - **Analysers (Meziantou, Roslynator, Sonar, BannedApiAnalyzers):** the rules switched off or changed in [.editorconfig](../../.editorconfig), the `NoWarn` lists in the project files and every `SuppressMessage` and `#pragma warning disable`.
   - **`xunit.v3`:** the test projects and the runner set in [global.json](../../global.json) (`Microsoft.Testing.Platform`).

   **Expect:** a list of the members, options and rules in use, to hold against the release notes.
   **Otherwise:** for a dependency that the list does not name, read the files that step 1 found.

## Workarounds

1. List what the repository carries because of a dependency:

   ```bash
   git grep -n -i -E "hack|workaround|temporary|until .* (fixed|released)|github\.com/[^ ]+/(issues|pull)/[0-9]+|[A-Za-z0-9-]+/[A-Za-z0-9.-]+#[0-9]+" -- '*.cs' '*.csproj' '*.props' '*.targets' '*.yml' '*.ps1' '*.psm1'
   git grep -n -E "NoWarn|SuppressMessage|#pragma warning disable" -- '*.cs' '*.csproj' '*.props' '*.targets' '*.ps1' '*.psm1' .editorconfig
   ```

   **Expect:** the hits, each with a reason or a removal condition.
   **Otherwise:** a hit without a reason is a finding of its own.
2. Compare the known workarounds of the [reference](../400-reference/055-dependency-review.md#workarounds) with the release.

   **Expect:** no removal condition is met.
   **Otherwise:** remove the workaround and its row in this change, and prove that the case it was for works without it.

## Apply

1. Apply what fits the repository, by these rules:
   - **Dependabot branch:** merge `main` into it first, then look at the diff: when it shows the whole file changed, Dependabot committed it with CRLF, as it did for `global.json` and [backports.yml](../../.github/workflows/backports.yml), and `git add --renormalize <file>` stores it with LF again, as [.gitattributes](../../.gitattributes) asks.
   - **New package:** add its `PackageVersion` to [Directory.Packages.props](../../Directory.Packages.props) and a `PackageReference` to the project, check its licence and its own dependencies (`dotnet nuget why`), and that it is trimming- and AOT-safe.
     Say so as a call-out in the pull request ([framework first](../000-handbook/010-working-rules.md#framework-first)).
   - **Per-framework package:** change the version of both frameworks' properties in the library project, or only the one whose line moved.
   - **Text that users see:** exception and log messages, documents and comments follow the [writing style](../000-handbook/050-writing-style.md), and log messages also the [logging rules](../000-handbook/110-csharp-coding.md#logging).
   - **Configuration:** set a new analyser option in [.editorconfig](../../.editorconfig) with the reason as a comment.
   - **Changelog:** [CHANGELOG.md](../../CHANGELOG.md), under `[Unreleased]`, when a consumer of the library notices the change.
   - **Releases:** a release of the library is a separate task; do not start one from a review.

   **Expect:** the diff holds only what a finding of the review asks for.
   **Otherwise:** move the rest to a pull request of its own.
2. Change a version only on request, in the files of the [placement table](../400-reference/055-dependency-review.md#placement), together with the dependencies that move with it.

   **Expect:** the restore succeeds and step 2 of [Placement](#placement) lists the new version.
   **Otherwise:** another package holds the old version back; `dotnet nuget why` names it.

## Validation

1. Run the [local check](005-ci.md#the-local-check), which for a package or SDK bump builds Debug and Release with warnings as errors, runs the tests, publishes the AOT check for both frameworks and checks the package:

   ```bash
   pwsh scripts/Invoke-LocalCheck.ps1
   ```

   **Expect:** `Local check OK.`
   **Otherwise:** fix the finding the failed step names.
2. Then check the following:
   - The AOT check of net10.0 and net11.0 shows no new `IL2xxx` or `IL3xxx` warning; a new or bumped package that the library reaches is the case this check exists for.
     Say which runtime ran, because the check publishes for the runtime of the machine.
   - Both builds, `-c Release` and `-c Debug`, end with 0 warnings; a new analyser release can add findings, which are fixed or switched off with the reason.
   - After a bump of the OpenAPI packages, regenerate the models and read the diff of the `*.g.cs` files:

     ```bash
     dotnet run --project tools/AzuraCast.NET.ModelGenerator -c Release
     ```

   - For a bump of [global.json](../../global.json), run the local check on the new SDK and read the [major move](../000-handbook/155-dotnet-major-move-of-the-library.md) when the major changes.
   - For a bump of a tool pin, run the step that uses it (`-Part codeql` for CodeQL, `-Part package` for CycloneDX and the package validation, `-Part site` for DocFX).
     For oasdiff and clio make a snapshot dry run with `-Ref` and an older release tag, because the run stops before both while the snapshot is current.
   - For a bump of an action, the local check reads the workflows and asks GitHub whether [the new pin](120-pins-of-the-actions.md) is the named version and has no known vulnerability; the pull request runs only its own two workflows, so name the other workflows with the action, whose run was not made.
   - Compare the library package of the base branch and the branch (`artifacts/package/release/`): the dependency list in the `.nuspec` and the size of the `.nupkg`.

   **Expect:** no new warning, and only differences that the release explains.
   **Otherwise:** fix the finding, or keep the old version and give the reason in the report.
3. Name in the report which of these ran, on which operating system, and what was not verified.

   **Expect:** every check of step 2 is named as passed or as not run.
   **Otherwise:** run what is missing, or say why it cannot run here.

## Afterwards

- Update the document that lists the fact, because the `covers` of a document do not say which of its facts a bump changes: the [dependencies page](../400-reference/045-dependencies.md) and any other document that names a version.
