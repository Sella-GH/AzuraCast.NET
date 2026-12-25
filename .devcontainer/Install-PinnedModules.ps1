#!/usr/bin/env pwsh
#Requires -Version 7.6

<#
.SYNOPSIS
Installs the PowerShell modules of the local check in a new dev container, in the versions that scripts/tool-pins.json pins.
#>
[CmdletBinding()]
param()

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot '../scripts/PinnedModule.psm1')

Install-PinnedModule -Name 'Pester'
Install-PinnedModule -Name 'PSScriptAnalyzer'
