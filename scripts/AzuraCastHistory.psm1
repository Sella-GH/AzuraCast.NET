# Adds the history to a local AzuraCast that its API cannot create: a DJ that streams, listeners that stay connected, and the tasks that turn them into reports.
# docs/200-development/095-seed-the-server.md describes the seed and these steps.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ProcessRunner.psm1')
Import-Module (Join-Path $PSScriptRoot 'AzuraCastStation.psm1')

# The user agents of the listeners: a command line tool, two browsers and a phone, which the reports tell apart
$script:BrowserAgents = @(
    'curl/8.23.0'
    'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/130.0.0.0 Safari/537.36'
    'Mozilla/5.0 (X11; Linux x86_64; rv:132.0) Gecko/20100101 Firefox/132.0'
    'Mozilla/5.0 (iPhone; CPU iPhone OS 17_5 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.5 Mobile/15E148 Safari/604.1'
)

function Get-AzuraCastHlsListenerCommand
{
    <#
    .SYNOPSIS
    The shell command of one listener that follows the playlist of an HLS stream and reads its segments for a number of seconds.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Url,

        [Parameter(Mandatory)]
        [string]$UserAgent,

        [Parameter(Mandatory)]
        [int]$Seconds
    )

    $folder = $Url.Substring(0, $Url.LastIndexOf('/'))
    return "end=`$((`$(date +%s) + $Seconds)) && while [ `$(date +%s) -lt `$end ]; do curl -s -A '$UserAgent' '$Url' > /tmp/hls.m3u8 && for s in `$(grep '\.ts' /tmp/hls.m3u8); do curl -s -o /dev/null -A '$UserAgent' '$folder/'`$s; done; sleep 3; done"
}

function Wait-AzuraCastHlsPlaylist
{
    <#
    .SYNOPSIS
    Waits until the web server of the container serves the playlist of the HLS stream, and throws when it does not in time.
    .DESCRIPTION
    A listener that reads a playlist which is not there counts for nothing, and the report of the streams then holds no row for the HLS stream.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Container,

        [Parameter(Mandatory)]
        [string]$Url,

        [int]$TimeoutSeconds = 180
    )

    $deadline = [System.TimeProvider]::System.GetUtcNow().AddSeconds($TimeoutSeconds)
    while ($true)
    {
        $probe = @('exec', $Container, 'curl', '-s', '-o', '/dev/null', '-w', '%{http_code}', $Url)
        $result = Invoke-Process -FilePath 'docker' -ArgumentList $probe
        if ($result.Output.Trim() -eq '200')
        {
            return
        }

        if ([System.TimeProvider]::System.GetUtcNow() -gt $deadline)
        {
            throw "The web server does not serve the HLS playlist after $TimeoutSeconds seconds (last status $($result.Output.Trim()))."
        }

        Start-Sleep -Seconds 3
    }
}

function Wait-AzuraCastListener
{
    <#
    .SYNOPSIS
    Waits until the station counts a listener of a mount whose name matches the pattern, and throws when none appears in time.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [uri]$BaseUrl,

        [Parameter(Mandatory)]
        [string]$ApiKey,

        [Parameter(Mandatory)]
        [int]$StationId,

        [Parameter(Mandatory)]
        [string]$MountPattern,

        [int]$TimeoutSeconds = 180
    )

    $deadline = [System.TimeProvider]::System.GetUtcNow().AddSeconds($TimeoutSeconds)
    while ($true)
    {
        $server = @{ BaseUrl = $BaseUrl; ApiKey = $ApiKey }
        $listeners = @(Invoke-AzuraCastApi @server -Method Get -Path "api/station/$StationId/listeners")
        if (@($listeners | Where-Object { $_.mount_name -like $MountPattern }).Count -gt 0)
        {
            return
        }

        if ([System.TimeProvider]::System.GetUtcNow() -gt $deadline)
        {
            throw "The station counts no listener of a mount like '$MountPattern' after $TimeoutSeconds seconds."
        }

        Start-Sleep -Seconds 5
    }
}

