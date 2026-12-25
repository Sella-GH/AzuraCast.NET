# The webhooks of a local AzuraCast: the message of the seed webhook, and the capture of the bodies that a webhook posts, for which a receiver in the container logs each call.
# docs/200-development/085-record-webhook-payloads.md describes the capture, whose raw bodies the recorder anonymises, and docs/200-development/095-seed-the-server.md the seed.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ProcessRunner.psm1')
Import-Module (Join-Path $PSScriptRoot 'AzuraCastStation.psm1')

$script:ReceiverFolder = '/tmp/hookrx'
$script:ReceiverPort = 9000
$script:WebhookName = 'webhook-capture'
$script:SeedWebhookHost = 'azuracast.example'

# The receiver appends one JSON line per call: the body is kept as the text that AzuraCast sent
$script:ReceiverScript = @'
<?php
$entry = ["time" => gmdate("c"), "method" => $_SERVER["REQUEST_METHOD"], "uri" => $_SERVER["REQUEST_URI"], "body" => file_get_contents("php://input")];
file_put_contents(__DIR__ . "/hooks.log", json_encode($entry, JSON_UNESCAPED_SLASHES) . "\n", FILE_APPEND);
http_response_code(200);
echo "ok";
'@

function Get-AzuraCastWebhookReceiverScript
{
    <#
    .SYNOPSIS
    The PHP script of the receiver that logs every call to hooks.log, one JSON line per call.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param()

    return $script:ReceiverScript
}

function ConvertFrom-AzuraCastWebhookLog
{
    <#
    .SYNOPSIS
    The calls of the receiver log, one object for each line, and nothing for a blank or a broken line.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with time, method, uri and body.
    #>
    [OutputType([pscustomobject[]])]
    [CmdletBinding()]
    param(
        [AllowEmptyCollection()]
        [AllowEmptyString()]
        [string[]]$Lines = @()
    )

    foreach ($text in $Lines)
    {
        if ([string]::IsNullOrWhiteSpace($text))
        {
            continue
        }

        try
        {
            $text | ConvertFrom-Json -ErrorAction Stop
        }
        catch [System.ArgumentException]
        {
            continue
        }
    }
}

function Get-AzuraCastWebhookCall
{
    <#
    .SYNOPSIS
    The calls that the receiver in the container has logged so far.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Container
    )

    $result = Invoke-Process -FilePath 'docker' -ArgumentList @('exec', $Container, 'sh', '-c', "cat $script:ReceiverFolder/hooks.log 2>/dev/null; true")
    $result | Assert-AzuraCastExitCode -Activity 'read the log of the webhook receiver'
    return @(ConvertFrom-AzuraCastWebhookLog -Lines $result.Lines)
}

function Wait-AzuraCastWebhookCall
{
    <#
    .SYNOPSIS
    Waits until the receiver has logged a call and returns the first one, or the first one whose body holds the text.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with time, method, uri and body.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Container,

        [Parameter(Mandatory)]
        [string]$Name,

        [int]$TimeoutSeconds = 90,

        [string]$Contains = ''
    )

    $deadline = [System.TimeProvider]::System.GetUtcNow().AddSeconds($TimeoutSeconds)
    do
    {
        $received = @(Get-AzuraCastWebhookCall -Container $Container)
        $calls = @($received | Where-Object { $_.body -match [regex]::Escape($Contains) })
        if ($calls.Count -gt 0)
        {
            return $calls[0]
        }

        Start-Sleep -Seconds 2
    }
    while ([System.TimeProvider]::System.GetUtcNow() -lt $deadline)

    throw "No webhook call arrived for $Name within $TimeoutSeconds seconds."
}

