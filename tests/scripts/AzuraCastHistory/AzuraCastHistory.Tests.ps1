#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'AzuraCastHistory'
}

Describe 'Get-AzuraCastHlsListenerCommand' {
    BeforeAll {
        $script:Hls = Get-AzuraCastHlsListenerCommand -Url 'http://127.0.0.1/hls/station/aac_lofi.m3u8' -UserAgent 'Test Agent/1.0' -Seconds 120
    }

    It 'follows the playlist for the seconds' {
        $script:Hls | Should -BeLike '*+ 120*'
        $script:Hls | Should -BeLike "*curl -s -A 'Test Agent/1.0' 'http://127.0.0.1/hls/station/aac_lofi.m3u8'*"
    }

    It 'reads each segment from the folder of the playlist' {
        $script:Hls | Should -BeLike "*'http://127.0.0.1/hls/station/'`$s*"
    }
}

Describe 'Clear-AzuraCastDjBroadcast' {
    It 'deletes every broadcast of the account' {
        Mock -ModuleName AzuraCastHistory Invoke-AzuraCastApi {
            if ($Path -eq 'api/station/1/streamers') { return @([pscustomobject]@{ id = 4; streamer_username = 'other' }, [pscustomobject]@{ id = 7; streamer_username = 'probe_dj' }) }
            if ($Path -eq 'api/station/1/streamer/7/broadcasts') { return @([pscustomobject]@{ id = 25 }, [pscustomobject]@{ id = 3 }) }
        }
        Clear-AzuraCastDjBroadcast -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -StationId 1 -Username 'probe_dj'
        Should -Invoke -ModuleName AzuraCastHistory Invoke-AzuraCastApi -Times 1 -ParameterFilter { $Method -eq 'Delete' -and $Path -eq 'api/station/1/streamer/7/broadcast/25' }
        Should -Invoke -ModuleName AzuraCastHistory Invoke-AzuraCastApi -Times 1 -ParameterFilter { $Method -eq 'Delete' -and $Path -eq 'api/station/1/streamer/7/broadcast/3' }
        Should -Invoke -ModuleName AzuraCastHistory Invoke-AzuraCastApi -Times 2 -ParameterFilter { $Method -eq 'Delete' }
    }

    It 'deletes nothing when the station has no account of that name' {
        Mock -ModuleName AzuraCastHistory Invoke-AzuraCastApi { if ($Path -eq 'api/station/1/streamers') { return @([pscustomobject]@{ id = 4; streamer_username = 'other' }) } }
        Clear-AzuraCastDjBroadcast -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -StationId 1 -Username 'probe_dj'
        Should -Invoke -ModuleName AzuraCastHistory Invoke-AzuraCastApi -Times 1
        Should -Invoke -ModuleName AzuraCastHistory Invoke-AzuraCastApi -Times 0 -ParameterFilter { $Method -eq 'Delete' }
    }
}

Describe 'Wait-AzuraCastHlsPlaylist' {
    BeforeEach {
        Mock -ModuleName AzuraCastHistory Start-Sleep { }
    }

    It 'returns when the web server answers 200' {
        Mock -ModuleName AzuraCastHistory Invoke-Process { return [pscustomobject]@{ ExitCode = 0; Output = '200'; Error = ''; Lines = @('200') } }
        { Wait-AzuraCastHlsPlaylist -Container 'azuracast' -Url 'http://127.0.0.1/hls/s/aac_lofi.m3u8' } | Should -Not -Throw
        Should -Invoke -ModuleName AzuraCastHistory Invoke-Process -Times 1 -ParameterFilter { $ArgumentList -contains 'http://127.0.0.1/hls/s/aac_lofi.m3u8' -and $ArgumentList -contains '%{http_code}' }
    }

    It 'throws when the playlist is never served' {
        Mock -ModuleName AzuraCastHistory Invoke-Process { return [pscustomobject]@{ ExitCode = 0; Output = '404'; Error = ''; Lines = @('404') } }
        { Wait-AzuraCastHlsPlaylist -Container 'azuracast' -Url 'http://127.0.0.1/hls/s/aac_lofi.m3u8' -TimeoutSeconds 0 } | Should -Throw '*does not serve the HLS playlist*404*'
    }
}

