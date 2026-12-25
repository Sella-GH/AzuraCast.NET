#!/usr/bin/env pwsh
#Requires -Version 7.6

<#
.SYNOPSIS
Prints the parts of the local check that one job of the pull request workflow has to run for the change.

.DESCRIPTION
Of the parts of the job it keeps those that the change against origin/<Base> needs, chosen as -Part auto of Invoke-LocalCheck.ps1 does, and those that wait for their name.
In GitHub Actions it also writes them to the output part of the step, which is empty when the job has nothing to do.
docs/500-operations/005-ci.md#the-jobs-of-a-pull-request describes the jobs.

.PARAMETER Part
The parts that the job may run, as a list without spaces.

.PARAMETER Base
The branch that the pull request targets, main by default.

.EXAMPLE
pwsh scripts/Select-LocalCheckJobPart.ps1 -Part build,package,coverage
#>
[CmdletBinding(PositionalBinding = $false)]
param(
    [Parameter(Mandatory)]
    [string[]]$Part,

    [string]$Base = 'main'
)

[System.AppContext]::SetData('REGEX_DEFAULT_MATCH_TIMEOUT', [timespan]::FromSeconds(1))
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'LocalCheckDefinition.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckJob.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckParts.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckStamp.psm1')

$root = Split-Path -Parent $PSScriptRoot
$definition = Get-LocalCheckDefinition -Root $root
$head = (Get-LocalCheckState -Root $root).Head
$needed = Get-LocalCheckNeededPart -Definition $definition -Root $root -Head $head -Base $Base

# pwsh -File passes a list as one string
$chosen = @(Select-LocalCheckJobPart -Definition $definition -Part ($Part -split ',') -Needed $needed.Part) -join ','
if ($env:GITHUB_OUTPUT) { "part=$chosen" | Add-Content -LiteralPath $env:GITHUB_OUTPUT }
Write-Host "Parts of this job: $($chosen ? $chosen : 'none') (needed: $($needed.Part.Count -gt 0 ? $needed.Part -join ', ' : 'none'), $($needed.Source))"
