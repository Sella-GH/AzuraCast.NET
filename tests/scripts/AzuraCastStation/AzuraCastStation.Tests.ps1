#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    . (Join-Path $PSScriptRoot '../AzuraCastTestHelpers.ps1')
    Import-ScriptModule 'AzuraCastStation'
}

Describe 'New-AzuraCastCredential' {
    It 'keeps the user name and makes a password of 32 letters and digits' {
        $credential = New-AzuraCastCredential -Username 'probe_dj'
        $credential.UserName | Should -BeExactly 'probe_dj'
        $credential.GetNetworkCredential().Password | Should -Match '^[A-Za-z0-9]{32}$'
    }

    It 'makes a new password for every credential' {
        $first = (New-AzuraCastCredential -Username 'a').GetNetworkCredential().Password
        $second = (New-AzuraCastCredential -Username 'a').GetNetworkCredential().Password
        $first | Should -Not -BeExactly $second
    }
}

Describe 'Invoke-AzuraCastApi' {
    BeforeAll {
        Mock -ModuleName AzuraCastStation Invoke-RestMethod { return 'answer' }
    }

    It 'sends the key and no body to a read' {
        Invoke-AzuraCastApi -BaseUrl 'http://127.0.0.1/' -ApiKey 'key-value' -Method Get -Path 'api/status' | Should -BeExactly 'answer'
        Should -Invoke -ModuleName AzuraCastStation Invoke-RestMethod -ParameterFilter {
            $Method -eq 'Get' -and $Uri.AbsoluteUri -eq 'http://127.0.0.1/api/status' -and $Headers['X-API-Key'] -eq 'key-value' -and $null -eq $Body
        }
    }

    It 'sends the items of a list one by one' {
        Mock -ModuleName AzuraCastStation Invoke-RestMethod { return , @([pscustomobject]@{ id = 1 }, [pscustomobject]@{ id = 2 }) }
        $items = @(Invoke-AzuraCastApi -BaseUrl 'http://127.0.0.1/' -ApiKey 'key-value' -Method Get -Path 'api/x' | Where-Object { $_.id -eq 2 })
        $items.Count | Should -Be 1
        $items[0].id | Should -Be 2
    }

    It 'sends a body as JSON' {
        Invoke-AzuraCastApi -BaseUrl 'http://127.0.0.1/' -ApiKey 'key-value' -Method Post -Path 'api/x' -Body @{ name = 'a' } | Out-Null
        Should -Invoke -ModuleName AzuraCastStation Invoke-RestMethod -ParameterFilter {
            $Method -eq 'Post' -and $ContentType -eq 'application/json' -and ($Body | ConvertFrom-Json).name -eq 'a'
        }
    }
}

Describe 'Set-AzuraCastDj' {
    BeforeAll {
        $script:Credential = New-TestCredential 'Secret123'
    }

    It 'creates the account when the station has none of that name' {
        Mock -ModuleName AzuraCastStation Invoke-AzuraCastApi { if ($Method -eq 'Get') { return @([pscustomobject]@{ id = 4; streamer_username = 'other' }) } }
        Set-AzuraCastDj -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -StationId 1 -Credential $script:Credential -DisplayName 'Probe DJ'
        Should -Invoke -ModuleName AzuraCastStation Invoke-AzuraCastApi -Times 1 -ParameterFilter {
            $Method -eq 'Post' -and $Path -eq 'api/station/1/streamers' -and $Body.streamer_username -eq 'probe_dj' -and $Body.streamer_password -eq 'Secret123' -and $Body.display_name -eq 'Probe DJ'
        }
    }

    It 'replaces the password of an account that exists' {
        Mock -ModuleName AzuraCastStation Invoke-AzuraCastApi { if ($Method -eq 'Get') { return @([pscustomobject]@{ id = 7; streamer_username = 'probe_dj' }) } }
        Set-AzuraCastDj -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' -StationId 1 -Credential $script:Credential -DisplayName 'Probe DJ'
        Should -Invoke -ModuleName AzuraCastStation Invoke-AzuraCastApi -Times 1 -ParameterFilter {
            $Method -eq 'Put' -and $Path -eq 'api/station/1/streamer/7' -and $Body.streamer_password -eq 'Secret123'
        }
        Should -Invoke -ModuleName AzuraCastStation Invoke-AzuraCastApi -Times 0 -ParameterFilter { $Method -eq 'Post' }
    }
}

Describe 'Get-AzuraCastListenerCommand' {
    It 'reads the mount with the user agent for the seconds and follows redirects' {
        Get-AzuraCastListenerCommand -Url 'http://127.0.0.1:8000/radio.mp3' -UserAgent 'Test Agent/1.0 (x)' -Seconds 90 |
            Should -BeExactly "curl -s -L -o /dev/null -m 90 -A 'Test Agent/1.0 (x)' 'http://127.0.0.1:8000/radio.mp3'"
    }
}

Describe 'Get-AzuraCastDjCommand' {
    BeforeAll {
        $credential = New-TestCredential 'Secret123'
        $script:Dj = Get-AzuraCastDjCommand -Credential $credential -Seconds 20
    }

    It 'streams the tone for the seconds and stops five seconds later' {
        $script:Dj | Should -BeLike 'timeout 25 *duration=20*curl -sS -m 25*'
    }

    It 'logs in to the DJ port with the credential' {
        $script:Dj | Should -BeLike "*-u 'probe_dj:Secret123'*http://127.0.0.1:8005/*"
    }

    It 'takes another port' {
        $credential = New-TestCredential 'Secret123'
        Get-AzuraCastDjCommand -Credential $credential -Seconds 5 -Port 8105 | Should -BeLike '*http://127.0.0.1:8105/*'
    }
}

Describe 'Assert-AzuraCastExitCode' {
    It 'passes an allowed exit code: <ExitCode>' -ForEach @(@{ ExitCode = 0 }, @{ ExitCode = 1 }) {
        { [pscustomobject]@{ ExitCode = $ExitCode; Lines = @() } | Assert-AzuraCastExitCode -Step 'stop' -AllowedExitCode 0, 1 } | Should -Not -Throw
    }

    It 'names the step, the exit code and the output of any other' {
        { [pscustomobject]@{ ExitCode = 2; Lines = @('one', 'two') } | Assert-AzuraCastExitCode -Step 'copy the file' } | Should -Throw 'Could not copy the file (exit code 2): one | two'
    }
}
