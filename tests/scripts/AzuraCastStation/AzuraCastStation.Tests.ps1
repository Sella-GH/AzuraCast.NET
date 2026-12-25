#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    . (Join-Path $PSScriptRoot '../AzuraCastTestHelpers.ps1')
    Import-ScriptModule 'AzuraCastStation'
}

Describe 'New-AzuraCastCredential' {
    It 'keeps the user name and makes a password of 32 letters and digits' {
        $credential = New-AzuraCastCredential -Username 'probe_dj'
        $credential.UserName | Should-BeString -CaseSensitive 'probe_dj'
        $credential.GetNetworkCredential().Password | Should-MatchString -CaseSensitive '^[A-Za-z0-9]{32}\z'
    }

    It 'makes a new password for every credential' {
        $first = (New-AzuraCastCredential -Username 'a').GetNetworkCredential().Password
        $second = (New-AzuraCastCredential -Username 'a').GetNetworkCredential().Password
        $first | Should-NotBeString -CaseSensitive $second
    }
}

Describe 'Invoke-AzuraCastApi' {
    BeforeAll {
        Mock -ModuleName AzuraCastStation Invoke-RestMethod { return 'answer' }
    }

    It 'sends the key and no body to a read' {
        Invoke-AzuraCastApi -BaseUrl 'http://127.0.0.1/' -ApiKey 'key-value' -Method Get -Path 'api/status' |
            Should-BeString -CaseSensitive 'answer'
        Should-Invoke -ModuleName AzuraCastStation Invoke-RestMethod -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Get' -and $Uri.AbsoluteUri -ceq 'http://127.0.0.1/api/status' -and
            $Headers['X-API-Key'] -ceq 'key-value' -and -not $PesterBoundParameters.ContainsKey('Body') -and
            $MaximumRedirection -eq 0 -and $ConnectionTimeoutSeconds -gt 0 -and $OperationTimeoutSeconds -gt 0
        }
    }

    It 'sends the items of a list one by one' {
        # Invoke-RestMethod returns a JSON list as one object, and so does this stand-in
        Mock -ModuleName AzuraCastStation Invoke-RestMethod {
            ConvertFrom-Json -InputObject '[{"id":1},{"id":2}]' -NoEnumerate
        }
        $call = @{ BaseUrl = 'http://127.0.0.1/'; ApiKey = 'key-value'; Method = 'Get'; Path = 'api/x' }
        $items = @(Invoke-AzuraCastApi @call | Where-Object { $_.id -eq 2 })
        $items | Should-BeCollection -Count 1
        $items[0].id | Should-Be 2
    }

    It 'sends a body as JSON' {
        $call = @{ BaseUrl = 'http://127.0.0.1/'; ApiKey = 'key-value'; Method = 'Post'; Path = 'api/x' }
        $null = Invoke-AzuraCastApi @call -Payload @{ name = 'a' }
        Should-Invoke -ModuleName AzuraCastStation Invoke-RestMethod -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Post' -and $ContentType -eq 'application/json' -and ($Body | ConvertFrom-Json).name -eq 'a'
        }
    }
}

Describe 'Set-AzuraCastDj' {
    BeforeAll {
        $script:Credential = New-TestCredential 'Secret123'
    }

    It 'creates the account when the station has none of that name' {
        Mock -ModuleName AzuraCastStation Invoke-AzuraCastApi {
            if ($Method -eq 'Get') { return @([pscustomobject]@{ id = 4; streamer_username = 'other' }) }
        }
        $account = @{ StationId = 1; Credential = $script:Credential; DisplayName = 'Probe DJ' }
        Set-AzuraCastDj -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' @account
        Should-Invoke -ModuleName AzuraCastStation Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Post' -and $Path -eq 'api/station/1/streamers' -and
            $Payload.streamer_username -ceq 'probe_dj' -and $Payload.streamer_password -ceq 'Secret123' -and
            $Payload.display_name -ceq 'Probe DJ'
        }
    }

    It 'replaces the password of an account that exists' {
        Mock -ModuleName AzuraCastStation Invoke-AzuraCastApi {
            if ($Method -eq 'Get') { return @([pscustomobject]@{ id = 7; streamer_username = 'probe_dj' }) }
        }
        $account = @{ StationId = 1; Credential = $script:Credential; DisplayName = 'Probe DJ' }
        Set-AzuraCastDj -BaseUrl 'http://127.0.0.1/' -ApiKey 'k' @account
        Should-Invoke -ModuleName AzuraCastStation Invoke-AzuraCastApi -Times 1 -Exactly -ParameterFilter {
            $Method -eq 'Put' -and $Path -eq 'api/station/1/streamer/7' -and $Payload.streamer_password -eq 'Secret123'
        }
        Should-Invoke -ModuleName AzuraCastStation Invoke-AzuraCastApi -Times 0 -Exactly -ParameterFilter {
            $Method -eq 'Post'
        }
    }
}

Describe 'Get-AzuraCastListenerCommand' {
    It 'reads the mount with the user agent for the seconds and follows redirects' {
        $mount = 'http://127.0.0.1:8000/radio.mp3'
        Get-AzuraCastListenerCommand -Url $mount -UserAgent 'Test Agent/1.0 (x)' -Seconds 90 |
            Should-BeString -CaseSensitive "curl -s -L -o /dev/null -m 90 -A 'Test Agent/1.0 (x)' 'http://127.0.0.1:8000/radio.mp3'"
    }
}

Describe 'Get-AzuraCastDjCommand' {
    BeforeAll {
        $credential = New-TestCredential 'Secret123'
        $script:Dj = Get-AzuraCastDjCommand -Credential $credential -Seconds 20
    }

    It 'streams the tone for the seconds and stops five seconds later' {
        $script:Dj | Should-BeLikeString -CaseSensitive 'timeout 25 *duration=20*curl -sS -m 25*'
    }

    It 'logs in to the DJ port with the credential' {
        $script:Dj | Should-BeLikeString -CaseSensitive "*-u 'probe_dj:Secret123'*http://127.0.0.1:8005/*"
    }

    It 'takes another port' {
        $credential = New-TestCredential 'Secret123'
        Get-AzuraCastDjCommand -Credential $credential -Seconds 5 -Port 8105 |
            Should-BeLikeString -CaseSensitive '*http://127.0.0.1:8105/*'
    }
}

Describe 'Assert-AzuraCastExitCode' {
    It 'passes an allowed exit code: <ExitCode>' -ForEach @(@{ ExitCode = 0 }, @{ ExitCode = 1 }) {
        $result = [pscustomobject]@{ ExitCode = $ExitCode; Lines = @() }
        $result | Assert-AzuraCastExitCode -Activity 'stop' -AllowedExitCode 0, 1
    }

    It 'names the step, the exit code and the output of any other' {
        $result = [pscustomobject]@{ ExitCode = 2; Lines = @('one', 'two') }
        { $result | Assert-AzuraCastExitCode -Activity 'copy the file' } |
            Should-Throw -ExceptionMessage 'Could not copy the file (exit code 2): one | two'
    }
}
