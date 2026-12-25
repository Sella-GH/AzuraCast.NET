# The one way the scripts run gh: Invoke-Process with the output trimmed, and the lookup of the executable.
# docs/500-operations/030-local-check.md describes the local check that uses it.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ProcessRunner.psm1')

function Find-Gh
{
    <#
    .SYNOPSIS
    The path of the GitHub CLI, or $null when it is not on PATH.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param()

    $gh = Get-Command gh -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($gh) { return $gh.Source }
    return $null
}

function Invoke-Gh
{
    <#
    .SYNOPSIS
    Runs gh in a folder and returns what it wrote and how it ended.
    .DESCRIPTION
    A nonzero exit code is the caller's to judge.
    A gh that cannot be started throws.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with ExitCode, Output and Error, both trimmed, and Lines, the non-empty lines of the output, then of the error.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Path,

        [Parameter(Mandatory)]
        [string[]]$ArgumentList
    )

    $result = Invoke-Process -FilePath 'gh' -ArgumentList $ArgumentList -WorkingDirectory $Path

    return [pscustomobject]@{
        ExitCode = $result.ExitCode
        Output = $result.Output.Trim()
        Error = $result.Error.Trim()
        Lines = $result.Lines
    }
}

Export-ModuleMember -Function Find-Gh, Invoke-Gh
