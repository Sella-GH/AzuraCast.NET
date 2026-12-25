#!/usr/bin/env pwsh
#Requires -Version 7.6

<#
.SYNOPSIS
Captures the bodies that a local AzuraCast posts to a webhook, one raw file for each trigger and for the test button.

.DESCRIPTION
Run it against the AzuraCast of docs/200-development/055-record-fixtures.md after the history script, once the listeners of the history have left, because the bodies show the number of listeners.
It starts a receiver in the container, adds a webhook to the station that has one trigger at a time, causes song changes, a listener, the station going offline and online and a DJ session with a title, presses the test button and saves the body of each call.
It turns the administrator setting filter_local_user_urls off for the run and gives it its earlier value back at the end, and it deletes the webhook and the receiver.
The base URL and the API key come from the environment variables AzuraCast__BaseUrl and AzuraCast__ApiKey, like the recorder, and no message of the script holds them.
The recorder anonymises the files: dotnet run --project tests/AzuraCast.NET.Recorder -c Release -- --payloads <OutputDirectory>.
With -WhatIf it names the container and changes nothing.

.PARAMETER OutputDirectory
The folder for the raw bodies, outside the repository because they hold the real host.

.PARAMETER Container
The name of the Docker container of AzuraCast.

.EXAMPLE
pwsh scripts/Save-AzuraCastWebhookPayloads.ps1 -OutputDirectory ../webhook-payloads
#>
[CmdletBinding(PositionalBinding = $false, SupportsShouldProcess)]
param(
    [Parameter(Mandatory, Position = 0)]
    [string]$OutputDirectory,

    [string]$Container = 'azuracast'
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'AzuraCastWebhooks.psm1') -Force

$baseUrl = $env:AzuraCast__BaseUrl
$apiKey = $env:AzuraCast__ApiKey
if (-not $baseUrl -or -not $apiKey)
{
    [Console]::Error.WriteLine('Set the environment variables AzuraCast__BaseUrl and AzuraCast__ApiKey.')
    exit 2
}

if (-not $PSCmdlet.ShouldProcess("AzuraCast in the container $Container", 'Capture the webhook bodies'))
{
    return
}

Invoke-AzuraCastWebhookCapture -BaseUrl $baseUrl -ApiKey $apiKey -OutputDirectory $OutputDirectory -Container $Container
