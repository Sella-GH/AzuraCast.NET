# Moves the tool pins: the version that each tool should have, the pins that differ from it, and the write of a version with its hashes.
# Update-ToolPin.ps1 is the command line, and docs/500-operations/030-local-check.md describes the pins.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'GitHubApi.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckTools.psm1')
Import-Module (Join-Path $PSScriptRoot 'PinnedArchive.psm1')

$script:Root = Split-Path -Parent $PSScriptRoot

function New-ToolPinError
{
    <#
    .SYNOPSIS
    An error record with an ID that a caller can tell apart, for a pin or a release that gives no version or no usable hash.
    #>
    [OutputType([System.Management.Automation.ErrorRecord])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Id,

        [Parameter(Mandatory)]
        [string]$Message
    )

    return [System.Management.Automation.ErrorRecord]::new([System.InvalidOperationException]::new($Message), $Id, [System.Management.Automation.ErrorCategory]::InvalidData, $null)
}

function Get-ReleasedToolPin
{
    <#
    .SYNOPSIS
    The pin of a tool that is released on GitHub.
    .DESCRIPTION
    A pin without repository, such as the pin of a Docker image, throws the error ID ToolRepositoryMissing.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Tool
    )

    $pin = Get-ToolPin -Name $Tool
    if (-not $pin.PSObject.Properties['repository'])
    {
        $file = Split-Path -Leaf (Get-ToolPinLocation -Name $Tool).Path
        throw (New-ToolPinError -Id 'ToolRepositoryMissing' -Message "the pin of $Tool names no repository, so its version cannot be checked or moved by this script. Change it in scripts/$file by hand")
    }

    return $pin
}

function Get-CodeQLActionVersion
{
    <#
    .SYNOPSIS
    The version of the CodeQL CLI that the github/codeql-action commit pinned in a workflow uses by default.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [string]$WorkflowPath = (Join-Path $script:Root '.github/workflows/codeql.yml')
    )

    $match = [regex]::Match([System.IO.File]::ReadAllText($WorkflowPath), 'github/codeql-action/init@([0-9a-f]{40})')
    if (-not $match.Success)
    {
        throw (New-ToolPinError -Id 'CodeQLActionNotFound' -Message "no github/codeql-action/init pinned to a commit in $WorkflowPath")
    }

    $file = Invoke-GitHubApi -Uri "repos/github/codeql-action/contents/src/defaults.json?ref=$($match.Groups[1].Value)" -WorkingDirectory $script:Root
    $defaults = [System.Text.Encoding]::UTF8.GetString([System.Convert]::FromBase64String($file.content)) | ConvertFrom-Json

    return $defaults.cliVersion
}

function Get-ToolPinTarget
{
    <#
    .SYNOPSIS
    The version that the pin of a tool should have: the newest stable release, and for a pin of codeql the default of the pinned github/codeql-action.
    .DESCRIPTION
    A local codeql runs what the workflow runs, so a newer bundle than the one of the action is no update.
    The newest release is the highest version among the 100 newest releases, so a patch of an older line that came out later does not count.
    A pin without repository throws the error ID ToolRepositoryMissing.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Tool
    )

    $pin = Get-ReleasedToolPin -Tool $Tool
    if ($Tool -eq 'codeql')
    {
        return Get-CodeQLActionVersion
    }

    $prefix = $pin.tag -f ''
    $releases = @(Invoke-GitHubApi -Uri "repos/$($pin.repository)/releases?per_page=100" -WorkingDirectory $script:Root)
    $names = @($releases | Where-Object { -not $_.draft -and -not $_.prerelease -and $_.tag_name.StartsWith($prefix) } | ForEach-Object { $_.tag_name.Substring($prefix.Length) })
    $version = Select-NewestStableTag -Name $names
    if (-not $version)
    {
        throw (New-ToolPinError -Id 'ToolReleaseNotFound' -Message "no stable release found on $($pin.repository)")
    }

    return $version
}

