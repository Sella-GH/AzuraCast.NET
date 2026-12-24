# The tool cache and the verified download of a pinned tool, which the checkouts on a machine share, also in runs that install at the same time.
# docs/500-operations/030-local-check.md describes the local check that uses it.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'LocalCheckStorage.psm1')

function Save-PinnedArchive
{
    <#
    .SYNOPSIS
    Downloads an archive to a file and throws when its SHA-256 is not the expected one.
    .DESCRIPTION
    A failed download throws a WebException, which a step reports as a skip, and another SHA-256 throws the error ID ChecksumMismatch.
    DisplayName is the name of the tool in the message of a failed download.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Uri,

        [Parameter(Mandatory)]
        [string]$Path,

        [Parameter(Mandatory)]
        [string]$Sha256,

        [Parameter(Mandatory)]
        [string]$DisplayName
    )

    $previous = $ProgressPreference
    $ProgressPreference = 'SilentlyContinue'
    try
    {
        Invoke-WebRequest -Uri $Uri -OutFile $Path
    }
    catch
    {
        throw [System.Net.WebException]::new("download of $DisplayName failed: $($_.Exception.Message)")
    }
    finally
    {
        $ProgressPreference = $previous
    }

    $actual = (Get-FileHash -Algorithm SHA256 -Path $Path).Hash.ToLowerInvariant()
    if ($actual -ne $Sha256)
    {
        $exception = [System.IO.InvalidDataException]::new("checksum mismatch for $(Split-Path -Leaf $Path): expected $Sha256, got $actual")
        throw [System.Management.Automation.ErrorRecord]::new($exception, 'ChecksumMismatch', [System.Management.Automation.ErrorCategory]::InvalidData, $Path)
    }
}

function Expand-PinnedArchive
{
    <#
    .SYNOPSIS
    Unpacks a zip completely, and of a tar.gz only the member, or everything with -WholeArchive.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Path,

        [Parameter(Mandatory)]
        [string]$Destination,

        [Parameter(Mandatory)]
        [string]$Member,

        [switch]$WholeArchive
    )

    if ($Path.EndsWith('.zip'))
    {
        Expand-Archive -LiteralPath $Path -DestinationPath $Destination -Force
        return
    }

    # The tar of Windows is used by its full path: GNU tar from Git for Windows reads a drive letter as a host name.
    $tar = if ($IsWindows) { Join-Path $env:SystemRoot 'System32/tar.exe' } else { 'tar' }
    [string[]]$members = if ($WholeArchive) { @() } else { $Member }
    & $tar -xzf $Path -C $Destination @members
    if ($LASTEXITCODE -ne 0) { throw "tar failed for $(Split-Path -Leaf $Path)" }
}

function Move-StagedTool
{
    <#
    .SYNOPSIS
    Moves an unpacked tool into its cache folder, unless another run has filled that folder in the meantime.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Staging,

        [Parameter(Mandatory)]
        [string]$Cache,

        [Parameter(Mandatory)]
        [string]$Executable
    )

    for ($attempt = 1; $attempt -le 2; $attempt++)
    {
        try
        {
            # Move-Item would move into a folder that exists, and this call fails instead
            [System.IO.Directory]::Move($Staging, $Cache)
            return
        }
        catch [System.IO.IOException]
        {
            if (Test-Path -LiteralPath (Join-Path $Cache $Executable) -PathType Leaf) { return }
            if ($attempt -eq 2) { throw }
            # A folder without the executable is of no use to anybody
            Remove-Item -LiteralPath $Cache -Recurse -Force -ErrorAction SilentlyContinue
        }
    }
}

function Install-PinnedArchive
{
    <#
    .SYNOPSIS
    The path of a pinned tool from the cache, downloading, checking the SHA-256 and unpacking its archive when the cache has no copy yet.
    .DESCRIPTION
    A zip is unpacked completely, and from a tar.gz only the member Executable is taken, or the whole archive with -WholeArchive.
    The name of the cache folder holds the start of the SHA-256, so a corrected checksum downloads the tool again.
    The archive is unpacked into a folder of its own beside the cache folder, which it becomes when the unpacking is complete, so a failed run leaves no half-filled cache.
    When another run has filled the cache in the meantime, its copy is used.
    DisplayName is the name of the tool in the message of a failed download.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Tool,

        [Parameter(Mandatory)]
        [string]$Version,

        [Parameter(Mandatory)]
        [string]$Executable,

        [Parameter(Mandatory)]
        [string]$Archive,

        [Parameter(Mandatory)]
        [string]$Uri,

        [Parameter(Mandatory)]
        [string]$Sha256,

        [Parameter(Mandatory)]
        [string]$DownloadDirectory,

        [string]$DisplayName = $Tool,

        [switch]$WholeArchive
    )

    $cache = Join-Path (Get-LocalCheckToolDirectory) "$Tool/$Version-$($Sha256.Substring(0, 16).ToLowerInvariant())"
    $cached = Join-Path $cache $Executable
    if (Test-Path -LiteralPath $cached -PathType Leaf) { return $cached }

    $download = Join-Path $DownloadDirectory $Archive
    Save-PinnedArchive -Uri $Uri -Path $download -Sha256 $Sha256 -DisplayName "$DisplayName $Version"

    $staging = "$cache.partial-$([guid]::NewGuid().ToString('N'))"
    try
    {
        $null = New-Item -ItemType Directory -Force -Path $staging
        Expand-PinnedArchive -Path $download -Destination $staging -Member $Executable -WholeArchive:$WholeArchive
        if (-not (Test-Path -LiteralPath (Join-Path $staging $Executable) -PathType Leaf)) { throw "$Archive holds no $Executable" }
        Move-StagedTool -Staging $staging -Cache $cache -Executable $Executable
    }
    finally
    {
        if (Test-Path -LiteralPath $staging) { Remove-Item -LiteralPath $staging -Recurse -Force }
    }

    return $cached
}

Export-ModuleMember -Function Save-PinnedArchive, Install-PinnedArchive
