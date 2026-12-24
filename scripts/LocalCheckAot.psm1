# The step AOT check of the local check (the part aot).
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'DotnetCommand.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckCommon.psm1')

$script:AotCheckProject = 'tests/AzuraCast.NET.AotCheck/AzuraCast.NET.AotCheck.csproj'
$script:SampleProject = 'samples/AzuraCast.NET.Samples.Console/AzuraCast.NET.Samples.Console.csproj'

function Invoke-AotCheckStep
{
    <#
    .SYNOPSIS
    Publishes the consumer of tests/AzuraCast.NET.AotCheck with native AOT for each target framework and runs it, then publishes the console sample with native AOT without running it.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Log
    )

    # Native AOT needs the platform's linker: the C++ build tools on Windows, clang and zlib on Linux, Xcode on macOS.
    $rid = [System.Runtime.InteropServices.RuntimeInformation]::RuntimeIdentifier
    $frameworks = (Get-MSBuildProperty -Project $script:AotCheckProject -Name 'TargetFrameworks').Split(';')
    $problems = @()
    foreach ($framework in $frameworks)
    {
        $output = Join-Path 'artifacts/aot-check' "$framework-$rid"
        $code = Invoke-Logged $Log 'dotnet' @('publish', $script:AotCheckProject, '-c', 'Release', '-f', $framework, '-r', $rid, '-o', $output, '-warnaserror')
        if ($code -ne 0)
        {
            $problems += "$framework publish exit code $code"
            continue
        }
        $executable = Join-Path $output ($IsWindows ? 'AzuraCast.NET.AotCheck.exe' : 'AzuraCast.NET.AotCheck')
        if (-not (Test-Path -LiteralPath $executable -PathType Leaf))
        {
            $problems += "$framework executable missing"
            continue
        }
        $code = Invoke-Logged $Log (Resolve-Path -LiteralPath $executable).Path @()
        if ($code -ne 0)
        {
            $problems += "$framework executable exit code $code"
        }
    }
    # The sample needs a server and an API key to run, so only its publish is checked.
    $sampleOutput = Join-Path 'artifacts/aot-check' "sample-$rid"
    $code = Invoke-Logged $Log 'dotnet' @('publish', $script:SampleProject, '-c', 'Release', '-r', $rid, '-o', $sampleOutput, '-warnaserror')
    if ($code -ne 0)
    {
        $problems += "sample publish exit code $code"
    }
    # The publish turns warnings into errors, and the search also catches an IL warning that a tool reports as a message.
    $il = @(Select-String -Path $Log -Pattern '\b(warning|error) IL[23]\d{3}\b' | ForEach-Object { $_.Line.Trim() } | Sort-Object -Unique)
    if ($il)
    {
        $problems += "$($il.Count) trimming or AOT warning(s)"
    }
    if ($problems) { New-StepResult -Status FAIL -Detail ($problems -join ', ') } else { New-StepResult -Status PASS -Detail "$($frameworks -join ', ') and the console sample on $rid" }
}

Export-ModuleMember -Function Invoke-AotCheckStep
