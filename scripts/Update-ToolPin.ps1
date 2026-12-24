#!/usr/bin/env pwsh
#Requires -Version 7.4
<#
.SYNOPSIS
Moves the pin of a tool to a release, or lists the pins that are out of date.

.DESCRIPTION
The pins of the project are in scripts/tool-pins-project.json, and the general ones are in scripts/tool-pins.json.
A general pin moves only with -General.
The release is read with gh api, or without a login when gh cannot.
Each archive of the tool is downloaded and compared with the SHA-256 that the release publishes for it, and the version and the hashes are written only when every archive matches.
One archive at a time is on the disk.
A tool without archives, such as a PowerShell module of the PowerShell Gallery, gets only its version written.
A pin without repository, such as the pin of a Docker image, is changed by hand.
docs/500-operations/030-local-check.md describes the pins.

.PARAMETER Tool
The name of a pinned tool, for example `gitleaks`.

.PARAMETER Version
The version to pin, for example `8.30.1`. The default is the version that is due: the newest stable release, unless a pinned action of a workflow sets it.
A version that is already pinned is downloaded and checked again.

.PARAMETER General
Moves a pin of scripts/tool-pins.json.

.PARAMETER Check
Changes nothing and lists the pins of both files that differ from the default of -Version, and those that cannot be checked.
The exit code is 0 whether or not a pin is out of date.

.EXAMPLE
pwsh scripts/Update-ToolPin.ps1 -Check

.EXAMPLE
pwsh scripts/Update-ToolPin.ps1 -Tool shellcheck -General

.EXAMPLE
pwsh scripts/Update-ToolPin.ps1 -Tool gitleaks -Version 8.30.1 -General
#>
[CmdletBinding(DefaultParameterSetName = 'Update')]
param(
    [Parameter(Mandatory, ParameterSetName = 'Update')]
    [string]$Tool,

    [Parameter(ParameterSetName = 'Update')]
    [ValidatePattern('^\d+\.\d+\.\d+$')]
    [string]$Version,

    [Parameter(ParameterSetName = 'Update')]
    [switch]$General,

    [Parameter(Mandatory, ParameterSetName = 'Check')]
    [switch]$Check
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'LocalCheckStorage.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckTools.psm1')
Import-Module (Join-Path $PSScriptRoot 'ToolPin.psm1')

$workDirectory = $null
try
{
    if ($Check)
    {
        $outdated = @(Get-OutdatedToolPin)
        foreach ($pin in $outdated)
        {
            $mark = if ($pin.General) { ' (general)' } else { '' }
            Write-Host "$($pin.Tool)${mark}: $($pin.Pinned) is pinned, $($pin.Target) is due ($($pin.Uri))"
        }
        $checked = 0
        foreach ($name in Get-ToolPinName)
        {
            $pin = Get-ToolPin -Name $name
            if ($pin.PSObject.Properties['repository'])
            {
                $checked++
                continue
            }
            $mark = if ((Get-ToolPinLocation -Name $name).General) { ' (general)' } else { '' }
            Write-Host "${name}${mark}: $($pin.version) is pinned, not checked, because the pin names no repository"
        }
        Write-Host "$($outdated.Count) of $checked checked pins out of date."
        exit 0
    }

    $location = Get-ToolPinLocation -Name $Tool
    $name = $location.Name
    if ($location.General -and -not $General)
    {
        Write-Host "Failed: the pin of $name is in scripts/tool-pins.json. It moves only with -General."
        exit 1
    }

    $pinned = (Get-ToolPin -Name $name).version
    if (-not $Version)
    {
        $Version = Get-ToolPinTarget -Tool $name
        if ($Version -eq $pinned)
        {
            Write-Host "$name $pinned is up to date."
            exit 0
        }
    }

    $workDirectory = Join-Path (Get-LocalCheckWorkDirectory) "local-check-tool-pin-$([guid]::NewGuid().ToString('N'))"
    $null = New-Item -ItemType Directory -Force -Path $workDirectory
    Set-ToolPin -Tool $name -Version $Version -DownloadDirectory $workDirectory
    if ($Version -eq $pinned)
    {
        Write-Host "$name $pinned is checked again."
        exit 0
    }
    Write-Host "${name}: $pinned to $Version in scripts/$(Split-Path -Leaf $location.Path)."
    Write-Host 'Next: update the documents that name the version.'
    exit 0
}
catch
{
    Write-Host "Failed: $($_.Exception.Message)"
    exit 1
}
finally
{
    if ($workDirectory -and (Test-Path $workDirectory)) { Remove-Item -Recurse -Force -Path $workDirectory -ErrorAction SilentlyContinue }
}
