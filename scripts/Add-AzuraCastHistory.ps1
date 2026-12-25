#!/usr/bin/env pwsh
#Requires -Version 7.6

<#
.SYNOPSIS
Adds the history that the seed list cannot create to a local AzuraCast: a DJ that streams, listeners that stay connected and the tasks that build the reports.

.DESCRIPTION
Run it after the seed list and before the recording, against the AzuraCast of docs/200-development/055-record-fixtures.md that runs in a local Docker container.
It lets the webhook of the seed send one message to a receiver in the container, so that its answer holds last_message_sent.
It gives the DJ account probe_dj of the station a new random password that only this run knows, deletes its broadcasts of an earlier run, switches the recording of streams on, streams twelve DJ sessions and gives the setting its earlier value back, also when the run fails or is stopped with Ctrl+C.
The station restarts before and after the sessions, which ends every listener that is still connected.
It then waits until the web server serves the HLS playlist, starts listeners with four user agents on the mount (each also as a visit of 20, 45 or 60 seconds) and one on the HLS stream, waits, checks that the station counts an HLS listener and runs the synchronised tasks and the analytics task.
The default of 90 minutes gives the history about 1800 songs, and with the DJ sessions before them (about 8 minutes) the run takes about 100 minutes, and the listeners stay for 30 more minutes.
The base URL and the API key come from the environment variables AzuraCast__BaseUrl and AzuraCast__ApiKey, like the recorder, and no output holds them.
The script streams a tone without titles, and the webhook capture sends the title that it needs itself.
With -WhatIf it names the container and changes nothing.

.PARAMETER Container
The name of the Docker container of AzuraCast.

.PARAMETER Minutes
How long the history grows between the start of the listeners and the tasks, so that the automatic playlist plays many songs (about 20 a minute) and the listeners connect for a while.

.PARAMETER KeepMinutes
How long the listeners stay connected after the run, so that the recorder finds them.

.EXAMPLE
pwsh scripts/Add-AzuraCastHistory.ps1 -Minutes 15
#>
[CmdletBinding(PositionalBinding = $false, SupportsShouldProcess)]
param(
    [string]$Container = 'azuracast',

    [ValidateRange(1, 240)]
    [int]$Minutes = 90,

    [ValidateRange(0, 240)]
    [int]$KeepMinutes = 30
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'AzuraCastHistory.psm1') -Force
Import-Module (Join-Path $PSScriptRoot 'AzuraCastWebhooks.psm1') -Force

$baseUrl = $env:AzuraCast__BaseUrl
$apiKey = $env:AzuraCast__ApiKey
if (-not $baseUrl -or -not $apiKey)
{
    [Console]::Error.WriteLine('Set the environment variables AzuraCast__BaseUrl and AzuraCast__ApiKey.')
    exit 2
}

if (-not $PSCmdlet.ShouldProcess("AzuraCast in the container $Container", 'Replace the DJ broadcasts and add listeners'))
{
    return
}

$target = @{ BaseUrl = $baseUrl; ApiKey = $apiKey; Container = $Container }
Send-AzuraCastSeedWebhook @target
Invoke-AzuraCastHistory @target -Minutes $Minutes -KeepMinutes $KeepMinutes
