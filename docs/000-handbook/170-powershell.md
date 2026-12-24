---
title: PowerShell rules
type: rules
summary: The PowerShell version, the form of a script, the analyser and formatter with one settings file, suppressions, Pester tests and the pitfalls of the language.
audience: [agent, human]
covers: [PSScriptAnalyzerSettings.psd1, scripts/Test-PowerShell.ps1]
last_reviewed: 2026-12-24
status: current
---

# PowerShell rules

These rules apply to every `*.ps1`, `*.psm1` and `*.psd1` file of the repository.
[Test-PowerShell.ps1](../../scripts/Test-PowerShell.ps1) checks them, and `-Fix` formats the files.

## Version and form

1. **A script that is started states `#Requires -Version 7.4`,** so Windows PowerShell 5 stops with a clear message instead of failing halfway.
2. **It sets `Set-StrictMode -Version Latest` and `$ErrorActionPreference = 'Stop'`,** so a typing error in a name or a failed command ends it.
3. **The exit code of a native command is checked,** because a failed one does not stop a script by default.
4. **A function has an approved verb and a singular or plural noun that says what it handles,** and a comment-based help with a synopsis when others call it, so a caller knows what it does without reading it.
5. **A script runs on Windows, macOS and Linux** unless its work exists only on one of them, because a contributor or a runner may use any of them.
   It joins paths with `Join-Path` and hard-codes no drive or user.
6. **A script takes the current time from a `TimeProvider`, such as `[System.TimeProvider]::System.GetUtcNow()`, never from `Get-Date`,** because a `TimeProvider` returns a `DateTimeOffset`, which names the same moment on every machine.
   Where a test needs a fixed time, the time is a parameter with this default.

## Analyser and formatter

1. **[PSScriptAnalyzerSettings.psd1](../../PSScriptAnalyzerSettings.psd1) is the only place for a rule.**
   The check, the pull request and the editor read it, so all of them report the same.
2. **Every severity fails, *Information* too,** because a finding that may stay is soon one of many.
3. **The default rules are on, except those that the settings file excludes,** each with its reason beside it, so that nobody switches one off without saying why.
4. **Braces stand on their own lines and the indentation is four spaces,** and a block on one line may stay on it, so that every file reads alike.
5. **The analyser runs only through the script of the repository.**
   Version 1.25 of PSScriptAnalyzer shares state between parallel rules without a lock and now and then hangs or crashes, so the script runs it in a child process and repeats a crashed run ([issue 2229](https://github.com/PowerShell/PSScriptAnalyzer/issues/2229)).
6. **A finding is fixed in the code,** because a suppression also hides the next finding in its scope.
   A suppression covers one function or one name, and its `Justification` holds what [every suppression carries](050-writing-style.md#comments):

   ```powershell
   [Diagnostics.CodeAnalysis.SuppressMessageAttribute('PSReviewUnusedParameter', 'Version', Justification = 'The script block below reads it, which the rule does not follow (2026-12-23).')]
   param([string]$Version)
   ```

## Tests

1. **A script with a decision in it has Pester tests,** because the analyser checks the style and not the behaviour.
2. **A test that needs a folder uses `$TestDrive`,** which Pester removes.
3. **A test never depends on the network, the display language or the state of the clone,** because it then fails on another machine.
4. **A stand-in for a native program is a real file,** because a mock of Pester does not reach into a child process.

## Pitfalls

- `$host`, `$args`, `$input`, `$error` and `$matches` are automatic variables, so a value of your own needs another name.
- A function returns everything that it does not capture, the output of native commands included.
  Send such a command to `Out-Host`, and `$LASTEXITCODE` stays set.
- A function that returns a list with one element returns the element.
  Put `@(...)` around the call before you index or count the result.
- PowerShell and its runtime translate their own messages into the display language.
  Match an error ID or a message that the script writes itself.
- `pwsh -File` passes a list as one string and reads a value that starts with `-` as a parameter.
  Call the script with `&` and a hashtable from a running session instead.
- `Set-Content` on the lines of a command changes the line endings and can join the lines.
  Join them yourself and write the text with `[IO.File]::WriteAllText`.
- `Install-PSResource` without `-Repository PSGallery` asks every registered repository and can fail because of one that does not matter.
