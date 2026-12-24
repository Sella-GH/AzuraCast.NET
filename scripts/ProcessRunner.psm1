# Runs a program with arguments and returns its exit code and its UTF-8 decoded output, for git, gh and the other tools of the scripts.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Invoke-Process
{
    <#
    .SYNOPSIS
    Runs a program and returns its exit code, standard output, standard error and the lines of both.
    .DESCRIPTION
    Throws when the program cannot be started, and a nonzero exit code is the caller's to judge.
    Lines holds the non-empty lines of the standard output, then of the standard error.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$FilePath,

        [AllowEmptyCollection()]
        [string[]]$ArgumentList = @(),

        [string]$WorkingDirectory = (Get-Location).ProviderPath
    )

    $utf8 = [System.Text.UTF8Encoding]::new($false)
    $info = [System.Diagnostics.ProcessStartInfo]::new($FilePath)
    $info.WorkingDirectory = $WorkingDirectory
    $info.RedirectStandardOutput = $true
    $info.RedirectStandardError = $true
    $info.StandardOutputEncoding = $utf8
    $info.StandardErrorEncoding = $utf8
    $info.UseShellExecute = $false
    foreach ($argument in $ArgumentList)
    {
        $info.ArgumentList.Add($argument)
    }

    $process = [System.Diagnostics.Process]::Start($info)
    try
    {
        $output = $process.StandardOutput.ReadToEndAsync()
        $errors = $process.StandardError.ReadToEndAsync()
        $process.WaitForExit()

        $outputText = $output.GetAwaiter().GetResult()
        $errorText = $errors.GetAwaiter().GetResult()
        $lines = @(($outputText + "`n" + $errorText) -split "`r?`n" | Where-Object { $_ -ne '' })

        return [pscustomobject]@{ ExitCode = $process.ExitCode; Output = $outputText; Error = $errorText; Lines = $lines }
    }
    finally
    {
        $process.Dispose()
    }
}

Export-ModuleMember -Function Invoke-Process
