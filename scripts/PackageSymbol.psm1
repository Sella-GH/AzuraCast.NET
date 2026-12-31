# Checks the links from the symbols of a package to its source: the local check calls it, and docs/500-operations/005-ci.md describes it.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ProcessRunner.psm1')

function Get-PackageSymbolProblem
{
    <#
    .SYNOPSIS
    What the validation tool finds wrong with the symbols of a package, one line for each assembly, and nothing when a debugger finds every source file.
    .DESCRIPTION
    The tool reads the .snupkg beside the .nupkg, and the pack has restored it from the manifest of the .NET tools.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Path
    )

    # Rule 119 downloads every source file from GitHub, so it needs the network and fails before the commit is pushed
    $arguments = @(
        'tool', 'run', 'meziantou.validate-nuget-package', $Path
        '--rules', 'Symbols', '--excluded-rule-ids', '119'
    )
    $result = Invoke-Process -FilePath 'dotnet' -ArgumentList $arguments
    if ($result.ExitCode -eq 0)
    {
        return
    }

    try
    {
        $report = $result.Output | ConvertFrom-Json -AsHashtable
    }
    catch [System.ArgumentException]
    {
        # Output that is no JSON holds no finding, and the throw for a failure without a finding reports it with the exit code
        $report = $null
    }
    $packages = if ($report -is [System.Collections.IDictionary]) { $report['Packages'] }
    $problems = @(if ($packages -is [System.Collections.IDictionary])
        {
            foreach ($package in $packages.Values) { $package['Errors'] }
        })
    if (-not $problems)
    {
        throw "the validation of $Path failed without a finding (exit code $($result.ExitCode)): $($result.Lines -join ' | ')"
    }

    foreach ($group in ($problems | Group-Object -Property { $_['FileName'] }))
    {
        $first = $group.Group[0]
        "$($group.Count) problems with the symbols of $($group.Name), such as $($first['ErrorCode']) $($first['Message'])"
    }
}

Export-ModuleMember -Function Get-PackageSymbolProblem