function Get-OutdatedToolPin
{
    <#
    .SYNOPSIS
    The pins of both files whose version is not the one that Get-ToolPinTarget gives: the tool, the pinned version, the version it should have, the page of that release and General, which is true for a pin of the general file.
    .DESCRIPTION
    A pin without repository has no target and is left out.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param()

    foreach ($name in Get-ToolPinName)
    {
        $pin = Get-ToolPin -Name $name
        if (-not $pin.PSObject.Properties['repository']) { continue }

        $target = Get-ToolPinTarget -Tool $name
        if ($pin.version -ne $target)
        {
            [pscustomobject]@{
                Tool = $name
                Pinned = $pin.version
                Target = $target
                Uri = "https://github.com/$($pin.repository)/releases/tag/$($pin.tag -f $target)"
                General = (Get-ToolPinLocation -Name $name).General
            }
        }
    }
}

function Get-ReleaseHash
{
    <#
    .SYNOPSIS
    The SHA-256 of each archive name of a release, as GitHub publishes it in the digest of the asset.
    .DESCRIPTION
    A release that does not exist, an archive that it lacks and an archive without a SHA-256 digest throw, each with an error ID of its own.
    #>
    [OutputType([hashtable])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Pin,

        [Parameter(Mandatory)]
        [string]$Version,

        [AllowEmptyCollection()]
        [string[]]$ArchiveName = @()
    )

    $tag = $Pin.tag -f $Version
    try
    {
        $release = Invoke-GitHubApi -Uri "repos/$($Pin.repository)/releases/tags/$tag" -WorkingDirectory $script:Root
    }
    catch
    {
        throw (New-ToolPinError -Id 'ToolReleaseNotFound' -Message "the release $tag of $($Pin.repository) cannot be read: $($_.Exception.Message)")
    }

    $hashes = @{}
    foreach ($name in $ArchiveName)
    {
        $asset = $release.assets | Where-Object { $_.name -ceq $name }
        if (-not $asset)
        {
            throw (New-ToolPinError -Id 'ToolArchiveNotFound' -Message "the release $tag of $($Pin.repository) has no $name")
        }
        if ($asset.digest -notmatch '^sha256:([0-9a-f]{64})$')
        {
            throw (New-ToolPinError -Id 'ToolDigestNotFound' -Message "GitHub gives no SHA-256 digest for $name in the release $tag of $($Pin.repository)")
        }
        $hashes[$name] = $Matches[1]
    }

    return $hashes
}

function Set-ToolPin
{
    <#
    .SYNOPSIS
    Writes a version of a tool and the SHA-256 of each platform into the file that holds its pin.
    .DESCRIPTION
    Every archive is downloaded from the address that the local check uses and compared with the hash that the release publishes, and the file is written only when all of them match.
    An archive that serves several platforms is downloaded once, and each download is deleted before the next one starts.
    A PowerShell module has no archive, so only its version is written.
    Every other key and the order of the entries stay, and so do the line endings of the file.
    A pin without repository throws the error ID ToolRepositoryMissing.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Tool,

        [Parameter(Mandatory)]
        [string]$Version,

        [Parameter(Mandatory)]
        [string]$DownloadDirectory
    )

    $pin = Get-ReleasedToolPin -Tool $Tool
    $location = Get-ToolPinLocation -Name $Tool
    $archives = @(Get-ToolArchive -Tool $location.Name -Version $Version)
    $downloads = @($archives | Sort-Object -Property Name -Unique)
    $hashes = Get-ReleaseHash -Pin $pin -Version $Version -ArchiveName @($downloads | ForEach-Object { $_.Name })

    foreach ($download in $downloads)
    {
        Write-Host "Checking $($download.Name)"
        $file = Join-Path $DownloadDirectory $download.Name
        Save-PinnedArchive -Uri $download.Uri -Path $file -Sha256 $hashes[$download.Name] -DisplayName "$($location.Name) $Version"
        Remove-Item -LiteralPath $file
    }

    $text = [System.IO.File]::ReadAllText($location.Path)
    $pins = $text | ConvertFrom-Json -AsHashtable
    $entry = $pins[$location.Name]
    $entry['version'] = $Version
    foreach ($archive in $archives)
    {
        $entry['archives'][$archive.Platform]['sha256'] = $hashes[$archive.Name]
    }

    $newLine = if ($text.Contains("`r`n")) { "`r`n" } else { "`n" }
    $json = ($pins | ConvertTo-Json -Depth 20).ReplaceLineEndings($newLine)
    if ($text.EndsWith("`n")) { $json += $newLine }
    [System.IO.File]::WriteAllText($location.Path, $json, [System.Text.UTF8Encoding]::new($false))
}

Export-ModuleMember -Function Get-ToolPinTarget, Get-OutdatedToolPin, Set-ToolPin