function Start-AzuraCastWebhookReceiver
{
    <#
    .SYNOPSIS
    Starts the receiver in the container, on the loopback address, and empties its log.
    #>
    [CmdletBinding(SupportsShouldProcess)]
    param(
        [Parameter(Mandatory)]
        [string]$Container
    )

    if (-not $PSCmdlet.ShouldProcess($Container, 'Start the webhook receiver'))
    {
        return
    }

    $file = Join-Path ([System.IO.Path]::GetTempPath()) "hookrx-$([guid]::NewGuid().ToString('N')).php"
    try
    {
        $encoding = [System.Text.UTF8Encoding]::new($false)
        [System.IO.File]::WriteAllText($file, (Get-AzuraCastWebhookReceiverScript), $encoding)
        $folder = @('exec', '-u', 'azuracast', $Container, 'mkdir', '-p', $script:ReceiverFolder)
        Invoke-Process -FilePath 'docker' -ArgumentList $folder |
            Assert-AzuraCastExitCode -Activity 'create the folder of the webhook receiver'
        Invoke-Process -FilePath 'docker' -ArgumentList @('cp', $file, "${Container}:$script:ReceiverFolder/index.php") |
            Assert-AzuraCastExitCode -Activity 'copy the webhook receiver into the container'
    }
    finally
    {
        Remove-Item -LiteralPath $file -Force -ErrorAction Continue
    }

    $address = "127.0.0.1:$script:ReceiverPort"
    $probe = Invoke-Process -FilePath 'docker' -ArgumentList @('exec', $Container, 'curl', '-s', '-o', '/dev/null', "http://$address/")
    if ($probe.ExitCode -ne 0)
    {
        $start = @('exec', '--detach', '-u', 'azuracast', $Container,
            'php', '-S', $address, '-t', $script:ReceiverFolder)
        Invoke-Process -FilePath 'docker' -ArgumentList $start |
            Assert-AzuraCastExitCode -Activity 'start the webhook receiver'
        Start-Sleep -Seconds 2
    }

    Clear-AzuraCastWebhookLog -Container $Container
}

function Clear-AzuraCastWebhookLog
{
    <#
    .SYNOPSIS
    Empties the log of the receiver.
    #>
    [CmdletBinding(SupportsShouldProcess)]
    param(
        [Parameter(Mandatory)]
        [string]$Container
    )

    if ($PSCmdlet.ShouldProcess($Container, 'Empty the log of the webhook receiver'))
    {
        Invoke-Process -FilePath 'docker' -ArgumentList @('exec', $Container, 'rm', '-f', "$script:ReceiverFolder/hooks.log") |
            Assert-AzuraCastExitCode -Activity 'empty the log of the webhook receiver'
    }
}

function Stop-AzuraCastWebhookReceiver
{
    <#
    .SYNOPSIS
    Stops the receiver and removes its folder from the container.
    #>
    [CmdletBinding(SupportsShouldProcess)]
    param(
        [Parameter(Mandatory)]
        [string]$Container
    )

    if ($PSCmdlet.ShouldProcess($Container, 'Stop the webhook receiver'))
    {
        Invoke-Process -FilePath 'docker' -ArgumentList @('exec', $Container, 'pkill', '-f', "php -S 127.0.0.1:$script:ReceiverPort") |
            # pkill answers 1 when no process matches, such as after a start that failed
            Assert-AzuraCastExitCode -Activity 'stop the webhook receiver' -AllowedExitCode 0, 1
        Invoke-Process -FilePath 'docker' -ArgumentList @('exec', $Container, 'rm', '-rf', $script:ReceiverFolder) |
            Assert-AzuraCastExitCode -Activity 'remove the folder of the webhook receiver'
    }
}

function Set-AzuraCastWebhookTrigger
{
    <#
    .SYNOPSIS
    Gives the capture webhook one trigger, and empties the log so that the next call is the one that this trigger causes.
    #>
    [CmdletBinding(SupportsShouldProcess)]
    param(
        [Parameter(Mandatory)]
        [uri]$BaseUrl,

        [Parameter(Mandatory)]
        [string]$ApiKey,

        [Parameter(Mandatory)]
        [string]$Container,

        [Parameter(Mandatory)]
        [int]$StationId,

        [Parameter(Mandatory)]
        [int]$WebhookId,

        [Parameter(Mandatory)]
        [string]$Trigger
    )

    if (-not $PSCmdlet.ShouldProcess("webhook $WebhookId", "Set the trigger $Trigger"))
    {
        return
    }

    $server = @{ BaseUrl = $BaseUrl; ApiKey = $ApiKey }
    $change = @{ triggers = @($Trigger) }
    $null = Invoke-AzuraCastApi @server -Method Put -Path "api/station/$StationId/webhook/$WebhookId" -Payload $change
    Clear-AzuraCastWebhookLog -Container $Container
}

