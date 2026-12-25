#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    . (Join-Path $PSScriptRoot '../AzuraCastTestHelpers.ps1')
    Import-ScriptModule 'AzuraCastWebhooks'
}

Describe 'Get-AzuraCastWebhookReceiverScript' {
    It 'appends the body of every call to the log of its own folder' {
        $text = Get-AzuraCastWebhookReceiverScript
        $text | Should-BeLikeString -CaseSensitive '*php://input*'
        $text | Should-BeLikeString -CaseSensitive '*hooks.log*FILE_APPEND*'
    }
}

Describe 'ConvertFrom-AzuraCastWebhookLog' {
    It 'reads one object for each line' {
        $lines = @('{"method":"POST","body":"{}"}', '{"method":"POST","body":"[]"}')
        $calls = @(ConvertFrom-AzuraCastWebhookLog -Lines $lines)
        $calls | Should-BeCollection -Count 2
        $calls[1].body | Should-BeString -CaseSensitive '[]'
    }

    It 'skips a blank line and a line that is no JSON' {
        $lines = @('', '   ', 'not json', '{"method":"POST"}')
        @(ConvertFrom-AzuraCastWebhookLog -Lines $lines) | Should-BeCollection -Count 1
    }

    It 'returns nothing for no line' {
        @(ConvertFrom-AzuraCastWebhookLog -Lines @()) | Should-BeCollection -Count 0
    }
}

Describe 'Wait-AzuraCastWebhookCall' {
    It 'returns the first call that has arrived' {
        Mock -ModuleName AzuraCastWebhooks Get-AzuraCastWebhookCall {
            return @([pscustomobject]@{ body = 'first' }, [pscustomobject]@{ body = 'second' })
        }
        $call = Wait-AzuraCastWebhookCall -Container 'azuracast' -Name 'song-changed'
        $call.body | Should-BeString -CaseSensitive 'first'
    }

    It 'skips a call whose body lacks the text' {
        Mock -ModuleName AzuraCastWebhooks Get-AzuraCastWebhookCall {
            return @([pscustomobject]@{ body = 'plain' }, [pscustomobject]@{ body = 'has First Live Song in it' })
        }
        $wait = @{ Container = 'azuracast'; Name = 'song-changed-live'; Contains = 'First Live Song' }
        (Wait-AzuraCastWebhookCall @wait).body | Should-BeLikeString -CaseSensitive '*First Live Song*'
    }

    It 'waits for a call that arrives later' {
        $script:Polls = 0
        Mock -ModuleName AzuraCastWebhooks Start-Sleep { }
        Mock -ModuleName AzuraCastWebhooks Get-AzuraCastWebhookCall {
            $script:Polls++
            if ($script:Polls -lt 3)
            {
                return @()
            }

            return @([pscustomobject]@{ body = 'late' })
        }

        $call = Wait-AzuraCastWebhookCall -Container 'azuracast' -Name 'song-changed'
        $call.body | Should-BeString -CaseSensitive 'late'
        Should-Invoke -ModuleName AzuraCastWebhooks Start-Sleep -Times 2 -Exactly
    }

    It 'names the payload when nothing arrives' {
        Mock -ModuleName AzuraCastWebhooks Start-Sleep { }
        Mock -ModuleName AzuraCastWebhooks Get-AzuraCastWebhookCall { return @() }
        { Wait-AzuraCastWebhookCall -Container 'azuracast' -Name 'live-connect' -TimeoutSeconds 0 } |
            Should-Throw -ExceptionMessage '*live-connect*'
    }
}

Describe 'Start-AzuraCastWebhookReceiver' {
    BeforeEach {
        Mock -ModuleName AzuraCastWebhooks Start-Sleep { }
        Mock -ModuleName AzuraCastWebhooks Invoke-Process { return [pscustomobject]@{ ExitCode = 0; Lines = @() } }
    }

    It 'starts no second receiver when one answers' {
        Start-AzuraCastWebhookReceiver -Container 'azuracast'
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-Process -Times 0 -Exactly -ParameterFilter {
            $ArgumentList -contains 'php'
        }
    }

    It 'starts a receiver when none answers' {
        Mock -ModuleName AzuraCastWebhooks Invoke-Process {
            return [pscustomobject]@{ ExitCode = 7; Lines = @() }
        } -ParameterFilter { $ArgumentList -contains 'curl' }
        Start-AzuraCastWebhookReceiver -Container 'azuracast'
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-Process -Times 1 -Exactly -ParameterFilter {
            $ArgumentList -contains 'php'
        }
    }

    It 'throws when it cannot <Step>' -ForEach @(
        @{ Step = 'create the folder of the webhook receiver'; Program = 'mkdir' }
        @{ Step = 'copy the webhook receiver into the container'; Program = 'cp' }
        @{ Step = 'empty the log of the webhook receiver'; Program = 'rm' }
    ) {
        Mock -ModuleName AzuraCastWebhooks Invoke-Process {
            return [pscustomobject]@{ ExitCode = 1; Lines = @() }
        } -ParameterFilter { $ArgumentList -contains $Program }
        { Start-AzuraCastWebhookReceiver -Container 'azuracast' } |
            Should-Throw -ExceptionMessage "Could not $Step (exit code 1)*"
    }
}

