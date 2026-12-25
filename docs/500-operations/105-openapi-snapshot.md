---
title: The OpenAPI snapshot
type: reference
summary: The files of the OpenAPI snapshot, the tests that read it, and what the script that updates it does with which parameters.
audience: [agent, human]
covers: [scripts/Update-OpenApiSnapshot.ps1, scripts/OpenApi*.psm1, .github/workflows/openapi-snapshot.yml, openapi/**, tests/AzuraCast.NET.Tests/Contract/PatchedDocumentTests.cs, tests/AzuraCast.NET.Tests/Contract/*Example*.cs, tests/AzuraCast.NET.Tests/Contract/OperationCoverage.cs, tests/AzuraCast.NET.Tests/Contract/OpenApiOperations.cs]
last_reviewed: 2026-12-25
status: current
---

# The OpenAPI snapshot

The library targets the newest stable AzuraCast release, and its tests read a snapshot of the AzuraCast OpenAPI document in [openapi/](../../openapi/), committed instead of downloaded, so the tests are reproducible:

| File | Content |
|---|---|
| [openapi.yml](../../openapi/openapi.yml) | [`web/static/openapi.yml`](https://github.com/AzuraCast/AzuraCast/blob/main/web/static/openapi.yml) of AzuraCast byte for byte, stored with LF line endings ([.gitattributes](../../.gitattributes)) |
| [upstream-commit.txt](../../openapi/upstream-commit.txt) | The AzuraCast commit of the release tag the document comes from |
| [patches.yml](../../openapi/patches.yml) | An [OpenAPI Overlay](https://spec.openapis.org/overlay/latest.html) whose actions fix the defects of the document, each with its reason in `description`; nothing is reported to AzuraCast ([the AzuraCast project](../000-handbook/015-gate-and-upstream.md#the-azuracast-project)) |
| [uncovered-operations.txt](../../openapi/uncovered-operations.txt) | The operation IDs that have no client method yet, sorted ordinally |

The contract tests in [tests/AzuraCast.NET.Tests/Contract/](../../tests/AzuraCast.NET.Tests/Contract/) apply the patches in strict mode with `BinkyLabs.OpenApi.Overlays` and read the result with `Microsoft.OpenApi`:

- the patched document has no parser error or warning except the duplicated template `/file/{id}/play` and `/file/{song_id}/play`, and the number of its operations is `OpenApiOperations.OperationCount` of [OpenApiOperations.cs](../../tests/AzuraCast.NET.Tests/Contract/OpenApiOperations.cs);
- every example fits its schema type, except those listed in [KnownExampleMismatches.cs](../../tests/AzuraCast.NET.Tests/Contract/KnownExampleMismatches.cs);
- the operations without a method that carries the internal attribute [`AzuraCastOperation`](../../src/AzuraCast.NET/Operations/AzuraCastOperationAttribute.cs) are exactly the ones in `uncovered-operations.txt`; a client slice that adds a method removes its line, and a new upstream operation fails the test until it is listed or implemented.

The [model generator](../200-development/135-model-generator.md) and its tests check that every patch matches, that every path parameter matches its template and that each operation has a unique operation ID.

[scripts/Update-OpenApiSnapshot.ps1](../../scripts/Update-OpenApiSnapshot.ps1) keeps the snapshot current, with its jobs in the `OpenApi*.psm1` modules; [Update the OpenAPI snapshot](095-update-the-openapi-snapshot.md) runs it.
It does these jobs in order:

| Job | What it does |
|---|---|
| Source | Looks up the newest stable release tag of AzuraCast, the highest version among the tags of three numbers such as `0.24.1`, downloads the document at the commit of that tag and stops with "up to date" when it equals the snapshot; AzuraCast `main` is rolling and carries fields that no stable server sends, so the script never follows it unless asked |
| Worktree | In a temporary Git worktree of `origin/main`, writes the snapshot and the commit file, sets the first three numbers of `VersionPrefix` in [Directory.Build.props](../../Directory.Build.props) to `info.version` and drops a fourth number ([the version scheme](025-releases.md#the-version-scheme)) |
| Comparison | Restores the local tools, and a failed restore stops the script with its output; then applies the patch file to the old and the new document with `clio` and compares the patched documents with `oasdiff`, which cannot load the document with its broken references |
| Generator | Runs the [model generator](../200-development/135-model-generator.md) in the worktree, which rewrites the generated models and the type table of the contract tests from the new snapshot; a generator that stops on a schema without a rule stops the script; it does not run while a patch has no match in the new document, and the pull request says so |
| Pull request | Replaces the branch `openapi/update`, with every commit that somebody added to it, and opens a pull request with the label `area-models`, or updates the open one, and never merges; the body lists the version change, the summary and changelog of `oasdiff`, the patches that no longer match, the number of generated files that changed and the recorded fixtures of changed operations, which need a new recording ([Record test fixtures](../200-development/055-record-fixtures.md)) |

| Parameter | Meaning |
|---|---|
| `-DryRun` | Does everything except commit, push and pull request, and writes the title and body to a file. `-WhatIf` does the same |
| `-Source <file>` | Compares a local document instead of the download |
| `-SourceCommit <commit>` | The commit that the pull request and `upstream-commit.txt` name with `-Source` |
| `-Ref <tag or branch>` | Takes the document from that tag (its commit goes to `upstream-commit.txt`) or from that branch (the newest commit that changed the document), for example `-Ref 0.24.0` for an older release or `-Ref main` for the rolling document |
| `-PatchFile <file>` | Compares with this overlay instead of `openapi/patches.yml`; the model generator still reads `openapi/patches.yml`, but does not run while a target of this file has no match in the new document |
| `-PullRequestFile <file>` | Where a dry run writes the title and body |

The workflow [openapi-snapshot.yml](../../.github/workflows/openapi-snapshot.yml) runs the script every day for the newest stable release tag, unless a pull request of `openapi/update` is open, because the script replaces the branch.
Started by hand, it takes the same value as `-Ref` in its optional input `ref`, and an empty input takes the newest stable release tag.
The script runs `clio` without `--strict`, which fails on a patch without a match and writes no document, so that it still compares the documents and lists every such patch from the tool's warnings; the contract tests apply the patches strictly with the library.
