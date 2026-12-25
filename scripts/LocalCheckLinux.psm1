# The step of the local check that runs the tests of the scripts in a Linux container, on a clone of the checked commit.
# docs/500-operations/080-script-tests-on-linux.md describes the container.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'GitCommand.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckCommon.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckDocker.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckTools.psm1')
Import-Module (Join-Path $PSScriptRoot 'ProcessRunner.psm1')

# The exit code of scripts/Invoke-ScriptTest.ps1 for a module or a tool that it cannot download
$script:DownloadFailed = 3

# What bash runs in the container, with the commit, the folders and the number of processes as its arguments. /source is the Git directory, which is read-only.
# The clone has its own files, with the line endings of Linux, and a branch at the commit, which also works for a commit that no branch has.
$script:ContainerCommand = @(
    'git config --global --add safe.directory ''*'''
    'git clone -q --shared --no-checkout /source /work'
    'cd /work'
    'git checkout -q -B script-test "$1"'
    'exec pwsh -NoProfile -NonInteractive -File scripts/Invoke-ScriptTest.ps1 -Folders "$2" -ThrottleLimit "$3" -OldestPowerShell'
) -join ' && '

function Test-LinuxHost
{
    <#
    .SYNOPSIS
    Whether this run is on Linux.
    #>
    [OutputType([bool])]
    [CmdletBinding()]
    param()

    return $IsLinux
}

function Read-FailedTestFile
{
    <#
    .SYNOPSIS
    The test files that failed by the output of scripts/Invoke-ScriptTest.ps1 in a log, or $null when its lines do not name as many as its total counts.
    #>
    [OutputType([string[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Log
    )

    $names = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::Ordinal)
    $failed = -1
    foreach ($line in Get-Content -LiteralPath $Log)
    {
        if ($line -cmatch '^==> (tests/scripts/.+\.Tests\.ps1) failed: ')
        {
            $null = $names.Add($Matches[1])
        }
        elseif ($line -cmatch ' ([0-9]+) of ([0-9]+) test files passed\.\z')
        {
            $failed = [int]$Matches[2] - [int]$Matches[1]
        }
    }
    # A test can print such a line itself, and the numbers then differ
    if ($names.Count -eq 0 -or $names.Count -ne $failed)
    {
        return $null
    }

    return [string[]]@($names)
}

function Invoke-LocalCheckLinuxStep
{
    <#
    .SYNOPSIS
    Runs scripts/Invoke-ScriptTest.ps1 for the Pester folders of the run in a Linux container, and returns the result of the step.
    .DESCRIPTION
    The container clones the commit of HEAD from the Git directory, which is all that it sees of the machine.
    Two volumes keep the downloaded modules and tools between runs.
    Without a folder there is nothing to test, and on Linux the Pester steps of the run were on Linux already, so the step passes.
    Without docker or an answer of its daemon it throws a NotSupportedException, and without a network for the image a WebException.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Status, Detail and FailedFile, the test files that failed, or $null when the log does not say which.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Context,

        [Parameter(Mandatory)]
        [string]$Log
    )

    $folders = @($Context.Pester.Linux)
    if ($folders.Count -eq 0)
    {
        return New-StepResult -Status PASS -Detail 'no test'
    }
    if (Test-LinuxHost)
    {
        return New-StepResult -Status PASS -Detail 'the tests of this run ran on Linux already'
    }

    $local = Get-LocalDocker
    $docker = $local.FilePath
    # Docker refuses more processors than it has
    $processors = [System.Math]::Min(8, $local.ProcessorCount)

    $pin = Get-ToolPin -Name 'script-test-image'
    if ((Invoke-Process -FilePath $docker -ArgumentList @('image', 'inspect', $pin.image)).ExitCode -ne 0)
    {
        $code = Invoke-Logged $Log $docker @('pull', '--quiet', $pin.image)
        if ($code -ne 0)
        {
            $message = "$(Get-Content -LiteralPath $Log -Tail 1)"
            if (Test-DockerNetworkError -Message $message)
            {
                throw [System.Net.WebException]::new("the pull of the image failed: $message")
            }
            return New-StepResult -Status FAIL -Detail "docker pull ended with exit code $code"
        }
    }

    $commit = @(Invoke-Git -Path $Context.Root -ArgumentList @('rev-parse', '--verify', 'HEAD'))[0]
    $gitDirectory = @(
        Invoke-Git -Path $Context.Root -ArgumentList @('rev-parse', '--path-format=absolute', '--git-common-dir'))[0]
    $source = "source=$gitDirectory"
    # docker reads the value of --mount as a line of CSV, so a comma in the path would end the field
    if ($source -match '[",]')
    {
        $source = "`"$($source.Replace('"', '""'))`""
    }
    $name = "local-check-script-test-$([guid]::NewGuid().ToString('N'))"
    $arguments = @(
        'run', '--rm', '--init', '--name', $name, '--cpus', "$processors"
        '--mount', "type=bind,$source,target=/source,readonly"
        '--mount', 'type=volume,source=local-check-script-test-tools,target=/root/.cache/local-check/tools'
        '--mount', 'type=volume,source=local-check-script-test-modules,target=/root/.local/share/powershell/Modules'
        $pin.image, 'bash', '-c', $script:ContainerCommand, 'bash', $commit, ($folders -join ','), "$processors"
    )
    try
    {
        $code = Invoke-Logged $Log $docker $arguments
    }
    finally
    {
        # A stopped run would otherwise leave the container behind
        $null = Invoke-Process -FilePath $docker -ArgumentList @('rm', '--force', $name)
    }

    if ($code -eq 0)
    {
        return New-StepResult -Status PASS -Detail "in the image $($pin.version)"
    }
    $download = @(Get-Content -LiteralPath $Log | Where-Object { $_ -cmatch '^Download failed: ' }) |
        Select-Object -Last 1
    if ($code -eq $script:DownloadFailed -and $download)
    {
        return New-StepResult -Status SKIP -Detail "in the container: $download"
    }

    return New-StepResult -Status FAIL -Detail "exit code $code in the container" -FailedFile (
        Read-FailedTestFile -Log $Log)
}

Export-ModuleMember -Function Invoke-LocalCheckLinuxStep
