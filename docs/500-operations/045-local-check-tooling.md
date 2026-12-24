---
title: Local check tooling
type: reference
summary: Lookup tables for the secret scan, the check of the shell scripts, the Pester tests, the shared helpers and the folders that the local check of this repository uses.
audience: [agent, human]
covers: [scripts/ProcessRunner.psm1, scripts/*Command.psm1, scripts/GitHubApi.psm1, scripts/LocalCheckCodeQL.psm1, scripts/LocalCheckSteps.psm1, scripts/LocalCheckStorage.psm1, scripts/LocalCheckTestGraph.psm1, scripts/Update-OpenApiSnapshot.ps1, .gitleaks.toml, .gitleaksignore, tests/scripts/TestHelpers.ps1, tests/scripts/Add-AzuraCastHistory/**, tests/scripts/Save-AzuraCastWebhookPayloads/**, tests/scripts/OpenApi*/**]
last_reviewed: 2026-12-24
status: current
---

# Local check tooling

This page completes [the local check](030-local-check.md) with the facts of this repository about the secret scan, the shell scripts, the tests of the scripts, the shared helpers and the folders.
The [runbook for the local check](055-run-the-local-check.md) has the way of a run, and [CI and the local check](005-ci.md) the steps and the pinned tools of this repository.
The [documentation check, the conventions check, the checks of the pull request text and the pre-commit hook](010-text-checks.md) and the [check of the PowerShell scripts](020-powershell-check.md) have pages of their own.

## The secret scan

The facts of the step:

