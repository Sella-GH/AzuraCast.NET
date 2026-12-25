# Checks the SBOM inside a package of the library: the local check calls it, and docs/500-operations/005-ci.md describes it.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Read-PackageEntry
{
    <#
    .SYNOPSIS
    The text of one file of an open package, or $null when the package has no such file.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [System.IO.Compression.ZipArchive]$ZipArchive,

        [Parameter(Mandatory)]
        [string]$Name
    )

    $entry = $ZipArchive.GetEntry($Name)
    if (-not $entry)
    {
        return $null
    }
    $reader = [System.IO.StreamReader]::new($entry.Open())
    try
    {
        return $reader.ReadToEnd()
    }
    finally
    {
        $reader.Dispose()
    }
}

function Get-PackageSbomProblem
{
    <#
    .SYNOPSIS
    What is wrong with the SBOM of a package, one line each, and nothing when it is right.
    .DESCRIPTION
    The package needs sbom/<ID>.cdx.json in the CycloneDX format, which names the ID and the version of the package.
    Every dependency of the .nuspec has to be a component of the SBOM with the same version that is not excluded.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Path,

        [Parameter(Mandatory)]
        [string]$Id,

        [Parameter(Mandatory)]
        [string]$Version
    )

    $archive = [System.IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $Path).ProviderPath)
    try
    {
        $nuspec = Read-PackageEntry -ZipArchive $archive -Name "$Id.nuspec"
        $json = Read-PackageEntry -ZipArchive $archive -Name "sbom/$Id.cdx.json"
    }
    finally
    {
        $archive.Dispose()
    }
    if (-not $nuspec)
    {
        return "$Id.nuspec missing in the package"
    }
    if (-not $json)
    {
        return "sbom/$Id.cdx.json missing in the package"
    }

    try
    {
        $sbom = $json | ConvertFrom-Json -AsHashtable
    }
    catch [System.ArgumentException]
    {
        return 'the SBOM is not JSON'
    }
    if ($sbom['bomFormat'] -ne 'CycloneDX')
    {
        return 'the SBOM is not in the CycloneDX format'
    }
    $subject = $sbom['metadata']?['component']
    if (${subject}?['name'] -ne $Id -or ${subject}?['version'] -ne $Version)
    {
        "the SBOM describes '$(${subject}?['name']) $(${subject}?['version'])'"
    }
    $component = @($sbom['components'] | Where-Object { $_ -and $_['scope'] -ne 'excluded' } | ForEach-Object { "$($_['name']) $($_['version'])" })
    $declared = foreach ($node in ([xml]$nuspec).SelectNodes("//*[local-name()='dependency']"))
    {
        "$($node.GetAttribute('id')) $($node.GetAttribute('version'))"
    }
    $dependency = $declared | Sort-Object -Culture 'en-US' -Unique
    foreach ($name in $dependency)
    {
        if ($name -notin $component)
        {
            "the SBOM lacks the dependency $name"
        }
    }
}

Export-ModuleMember -Function Get-PackageSbomProblem