function Clear-AzuraCastDjBroadcast
{
    <#
    .SYNOPSIS
    Deletes every broadcast of the DJ account on the station.
    .DESCRIPTION
    The fixtures give the twelve broadcasts of one run their fixed IDs, so a run that refreshes the history first deletes the broadcasts of an earlier run.
    #>
    [CmdletBinding(SupportsShouldProcess)]
    param(
        [Parameter(Mandatory)]
        [uri]$BaseUrl,

        [Parameter(Mandatory)]
        [string]$ApiKey,

        [Parameter(Mandatory)]
        [int]$StationId,

        [Parameter(Mandatory)]
        [string]$Username
    )

    $server = @{ BaseUrl = $BaseUrl; ApiKey = $ApiKey }
    $streamers = @(Invoke-AzuraCastApi @server -Method Get -Path "api/station/$StationId/streamers")
    $streamer = $streamers | Where-Object { $_.streamer_username -eq $Username }
    if (-not $streamer)
    {
        return
    }

    $account = "api/station/$StationId/streamer/$($streamer.id)"
    foreach ($broadcast in @(Invoke-AzuraCastApi @server -Method Get -Path "$account/broadcasts"))
    {
        if ($PSCmdlet.ShouldProcess("broadcast $($broadcast.id) of $Username", 'Delete'))
        {
            $null = Invoke-AzuraCastApi @server -Method Delete -Path "$account/broadcast/$($broadcast.id)"
        }
    }
}

function Invoke-AzuraCastTask
{
    <#
    .SYNOPSIS
    Runs one command of azuracast_cli in the container and throws when it fails.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Container,

        [Parameter(Mandatory)]
        [string[]]$Task
    )

    $result = Invoke-Process -FilePath 'docker' -ArgumentList (@('exec', $Container, 'azuracast_cli') + $Task)
    if ($result.ExitCode -ne 0)
    {
        throw "The task $($Task -join ' ') failed (exit code $($result.ExitCode)): $($result.Lines -join ' | ')"
    }
}

function Get-AzuraCastStreamRecording
{
    <#
    .SYNOPSIS
    Whether the station is set to record its live streams (record_streams).
    #>
    [OutputType([bool])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [uri]$BaseUrl,

        [Parameter(Mandatory)]
        [string]$ApiKey,

        [Parameter(Mandatory)]
        [int]$StationId
    )

    $station = Invoke-AzuraCastApi -BaseUrl $BaseUrl -ApiKey $ApiKey -Method Get -Path "api/station/$StationId/profile/edit"
    return [bool]$station.backend_config.record_streams
}

function Set-AzuraCastStreamRecording
{
    <#
    .SYNOPSIS
    Sets whether the station records its live streams and restarts it, which ends every connected listener.
    .DESCRIPTION
    The setting reaches the running station only with a restart, and AzuraCast keeps every other key of backend_config.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [uri]$BaseUrl,

        [Parameter(Mandatory)]
        [string]$ApiKey,

        [Parameter(Mandatory)]
        [int]$StationId,

        [Parameter(Mandatory)]
        [bool]$Enabled
    )

    $server = @{ BaseUrl = $BaseUrl; ApiKey = $ApiKey }
    $setting = @{ backend_config = @{ record_streams = $Enabled } }
    $null = Invoke-AzuraCastApi @server -Method Put -Path "api/station/$StationId/profile/edit" -Payload $setting
    $null = Invoke-AzuraCastApi @server -Method Post -Path "api/station/$StationId/restart"
}

function Wait-AzuraCastDjPort
{
    <#
    .SYNOPSIS
    Waits until the station accepts connections on the DJ port, and throws when it does not in time.
    .DESCRIPTION
    A DJ that connects while the station still starts makes no broadcast.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Container,

        [int]$Port = 8005,

        [int]$TimeoutSeconds = 180
    )

    $deadline = [System.TimeProvider]::System.GetUtcNow().AddSeconds($TimeoutSeconds)
    while ($true)
    {
        # Any answer of the port will do, and 404 is the usual one
        $probe = @('exec', $Container, 'curl', '-s', '-o', '/dev/null', '-m', '5', "http://127.0.0.1:$Port/")
        $result = Invoke-Process -FilePath 'docker' -ArgumentList $probe
        if ($result.ExitCode -eq 0)
        {
            return
        }

        if ([System.TimeProvider]::System.GetUtcNow() -gt $deadline)
        {
            throw "The DJ port $Port does not answer after $TimeoutSeconds seconds (last exit code of curl $($result.ExitCode))."
        }

        Start-Sleep -Seconds 3
    }
}

