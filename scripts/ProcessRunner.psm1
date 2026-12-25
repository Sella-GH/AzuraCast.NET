# Runs a program with arguments and returns its exit code and its UTF-8 decoded output, for git, gh and the other tools of the scripts.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Invoke-Process
{
    <#
    .SYNOPSIS
    Runs a program and returns what it wrote and how it ended.
    .DESCRIPTION
    Throws when the program cannot be started, and a nonzero exit code is the caller's to judge.
    WorkingDirectory is absolute or relative to the current location.
    .PARAMETER TimeoutSeconds
    The time after which the program and every process that it started are killed, and 0 for no limit.
    When a process that left the tree still holds a stream open, Output and Error can be empty.
    .PARAMETER OwnConsole
    Gives the program a console of its own on Windows and a closed standard input.
    What it changes in the console, such as the code page, then does not reach the caller, and it never waits for an answer.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with ExitCode, Output, the standard output, Error, the standard error, Lines, the non-empty lines of the one, then of the other, and TimedOut.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$FilePath,

        [AllowEmptyCollection()]
        [string[]]$ArgumentList = @(),

        [string]$WorkingDirectory = (Get-Location).ProviderPath,

        [ValidateRange('NonNegative')]
        [int]$TimeoutSeconds = 0,

        [switch]$OwnConsole
    )

    $utf8 = [System.Text.UTF8Encoding]::new($false)
    $info = [System.Diagnostics.ProcessStartInfo]::new($FilePath)
    $info.WorkingDirectory = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($WorkingDirectory)
    $info.RedirectStandardOutput = $true
    $info.RedirectStandardError = $true
    $info.StandardOutputEncoding = $utf8
    $info.StandardErrorEncoding = $utf8
    $info.UseShellExecute = $false
    $info.CreateNoWindow = $OwnConsole
    $info.RedirectStandardInput = $OwnConsole
    foreach ($argument in $ArgumentList)
    {
        $info.ArgumentList.Add($argument)
    }

    $process = [System.Diagnostics.Process]::Start($info)
    try
    {
        if ($OwnConsole)
        {
            $process.StandardInput.Close()
        }
        $output = $process.StandardOutput.ReadToEndAsync()
        $errors = $process.StandardError.ReadToEndAsync()
        $timedOut = $false
        if ($TimeoutSeconds -gt 0)
        {
            $all = [System.Threading.Tasks.Task[]]@($process.WaitForExitAsync(), $output, $errors)
            $watch = [System.Diagnostics.Stopwatch]::StartNew()
            # Short waits, because a stop of the pipeline cannot break into one long wait
            while (-not $timedOut -and -not [System.Threading.Tasks.Task]::WaitAll($all, 200))
            {
                $timedOut = $watch.Elapsed.TotalSeconds -ge $TimeoutSeconds
            }
            if ($timedOut)
            {
                $process.Kill($true)
                # A process that left the tree can hold a stream open for ever
                $null = [System.Threading.Tasks.Task]::WaitAll($all, 5000)
            }
        }
        else
        {
            $process.WaitForExit()
        }

        $outputText = if (-not $timedOut -or $output.IsCompleted) { $output.GetAwaiter().GetResult() } else { '' }
        $errorText = if (-not $timedOut -or $errors.IsCompleted) { $errors.GetAwaiter().GetResult() } else { '' }
        $lines = @(($outputText + "`n" + $errorText) -split "`r?`n" | Where-Object { $_ -ne '' })

        return [pscustomobject]@{
            ExitCode = $process.ExitCode
            Output = $outputText
            Error = $errorText
            Lines = $lines
            TimedOut = $timedOut
        }
    }
    finally
    {
        # A stop of the pipeline ends the wait while the program still runs
        if ($TimeoutSeconds -gt 0 -and -not $process.HasExited)
        {
            $process.Kill($true)
        }
        $process.Dispose()
    }
}

Export-ModuleMember -Function Invoke-Process
