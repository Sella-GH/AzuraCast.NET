#!/usr/bin/env pwsh
#Requires -Version 7.4
<#
.SYNOPSIS
Lints and formats the PowerShell of a repository with PSScriptAnalyzer and its one settings file.

.DESCRIPTION
Runs Invoke-ScriptAnalyzer with PSScriptAnalyzerSettings.psd1 over every tracked or untracked and not ignored *.ps1, *.psm1 and *.psd1 file and prints each finding as path:line: [rule] message.
Then checks the format: Invoke-Formatter with the same settings must not change any file.
The files that it would change are listed, and the script fails.
With -Fix the formatter rewrites those files instead, and each file keeps its own line endings.
Exit code 0 means no finding and nothing to reformat, also for a repository without a PowerShell file, 1 means findings or files to reformat, and 2 that the check could not run.
The version of PSScriptAnalyzer is its pin in scripts/tool-pins.json, and it is installed for the current user from the PowerShell Gallery when it is missing.
docs/500-operations/020-powershell-check.md describes the check.

PSScriptAnalyzer 1.25 runs its rules on parallel tasks that share state, and a run then fails or hangs now and then (a null reference, a missing Get-Command).
The script therefore does its work in a child pwsh with DOTNET_PROCESSOR_COUNT=1, which makes the rules run mostly one after the other, and a time limit.
It tries up to five times while a run crashes or hangs, and prints only the last run.
A finding is a result, never a reason to repeat.
With -Fix a run writes the files only after it has checked every file, so a run that crashed or hung changed no file and its repeat checks the same files.

.PARAMETER Fix
Rewrite the files that the formatter would change, instead of failing on them.

.PARAMETER Path
The root of the repository to check, whose PSScriptAnalyzerSettings.psd1 is used. The root of the repository that holds the script when omitted.

.EXAMPLE
./scripts/Test-PowerShell.ps1

.EXAMPLE
./scripts/Test-PowerShell.ps1 -Fix
#>
[CmdletBinding()]
param(
    [switch]$Fix,

    [string]$Path = (Join-Path $PSScriptRoot '..')
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'GitCommand.psm1')
Import-Module (Join-Path $PSScriptRoot 'PinnedModule.psm1')

try
{
    $root = (Resolve-Path -LiteralPath $Path).Path
    $settings = Join-Path $root 'PSScriptAnalyzerSettings.psd1'
    $files = @(Invoke-Git -Path $root -ArgumentList @('ls-files', '--cached', '--others', '--exclude-standard', '*.ps1', '*.psm1', '*.psd1') -UnquotedPaths | Where-Object { Test-Path -LiteralPath (Join-Path $root $_) } | Sort-Object -Unique)
}
catch
{
    [System.Console]::Error.WriteLine($_.Exception.Message)
    exit 2
}
if ($files.Count -eq 0)
{
    Write-Host 'PowerShell check passed: no PowerShell files.'
    exit 0
}

# A variable of its own marks the child, because a machine can set the number of processors for every process
if ($env:TEST_POWERSHELL_CHILD -ne '1')
{
    try
    {
        Install-PinnedModule -Name PSScriptAnalyzer
    }
    catch
    {
        [System.Console]::Error.WriteLine($_.Exception.Message)
        exit 2
    }
    $childArguments = @('-NoProfile', '-File', $PSCommandPath, '-Path', $root)
    if ($Fix)
    {
        $childArguments += '-Fix'
    }

    $reason = ''
    for ($attempt = 1; $attempt -le 5; $attempt++)
    {
        $info = [System.Diagnostics.ProcessStartInfo]::new([System.Environment]::ProcessPath)
        foreach ($argument in $childArguments)
        {
            $info.ArgumentList.Add($argument)
        }
        $info.Environment['DOTNET_PROCESSOR_COUNT'] = '1'
        $info.Environment['TEST_POWERSHELL_CHILD'] = '1'
        $info.RedirectStandardInput = $true
        $info.RedirectStandardOutput = $true
        $info.RedirectStandardError = $true
        $process = [System.Diagnostics.Process]::Start($info)
        $process.StandardInput.Close()
        $stdout = $process.StandardOutput.ReadToEndAsync()
        $stderr = $process.StandardError.ReadToEndAsync()
        if (-not $process.WaitForExit(300000))
        {
            $process.Kill($true)
            $reason = 'The run did not finish in five minutes.'
            continue
        }
        # Exit code 0 means no finding, 1 findings or files to reformat, and anything else a failure of the analyser itself
        if ($process.ExitCode -in 0, 1)
        {
            Write-Host $stdout.GetAwaiter().GetResult().TrimEnd()
            exit $process.ExitCode
        }
        $reason = $stderr.GetAwaiter().GetResult().Trim()
    }
    Write-Host "PSScriptAnalyzer failed in five runs: $reason"
    exit 2
}

