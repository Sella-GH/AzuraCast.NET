# The steps Pack Release and Package of the local check (the part package).
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'DotnetCommand.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckCommon.psm1')
Import-Module (Join-Path $PSScriptRoot 'PackageSbom.psm1')
Import-Module (Join-Path $PSScriptRoot 'PackageSuppression.psm1')
Import-Module (Join-Path $PSScriptRoot 'PackageSymbol.psm1')

function Invoke-PackStep
{
    <#
    .SYNOPSIS
    dotnet pack of the Release build into artifacts/package/release, which it empties first.
    .DESCRIPTION
    Packing is incremental, so without that the step Package could not tell that this run wrote the packages.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Log,

        [Parameter(Mandatory)]
        [string]$Solution
    )

    Remove-Item -Recurse -Force -LiteralPath 'artifacts/package/release' -ErrorAction Ignore

    return Invoke-CommandStep $Log dotnet @('pack', $Solution, '-c', 'Release', '--no-build')
}

function Invoke-PackageStep
{
    <#
    .SYNOPSIS
    Checks the packages of the Release build: the two of the library at the MSBuild version, written by this run, with a complete SBOM and a link to every source file, and no other.
    It also checks that the suppression file of the library hides no break that the compatibility rules forbid.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        $Context,

        [Parameter(Mandatory)]
        [string]$Log,

        [Parameter(Mandatory)]
        [string]$Project
    )

    $version = Get-MSBuildProperty -Project $Project -Name 'Version' -Configuration 'Release'
    "Version: $version" | Add-Content -Path $Log
    $folder = 'artifacts/package/release'
    $expected = @("AzuraCast.NET.$version.nupkg", "AzuraCast.NET.$version.snupkg")
    $problems = @()
    foreach ($name in $expected)
    {
        $file = Get-Item -Path (Join-Path $folder $name) -ErrorAction SilentlyContinue
        if (-not $file)
        {
            $problems += "$name missing"
        }
        elseif ([System.DateTimeOffset]$file.LastWriteTimeUtc -lt $Context.RunStart)
        {
            $problems += "$name not written by this run"
        }
        elseif ($file.Extension -eq '.nupkg')
        {
            $problems += @(Get-PackageSbomProblem -Path $file.FullName -Id 'AzuraCast.NET' -Version $version)
            $problems += @(Get-PackageSymbolProblem -Path $file.FullName)
        }
    }
    $foreign = Get-ChildItem -Path $folder -Filter '*.*nupkg' -ErrorAction SilentlyContinue | Where-Object { $_.Name -notmatch '^AzuraCast\.NET\.\d' }
    foreach ($file in $foreign)
    {
        $problems += "unexpected package $($file.Name)"
    }
    $baseline = Get-MSBuildProperty -Project $Project -Name 'PackageValidationBaselineVersion' -Configuration 'Release'
    $suppressionFile = [System.IO.Path]::Combine([System.IO.Path]::GetDirectoryName($Project), 'CompatibilitySuppressions.xml')
    $problems += @(Get-PackageSuppressionProblem -Path $suppressionFile -Version $version -Baseline $baseline)
    $problems | Add-Content -Path $Log
    if ($problems) { New-StepResult -Status FAIL -Detail ($problems -join ', ') } else { New-StepResult -Status PASS -Detail "AzuraCast.NET $version" }
}

Export-ModuleMember -Function Invoke-PackStep, Invoke-PackageStep