Describe 'Wait-AzuraCastListener' {
    BeforeEach {
        Mock -ModuleName AzuraCastHistory Start-Sleep { }
    }

    It 'returns when a listener of a matching mount exists' {
        Mock -ModuleName AzuraCastHistory Invoke-AzuraCastApi { return @([pscustomobject]@{ mount_name = '/radio.mp3 (128kbps MP3)' }, [pscustomobject]@{ mount_name = 'HLS: aac_lofi' }) }
        { Wait-AzuraCastListener -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -StationId 1 -MountPattern 'HLS*' } | Should -Not -Throw
        Should -Invoke -ModuleName AzuraCastHistory Invoke-AzuraCastApi -Times 1 -ParameterFilter { $Path -eq 'api/station/1/listeners' }
    }

    It 'throws when no listener of a matching mount appears' {
        Mock -ModuleName AzuraCastHistory Invoke-AzuraCastApi { return @([pscustomobject]@{ mount_name = '/radio.mp3 (128kbps MP3)' }) }
        { Wait-AzuraCastListener -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -StationId 1 -MountPattern 'HLS*' -TimeoutSeconds 0 } | Should -Throw "*no listener of a mount like 'HLS*'*"
    }
}

Describe 'Get-AzuraCastStreamRecording' {
    It 'reads the setting of the station: <Value>' -ForEach @(@{ Value = $true }, @{ Value = $false }) {
        Mock -ModuleName AzuraCastHistory Invoke-AzuraCastApi { return [pscustomobject]@{ backend_config = [pscustomobject]@{ record_streams = $Value } } }
        Get-AzuraCastStreamRecording -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -StationId 1 | Should -Be $Value
        Should -Invoke -ModuleName AzuraCastHistory Invoke-AzuraCastApi -Times 1 -ParameterFilter { $Method -eq 'Get' -and $Path -eq 'api/station/1/profile/edit' }
    }
}

Describe 'Set-AzuraCastStreamRecording' {
    It 'writes only the setting and then restarts the station: <Value>' -ForEach @(@{ Value = $true }, @{ Value = $false }) {
        $script:Calls = [System.Collections.Generic.List[string]]::new()
        Mock -ModuleName AzuraCastHistory Invoke-AzuraCastApi { $script:Calls.Add("$Method $Path $(if ($Body) { ConvertTo-Json -InputObject $Body -Compress })".TrimEnd()) }
        Set-AzuraCastStreamRecording -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -StationId 1 -Enabled $Value
        $script:Calls | Should -Be @(
            "Put api/station/1/profile/edit {`"backend_config`":{`"record_streams`":$($Value.ToString().ToLowerInvariant())}}"
            'Post api/station/1/restart'
        )
    }
}

Describe 'Wait-AzuraCastDjPort' {
    BeforeEach {
        Mock -ModuleName AzuraCastHistory Start-Sleep { }
    }

    It 'asks again until the port answers' {
        $script:Answers = [System.Collections.Generic.Queue[int]]::new([int[]]@(7, 7, 0))
        Mock -ModuleName AzuraCastHistory Invoke-Process { return [pscustomobject]@{ ExitCode = $script:Answers.Dequeue(); Output = ''; Error = ''; Lines = @() } }
        Wait-AzuraCastDjPort -Container 'azuracast'
        Should -Invoke -ModuleName AzuraCastHistory Invoke-Process -Times 3 -Exactly -ParameterFilter { $ArgumentList -contains 'http://127.0.0.1:8005/' }
    }

    It 'throws when the port never answers' {
        Mock -ModuleName AzuraCastHistory Invoke-Process { return [pscustomobject]@{ ExitCode = 7; Output = ''; Error = ''; Lines = @() } }
        { Wait-AzuraCastDjPort -Container 'azuracast' -TimeoutSeconds 0 } | Should -Throw '*DJ port 8005 does not answer*curl 7*'
    }
}

