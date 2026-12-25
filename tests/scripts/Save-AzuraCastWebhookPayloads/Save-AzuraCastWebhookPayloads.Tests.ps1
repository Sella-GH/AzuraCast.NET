#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    $script:Saved = @{ BaseUrl = $env:AzuraCast__BaseUrl; ApiKey = $env:AzuraCast__ApiKey }
}

AfterAll {
    $env:AzuraCast__BaseUrl = $script:Saved.BaseUrl
    $env:AzuraCast__ApiKey = $script:Saved.ApiKey
}

Describe 'Save-AzuraCastWebhookPayloads.ps1' {
    It 'stops before it reaches a server without <Missing>' -ForEach @(
        @{ Missing = 'AzuraCast__BaseUrl'; BaseUrl = $null; ApiKey = '<api key>' }
        @{ Missing = 'AzuraCast__ApiKey'; BaseUrl = 'https://azuracast.example'; ApiKey = $null }
    ) {
        $env:AzuraCast__BaseUrl = $BaseUrl
        $env:AzuraCast__ApiKey = $ApiKey
        $script = Join-Path $script:Scripts 'Save-AzuraCastWebhookPayloads.ps1'
        $run = Invoke-ChildScript $script @('-OutputDirectory', $TestDrive)
        $run.ExitCode | Should-Be 2
        ($run.Line -join "`n") | Should-MatchString -CaseSensitive 'AzuraCast__BaseUrl and AzuraCast__ApiKey'
    }

    It 'names the container and reaches no server with -WhatIf' {
        $env:AzuraCast__BaseUrl = 'https://azuracast.example'
        $env:AzuraCast__ApiKey = '<api key>'
        $script = Join-Path $script:Scripts 'Save-AzuraCastWebhookPayloads.ps1'
        $run = Invoke-ChildScript $script @('-OutputDirectory', $TestDrive, '-Container', 'radio', '-WhatIf')
        $run.ExitCode | Should-Be 0
        ($run.Line -join "`n") | Should-MatchString -CaseSensitive 'AzuraCast in the container radio'
    }
}