function Invoke-AzuraCastWebhookCapture
{
    <#
    .SYNOPSIS
    Causes every trigger of the webhook on a quiet station and saves the body of each call as a raw file in the output folder.
    .DESCRIPTION
    The administrator setting filter_local_user_urls is turned off for the run, because AzuraCast refuses a webhook URL on the loopback address while it is on, and gets its earlier value back at the end.
    The webhook holds one trigger at a time, because no header and no field of a body names its trigger.
    The test button has no trigger of its own.
    The station must have no listener, because the bodies show the number of listeners.
    A DJ session of the probe_dj streamer gives the three live triggers, with a title that the run sends to the harbor of the DJ port.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [uri]$BaseUrl,

        [Parameter(Mandatory)]
        [string]$ApiKey,

        [Parameter(Mandatory)]
        [string]$OutputDirectory,

        [string]$Container = 'azuracast',

        [int]$StationId = 1,

        [int]$DjSeconds = 75,

        [int]$TimeoutSeconds = 90
    )

    $server = @{ BaseUrl = $BaseUrl; ApiKey = $ApiKey }
    $nowPlaying = Invoke-AzuraCastApi @server -Method Get -Path "api/nowplaying/$StationId"
    if ($nowPlaying.listeners.current -gt 0)
    {
        throw "The station has $($nowPlaying.listeners.current) listeners. Wait until the listeners of the history have left."
    }

    $settings = Invoke-AzuraCastApi @server -Method Get -Path 'api/admin/settings'
    $filter = [bool]$settings.filter_local_user_urls
    $webhookId = 0
    $stopped = $false
    # .NET resolves a relative path against the folder of the process
    $OutputDirectory = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDirectory)
    $null = New-Item -ItemType Directory -Path $OutputDirectory -Force
    $dj = New-AzuraCastCredential -Username 'probe_dj'
    $streamUrl = 'http://127.0.0.1:8000/radio.mp3'
    try
    {
        $unfiltered = @{ filter_local_user_urls = $false }
        $null = Invoke-AzuraCastApi @server -Method Put -Path 'api/admin/settings' -Payload $unfiltered
        Start-AzuraCastWebhookReceiver -Container $Container
        Set-AzuraCastDj @server -StationId $StationId -Credential $dj -DisplayName 'Probe DJ'

        $webhook = @{
            name = $script:WebhookName
            type = 'generic'
            is_enabled = $true
            triggers = @('song_changed')
            config = @{ webhook_url = "http://127.0.0.1:$script:ReceiverPort/hook"; timeout = '5' }
        }
        $created = Invoke-AzuraCastApi @server -Method Post -Path "api/station/$StationId/webhooks" -Payload $webhook
        $webhookId = [int]$created.id
        $wait = @{ Container = $Container; TimeoutSeconds = $TimeoutSeconds }
        $save = {
            param([string]$name, [string]$contains = '')
            $call = Wait-AzuraCastWebhookCall -Name $name -Contains $contains @wait
            $file = Join-Path $OutputDirectory "$name.json"
            [System.IO.File]::WriteAllText($file, $call.body, [System.Text.UTF8Encoding]::new($false))
        }
        $hook = @{ Container = $Container; StationId = $StationId; WebhookId = $webhookId }
        $trigger = { param([string]$value) Set-AzuraCastWebhookTrigger @server @hook -Trigger $value }
        $docker = {
            param([string]$activity, [string[]]$argument)
            Invoke-Process -FilePath 'docker' -ArgumentList $argument | Assert-AzuraCastExitCode -Activity $activity
        }

        & $trigger 'song_changed'
        & $save 'song-changed'

        & $trigger 'listener_gained'
        $listener = Get-AzuraCastListenerCommand -Url $streamUrl -UserAgent 'curl/8.23.0' -Seconds 50
        & $docker 'start a listener' @('exec', '--detach', $Container, 'sh', '-c', $listener)
        & $save 'listener-gained'

        & $trigger 'listener_lost'
        & $save 'listener-lost'

        & $trigger 'station_offline'
        # Set before the call, because a call that fails or times out can have stopped the backend
        $stopped = $true
        $null = Invoke-AzuraCastApi @server -Method Post -Path "api/station/$StationId/backend/stop"
        & $save 'station-offline'

        & $trigger 'station_online'
        $null = Invoke-AzuraCastApi @server -Method Post -Path "api/station/$StationId/backend/start"
        $stopped = $false
        & $save 'station-online'

        & $trigger 'live_connect'
        $session = Get-AzuraCastDjCommand -Credential $dj -Seconds $DjSeconds
        & $docker 'start the DJ session' @('exec', '--detach', $Container, 'sh', '-c', $session)
        & $save 'live-connect'

        & $trigger 'song_changed_live'
        Send-AzuraCastDjTitle -Container $Container -Credential $dj -Artist 'Probe DJ' -Title 'First Live Song'
        & $save 'song-changed-live' 'First Live Song'

        & $trigger 'live_disconnect'
        & $save 'live-disconnect'

        # The test button ignores the trigger, and no DJ connects again, so that the only call is its own
        & $trigger 'live_connect'
        $null = Invoke-AzuraCastApi @server -Method Put -Path "api/station/$StationId/webhook/$webhookId/test"
        & $save 'test-button'
    }
    finally
    {
        try
        {
            if ($stopped)
            {
                $null = Invoke-AzuraCastApi @server -Method Post -Path "api/station/$StationId/backend/start"
            }
        }
        finally
        {
            try
            {
                if ($webhookId -gt 0)
                {
                    $null = Invoke-AzuraCastApi @server -Method Delete -Path "api/station/$StationId/webhook/$webhookId"
                }
            }
            finally
            {
                try
                {
                    $earlier = @{ filter_local_user_urls = $filter }
                    $null = Invoke-AzuraCastApi @server -Method Put -Path 'api/admin/settings' -Payload $earlier
                }
                finally
                {
                    Stop-AzuraCastWebhookReceiver -Container $Container
                }
            }
        }
    }
}

