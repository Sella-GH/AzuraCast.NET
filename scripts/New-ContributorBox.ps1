#!/usr/bin/env pwsh
#Requires -Version 7.6

<#
.SYNOPSIS
Makes a fresh Ubuntu 26.04 WSL distribution that is ready to build, test and record fixtures for this repository, with a local AzuraCast and its test data.

.DESCRIPTION
Installs the distribution, then provisions it with scripts/contributor-box/provision.sh: the tools of docs/200-development/005-setup.md except the GitHub CLI, PowerShell, ffmpeg, Docker Engine, .NET 11 and the .NET 10 runtime, a clone of the repository, the stable AzuraCast with test data and a made-up key, and the user secrets and environment variables of the recorder.
All WSL distributions share one network, so Docker and the shells of the box run in a network namespace of their own, and only the AzuraCast web port is forwarded to 127.0.0.1 of Windows.
The box ends ready for docs/200-development/095-seed-the-server.md, and it takes about 15 minutes.
No output holds the key.
It stays in the home folder of the box user.
Remove the box with wsl --unregister and its name.
With -WhatIf it names the box and installs nothing.

.PARAMETER Name
The name of the new WSL distribution.
The script refuses a name that a distribution already has.

.PARAMETER Distribution
The distribution that wsl.exe --install installs.

.PARAMETER Repository
The repository to clone, which can be a fork: a URL that the box can clone without a sign-in, or the path of a clone on Windows as the box sees it, such as /mnt/s/src/Sella-GH/AzuraCast.NET.

.PARAMETER UserName
The user of the box, with passwordless sudo: a name of at most 32 lower-case letters, digits, _ and - that starts with a letter or _ and is not root.

.PARAMETER WebPort
The port on 127.0.0.1 of Windows that reaches the AzuraCast web interface and API of the box.

.EXAMPLE
pwsh scripts/New-ContributorBox.ps1 -Name my-box -WebPort 18090
#>
[CmdletBinding(PositionalBinding = $false, SupportsShouldProcess)]
param(
    [ValidatePattern('^[A-Za-z0-9][A-Za-z0-9._-]{0,63}\z')]
    [string]$Name = 'azuracast-net',

    [ValidatePattern('^[A-Za-z0-9][A-Za-z0-9._-]*\z')]
    [string]$Distribution = 'Ubuntu-26.04',

    [ValidatePattern('^[A-Za-z0-9 ._~:/@%+=-]+\z')]
    [string]$Repository = 'https://github.com/Sella-GH/AzuraCast.NET.git',

    [ValidatePattern('^(?!root\z)[a-z_][a-z0-9_-]{0,31}\z', Options = 'None')]
    [string]$UserName = 'contrib',

    [ValidateRange(1024, 65535)]
    [int]$WebPort = 18080
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

if (-not $IsWindows)
{
    [Console]::Error.WriteLine('This script makes a WSL distribution and runs on Windows only. On an Ubuntu 26.04 machine, run scripts/contributor-box/provision.sh as root.')
    exit 2
}

if (-not $PSCmdlet.ShouldProcess("WSL distribution $Name", "Install $Distribution"))
{
    return
}

Import-Module (Join-Path $PSScriptRoot 'ContributorBox.psm1') -Force

$box = @{ Name = $Name; Distribution = $Distribution; Repository = $Repository; UserName = $UserName; WebPort = $WebPort }
Install-ContributorBox @box | ForEach-Object { Write-Host $_ }
