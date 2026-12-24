# The OpenAPI document and the version files of the snapshot update: reading and writing the text, and the version and the server path in it.
# docs/500-operations/095-update-the-openapi-snapshot.md describes the update.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$script:Utf8 = [System.Text.UTF8Encoding]::new($false)
$script:VersionPrefixPattern = '(<VersionPrefix>)(\d+\.\d+\.\d+(?:\.\d+)?)(</VersionPrefix>)'

function Read-NormalisedText
{
    <#
    .SYNOPSIS
    Reads a text file as UTF-8 and replaces CRLF with LF, so a checkout with another line ending compares equal.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Path
    )

    return [System.IO.File]::ReadAllText($Path, $script:Utf8).Replace("`r`n", "`n")
}

function Write-LfFile
{
    <#
    .SYNOPSIS
    Writes a text as UTF-8 without a byte order mark and with LF line endings, and creates the folder.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Path,

        [Parameter(Mandatory)]
        [string]$Text
    )

    $null = New-Item -ItemType Directory -Force -Path (Split-Path -Parent $Path)
    [System.IO.File]::WriteAllText($Path, $Text.Replace("`r`n", "`n"), $script:Utf8)
}

function Get-DocumentVersion
{
    <#
    .SYNOPSIS
    The info.version of an OpenAPI document.
    .DESCRIPTION
    The script has no YAML parser, so it reads the line under the top-level `info:`.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Text
    )

    $match = [regex]::Match($Text, "(?m)^info:[ \t]*\n(?:[ \t]+.*\n|[ \t]*\n)*?[ \t]+version:[ \t]*['""]?([^'""\s]+)")
    if (-not $match.Success)
    {
        throw 'info.version not found in the OpenAPI document'
    }

    return $match.Groups[1].Value
}

function Get-ServerPathPrefix
{
    <#
    .SYNOPSIS
    The path prefix of the first server URL, which the recorded fixtures include (the servers URL of the document ends in /api).
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Text
    )

    $match = [regex]::Match($Text, "(?m)^servers:[ \t]*\n(?:[ \t]+.*\n)*?[ \t]+(?:-[ \t]+)?url:[ \t]*['""]?([^'""\s]+)")
    if (-not $match.Success)
    {
        return '/api'
    }
    try
    {
        return ([uri]$match.Groups[1].Value).AbsolutePath.TrimEnd('/')
    }
    catch
    {
        return '/api'
    }
}

function Get-VersionPrefix
{
    <#
    .SYNOPSIS
    The VersionPrefix of a props file, such as 0.24.1 or 0.24.1.2.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Path
    )

    $match = [regex]::Match([System.IO.File]::ReadAllText($Path), $script:VersionPrefixPattern, 'None', [timespan]::FromSeconds(5))
    if (-not $match.Success)
    {
        throw "no VersionPrefix of the form x.y.z[.n] in $Path"
    }

    return $match.Groups[2].Value
}

function Set-VersionPrefix
{
    <#
    .SYNOPSIS
    Sets the VersionPrefix in a props file to the three numbers of a version, which drops a fourth number, and keeps the byte order mark of the file.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Path,

        [Parameter(Mandatory)]
        [string]$Version
    )

    if ($Version -notmatch '^\d+\.\d+\.\d+$')
    {
        throw "info.version '$Version' has not three numbers, so it cannot be a VersionPrefix"
    }
    $bytes = [System.IO.File]::ReadAllBytes($Path)
    $hasBom = $bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF
    $text = [System.IO.File]::ReadAllText($Path)
    if (-not [regex]::IsMatch($text, $script:VersionPrefixPattern))
    {
        throw "no VersionPrefix of the form x.y.z[.n] in $Path"
    }
    $updated = [regex]::Replace($text, $script:VersionPrefixPattern, ('${1}' + $Version + '${3}'), 'None', [timespan]::FromSeconds(5))
    [System.IO.File]::WriteAllText($Path, $updated, [System.Text.UTF8Encoding]::new($hasBom))
}

Export-ModuleMember -Function Read-NormalisedText, Write-LfFile, Get-DocumentVersion, Get-ServerPathPrefix, Get-VersionPrefix, Set-VersionPrefix
