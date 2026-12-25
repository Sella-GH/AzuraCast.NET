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
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Status, which is PASS or FAIL, and Detail.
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
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Status, which is PASS or FAIL, and Detail.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Context,

        [Parameter(Mandatory)]
        [string]$Log,

        [Parameter(Mandatory)]
        [string]$Project
    )

    $version = Get-MSBuildProperty -Project $Project -Name 'Version' -Configuration 'Release'
    "Version: $version" | Add-Content -LiteralPath $Log
    $folder = 'artifacts/package/release'
    $expected = @("AzuraCast.NET.$version.nupkg", "AzuraCast.NET.$version.snupkg")
    $problems = [System.Collections.Generic.List[string]]::new()
    foreach ($name in $expected)
    {
        $file = Get-Item -LiteralPath (Join-Path $folder $name) -ErrorAction SilentlyContinue
        if (-not $file)
        {
            $problems.Add("$name missing")
        }
        elseif ([System.DateTimeOffset]$file.LastWriteTimeUtc -lt $Context.RunStart)
        {
            $problems.Add("$name not written by this run")
        }
        elseif ($file.Extension -eq '.nupkg')
        {
            $sbom = @(Get-PackageSbomProblem -Path $file.FullName -Id 'AzuraCast.NET' -Version $version)
            $problems.AddRange([string[]]$sbom)
            $problems.AddRange([string[]]@(Get-PackageSymbolProblem -Path $file.FullName))
        }
    }
    $foreign = Get-ChildItem -LiteralPath $folder -Filter '*.*nupkg' -ErrorAction SilentlyContinue |
        Where-Object { $_.Name -notmatch '^AzuraCast\.NET\.[0-9]' }
    foreach ($file in $foreign)
    {
        $problems.Add("unexpected package $($file.Name)")
    }
    $baseline = Get-MSBuildProperty -Project $Project -Name 'PackageValidationBaselineVersion' -Configuration 'Release'
    $directory = [System.IO.Path]::GetDirectoryName($Project)
    $suppressionFile = [System.IO.Path]::Combine($directory, 'CompatibilitySuppressions.xml')
    $suppressed = @(Get-PackageSuppressionProblem -Path $suppressionFile -Version $version -Baseline $baseline)
    $problems.AddRange([string[]]$suppressed)
    $problems | Add-Content -LiteralPath $Log
    if ($problems.Count -gt 0)
    {
        New-StepResult -Status FAIL -Detail ($problems -join ', ')
    }
    else
    {
        New-StepResult -Status PASS -Detail "AzuraCast.NET $version"
    }
}

Export-ModuleMember -Function Invoke-PackStep, Invoke-PackageStep