Describe 'Wait-AzuraCastDjRecording' {
    BeforeEach {
        Mock -ModuleName AzuraCastHistory Start-Sleep { }
        Mock -ModuleName AzuraCastHistory Invoke-AzuraCastTask { }
        $script:Without = [pscustomobject]@{ id = 2; recording = $null }
        $script:With = [pscustomobject]@{ id = 1; recording = [pscustomobject]@{ path = 'probe_dj/stream_1.mp3' } }
    }

    It 'runs the synchronised tasks until every broadcast has a recording' {
        $script:Reads = 0
        Mock -ModuleName AzuraCastHistory Invoke-AzuraCastApi {
            if ($Path -eq 'api/station/1/streamers') { return @([pscustomobject]@{ id = 4; streamer_username = 'other' }, [pscustomobject]@{ id = 7; streamer_username = 'probe_dj' }) }
            $script:Reads++
            if ($script:Reads -eq 1) { return @($script:Without, $script:With) }
            return @($script:With, $script:With)
        }
        Wait-AzuraCastDjRecording -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -Container 'azuracast' -StationId 1 -Username 'probe_dj' -Count 2
        Should -Invoke -ModuleName AzuraCastHistory Invoke-AzuraCastApi -Times 2 -Exactly -ParameterFilter { $Path -eq 'api/station/1/streamer/7/broadcasts' }
        Should -Invoke -ModuleName AzuraCastHistory Invoke-AzuraCastTask -Times 2 -Exactly -ParameterFilter { $Task -eq 'azuracast:sync:run' }
    }

    It 'throws when a broadcast stays without a recording' {
        Mock -ModuleName AzuraCastHistory Invoke-AzuraCastApi {
            if ($Path -eq 'api/station/1/streamers') { return @([pscustomobject]@{ id = 7; streamer_username = 'probe_dj' }) }
            return @($script:Without, $script:With)
        }
        { Wait-AzuraCastDjRecording -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -Container 'azuracast' -StationId 1 -Username 'probe_dj' -Count 2 -TimeoutSeconds 0 } |
            Should -Throw '*probe_dj has 2 broadcasts, 1 of them with a recording, instead of 2*'
    }

    It 'throws when a session made no broadcast' {
        Mock -ModuleName AzuraCastHistory Invoke-AzuraCastApi {
            if ($Path -eq 'api/station/1/streamers') { return @([pscustomobject]@{ id = 7; streamer_username = 'probe_dj' }) }
            return @($script:With)
        }
        { Wait-AzuraCastDjRecording -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -Container 'azuracast' -StationId 1 -Username 'probe_dj' -Count 2 -TimeoutSeconds 0 } |
            Should -Throw '*probe_dj has 1 broadcasts, 1 of them with a recording, instead of 2*'
    }
}

Describe 'Invoke-AzuraCastDjBroadcast' {
    BeforeEach {
        $script:Steps = [System.Collections.Generic.List[string]]::new()
        $script:Broadcast = @{ BaseUrl = 'http://127.0.0.1/'; ApiKey = 'k'; Container = 'azuracast'; StationId = 1; SessionSeconds = @(5, 6); PauseSeconds = 0 }
        Mock -ModuleName AzuraCastHistory Start-Sleep { }
        Mock -ModuleName AzuraCastHistory Set-AzuraCastDj { $script:Steps.Add('dj') }
        Mock -ModuleName AzuraCastHistory Clear-AzuraCastDjBroadcast { $script:Steps.Add('clear') }
        Mock -ModuleName AzuraCastHistory Get-AzuraCastStreamRecording { return $false }
        Mock -ModuleName AzuraCastHistory Set-AzuraCastStreamRecording { $script:Steps.Add("recording $Enabled") }
        Mock -ModuleName AzuraCastHistory Wait-AzuraCastDjPort { $script:Steps.Add('port') }
        Mock -ModuleName AzuraCastHistory Invoke-Process { $script:Steps.Add('session') }
        Mock -ModuleName AzuraCastHistory Wait-AzuraCastDjRecording { $script:Steps.Add("collect $Count") }
    }

    It 'records the sessions, collects each recording before the next session and switches the setting off again' {
        Invoke-AzuraCastDjBroadcast @Broadcast
        $script:Steps | Should -Be @('dj', 'clear', 'recording True', 'port', 'session', 'collect 1', 'session', 'collect 2', 'recording False')
    }

    It 'gives the setting back when a session fails' {
        Mock -ModuleName AzuraCastHistory Wait-AzuraCastDjRecording { throw 'no recording' }
        { Invoke-AzuraCastDjBroadcast @Broadcast } | Should -Throw 'no recording'
        $script:Steps[-1] | Should -BeExactly 'recording False'
    }

    It 'gives the setting back when the restart after switching it on fails' {
        Mock -ModuleName AzuraCastHistory Set-AzuraCastStreamRecording { throw 'no restart' } -ParameterFilter { $Enabled }
        { Invoke-AzuraCastDjBroadcast @Broadcast } | Should -Throw 'no restart'
        $script:Steps | Should -Be @('dj', 'clear', 'recording False')
    }

    It 'leaves a setting on that was on before, and warns about it' {
        Mock -ModuleName AzuraCastHistory Get-AzuraCastStreamRecording { return $true }
        Invoke-AzuraCastDjBroadcast @Broadcast -WarningVariable warnings -WarningAction SilentlyContinue
        $script:Steps[-1] | Should -BeExactly 'recording True'
        $warnings | Should -BeLike '*already records its streams*'
    }
}