function Wait-AzuraCastDjRecording
{
    <#
    .SYNOPSIS
    Waits until the DJ account has the given number of broadcasts and each of them has a recording, and throws when that does not happen in time.
    .DESCRIPTION
    AzuraCast gives a recording to any broadcast without one that started within a minute of it, so short sessions get the recordings of their neighbours when it collects several at once.
    A run therefore calls this after every session, and it runs the synchronised tasks, which collect the recordings, instead of waiting for their next minute.
    #>
    [CmdletBinding()]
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
        [string]$Username,

        [Parameter(Mandatory)]
        [int]$Count,

        [int]$TimeoutSeconds = 90
    )

    $server = @{ BaseUrl = $BaseUrl; ApiKey = $ApiKey }
    $streamers = @(Invoke-AzuraCastApi @server -Method Get -Path "api/station/$StationId/streamers")
    $streamer = $streamers | Where-Object { $_.streamer_username -eq $Username }
    $deadline = [System.TimeProvider]::System.GetUtcNow().AddSeconds($TimeoutSeconds)
    while ($true)
    {
        Invoke-AzuraCastTask -Container $Container -Task 'azuracast:sync:run'
        $path = "api/station/$StationId/streamer/$($streamer.id)/broadcasts"
        $broadcasts = @(Invoke-AzuraCastApi @server -Method Get -Path $path)
        $recorded = @($broadcasts | Where-Object { $null -ne $_.recording })
        if ($broadcasts.Count -eq $Count -and $recorded.Count -eq $Count)
        {
            return
        }

        if ([System.TimeProvider]::System.GetUtcNow() -gt $deadline)
        {
            throw "The DJ $Username has $($broadcasts.Count) broadcasts, $($recorded.Count) of them with a recording, instead of $Count after $TimeoutSeconds seconds."
        }

        Start-Sleep -Seconds 2
    }
}

function Invoke-AzuraCastDjBroadcast
{
    <#
    .SYNOPSIS
    Streams one DJ session after the other while the station records them, and gives the station its earlier recording setting back.
    .DESCRIPTION
    The DJ account gets a new random password that only this run knows, and its broadcasts of an earlier run are deleted.
    The earlier setting comes back with a restart also when a session fails or the run is stopped, because every other fixture shows the setting of the seed.
    #>
    [CmdletBinding()]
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
        [AllowEmptyCollection()]
        [int[]]$SessionSeconds,

        [Parameter(Mandatory)]
        [int]$PauseSeconds
    )

    $dj = New-AzuraCastCredential -Username 'probe_dj'
    Set-AzuraCastDj -BaseUrl $BaseUrl -ApiKey $ApiKey -StationId $StationId -Credential $dj -DisplayName 'Probe DJ'
    Clear-AzuraCastDjBroadcast -BaseUrl $BaseUrl -ApiKey $ApiKey -StationId $StationId -Username $dj.UserName

    $recordedBefore = Get-AzuraCastStreamRecording -BaseUrl $BaseUrl -ApiKey $ApiKey -StationId $StationId
    if ($recordedBefore)
    {
        Write-Warning "Station $StationId already records its streams, so the setting stays on after the run. The fixtures show it off, so switch record_streams off and restart the station before a recording."
    }

    try
    {
        Set-AzuraCastStreamRecording -BaseUrl $BaseUrl -ApiKey $ApiKey -StationId $StationId -Enabled $true
        Wait-AzuraCastDjPort -Container $Container

        $sessions = 0
        foreach ($seconds in $SessionSeconds)
        {
            Start-Sleep -Seconds $PauseSeconds
            $command = Get-AzuraCastDjCommand -Credential $dj -Seconds $seconds
            # The time-out of curl is the normal end of a session, so its exit code says nothing
            $null = Invoke-Process -FilePath 'docker' -ArgumentList @('exec', $Container, 'sh', '-c', $command)
            $sessions++
            $recording = @{ BaseUrl = $BaseUrl; ApiKey = $ApiKey; Container = $Container; StationId = $StationId }
            Wait-AzuraCastDjRecording @recording -Username $dj.UserName -Count $sessions
        }
    }
    finally
    {
        Set-AzuraCastStreamRecording -BaseUrl $BaseUrl -ApiKey $ApiKey -StationId $StationId -Enabled $recordedBefore
    }
}

