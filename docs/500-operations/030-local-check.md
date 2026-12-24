---
title: The local check
type: reference
summary: The parameters, parts and steps of Invoke-LocalCheck.ps1, the project module, the choice of the tests, the stamp, the push, the commit status, the pinned tools and the folders.
audience: [agent, human]
covers: [scripts/Invoke-LocalCheck.ps1, scripts/GitBase.psm1, scripts/LocalCheck*.psm1, scripts/Pinned*.psm1, scripts/ToolPin.psm1, scripts/Update-ToolPin.ps1, scripts/tool-pins.json]
last_reviewed: 2026-12-24
status: current
---

# The local check

[scripts/Invoke-LocalCheck.ps1](../../scripts/Invoke-LocalCheck.ps1) runs the checks of the repository on the committed state, and with `-Push` it pushes the branch when they pass.
The general steps and the rules for a push are in these scripts, and [`scripts/LocalCheckProject.psm1`](../../scripts/LocalCheckProject.psm1) adds what [the project](#the-project-module) needs.

```bash
pwsh scripts/Invoke-LocalCheck.ps1 -Push
```

It needs git and PowerShell 7.4 or later, and `-PostStatus` needs [gh](https://cli.github.com/).
It downloads [its other tools](#the-pinned-tools).
It checks the repository that it lies in, and refuses to start from a folder of another one.
Every step runs, also after a failure, and a table at the end shows each one as `PASS`, `FAIL` or `SKIP`.
A failed step prints the end of its log and the path of the whole log.
With the variable `CI`, which CI systems set, it prints up to 2,000 lines, because nobody can open the log there afterwards.

## The parameters

| Parameter | Meaning |
|---|---|
| `-Part` | The [parts](#the-parts) to run, `auto` by default. A list has no spaces, such as `-Part docs,shell`, because `pwsh -File` passes it as one string |
| `-Base` | The branch that the pull request targets, `main` by default, and the change is measured against [the base](#the-base) that it names. For a layer of a stack it is the branch below |
| `-Strict` | A skipped step fails the run, also one that [may be skipped](#skipped-steps) |
| `-Push` | [Pushes](#the-push) the branch after a run that wrote a stamp |
| `-PostStatus` | Runs no step and [posts the commit status](#the-status). It takes no other parameter |

The exit code is 0 when no step failed.
It is 1 when one did, and when `-Push` or `-PostStatus` could not do its work.

## The parts

A part is a named set of steps:

| Part | Steps |
|---|---|
| None, so they always run | gitleaks, Documentation check, Documentation coverage, Conventions check, Clean working tree |
| `docs` | Documentation check tests |
| `workflows` | Workflow triggers, actionlint |
| `powershell` | PSScriptAnalyzer |
| `shell` | ShellCheck, Executable bits |
| `pester` | Pester |
| `hooks` | Git hook tests |

The project adds its own parts after these, for example one for its build.
A part brings the parts that it needs, and one that takes long can wait for its name.
Two names stand for several parts:

- `auto` stands for the parts that the change needs.
  `-Part auto,<name>` runs those and the part `<name>` of the project.
- `all` stands for every part that does not wait for its name.

The first line of a run names its parts and where they came from.

### The base

The change of a run is measured against the base, which follows from the branch `<Base>` that `-Base` names:

| The clone | The base |
|---|---|
| Has `origin/<Base>` | `origin/<Base>` |
| Has no remote at all | The local branch `<Base>`. On that branch itself a clean working tree holds no change, so every automatic part runs and the two checks that compare with the base find nothing |
| Has a remote but no `origin/<Base>` | None, because the clone is incomplete. The two checks that compare with the base are skipped, so the run writes no stamp |

Without a remote there is nothing to push to and no pull request, so `-Push` and `-PostStatus` refuse.
The scripts of the checks of the changed lines, the documentation coverage and the pull request text take `main` in the same way when nobody names a base.

### Which parts run

With `auto` each path that differs between the merge base with [the base](#the-base) and `HEAD` takes the parts of every rule that matches it:

| Path | Parts | Reason |
|---|---|---|
| `scripts/Invoke-LocalCheck.ps1`, `scripts/LocalCheck*.psm1`, `.gitattributes`, `.gitignore` | All, with every test folder | They can change the result of any step |
| `*.ps1`, `*.psm1`, `*.psd1` | `powershell` | PSScriptAnalyzer reads them |
| `*.sh`, `.githooks/*` | `shell` | ShellCheck reads them |
| `scripts/*`, `tests/scripts/*`, `PSScriptAnalyzerSettings.psd1` | `docs` or `pester`, for the folders of [the test graph](#the-test-graph) | Only a test that names the file reads it |
| `.githooks/*`, `tests/githooks/*`, and a script that a hook depends on | `hooks` | The hook runs it |
| [scripts/tool-pins.json](../../scripts/tool-pins.json), `scripts/tool-pins-project.json` | `workflows`, `powershell`, `shell`, with every test folder | They name the versions of the tools |
| `.github/workflows/*`, `.github/actionlint.*` | `workflows` | The two steps read them |
| Other files of `.github/`, `docs/*`, `*.md`, `.gitleaks.toml`, `.gitleaksignore`, `.vscode/*`, `.devcontainer/*`, `.claude/*`, `.agents/*` | None | Only steps that always run read them, or a step whose part waits for its name |
| A path that a rule of the project matches | Those of that rule | It adds to the rules above |
| A path without a rule | All, with every test folder | Nobody has said yet what reads it |

An empty change and a missing base need all parts too.
A pattern is matched with `-like`, which ignores the case and lets `*` span a `/`.
A test fails when a tracked file has no rule, so a new kind of file gets one in the same change.

### The test graph

The steps Pester and Documentation check tests run only the folders of `tests/scripts/` that the change can reach.
[LocalCheckTestGraph.psm1](../../scripts/LocalCheckTestGraph.psm1) finds them:

- A file depends on each file that it names in the arguments of `Import-Module`, `Import-ScriptModule`, `Join-Path` or a dot-source, directly or through other files.
- A name anywhere else is no dependency, so a test names each script that it reads, runs or imports in one of those forms.
- A script that does not parse selects every folder.
- The folders of the documentation check and of the checks of the pull request text belong to the part `docs`, all others to `pester`.
- A part `docs` or `pester` that is named runs all its folders.

A test fails on a string that hides the name of a script from the graph.
Where the string is only data, a comment on the line or the line above says so, and one for the whole file stands anywhere in it:

```powershell
# test-graph: allow-data - <reason>
# test-graph: allow-file - <reason>
```

A waiver without a reason or without a string that needs it fails too.
A string with a variable that ends in the extension of a file of `scripts/` fails too, because the graph cannot read it.
The guard does not see a name that is joined from several strings or found by listing a folder.

## The general steps

| Step | Fails when |
|---|---|
| gitleaks | [gitleaks](https://github.com/gitleaks/gitleaks) finds a secret in a commit that `HEAD` reaches. The output never shows the secret. A reviewed finding goes into `.gitleaksignore`, with its reason above it |
| Documentation check | A Markdown file breaks a rule of the [documentation check](010-text-checks.md#the-documentation-check) |
| Documentation coverage | The check itself cannot run. It lists the documents that the change should review, and the text of the pull request settles them. Only a repository with `scripts/Test-DocumentationCoverage.ps1` has the step |
| Documentation check tests, Pester | A test fails. The last lines name the failed tests, ten at most |
| Workflow triggers | A workflow starts by itself on an event that the project module does not allow it, or its `on` key has a form that the step cannot read. It reads a block, one event, and a list in brackets on one line |
| actionlint | [actionlint](https://github.com/rhysd/actionlint) or ShellCheck finds something in a workflow. ShellCheck leaves out a workflow with a block script of nearly 4 KiB or more (nearly 64 KiB on Linux), because [actionlint would wait for ever](https://github.com/rhysd/actionlint/issues/763), and the result names it |
| Conventions check | A changed line breaks a rule of the [conventions check](010-text-checks.md#the-conventions-check) |
| PSScriptAnalyzer | The [check of the PowerShell scripts](020-powershell-check.md) finds something |
| ShellCheck | [ShellCheck](https://www.shellcheck.net/) finds something in a `*.sh` file or a file of `.githooks/`. Settings of the machine do not count |
| Executable bits | One of those files is not executable in the index of Git, so it would not start on Linux |
| Git hook tests | A test of [tests/githooks/test.sh](../../tests/githooks/test.sh) fails |
| Clean working tree | The run changed or left a file that `.gitignore` does not cover |

### Skipped steps

A step is skipped when it cannot run here, for example when a tool cannot be downloaded or does not exist for the platform.
A skipped step is not a pass, so the run writes no stamp, pushes nothing and posts no status.

The project can allow the skip of a step of its own, with the reason in `MaySkip` of [its module](#the-project-module).
Such a run counts, and the table still shows the step as `SKIP`, with the reason.
The stamp and the commit status name the step, and the pull request has to name it too.

## The project module

`scripts/LocalCheckProject.psm1` belongs to the project and exports the function `Get-LocalCheckProject`.
A run without it stops, because it would pass without the build and the tests of the project.
The function returns a hashtable, and an unknown key or a name that does not exist stops the run:

| Key | Content |
|---|---|
| `Name` | The name of the repository, which starts the names of the log folders |
| `Part` | The parts in the order of a run, each with `Name` and optionally `Needs`, the parts that it brings, and `OnRequest = $true` for one that waits for its name |
| `Path` | The rules for the changed paths, each with `Pattern` and optionally `Exclude`, `Part` (names of parts without `OnRequest`, or `all`) and `Test` |
| `Step` | The steps in the order of a run, each with `Name`, `Action` and optionally `Part` and `MaySkip`. A step without a part always runs |
| `Trigger` | The events on which a workflow may start by itself, such as `@{ 'ci.yml' = 'push' }`. A start by hand or from another workflow is always allowed |
| `GitleaksConfiguration` | The configuration of gitleaks when it is not `.gitleaks.toml` in the root |

`Test` of a path rule is `Graph` for the folders of the test graph, `All` for every folder, `None` for no folder, or folders such as `tests/scripts/Version`.
A rule whose parts run Pester folders takes `All` when it names none, because the step would pass without a test.

`Action` is a script block that takes the context and the path of the log and returns `New-StepResult`:

```powershell
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'LocalCheckCommon.psm1')

function Get-LocalCheckProject
{
    [Diagnostics.CodeAnalysis.SuppressMessageAttribute('PSReviewUnusedParameter', 'Context', Justification = 'Every action declares both parameters, 2026-12-24')]
    [CmdletBinding()]
    param()

    return @{
        Name = 'sample'
        Part = @(@{ Name = 'build' }, @{ Name = 'package'; Needs = 'build' })
        Path = @(@{ Pattern = 'src/*'; Part = 'build' })
        Step = @(
            @{ Name = 'Build'; Part = 'build'; Action = { param($Context, $Log) Invoke-CommandStep $Log pwsh @('-NoProfile', '-File', 'scripts/Build.ps1') } }
        )
    }
}
```

| Function | Job |
|---|---|
| `New-StepResult` | The result: `PASS`, `FAIL` or `SKIP` with a detail for the table |
| `Invoke-CommandStep` | Runs a program with its output in the log and returns `PASS` or `FAIL` by its exit code |
| `Invoke-Logged` | Runs a program with its output in the log and returns the exit code |
| `Get-PinnedTool` of [LocalCheckTools.psm1](../../scripts/LocalCheckTools.psm1) | The path of a [pinned tool](#the-pinned-tools), downloaded when it is missing |

The first three are in [LocalCheckCommon.psm1](../../scripts/LocalCheckCommon.psm1).
The context has the properties `Root`, `Base`, `Part`, `Step`, `StepName`, `LogDirectory`, `RunStart`, `Pester` and `Definition`.
A step runs from the root of the repository.
An action returns exactly one result with the status `PASS`, `FAIL` or `SKIP`.
A step with no result, several of them or another status has failed, and so has one that leaves its action with `break` or `continue`.
An `exit` in an action ends the whole run, which then has failed.
One that throws has failed, but a `NotSupportedException` or a `WebException` means that it was skipped.
Every action declares both parameters, so `Get-LocalCheckProject` suppresses `PSReviewUnusedParameter` for `Context` when an action does not read it.

## The stamp

A run deletes the stamp of `HEAD` first, and again when it fails.
It writes a new one when every step of its parts ran and passed or was allowed to be skipped, the working tree was clean before and after, and `HEAD` did not move.

| Subject | Fact |
|---|---|
| Place | `local-check/<commit>.json` in the Git directory, which all worktrees of a clone share. The newest 50 stay |
| Content | `tree`, `head`, `base`, `parts`, `pester`, `skipped`, `passedAt` and `steps` |
| Parts that do not cover the change | The run writes the stamp and says what is missing |
| A file without one of the keys | It is no stamp |

## The push

| Subject | Fact |
|---|---|
| What | The checked commit to the branch of the same name on `origin`, with its upstream, after a run that wrote the stamp itself. A later commit stays here |
| The lease | The push replaces the branch only while it is at the commit that `origin/<branch>` had in this clone when the run started. A branch after a rebase is pushed, and one that someone else pushed to is not |
| Refused before the first step | A repository without a remote, a detached `HEAD`, the branch of `-Base`, the default branch of `origin`, an `origin` that does not answer, and a branch where `origin/<branch>` is at a commit that this branch never held, by its reflog |
| Refused after the run | Another branch than at the start, and a push that git rejects. The stamp stays |
| Login | Git never asks for a password, so a missing HTTPS login fails at once, although ssh still asks for the passphrase of a key |

A commit that this branch never held came from someone else or from another clone, and a fetch brought it here.
Look at it with `git log HEAD..origin/<branch>`, take it over with a rebase or a merge, and run the check again.

## The status

A repository whose gate is the local check needs its result on GitHub.
Open the pull request after the push, then run:

```bash
pwsh scripts/Invoke-LocalCheck.ps1 -PostStatus
```

It posts the commit status `local-check` on the head of the pull request with [gh](https://cli.github.com/).
The description names the time, the base, the skipped steps and the parts.
It posts nothing, and says why, in these cases:

- The repository has no remote, or `origin` is not on GitHub.
- `gh` is not installed, or a call of `git` or `gh` fails, for example without a login.
- `HEAD` is detached.
- The working tree is not clean, or `HEAD` has no stamp.
- The branch has no open pull request or several, or the head is another commit.
- The run compared the change with another branch than the base of the pull request, or it did not cover that change.
- A check of [the title, the text or the commits](010-text-checks.md#the-checks-of-the-pull-request-text) fails.

A new commit needs a new run and a new status.
After a change of the text alone, only `-PostStatus` runs again.

## The pinned tools

[scripts/tool-pins.json](../../scripts/tool-pins.json) names the version of each tool, and for a downloaded one the SHA-256 of its download for Windows, Linux and macOS, on x64 and Arm.
A PowerShell module comes from the PowerShell Gallery.
A project adds its own tools in `scripts/tool-pins-project.json`, in the same form.
A name in both files is an error.

A program on `PATH` that reports the pinned version is used as it is.
Otherwise the copy in the [folder of the tools](#the-folders) is used, and a missing one is downloaded.
A download whose checksum differs is deleted, and the step fails.
The folder of a tool has its version and the start of the checksum in its name, so a corrected checksum downloads it again.
[scripts/Update-ToolPin.ps1](../../scripts/Update-ToolPin.ps1) moves a pin to another version and writes the checksums.
A pin in `scripts/tool-pins.json` moves only with `-General`.
The pins of this project are in `scripts/tool-pins-project.json`.

## The folders

| What | Without `LOCAL_CHECK_ROOT` | With it |
|---|---|---|
| Logs | `local-check-<name>-<time>-<random>` in the temporary folder | `logs/<name>-<time>-<random>` |
| Tools | `%LOCALAPPDATA%\local-check\tools` on Windows, `~/.cache/local-check/tools` elsewhere | `tools` |
| Large temporary files | The temporary folder | `work` |

The variable names an absolute path, for example to spare the system drive.
A value that is not absolute, is not writable or holds one of the wildcard characters `*`, `?`, `[` and `]` stops the run.
The checkouts on a machine share these folders, so each tool is there once.
Below `LOCAL_CHECK_ROOT` the newest 20 log folders of `<name>` stay, and those of the last day.
