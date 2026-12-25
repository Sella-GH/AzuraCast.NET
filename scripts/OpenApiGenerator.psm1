# The run of the model generator in the worktree of the snapshot update.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ProcessRunner.psm1')
Import-Module (Join-Path $PSScriptRoot 'GitCommand.psm1')

function Invoke-ModelGenerator
{
    <#
    .SYNOPSIS
    Runs the model generator in the worktree and returns the files that it added, changed or deleted, as git status lines.
    .DESCRIPTION
    The generator reads openapi/openapi.yml and openapi/patches.yml of the worktree and writes the models.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Worktree,

        [Parameter(Mandatory)]
        [string]$Project,

        [Parameter(Mandatory)]
        [string[]]$GeneratedPath
    )

    $arguments = @('run', '--project', $Project, '-c', 'Release', '--', '--root', $Worktree)
    $result = Invoke-Process -FilePath 'dotnet' -ArgumentList $arguments -WorkingDirectory $Worktree
    if ($result.ExitCode -ne 0)
    {
        throw "the model generator failed (exit code $($result.ExitCode)): $($result.Lines -join ' | ')"
    }

    $status = @('status', '--porcelain', '--untracked-files=all', '--') + $GeneratedPath

    return @(Invoke-Git -Path $Worktree -ArgumentList $status)
}

Export-ModuleMember -Function Invoke-ModelGenerator