| Subject | Fact |
|---|---|
| Tool and rules | gitleaks with its default rules; [.gitleaks.toml](../../.gitleaks.toml) only extends them |
| A known and reviewed finding | Its fingerprint goes into [.gitleaksignore](../../.gitleaksignore) as [the step gitleaks](030-local-check.md#the-general-steps) says, with a reason such as that the key was revoked; the history is never rewritten |

## The shell script check

The step ShellCheck runs over the scripts of [scripts/contributor-box/](../../scripts/contributor-box/), the Git hook and [its test](../../tests/githooks/test.sh):

| Subject | Fact |
|---|---|
| Severity | Every severity fails |
| Sourced files | `--external-sources` and `--source-path=SCRIPTDIR` follow a script that another one sources from its own folder, such as [box-common.sh](../../scripts/contributor-box/box-common.sh), which is executable like the others, because the step Executable bits asks it of every `*.sh` file |
| A sourced file outside the repository | `# shellcheck source=/dev/null` above the line, with the reason, because a file such as `/etc/os-release` is there on Linux and missing on Windows, and the result must be the same on both |
| A finding that does not apply | `# shellcheck disable=<rule>` above the line, with the reason in a comment |
| Own settings | `--norc` ignores a `.shellcheckrc`, and the steps ShellCheck and actionlint clear `SHELLCHECK_OPTS` while they run, so the settings of a machine hide no finding |
| Workflows | actionlint runs the same ShellCheck over the `run:` steps in bash or sh, and over none with `shell: pwsh` |
| What it misses | A script inside a here-document, such as the ones that [40-network.sh](../../scripts/contributor-box/40-network.sh) writes, which ShellCheck reads as text |

## The Pester tests

| Subject | Fact |
|---|---|
| Place | `tests/scripts/<script or module>/<name>.Tests.ps1`, with the shared helpers in [tests/scripts/TestHelpers.ps1](../../tests/scripts/TestHelpers.ps1) |
| Scope | The tests cover the refusals, the failure paths and the parameters of every module and script except [Add-AzuraCastHistory.ps1](../../scripts/Add-AzuraCastHistory.ps1) and [Save-AzuraCastWebhookPayloads.ps1](../../scripts/Save-AzuraCastWebhookPayloads.ps1), whose tests cover only the refusal without an address or a key, because the rest needs a server. The tests of the `OpenApi*.psm1` modules cover only some of their functions, for example not the runs of `clio` and `oasdiff` in [OpenApiComparison.psm1](../../scripts/OpenApiComparison.psm1) |
| GitHub | A test never calls it: the tests of [GhCommand.psm1](../../scripts/GhCommand.psm1) mock `Invoke-Process`, and those of [ToolPin.psm1](../../scripts/ToolPin.psm1) mock `Invoke-GitHubApi` and the download |
| Git | The tests of [GitCommand.psm1](../../scripts/GitCommand.psm1), [LocalCheckParts.psm1](../../scripts/LocalCheckParts.psm1), [LocalCheckStamp.psm1](../../scripts/LocalCheckStamp.psm1), [LocalCheckStatus.psm1](../../scripts/LocalCheckStatus.psm1) and [LocalCheckPush.psm1](../../scripts/LocalCheckPush.psm1) run `git` in temporary repositories, with a bare repository as `origin` where the push needs one |
| Which folders run | Those that [the test graph](030-local-check.md#the-test-graph) reaches. [TestHelpers.ps1](../../tests/scripts/TestHelpers.ps1) selects every folder, and the other helpers select the folders that dot-source them |
| The guard | A changed `.ps1` or `.psm1` file of `tests/scripts/` also runs the tests of [LocalCheckTestGraph.psm1](../../scripts/LocalCheckTestGraph.psm1), which read every test file and fail on a name that the graph cannot see. The [review](../000-handbook/060-code-review.md#review-guidelines) covers what the guard misses |

## The shared helpers

The scripts share these helpers for programs, git, gh, the GitHub API and MSBuild properties, each with Pester tests:

| Module | Job |
|---|---|
| [ProcessRunner.psm1](../../scripts/ProcessRunner.psm1) | `Invoke-Process` runs a program and returns its exit code, output and error; a nonzero exit code is the caller's to judge |
| [GitCommand.psm1](../../scripts/GitCommand.psm1) | `Invoke-Git` runs git in a folder, and `-OnFailure` chooses whether a nonzero exit code throws, returns `$null` or returns the result; `-UnquotedPaths` sets `core.quotepath=false`, and `-NoPrompt` sets `GIT_TERMINAL_PROMPT=0` and `GCM_INTERACTIVE=never` for the call, so that a missing HTTPS login fails at once, although ssh still asks for the passphrase of a key, and restores them afterwards; `Get-GitCurrentBranch` returns the branch, or an empty string for a detached `HEAD` |
| [GhCommand.psm1](../../scripts/GhCommand.psm1) | `Invoke-Gh` runs gh in a folder and returns the exit code with the trimmed output and error, and `Find-Gh` returns its path or `$null` |
| [GitHubApi.psm1](../../scripts/GitHubApi.psm1) | `Invoke-GitHubApi` returns the parsed answer of a GET, from gh or, when gh is missing or fails, from the GitHub API without a login, and `Select-NewestStableTag` returns the highest version of three numbers among tag names |
| [DotnetCommand.psm1](../../scripts/DotnetCommand.psm1) | `Get-MSBuildProperty` reads a property that MSBuild evaluates for a project with `dotnet msbuild -getProperty` |

## The storage root

The variable `LOCAL_CHECK_ROOT` moves [the folders of the local check](030-local-check.md#the-folders), and these of this repository with them:

| What | Without the variable | With it |
|---|---|---|
| The CodeQL packs and the compiled queries | `~/.codeql` | `tools/codeql-caches` |
| The CodeQL databases, which the step deletes | `azuracast-net-codeql-*` in the temporary folder | `work/azuracast-net-codeql-*` |
| The work folder of the [snapshot update](095-update-the-openapi-snapshot.md), which the script deletes, and the pull request text of its dry run | `azuracast-net-openapi-*` in the temporary folder | `work/azuracast-net-openapi-*` |

| Subject | Fact |
|---|---|
| What stays where it is | The [stamp](030-local-check.md#the-stamp) in the Git directory, the PowerShell modules, which other programs use too, and the temporary files of the builds, the tests and the check of the pull request text |
| An empty value | Counts as unset, and a missing folder is created |
| A changed value | Reaches only programs that start afterwards, so restart the editor and the terminal |
| Module | [LocalCheckStorage.psm1](../../scripts/LocalCheckStorage.psm1), the only code that reads the variable |
