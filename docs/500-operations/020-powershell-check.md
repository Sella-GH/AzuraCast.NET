---
title: The check of the PowerShell scripts
type: reference
summary: What Test-PowerShell.ps1 checks and formats, its parameters and exit codes, the pinned modules and the rules that are off.
audience: [agent, human]
covers: [scripts/Test-PowerShell.ps1, scripts/PinnedModule.psm1, scripts/tool-pins.json, PSScriptAnalyzerSettings.psd1]
last_reviewed: 2026-12-24
status: current
---

# The check of the PowerShell scripts

[scripts/Test-PowerShell.ps1](../../scripts/Test-PowerShell.ps1) runs [PSScriptAnalyzer](https://github.com/PowerShell/PSScriptAnalyzer) with [PSScriptAnalyzerSettings.psd1](../../PSScriptAnalyzerSettings.psd1) over the scripts of the repository and checks their format.
The rules for writing a script are in the [handbook](../000-handbook/170-powershell.md).

```bash
pwsh scripts/Test-PowerShell.ps1
pwsh scripts/Test-PowerShell.ps1 -Fix
```

## What it does

| Subject | Fact |
|---|---|
| Files | Every tracked or untracked, not ignored `*.ps1`, `*.psm1` and `*.psd1` file. A repository without one passes |
| Findings | Every severity fails, printed as `<path>:<line>: [<rule>] <message>`. A script that does not parse is a finding too, with the ID of the parser error as the rule |
| Format | `Invoke-Formatter` with the same settings must change no file |
| `-Fix` | Rewrites the files that the formatter would change instead of failing on them, and only after it has checked every file. Each file keeps its line endings |
| `-Path` | The root of another checkout, whose own settings file is used |
| Exit code | 0 without a finding, 1 with findings or files to format, 2 when the check could not run |

## The rules

| Rules | State |
|---|---|
| The default rules of PSScriptAnalyzer | On, except those that the settings file switches off |
| Braces on their own line, four spaces, consistent whitespace, correct casing, no semicolon at the end of a line, syntax of PowerShell 7.4 | On in the settings file, because they are off by default |
| The rules that are off | Each one stands with its reason in [PSScriptAnalyzerSettings.psd1](../../PSScriptAnalyzerSettings.psd1) |

A finding that does not apply is suppressed in the function with `[Diagnostics.CodeAnalysis.SuppressMessageAttribute]` and a `Justification` that holds the reason and the date, never by switching the rule off for every script.

## The pinned modules

[scripts/tool-pins.json](../../scripts/tool-pins.json) names the version of PSScriptAnalyzer and of [Pester](https://pester.dev/), so that every machine reports the same findings.
[scripts/PinnedModule.psm1](../../scripts/PinnedModule.psm1) reads it and installs a missing version for the current user from the PowerShell Gallery.

## Why it starts a second process

PSScriptAnalyzer 1.25 runs its rules on parallel tasks that share state, so a run fails or hangs now and then.
The script therefore works in a child `pwsh` with `DOTNET_PROCESSOR_COUNT=1` and a limit of five minutes.
It tries up to five times while a run crashes or hangs.
A finding is a result and never repeated, and a run that crashed has rewritten no file.