function Set-AzuraCastHostEntry
{
    <#
    .SYNOPSIS
    Adds or removes the line of /etc/hosts that points a name at the loopback address inside the container.
    #>
    [CmdletBinding(SupportsShouldProcess)]
    param(
        [Parameter(Mandatory)]
        [string]$Container,

        [Parameter(Mandatory)]
        [string]$HostName,

        [switch]$Remove
    )

    if (-not $PSCmdlet.ShouldProcess($Container, "Change the host entry $HostName"))
    {
        return
    }

    # The file is a mount that a rename cannot replace, so the script rewrites its content in place
    $command = if ($Remove)
    {
        "grep -v ' $HostName`$' /etc/hosts > /tmp/hosts.new; cat /tmp/hosts.new > /etc/hosts; rm -f /tmp/hosts.new"
    }
    else
    {
        "grep -q ' $HostName`$' /etc/hosts || echo '127.0.0.1 $HostName' >> /etc/hosts"
    }

    Invoke-Process -FilePath 'docker' -ArgumentList @('exec', $Container, 'sh', '-c', $command) |
        Assert-AzuraCastExitCode -Activity 'change the host entry'
}

function Send-AzuraCastSeedWebhook
{
    <#
    .SYNOPSIS
    Lets the webhook of the seed send one message, so that its answer holds the time of the last message.
    .DESCRIPTION
    The seed webhook points at a name that no server resolves, and AzuraCast stores last_message_sent only after a send that succeeded.
    The test button does not store it.
    The run lets the name point at a receiver in the container and turns filter_local_user_urls off, because AzuraCast refuses a loopback address while it is on.
    It stops the backend of the station for the trigger station_offline, waits for the call, starts the backend and waits until the webhook shows last_message_sent.
    The setting, the host entry and the receiver are restored at the end, also when the message does not arrive.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [uri]$BaseUrl,

        [Parameter(Mandatory)]
        [string]$ApiKey,

        [string]$Container = 'azuracast',

        [int]$StationId = 1,

        [int]$TimeoutSeconds = 90
    )

    $server = @{ BaseUrl = $BaseUrl; ApiKey = $ApiKey }
    $webhooks = @(Invoke-AzuraCastApi @server -Method Get -Path "api/station/$StationId/webhooks")
    $webhook = $webhooks |
        Where-Object { $_.config.webhook_url -match [regex]::Escape($script:SeedWebhookHost) } |
        Select-Object -First 1
    if ($null -eq $webhook)
    {
        throw "Station $StationId has no webhook that points at $script:SeedWebhookHost. Run the seed list first."
    }

    # The now-playing process sends station_offline, and it reaches a station of a new install only seconds after the load of the test data
    try
    {
        $null = Invoke-AzuraCastApi @server -Method Get -Path "api/nowplaying/$StationId"
    }
    catch [Microsoft.PowerShell.Commands.HttpResponseException]
    {
        throw "Now playing of station $StationId answers $([int]$_.Exception.Response.StatusCode), so the station sends no message to the webhook. Wait until now playing answers and run the script again."
    }

    $settings = Invoke-AzuraCastApi @server -Method Get -Path 'api/admin/settings'
    $filter = [bool]$settings.filter_local_user_urls
    $stopped = $false
    try
    {
        $unfiltered = @{ filter_local_user_urls = $false }
        $null = Invoke-AzuraCastApi @server -Method Put -Path 'api/admin/settings' -Payload $unfiltered
        Set-AzuraCastHostEntry -Container $Container -HostName $script:SeedWebhookHost
        Start-AzuraCastWebhookReceiver -Container $Container

        # Set before the call, because a call that fails or times out can have stopped the backend
        $stopped = $true
        $null = Invoke-AzuraCastApi @server -Method Post -Path "api/station/$StationId/backend/stop"
        $null = Wait-AzuraCastWebhookCall -Container $Container -Name 'the seed webhook' -TimeoutSeconds $TimeoutSeconds
        $null = Invoke-AzuraCastApi @server -Method Post -Path "api/station/$StationId/backend/start"
        $stopped = $false

        $deadline = [System.TimeProvider]::System.GetUtcNow().AddSeconds($TimeoutSeconds)
        do
        {
            $current = Invoke-AzuraCastApi @server -Method Get -Path "api/station/$StationId/webhook/$($webhook.id)"
            if ($null -ne $current.metadata -and $null -ne $current.metadata.last_message_sent)
            {
                return
            }

            Start-Sleep -Seconds 2
        }
        while ([System.TimeProvider]::System.GetUtcNow() -lt $deadline)

        throw "The seed webhook shows no last_message_sent after $TimeoutSeconds seconds."
    }
    finally
    {
        try
        {
            if ($stopped)
            {
                $null = Invoke-AzuraCastApi @server -Method Post -Path "api/station/$StationId/backend/start"
            }
        }
        finally
        {
            try
            {
                $earlier = @{ filter_local_user_urls = $filter }
                $null = Invoke-AzuraCastApi @server -Method Put -Path 'api/admin/settings' -Payload $earlier
            }
            finally
            {
                try
                {
                    Set-AzuraCastHostEntry -Container $Container -HostName $script:SeedWebhookHost -Remove
                }
                finally
                {
                    Stop-AzuraCastWebhookReceiver -Container $Container
                }
            }
        }
    }
}