Describe 'Stop-AzuraCastWebhookReceiver' {
    BeforeEach {
        Mock -ModuleName AzuraCastWebhooks Invoke-Process { return [pscustomobject]@{ ExitCode = 0; Lines = @() } }
    }

    It 'removes the folder also when no receiver runs' {
        Mock -ModuleName AzuraCastWebhooks Invoke-Process {
            return [pscustomobject]@{ ExitCode = 1; Lines = @() }
        } -ParameterFilter { $ArgumentList -contains 'pkill' }
        Stop-AzuraCastWebhookReceiver -Container 'azuracast'
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-Process -Times 1 -Exactly -ParameterFilter {
            $ArgumentList -contains '-rf'
        }
    }

    It 'throws when pkill fails for another reason' {
        Mock -ModuleName AzuraCastWebhooks Invoke-Process {
            return [pscustomobject]@{ ExitCode = 2; Lines = @() }
        } -ParameterFilter { $ArgumentList -contains 'pkill' }
        { Stop-AzuraCastWebhookReceiver -Container 'azuracast' } |
            Should-Throw -ExceptionMessage 'Could not stop the webhook receiver (exit code 2)*'
    }
}

Describe 'Set-AzuraCastWebhookTrigger' {
    It 'gives the webhook only the trigger and empties the log' {
        Mock -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi { }
        Mock -ModuleName AzuraCastWebhooks Clear-AzuraCastWebhookLog { }
        $hook = @{ Container = 'azuracast'; StationId = 1; WebhookId = 4 }
        Set-AzuraCastWebhookTrigger -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' @hook -Trigger 'listener_lost'
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Put' -and $Path -eq 'api/station/1/webhook/4' -and
            $Payload.triggers.Count -eq 1 -and $Payload.triggers[0] -eq 'listener_lost'
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Clear-AzuraCastWebhookLog -Times 1 -Exactly
    }
}

Describe 'Set-AzuraCastHostEntry' {
    It 'adds the name once' {
        Mock -ModuleName AzuraCastWebhooks Invoke-Process { return [pscustomobject]@{ ExitCode = 0; Lines = @() } }
        Set-AzuraCastHostEntry -Container 'azuracast' -HostName 'azuracast.example'
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-Process -Times 1 -Exactly -ParameterFilter {
            $ArgumentList[-1] -like "grep -q*|| echo '127.0.0.1 azuracast.example' >> /etc/hosts"
        }
    }

    It 'removes the name by rewriting the file in place' {
        Mock -ModuleName AzuraCastWebhooks Invoke-Process { return [pscustomobject]@{ ExitCode = 0; Lines = @() } }
        Set-AzuraCastHostEntry -Container 'azuracast' -HostName 'azuracast.example' -Remove
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-Process -Times 1 -Exactly -ParameterFilter {
            $ArgumentList[-1] -like 'grep -v*cat /tmp/hosts.new > /etc/hosts*'
        }
    }
}

