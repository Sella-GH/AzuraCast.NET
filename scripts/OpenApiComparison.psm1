# The comparison of two snapshots: the restore of the local tools, the overlay applied to both, the oasdiff runs and the operations that the changelog names.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ProcessRunner.psm1')

function Restore-DotnetTool
{
    <#
    .SYNOPSIS
    Restores the local tools of the manifest that applies to the working directory, and throws with the output when it fails.
    #>
    [OutputType([void])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$WorkingDirectory
    )

    $result = Invoke-Process -FilePath 'dotnet' -ArgumentList @('tool', 'restore') -WorkingDirectory $WorkingDirectory
    if ($result.ExitCode -ne 0)
    {
        throw "dotnet tool restore failed (exit code $($result.ExitCode)): $($result.Lines -join ' | ')"
    }
}

function Invoke-Overlay
{
    <#
    .SYNOPSIS
    Applies the overlay file to a document and returns the targets that matched nothing and the other warnings.
    .DESCRIPTION
    The run leaves out --strict, which fails on a target without a match and writes no document, so that the comparison still runs and every such target is listed from the warnings of the tool.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Unmatched, the targets without a match, and OtherWarnings.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$InputPath,

        [Parameter(Mandatory)]
        [string]$OverlayPath,

        [Parameter(Mandatory)]
        [string]$OutputPath,

        [Parameter(Mandatory)]
        [string]$WorkingDirectory
    )

    $arguments = @('clio', 'apply', $InputPath, '--overlay', $OverlayPath, '--output', $OutputPath, '--force')
    $result = Invoke-Process -FilePath 'dotnet' -ArgumentList $arguments -WorkingDirectory $WorkingDirectory
    if ($result.ExitCode -ne 0)
    {
        throw "applying $OverlayPath to $InputPath failed (exit code $($result.ExitCode)): $($result.Lines -join ' | ')"
    }
    $unmatched = @(foreach ($line in $result.Lines)
        {
            if ($line -match "Target '(.+)' matched 0 nodes") { $Matches[1] }
        })
    $other = @($result.Lines |
            Where-Object { $_ -match '^\s+- ' -and $_ -notmatch 'matched 0 nodes' } |
            ForEach-Object { $_.Trim().Substring(2) })

    return [pscustomobject]@{ Unmatched = $unmatched; OtherWarnings = $other }
}

function Invoke-Oasdiff
{
    <#
    .SYNOPSIS
    Runs oasdiff and returns its output as one text, and throws when it fails.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Oasdiff,

        [Parameter(Mandatory)]
        [string[]]$Arguments,

        [Parameter(Mandatory)]
        [string]$WorkingDirectory
    )

    $result = Invoke-Process -FilePath $Oasdiff -ArgumentList $Arguments -WorkingDirectory $WorkingDirectory
    if ($result.ExitCode -ne 0)
    {
        throw "oasdiff $($Arguments -join ' ') failed (exit code $($result.ExitCode)): $($result.Lines -join ' | ')"
    }

    return ($result.Lines -join "`n")
}

function Get-ChangedOperation
{
    <#
    .SYNOPSIS
    The operations that the changelog names, as method and path template.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$ChangelogJson
    )

    if (-not $ChangelogJson.Trim() -or $ChangelogJson.Trim() -eq 'null')
    {
        return @()
    }

    # Two paths can differ in capital letters alone, which -Unique would otherwise take for one
    return @($ChangelogJson |
            ConvertFrom-Json -Depth 20 |
            Where-Object { $_.PSObject.Properties['operation'] -and $_.PSObject.Properties['path'] } |
            ForEach-Object { [pscustomobject]@{ Method = $_.operation.ToUpperInvariant(); Path = [string]$_.path } } |
            Sort-Object -Property Method, Path -Culture 'en-US' -CaseSensitive -Unique)
}

Export-ModuleMember -Function Restore-DotnetTool, Invoke-Overlay, Invoke-Oasdiff, Get-ChangedOperation
