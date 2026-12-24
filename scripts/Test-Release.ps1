#!/usr/bin/env pwsh
#Requires -Version 7.4
<#
.SYNOPSIS
Checks that the current commit can be released and prints the package version.

.DESCRIPTION
A release comes from a branch release/<x.y.z> whose name equals the first three numbers of the package version,
the tag v<version> must not exist yet, nuget.org must not have the version yet, and CHANGELOG.md must hold a section for the version.
PackageValidationBaselineVersion must be the newest version on nuget.org below it, because the pack compares the public API with that release.
With -DryRun each failed condition is a warning and the script ends with exit code 0, so a dry run works from any branch.
It also says whether the branch is the newest release branch of this clone, local or on origin, because only a release from that branch publishes the site.
docs/500-operations/025-releases.md is the runbook.

.PARAMETER Branch
The branch to release from. Defaults to the current branch.

.PARAMETER DryRun
Reports the failed conditions as warnings instead of failing.
#>
[CmdletBinding()]
param(
    [string]$Branch,

    [switch]$DryRun
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'GitCommand.psm1')
Import-Module (Join-Path $PSScriptRoot 'DotnetCommand.psm1')
Import-Module (Join-Path $PSScriptRoot 'ReleaseBranch.psm1')

$root = Split-Path -Parent $PSScriptRoot
Push-Location $root
try
{
    if (-not $Branch)
    {
        # A detached HEAD has no branch name, and the messages call it HEAD
        $Branch = Get-GitCurrentBranch -Path $root
        if (-not $Branch) { $Branch = 'HEAD' }
    }
    $version = Get-MSBuildProperty -Project 'src/AzuraCast.NET/AzuraCast.NET.csproj' -Name 'Version' -Configuration 'Release'
    if ($version -notmatch '^(\d+\.\d+\.\d+)(\.\d+)?$')
    {
        throw "The package version '$version' is not <x.y.z> or <x.y.z.n>."
    }
    $azuraCastVersion = $Matches[1]
    # nuget.org lists versions in their normalised form, which drops a fourth number of 0.
    $listedVersion = ($Matches[2] -eq '.0') ? $azuraCastVersion : $version
    $tag = "v$version"
    $problems = [System.Collections.Generic.List[string]]::new()

    if ($Branch -ne "release/$azuraCastVersion")
    {
        $problems.Add("The branch is '$Branch', but version $version is released from 'release/$azuraCastVersion'.")
    }

    $localTag = Invoke-Git -Path $root -ArgumentList @('tag', '--list', $tag)
    $remoteTag = Invoke-Git -Path $root -ArgumentList @('ls-remote', '--tags', 'origin', "refs/tags/$tag") -OnFailure Result
    if ($localTag -or ($remoteTag.ExitCode -eq 0 -and $remoteTag.Output))
    {
        $problems.Add("The tag $tag exists already. Raise the fourth number of VersionPrefix in Directory.Build.props.")
    }
    elseif ($remoteTag.ExitCode -ne 0)
    {
        $problems.Add("origin did not answer the question whether the tag $tag exists. Start the release again later.")
    }

    $packageId = (Get-MSBuildProperty -Project 'src/AzuraCast.NET/AzuraCast.NET.csproj' -Name 'PackageId' -Configuration 'Release').ToLowerInvariant()
    $published = Invoke-RestMethod -Uri "https://api.nuget.org/v3-flatcontainer/$packageId/index.json" -SkipHttpErrorCheck -StatusCodeVariable publishedStatus
    if ($publishedStatus -eq 200 -and $published.versions -contains $listedVersion)
    {
        $problems.Add("Version $version is on nuget.org already. Raise the fourth number of VersionPrefix in Directory.Build.props.")
    }
    elseif ($publishedStatus -notin 200, 404)
    {
        $problems.Add("nuget.org answered $publishedStatus to the question whether version $version exists. Start the release again later.")
    }
    elseif ($publishedStatus -eq 200)
    {
        $previous = $published.versions | Where-Object { $_ -match '^\d+(\.\d+){2,3}$' -and [version]$_ -lt [version]$listedVersion } | Sort-Object { [version]$_ } | Select-Object -Last 1
        $baseline = Get-MSBuildProperty -Project 'src/AzuraCast.NET/AzuraCast.NET.csproj' -Name 'PackageValidationBaselineVersion' -Configuration 'Release'
        if ($previous -and $baseline -ne $previous)
        {
            $problems.Add("The API baseline is '$baseline', but the newest release below $version is $previous. Raise PackageValidationBaselineVersion in src/AzuraCast.NET/AzuraCast.NET.csproj.")
        }
    }

    $changelog = Get-Content -Raw -Path CHANGELOG.md
    if ($changelog -notmatch "(?m)^## \[$([regex]::Escape($version))\]")
    {
        $problems.Add("CHANGELOG.md has no section '## [$version]'. Move the Unreleased entries into it.")
    }

    foreach ($problem in $problems)
    {
        if ($DryRun) { Write-Warning $problem } else { Write-Host "::error::$problem" }
    }

    $releaseBranches = @(Invoke-Git -Path $root -ArgumentList @('for-each-ref', '--format=%(refname)', 'refs/heads/release/', 'refs/remotes/origin/release/')) -replace '^refs/(heads|remotes/origin)/', ''
    $newest = Test-NewestReleaseBranch -Branch $Branch -ReleaseBranch $releaseBranches

    if ($env:GITHUB_OUTPUT) { "version=$version", "site=$($newest.ToString().ToLowerInvariant())" | Add-Content -Path $env:GITHUB_OUTPUT }
    Write-Host "Version: $version, tag: $tag, branch: $Branch, newest release branch: $newest, dry run: $([bool] $DryRun)"

    if ($problems.Count -gt 0 -and -not $DryRun) { exit 1 }
    exit 0
}
finally
{
    Pop-Location
}
