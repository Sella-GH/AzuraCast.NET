# Makes a contributor box: a fresh WSL distribution with a local AzuraCast, provisioned by the scripts in scripts/contributor-box/.
# docs/200-development/105-contributor-box.md describes the box.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ProcessRunner.psm1')

$script:ProvisionFolder = Join-Path $PSScriptRoot 'contributor-box'

# Without it, wsl.exe writes UTF-16
$env:WSL_UTF8 = '1'

function Invoke-WslCapture
{
    <#
    .SYNOPSIS
    Runs wsl.exe and returns the result of Invoke-Process, for output that the caller reads.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string[]]$ArgumentList
    )

    return Invoke-Process -FilePath 'wsl.exe' -ArgumentList $ArgumentList
}

function Invoke-WslStream
{
    <#
    .SYNOPSIS
    Runs wsl.exe with its output in the console as it comes, and returns the exit code.
    #>
    [OutputType([int])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string[]]$ArgumentList
    )

    & wsl.exe @ArgumentList | Out-Host
    return $LASTEXITCODE
}

function Test-LocalTcpPortInUse
{
    <#
    .SYNOPSIS
    True when a program on this machine listens on the TCP port.
    #>
    [OutputType([bool])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [int]$Port
    )

    $listeners = [System.Net.NetworkInformation.IPGlobalProperties]::GetIPGlobalProperties().GetActiveTcpListeners()
    return [bool]($listeners | Where-Object { $_.Port -eq $Port })
}

function Get-WslDistributionName
{
    <#
    .SYNOPSIS
    The names of the installed WSL distributions, none when wsl.exe lists none.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param()

    $result = Invoke-WslCapture -ArgumentList @('--list', '--quiet')
    if ($result.ExitCode -ne 0)
    {
        return @()
    }

    return @($result.Lines | ForEach-Object { $_.Trim().Trim([char]0xFEFF) } | Where-Object { $_ })
}

function Get-ContributorBoxProvisionArgument
{
    <#
    .SYNOPSIS
    The arguments of provision.sh for one stage of a box in WSL.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$FolderPath,

        [Parameter(Mandatory)]
        [ValidateSet('system', 'user')]
        [string]$Stage,

        [Parameter(Mandatory)]
        [string]$UserName,

        [Parameter(Mandatory)]
        [string]$Repository,

        [Parameter(Mandatory)]
        [int]$WebPort
    )

    return @('bash', "$FolderPath/provision.sh", '--wsl', '--stage', $Stage, '--user', $UserName, '--repository', $Repository, '--web-port', "$WebPort")
}

function Invoke-ContributorBoxStep
{
    <#
    .SYNOPSIS
    Runs wsl.exe for one step of the box and throws with the step name when it fails.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Step,

        [Parameter(Mandatory)]
        [string[]]$ArgumentList
    )

    Write-Host "==> $Step"
    $exitCode = Invoke-WslStream -ArgumentList $ArgumentList
    if ($exitCode -ne 0)
    {
        throw "$Step failed (exit code $exitCode)."
    }
}

function Get-ContributorBoxSummary
{
    <#
    .SYNOPSIS
    The lines that tell the contributor how to enter the box, where Windows reaches AzuraCast, the next step and how to remove the box.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Name,

        [Parameter(Mandatory)]
        [int]$WebPort
    )

    return @(
        "The box $Name is ready."
        "Enter it:            wsl -d $Name"
        "Run one command:     wsl -d $Name -- azn '<command>'"
        "AzuraCast in Windows: http://127.0.0.1:$WebPort/"
        "Keep it running:     wsl -d $Name -- sleep infinity   (WSL stops the box 15 seconds after its last shell)"
        'Next step:           docs/200-development/095-seed-the-server.md'
        "Remove it:           wsl --unregister $Name"
    )
}

function Install-ContributorBox
{
    <#
    .SYNOPSIS
    Installs a WSL distribution and provisions it as a contributor box.
    .DESCRIPTION
    Refuses a name that a distribution already has and a web port that a program of this machine listens on.
    Runs the system stage of provision.sh as root, terminates the distribution so that its /etc/wsl.conf applies, and runs the user stage.
    Returns the summary lines.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Name,

        [Parameter(Mandatory)]
        [string]$Distribution,

        [Parameter(Mandatory)]
        [string]$Repository,

        [Parameter(Mandatory)]
        [string]$UserName,

        [Parameter(Mandatory)]
        [int]$WebPort
    )

    if ($Name -in (Get-WslDistributionName))
    {
        throw "A WSL distribution named $Name exists. Choose another name, or remove it with: wsl --unregister $Name"
    }

    if (Test-LocalTcpPortInUse -Port $WebPort)
    {
        throw "Port $WebPort is taken on this machine. Choose another -WebPort."
    }

    Invoke-ContributorBoxStep -Step "Installing $Distribution as $Name" -ArgumentList @('--install', $Distribution, '--name', $Name, '--no-launch')

    try
    {
        $folder = ($script:ProvisionFolder -replace '\\', '/')
        $path = Invoke-WslCapture -ArgumentList @('-d', $Name, '-u', 'root', '--exec', 'wslpath', '-a', $folder)
        if ($path.ExitCode -ne 0 -or -not $path.Lines)
        {
            throw "wslpath could not convert $folder (exit code $($path.ExitCode))."
        }
        $folderPath = $path.Lines[0].Trim()

        foreach ($stage in 'system', 'user')
        {
            $provision = Get-ContributorBoxProvisionArgument -FolderPath $folderPath -Stage $stage -UserName $UserName -Repository $Repository -WebPort $WebPort
            Invoke-ContributorBoxStep -Step "Provisioning the box, stage $stage" -ArgumentList (@('-d', $Name, '-u', 'root', '--exec') + $provision)
            if ($stage -eq 'system')
            {
                Invoke-ContributorBoxStep -Step 'Restarting the box so that its wsl.conf applies' -ArgumentList @('--terminate', $Name)
            }
        }
    }
    catch
    {
        throw "$($_.Exception.Message) Remove the half-made box with: wsl --unregister $Name"
    }

    return Get-ContributorBoxSummary -Name $Name -WebPort $WebPort
}

Export-ModuleMember -Function Install-ContributorBox, Get-ContributorBoxProvisionArgument, Get-ContributorBoxSummary, Get-WslDistributionName, Test-LocalTcpPortInUse
