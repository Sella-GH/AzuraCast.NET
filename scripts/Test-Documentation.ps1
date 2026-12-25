#!/usr/bin/env pwsh
#Requires -Version 7.6

<#
.SYNOPSIS
Checks the Markdown files of the repository against docs/000-handbook/030-documentation.md.

.DESCRIPTION
Prints one line per finding as path:line: [rule] message, then the number of findings, or docs-check: OK and the number of files.
docs/500-operations/010-text-checks.md describes every rule.
Takes the Markdown files that git lists, tracked and untracked but not ignored, and walks the directories when the root is no git work tree.
Documents that documentation.exclude of scripts/checks.json names are not checked.
Exit code 0 for no findings, 1 for findings, 2 for a usage error or a failure of the check.

.PARAMETER Root
The repository root, the current location when omitted.

.PARAMETER WriteIndex
Writes the generated index into docs/README.md and checks nothing.

.PARAMETER FixSentences
Puts every sentence of a line of prose on its own line and checks nothing.

.PARAMETER ArgumentList
What no other parameter takes, which ends the run as an unknown argument.

.EXAMPLE
pwsh scripts/Test-Documentation.ps1

.EXAMPLE
pwsh scripts/Test-Documentation.ps1 -FixSentences -WriteIndex
#>
[CmdletBinding(PositionalBinding = $false)]
param(
    [string]$Root = '.',

    [switch]$WriteIndex,

    [switch]$FixSentences,

    [Parameter(ValueFromRemainingArguments)]
    [string[]]$ArgumentList = @()
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

if ($ArgumentList.Count -gt 0)
{
    [Console]::Error.WriteLine("docs-check: unknown argument `"$($ArgumentList[0])`"")
    exit 2
}

try
{
    Import-Module (Join-Path $PSScriptRoot 'DocsCheck.psm1') -Force
    $result = Invoke-DocsCheck -Root $Root -WriteIndex:$WriteIndex -FixSentences:$FixSentences
}
catch
{
    # Whatever failed, the check could not run, which has an exit code of its own
    [Console]::Error.WriteLine("docs-check: the check failed: $($_.Exception.Message)")
    exit 2
}

foreach ($line in $result.Output)
{
    Write-Output $line
}
foreach ($line in $result.Error)
{
    [Console]::Error.WriteLine($line)
}
[int]$code = $result.ExitCode
exit $code