function Send-AzuraCastDjTitle
{
    <#
    .SYNOPSIS
    Sends the title of the song that a DJ plays to the harbor of the DJ port, like a streaming program does.
    #>
    [CmdletBinding(SupportsShouldProcess)]
    param(
        [Parameter(Mandatory)]
        [string]$Container,

        [Parameter(Mandatory)]
        [pscredential]$Credential,

        [Parameter(Mandatory)]
        [string]$Artist,

        [Parameter(Mandatory)]
        [string]$Title,

        [int]$Port = 8005
    )

    if (-not $PSCmdlet.ShouldProcess($Container, "Send the title $Title"))
    {
        return
    }

    $artistText = [uri]::EscapeDataString($Artist)
    $titleText = [uri]::EscapeDataString($Title)
    $login = "$($Credential.UserName):$($Credential.GetNetworkCredential().Password)"
    # The harbor takes the update only after the stream has started and answers nothing useful, so the run waits a moment first
    Start-Sleep -Seconds 5
    $update = "http://127.0.0.1:$Port/admin/metadata?mount=/&mode=updinfo&artist=$artistText&title=$titleText"
    Invoke-Process -FilePath 'docker' -ArgumentList @('exec', $Container, 'curl', '-s', '-u', $login, $update) |
        Assert-AzuraCastExitCode -Activity 'send the title of the DJ'
}

Export-ModuleMember -Function Get-AzuraCastWebhookReceiverScript, ConvertFrom-AzuraCastWebhookLog,
Get-AzuraCastWebhookCall, Wait-AzuraCastWebhookCall, Start-AzuraCastWebhookReceiver, Clear-AzuraCastWebhookLog,
Stop-AzuraCastWebhookReceiver, Set-AzuraCastWebhookTrigger, Set-AzuraCastHostEntry, Send-AzuraCastSeedWebhook,
Send-AzuraCastDjTitle, Invoke-AzuraCastWebhookCapture