Describe 'Send-AzuraCastSeedWebhook' {
    BeforeEach {
        $script:Sent = $true
        $script:Steps = [System.Collections.Generic.List[string]]::new()
        Mock -ModuleName AzuraCastWebhooks Start-Sleep { }
        Mock -ModuleName AzuraCastWebhooks Start-AzuraCastWebhookReceiver { $script:Steps.Add('start receiver') }
        Mock -ModuleName AzuraCastWebhooks Stop-AzuraCastWebhookReceiver { $script:Steps.Add('stop receiver') }
        Mock -ModuleName AzuraCastWebhooks Set-AzuraCastHostEntry {
            $script:Steps.Add($PesterBoundParameters['Remove'] ? 'remove host' : 'add host')
        }
        Mock -ModuleName AzuraCastWebhooks Wait-AzuraCastWebhookCall { return [pscustomobject]@{ body = '{}' } }
        Mock -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi {
            if ($Method -ne 'Get')
            {
                $script:Steps.Add("$Method $Path")
            }

            if ($Path -eq 'api/station/1/webhooks')
            {
                $config = [pscustomobject]@{ webhook_url = 'http://azuracast.example:9000/hook' }
                return @([pscustomobject]@{ id = 3; config = $config })
            }

            if ($Path -eq 'api/admin/settings' -and $Method -eq 'Get')
            {
                return [pscustomobject]@{ filter_local_user_urls = $true }
            }

            if ($Path -eq 'api/station/1/webhook/3')
            {
                $sent = if ($script:Sent) { [pscustomobject]@{ last_message_sent = 1797523855 } } else { $null }
                return [pscustomobject]@{ metadata = $sent }
            }
        }
    }

    It 'stops and starts the backend, then restores the setting, the host entry and the receiver' {
        Send-AzuraCastSeedWebhook -BaseUrl 'http://127.0.0.1/' -ApiKey 'k'
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Post' -and $Path -eq 'api/station/1/backend/stop'
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Post' -and $Path -eq 'api/station/1/backend/start'
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Put' -and $Path -eq 'api/admin/settings' -and $Payload.filter_local_user_urls -eq $true
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Set-AzuraCastHostEntry -Times 1 -Exactly -ParameterFilter {
            $Remove
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Stop-AzuraCastWebhookReceiver -Times 1 -Exactly
        $script:Steps | Should-BeCollection @(
            'Put api/admin/settings', 'add host', 'start receiver', 'Post api/station/1/backend/stop',
            'Post api/station/1/backend/start', 'Put api/admin/settings', 'remove host', 'stop receiver')
    }

    It 'stops the receiver also when the host entry stays' {
        Mock -ModuleName AzuraCastWebhooks Set-AzuraCastHostEntry {
            throw 'Could not change the host entry'
        } -ParameterFilter { $Remove }
        { Send-AzuraCastSeedWebhook -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' } |
            Should-Throw -ExceptionMessage '*host entry*'
        Should-Invoke -ModuleName AzuraCastWebhooks Stop-AzuraCastWebhookReceiver -Times 1 -Exactly
    }

    It 'removes the host entry and the receiver also when the setting stays' {
        Mock -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi {
            throw 'The settings do not answer'
        } -ParameterFilter { $Method -eq 'Put' -and $Payload.filter_local_user_urls -eq $true }
        { Send-AzuraCastSeedWebhook -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' } |
            Should-Throw -ExceptionMessage '*settings do not answer*'
        Should-Invoke -ModuleName AzuraCastWebhooks Set-AzuraCastHostEntry -Times 1 -Exactly -ParameterFilter {
            $Remove
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Stop-AzuraCastWebhookReceiver -Times 1 -Exactly
    }

    It 'throws when the webhook shows no last_message_sent' {
        $script:Sent = $false
        { Send-AzuraCastSeedWebhook -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -TimeoutSeconds 0 } |
            Should-Throw -ExceptionMessage '*no last_message_sent*'
        Should-Invoke -ModuleName AzuraCastWebhooks Stop-AzuraCastWebhookReceiver -Times 1 -Exactly
    }

    It 'starts the backend again and restores the setting when no call arrives' {
        Mock -ModuleName AzuraCastWebhooks Wait-AzuraCastWebhookCall { throw 'No webhook call arrived' }
        { Send-AzuraCastSeedWebhook -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' } |
            Should-Throw -ExceptionMessage '*No webhook call*'
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Post' -and $Path -eq 'api/station/1/backend/start'
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Put' -and $Path -eq 'api/admin/settings' -and $Payload.filter_local_user_urls -eq $true
        }
    }

    It 'restores the setting, the host entry and the receiver when the backend does not answer' {
        Mock -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi {
            throw 'The backend does not answer'
        } -ParameterFilter { $Path -like '*/backend/*' }
        { Send-AzuraCastSeedWebhook -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' } |
            Should-Throw -ExceptionMessage '*does not answer*'
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Path -eq 'api/station/1/backend/start'
        }
        $script:Steps | Should-BeCollection @(
            'Put api/admin/settings', 'add host', 'start receiver',
            'Put api/admin/settings', 'remove host', 'stop receiver')
    }

    It 'refuses a station whose now playing does not answer, before it changes anything' {
        Mock -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi {
            if ($Path -eq 'api/station/1/webhooks')
            {
                $config = [pscustomobject]@{ webhook_url = 'http://azuracast.example:9000/hook' }
                return @([pscustomobject]@{ id = 3; config = $config })
            }

            if ($Path -eq 'api/nowplaying/1')
            {
                $response = [System.Net.Http.HttpResponseMessage]::new([System.Net.HttpStatusCode]::NotFound)
                throw [Microsoft.PowerShell.Commands.HttpResponseException]::new('Not found', $response)
            }
        }

        { Send-AzuraCastSeedWebhook -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' } |
            Should-Throw -ExceptionMessage '*answers 404*Wait until now playing answers*'
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 0 -Exactly -ParameterFilter {
            $Method -ne 'Get'
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Set-AzuraCastHostEntry -Times 0 -Exactly
    }

    It 'refuses a station without the seed webhook' {
        Mock -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi { return @() }
        { Send-AzuraCastSeedWebhook -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' } |
            Should-Throw -ExceptionMessage '*Run the seed list first*'
    }
}

Describe 'Send-AzuraCastDjTitle' {
    It 'sends the escaped title with the login of the DJ to the DJ port' {
        Mock -ModuleName AzuraCastWebhooks Start-Sleep { }
        Mock -ModuleName AzuraCastWebhooks Invoke-Process { return [pscustomobject]@{ ExitCode = 0; Lines = @() } }
        $song = @{ Artist = 'Probe DJ'; Title = 'First Live Song' }
        Send-AzuraCastDjTitle -Container 'azuracast' -Credential (New-TestCredential 'Secret123') @song
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-Process -Times 1 -Exactly -ParameterFilter {
            $ArgumentList -contains 'probe_dj:Secret123' -and
            $ArgumentList[-1] -ceq 'http://127.0.0.1:8005/admin/metadata?mount=/&mode=updinfo&artist=Probe%20DJ&title=First%20Live%20Song'
        }
    }
}

Describe 'Invoke-AzuraCastWebhookCapture' {
    BeforeEach {
        $script:Output = Join-Path $TestDrive "payloads-$([guid]::NewGuid().ToString('N'))"
        Mock -ModuleName AzuraCastWebhooks Start-AzuraCastWebhookReceiver { }
        Mock -ModuleName AzuraCastWebhooks Stop-AzuraCastWebhookReceiver { }
        Mock -ModuleName AzuraCastWebhooks Set-AzuraCastDj { }
        Mock -ModuleName AzuraCastWebhooks Set-AzuraCastWebhookTrigger { }
        Mock -ModuleName AzuraCastWebhooks Send-AzuraCastDjTitle { }
        Mock -ModuleName AzuraCastWebhooks Invoke-Process { return [pscustomobject]@{ ExitCode = 0; Lines = @() } }
        Mock -ModuleName AzuraCastWebhooks Wait-AzuraCastWebhookCall {
            return [pscustomobject]@{ body = "{`"name`":`"$Name`"}" }
        }
        Mock -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi {
            if ($Path -eq 'api/nowplaying/1')
            {
                return [pscustomobject]@{ listeners = [pscustomobject]@{ current = $script:Listeners } }
            }

            if ($Path -eq 'api/admin/settings' -and $Method -eq 'Get')
            {
                return [pscustomobject]@{ filter_local_user_urls = $true }
            }

            if ($Method -eq 'Post' -and $Path -eq 'api/station/1/webhooks')
            {
                return [pscustomobject]@{ id = 7 }
            }
        }
    }

    It 'refuses a station that has listeners and changes nothing' {
        $script:Listeners = 2
        { Invoke-AzuraCastWebhookCapture -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -OutputDirectory $script:Output } |
            Should-Throw -ExceptionMessage '*2 listeners*'
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 0 -Exactly -ParameterFilter {
            $Method -ne 'Get'
        }
    }

    It 'saves the nine bodies, deletes the webhook and turns the filter on again' {
        $script:Listeners = 0
        Invoke-AzuraCastWebhookCapture -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -OutputDirectory $script:Output

        (Get-ChildItem $script:Output -Filter '*.json').BaseName | Sort-Object |
            Should-BeCollection @(
                'listener-gained', 'listener-lost', 'live-connect', 'live-disconnect', 'song-changed',
                'song-changed-live', 'station-offline', 'station-online', 'test-button')
        Get-Content (Join-Path $script:Output 'live-connect.json') -Raw |
            Should-BeString -CaseSensitive '{"name":"live-connect"}'
        # Once for the DJ and once for the test button, whose call a song change could forestall
        Should-Invoke -ModuleName AzuraCastWebhooks Set-AzuraCastWebhookTrigger -Times 2 -Exactly -ParameterFilter {
            $Trigger -eq 'live_connect'
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Set-AzuraCastWebhookTrigger -Times 1 -Exactly -ParameterFilter {
            $Trigger -eq 'song_changed'
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Delete' -and $Path -eq 'api/station/1/webhook/7'
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Put' -and $Path -eq 'api/admin/settings' -and $Payload.filter_local_user_urls -eq $false
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Put' -and $Path -eq 'api/admin/settings' -and $Payload.filter_local_user_urls -eq $true
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Stop-AzuraCastWebhookReceiver -Times 1 -Exactly
    }

    It 'takes a relative folder from the current location of PowerShell' {
        $script:Listeners = 0
        Push-Location -Path $TestDrive
        try
        {
            Invoke-AzuraCastWebhookCapture -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -OutputDirectory 'relative-payloads'
        }
        finally
        {
            Pop-Location
        }

        Get-ChildItem (Join-Path $TestDrive 'relative-payloads') -Filter '*.json' | Should-BeCollection -Count 9
    }

    It 'throws when the listener does not start, and still cleans up' {
        $script:Listeners = 0
        Mock -ModuleName AzuraCastWebhooks Invoke-Process { return [pscustomobject]@{ ExitCode = 1; Lines = @() } }
        { Invoke-AzuraCastWebhookCapture -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -OutputDirectory $script:Output } |
            Should-Throw -ExceptionMessage 'Could not start a listener (exit code 1)*'
        Should-Invoke -ModuleName AzuraCastWebhooks Stop-AzuraCastWebhookReceiver -Times 1 -Exactly
    }

    It 'restores the setting and removes the receiver when a payload does not arrive' {
        $script:Listeners = 0
        Mock -ModuleName AzuraCastWebhooks Wait-AzuraCastWebhookCall { throw 'No webhook call arrived' }
        { Invoke-AzuraCastWebhookCapture -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -OutputDirectory $script:Output } |
            Should-Throw -ExceptionMessage '*No webhook call*'
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Put' -and $Path -eq 'api/admin/settings' -and $Payload.filter_local_user_urls -eq $true
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Delete'
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Stop-AzuraCastWebhookReceiver -Times 1 -Exactly
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 0 -Exactly -ParameterFilter {
            $Path -like '*/backend/*'
        }
    }

    It 'starts the backend again when the payload of the stop does not arrive' {
        $script:Listeners = 0
        Mock -ModuleName AzuraCastWebhooks Wait-AzuraCastWebhookCall {
            throw 'No webhook call arrived'
        } -ParameterFilter { $Name -eq 'station-offline' }
        { Invoke-AzuraCastWebhookCapture -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -OutputDirectory $script:Output } |
            Should-Throw -ExceptionMessage '*No webhook call*'
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Post' -and $Path -eq 'api/station/1/backend/start'
        }
    }

    It 'cleans up the rest when <Name>' -ForEach @(
        @{ Name = 'the webhook stays'; Failing = 'Delete' }
        @{ Name = 'the setting stays'; Failing = 'Put' }
    ) {
        $script:Listeners = 0
        $script:Failing = $Failing
        Mock -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi {
            throw 'The server does not answer'
        } -ParameterFilter {
            $Method -eq $script:Failing -and ($Method -eq 'Delete' -or $Payload.filter_local_user_urls -eq $true)
        }
        { Invoke-AzuraCastWebhookCapture -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -OutputDirectory $script:Output } |
            Should-Throw -ExceptionMessage '*does not answer*'
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Put' -and $Path -eq 'api/admin/settings' -and $Payload.filter_local_user_urls -eq $true
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Stop-AzuraCastWebhookReceiver -Times 1 -Exactly
    }

    It 'removes the webhook and restores the settings when the backend does not start again' {
        $script:Listeners = 0
        Mock -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi {
            throw 'The backend does not answer'
        } -ParameterFilter { $Path -like '*/backend/*' }
        { Invoke-AzuraCastWebhookCapture -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -OutputDirectory $script:Output } |
            Should-Throw -ExceptionMessage '*does not answer*'
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Path -eq 'api/station/1/backend/start'
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Delete'
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Put' -and $Path -eq 'api/admin/settings' -and $Payload.filter_local_user_urls -eq $true
        }
        Should-Invoke -ModuleName AzuraCastWebhooks Stop-AzuraCastWebhookReceiver -Times 1 -Exactly
    }
}