# The analyser can leave tasks behind that keep the process alive, so every end of the child is an explicit exit
function Stop-Check
{
    param([int]$ExitCode)

    [System.Console]::Out.Flush()
    [System.Environment]::Exit($ExitCode)
}

try
{
    Import-Module PSScriptAnalyzer -RequiredVersion (Get-PinnedModuleVersion -Name PSScriptAnalyzer)
    Write-Host "PSScriptAnalyzer $((Get-Module PSScriptAnalyzer).Version)"

    # PSUseCorrectCasing runs in a pass of its own, with the same settings file, so that the analysis of a file stays small
    $data = Import-PowerShellDataFile $settings
    $mainSettings = @{} + $data
    $mainSettings.ExcludeRules = @($data.ExcludeRules) + 'PSUseCorrectCasing'
    $casingSettings = @{ IncludeRules = @('PSUseCorrectCasing'); Rules = @{ PSUseCorrectCasing = $data.Rules.PSUseCorrectCasing } }
    if ($data.ContainsKey('Severity'))
    {
        # The first pass already reports what does not parse
        $casingSettings.Severity = [string[]]@($data.Severity | Where-Object { $_ -ne 'ParseError' })
    }

    $failed = $false
    $rewrites = @()

    foreach ($file in $files)
    {
        $path = Join-Path $root $file
        $findings = @(Invoke-ScriptAnalyzer -Path $path -Settings $mainSettings -ErrorAction Stop)
        $findings += @(Invoke-ScriptAnalyzer -Path $path -Settings $casingSettings -ErrorAction Stop)
        foreach ($finding in @($findings | Sort-Object Line, RuleName))
        {
            $failed = $true
            $line = [Math]::Max($finding.Line, 1)
            Write-Host "${file}:${line}: [$($finding.RuleName)] $($finding.Message)"
        }

        $bytes = [System.IO.File]::ReadAllBytes($path)
        $hasBom = $bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF
        $skip = if ($hasBom) { 3 } else { 0 }
        $text = [System.Text.UTF8Encoding]::new($false).GetString($bytes, $skip, $bytes.Length - $skip)
        # The formatter works on LF, and the file keeps its own line endings (the checkout can differ from Git)
        $crlf = $text.Contains("`r`n")
        $lf = $text.Replace("`r`n", "`n")
        $formatted = Invoke-Formatter -ScriptDefinition $lf -Settings $settings -ErrorAction Stop
        if ($formatted -ceq $lf)
        {
            continue
        }
        if ($Fix)
        {
            if ($crlf)
            {
                $formatted = $formatted.Replace("`r`n", "`n").Replace("`n", "`r`n")
            }
            $encoding = [System.Text.UTF8Encoding]::new($hasBom)
            $rewrites += [pscustomobject]@{ File = $file; Path = $path; Bytes = [byte[]]($encoding.GetPreamble() + $encoding.GetBytes($formatted)) }
        }
        else
        {
            $failed = $true
            Write-Host "${file}: would be reformatted by Invoke-Formatter"
        }
    }

    foreach ($rewrite in $rewrites)
    {
        [System.IO.File]::WriteAllBytes($rewrite.Path, $rewrite.Bytes)
        Write-Host "$($rewrite.File): reformatted"
    }

    if ($failed)
    {
        Write-Host 'PowerShell check failed. Run scripts/Test-PowerShell.ps1 -Fix for the format. Fix or suppress the findings (docs/500-operations/020-powershell-check.md).'
        Stop-Check 1
    }
    Write-Host "PowerShell check passed: $($files.Count) files."
    Stop-Check 0
}
catch
{
    [System.Console]::Error.WriteLine($_.Exception.Message)
    Stop-Check 2
}