function Invoke-AzuraCastHistory
{
    <#
    .SYNOPSIS
    Lets a DJ and listeners use a local AzuraCast for a while, then runs the tasks that turn it into history and reports.
    .DESCRIPTION
    The DJ streams first, one recorded session after the other with a pause between them, because the station restarts before and after them and a restart ends every connected listener.
    The web server then reloads its configuration so that it serves the HLS stream.
    The listeners read for Minutes plus KeepMinutes, so that they are still connected when the recorder runs afterwards, and the run waits until Minutes have passed.
    Each user agent also visits the mount for the seconds of VisitSeconds, so that the reports hold listeners of three lengths of time.
    The run throws when the web server serves no HLS playlist before the listeners start, and when the station counts no HLS listener at the end.
    At the end the synchronised tasks run once, and the analytics task builds the reports from the listeners.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [uri]$BaseUrl,

        [Parameter(Mandatory)]
        [string]$ApiKey,

        [string]$Container = 'azuracast',

        [int]$StationId = 1,

        [string]$StationShortName = 'azuratest_radio',

        [int]$Minutes = 90,

        [int]$KeepMinutes = 30,

        [int[]]$DjSessionSeconds = @(9, 25, 14, 30, 12, 18, 10, 22, 16, 11, 20, 13),

        [int[]]$VisitSeconds = @(20, 45, 60, 60),

        [int]$PauseSeconds = 12
    )

    $listenerSeconds = ($Minutes + $KeepMinutes) * 60
    $streamUrl = 'http://127.0.0.1:8000/radio.mp3'
    $hlsUrl = "http://127.0.0.1/hls/$StationShortName/aac_lofi.m3u8"

    $station = @{ BaseUrl = $BaseUrl; ApiKey = $ApiKey; Container = $Container; StationId = $StationId }
    Invoke-AzuraCastDjBroadcast @station -SessionSeconds $DjSessionSeconds -PauseSeconds $PauseSeconds

    # A web server that started before the station wrote its configuration serves no HLS files and writes no HLS log, so the listeners would not count
    Invoke-Process -FilePath 'docker' -ArgumentList @('exec', $Container, 'nginx', '-s', 'reload') |
        Assert-AzuraCastExitCode -Activity 'reload the web server'

    Wait-AzuraCastHlsPlaylist -Container $Container -Url $hlsUrl

    $started = [System.TimeProvider]::System.GetUtcNow()
    for ($index = 0; $index -lt $script:BrowserAgents.Count; $index++)
    {
        $agent = $script:BrowserAgents[$index]
        $command = Get-AzuraCastListenerCommand -Url $streamUrl -UserAgent $agent -Seconds $listenerSeconds
        Invoke-Process -FilePath 'docker' -ArgumentList @('exec', '--detach', $Container, 'sh', '-c', $command) |
            Assert-AzuraCastExitCode -Activity 'start a listener'

        # A listener that leaves after a while gives the reports a finished visit, which a listener that stays does not, and the lengths differ so that the report by listening time has several rows
        $visitLength = $VisitSeconds[$index % $VisitSeconds.Count]
        $short = Get-AzuraCastListenerCommand -Url $streamUrl -UserAgent "$agent Visit" -Seconds $visitLength
        Invoke-Process -FilePath 'docker' -ArgumentList @('exec', '--detach', $Container, 'sh', '-c', $short) |
            Assert-AzuraCastExitCode -Activity 'start a visit of a listener'
    }

    $agent = $script:BrowserAgents[1]
    $hlsCommand = Get-AzuraCastHlsListenerCommand -Url $hlsUrl -UserAgent $agent -Seconds $listenerSeconds
    Invoke-Process -FilePath 'docker' -ArgumentList @('exec', '--detach', $Container, 'sh', '-c', $hlsCommand) |
        Assert-AzuraCastExitCode -Activity 'start the HLS listener'

    $remaining = [timespan]::FromMinutes($Minutes) - ([System.TimeProvider]::System.GetUtcNow() - $started)
    if ($remaining -gt [timespan]::Zero)
    {
        Start-Sleep -Seconds ([int]$remaining.TotalSeconds)
    }

    Wait-AzuraCastListener -BaseUrl $BaseUrl -ApiKey $ApiKey -StationId $StationId -MountPattern 'HLS*'

    Invoke-AzuraCastTask -Container $Container -Task 'azuracast:sync:run'
    Invoke-AzuraCastTask -Container $Container -Task 'azuracast:sync:task', 'run_analytics'
}

Export-ModuleMember -Function Get-AzuraCastHlsListenerCommand, Wait-AzuraCastHlsPlaylist, Wait-AzuraCastListener,
Clear-AzuraCastDjBroadcast, Get-AzuraCastStreamRecording, Set-AzuraCastStreamRecording, Wait-AzuraCastDjPort,
Wait-AzuraCastDjRecording, Invoke-AzuraCastDjBroadcast, Invoke-AzuraCastHistory