Describe 'Invoke-AzuraCastHistory' {
    BeforeEach {
        Mock -ModuleName AzuraCastHistory Wait-AzuraCastHlsPlaylist { }
        Mock -ModuleName AzuraCastHistory Wait-AzuraCastListener { }
        Mock -ModuleName AzuraCastHistory Set-AzuraCastDj { }
        Mock -ModuleName AzuraCastHistory Clear-AzuraCastDjBroadcast { }
        Mock -ModuleName AzuraCastHistory Get-AzuraCastStreamRecording { return $false }
        Mock -ModuleName AzuraCastHistory Set-AzuraCastStreamRecording { }
        Mock -ModuleName AzuraCastHistory Wait-AzuraCastDjPort { }
        Mock -ModuleName AzuraCastHistory Wait-AzuraCastDjRecording { }
        Mock -ModuleName AzuraCastHistory Start-Sleep { }
        $script:Processes = [System.Collections.Generic.List[string]]::new()
        Mock -ModuleName AzuraCastHistory Invoke-Process {
            $script:Processes.Add($ArgumentList -join ' ')
            return [pscustomobject]@{ ExitCode = 0; Output = ''; Error = ''; Lines = @() }
        }
    }

    It 'reloads the web server, starts nine listeners, streams every session and runs the two tasks last' {
        Invoke-AzuraCastHistory -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -Minutes 0 -DjSessionSeconds @(5, 6, 7)

        Should -Invoke -ModuleName AzuraCastHistory Set-AzuraCastDj -Times 1 -ParameterFilter { $Credential.UserName -eq 'probe_dj' -and $StationId -eq 1 }
        Should -Invoke -ModuleName AzuraCastHistory Clear-AzuraCastDjBroadcast -Times 1 -ParameterFilter { $Username -eq 'probe_dj' -and $StationId -eq 1 }
        Should -Invoke -ModuleName AzuraCastHistory Invoke-Process -Times 1 -ParameterFilter { $ArgumentList -contains 'nginx' }
        Should -Invoke -ModuleName AzuraCastHistory Invoke-Process -Times 9 -ParameterFilter { $ArgumentList -contains '--detach' }
        Should -Invoke -ModuleName AzuraCastHistory Invoke-Process -Times 3 -ParameterFilter { $ArgumentList[-1] -like 'timeout *' }
        Should -Invoke -ModuleName AzuraCastHistory Invoke-Process -Times 1 -ParameterFilter { $ArgumentList -contains 'azuracast:sync:run' }
        Should -Invoke -ModuleName AzuraCastHistory Invoke-Process -Times 1 -ParameterFilter { $ArgumentList -contains 'azuracast:sync:task' -and $ArgumentList -contains 'run_analytics' }
        $script:Processes[-2] | Should -BeLike '*azuracast_cli azuracast:sync:run'
        $script:Processes[-1] | Should -BeLike '*azuracast_cli azuracast:sync:task run_analytics'
    }

    It 'starts no listener before the station has its earlier setting back' {
        $script:Steps = [System.Collections.Generic.List[string]]::new()
        Mock -ModuleName AzuraCastHistory Invoke-AzuraCastDjBroadcast { $script:Steps.Add('broadcasts') }
        Mock -ModuleName AzuraCastHistory Invoke-Process { $script:Steps.Add('listener') } -ParameterFilter { $ArgumentList -contains '--detach' }

        Invoke-AzuraCastHistory -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -Minutes 0

        $script:Steps | Should -Be (@('broadcasts') + @('listener') * 9)
    }

    It 'keeps the listeners connected for the run and the extra minutes' {
        Invoke-AzuraCastHistory -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -Minutes 2 -KeepMinutes 3 -DjSessionSeconds @()

        Should -Invoke -ModuleName AzuraCastHistory Invoke-Process -Times 4 -ParameterFilter { $ArgumentList[-1] -like '*-m 300 *' }
    }

    It 'lets the visits last for different seconds' {
        Invoke-AzuraCastHistory -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -Minutes 0 -DjSessionSeconds @()

        Should -Invoke -ModuleName AzuraCastHistory Invoke-Process -Times 1 -ParameterFilter { $ArgumentList[-1] -like '*-m 20 *Visit*' }
        Should -Invoke -ModuleName AzuraCastHistory Invoke-Process -Times 1 -ParameterFilter { $ArgumentList[-1] -like '*-m 45 *Visit*' }
        Should -Invoke -ModuleName AzuraCastHistory Invoke-Process -Times 2 -ParameterFilter { $ArgumentList[-1] -like '*-m 60 *Visit*' }
    }

    It 'waits for the HLS playlist before the listeners and for an HLS listener before the tasks' {
        $script:Steps = [System.Collections.Generic.List[string]]::new()
        Mock -ModuleName AzuraCastHistory Wait-AzuraCastHlsPlaylist { $script:Steps.Add('playlist') }
        Mock -ModuleName AzuraCastHistory Wait-AzuraCastListener { $script:Steps.Add("listener of $MountPattern on station $StationId") }
        Mock -ModuleName AzuraCastHistory Invoke-Process {
            if ($ArgumentList -contains '--detach') { $script:Steps.Add('start') }
            if ($ArgumentList -contains 'azuracast_cli') { $script:Steps.Add('task') }
            return [pscustomobject]@{ ExitCode = 0; Output = ''; Error = ''; Lines = @() }
        }

        Invoke-AzuraCastHistory -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -Minutes 0 -DjSessionSeconds @()

        $script:Steps | Should -Be (@('playlist') + @('start') * 9 + @('listener of HLS* on station 1', 'task', 'task'))
    }

    It 'streams twelve sessions by default' {
        Invoke-AzuraCastHistory -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -Minutes 0

        Should -Invoke -ModuleName AzuraCastHistory Invoke-Process -Times 12 -ParameterFilter { $ArgumentList[-1] -like 'timeout *' }
    }

    It 'throws when the web server does not reload, before it starts a listener' {
        Mock -ModuleName AzuraCastHistory Invoke-Process { return [pscustomobject]@{ ExitCode = 1; Output = ''; Error = 'boom'; Lines = @('boom') } } -ParameterFilter { $ArgumentList -contains 'nginx' }

        { Invoke-AzuraCastHistory -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -Minutes 0 -DjSessionSeconds @() } | Should -Throw 'Could not reload the web server (exit code 1): boom'
        Should -Invoke -ModuleName AzuraCastHistory Invoke-Process -Times 0 -ParameterFilter { $ArgumentList -contains '--detach' }
    }

    It 'throws when a listener does not start: <Step>' -ForEach @(
        @{ Step = 'start a listener'; Command = '*-A ''curl/8.23.0'' *' }
        @{ Step = 'start a visit of a listener'; Command = '*Visit*' }
        @{ Step = 'start the HLS listener'; Command = '*hls.m3u8*' }
    ) {
        Mock -ModuleName AzuraCastHistory Invoke-Process { return [pscustomobject]@{ ExitCode = 125; Output = ''; Error = ''; Lines = @() } } -ParameterFilter { $ArgumentList[-1] -like $Command }

        { Invoke-AzuraCastHistory -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -Minutes 0 -DjSessionSeconds @() } | Should -Throw "Could not $Step (exit code 125)*"
    }

    It 'throws when a task fails' {
        Mock -ModuleName AzuraCastHistory Invoke-Process { return [pscustomobject]@{ ExitCode = 1; Output = ''; Error = 'boom'; Lines = @('boom') } } -ParameterFilter { $ArgumentList -contains 'azuracast:sync:task' }

        { Invoke-AzuraCastHistory -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -Minutes 0 -DjSessionSeconds @() } | Should -Throw '*azuracast:sync:task run_analytics failed*boom*'
    }
}
