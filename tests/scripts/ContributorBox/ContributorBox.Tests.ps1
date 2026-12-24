#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'ContributorBox'

    function script:New-WslResult([int]$ExitCode, [string[]]$Line = @())
    {
        return [pscustomobject]@{ ExitCode = $ExitCode; Output = ($Line -join "`n"); Error = ''; Lines = $Line }
    }
}

Describe 'Get-WslDistributionName' {
    It 'returns the trimmed names of the listed distributions' {
        Mock -ModuleName ContributorBox Invoke-WslCapture { New-WslResult 0 @(" Ubuntu-24.04 ", 'docker-desktop') }
        Get-WslDistributionName | Should -Be @('Ubuntu-24.04', 'docker-desktop')
    }

    It 'returns none when wsl.exe fails because nothing is installed' {
        Mock -ModuleName ContributorBox Invoke-WslCapture { New-WslResult 1 @('no distributions') }
        @(Get-WslDistributionName).Count | Should -Be 0
    }
}

Describe 'Get-ContributorBoxProvisionArgument' {
    It 'passes the stage and the options to provision.sh of the folder' {
        $argument = Get-ContributorBoxProvisionArgument -FolderPath '/mnt/c/repo/scripts/contributor-box' -Stage user -UserName contrib -Repository 'https://example.test/r.git' -WebPort 18080
        # test-graph: allow-data - The path is an argument for the box, and the test does not read the file.
        $argument | Should -Be @('bash', '/mnt/c/repo/scripts/contributor-box/provision.sh', '--wsl', '--stage', 'user', '--user', 'contrib', '--repository', 'https://example.test/r.git', '--web-port', '18080')
    }
}

Describe 'Get-ContributorBoxSummary' {
    It 'names the entry, the Windows URL, the keep-alive, the next step and the removal' {
        $text = (Get-ContributorBoxSummary -Name box -WebPort 18090) -join "`n"
        $text | Should -BeLike '*wsl -d box*'
        $text | Should -BeLike '*http://127.0.0.1:18090/*'
        $text | Should -BeLike '*wsl -d box -- sleep infinity*'
        $text | Should -BeLike '*095-seed-the-server.md*'
        $text | Should -BeLike '*wsl --unregister box*'
    }
}

Describe 'Install-ContributorBox' {
    BeforeEach {
        Mock -ModuleName ContributorBox Test-LocalTcpPortInUse { $false }
        Mock -ModuleName ContributorBox Get-WslDistributionName { @('Ubuntu-24.04') }
        Mock -ModuleName ContributorBox Invoke-WslCapture { New-WslResult 0 @('/mnt/c/repo/scripts/contributor-box') }
        Mock -ModuleName ContributorBox Invoke-WslStream { 0 }
        Mock -ModuleName ContributorBox Write-Host { }
        $script:Arguments = @{ Name = 'box'; Distribution = 'Ubuntu-26.04'; Repository = 'https://example.test/r.git'; UserName = 'contrib'; WebPort = 18080 }
    }

    It 'refuses a name that a distribution has and installs nothing' {
        Mock -ModuleName ContributorBox Get-WslDistributionName { @('box') }
        { Install-ContributorBox @script:Arguments } | Should -Throw '*named box exists*'
        Should -Invoke -ModuleName ContributorBox Invoke-WslStream -Times 0
    }

    It 'refuses a web port that is taken on this machine' {
        Mock -ModuleName ContributorBox Test-LocalTcpPortInUse { $true }
        { Install-ContributorBox @script:Arguments } | Should -Throw '*Port 18080 is taken*'
        Should -Invoke -ModuleName ContributorBox Invoke-WslStream -Times 0
    }

    It 'installs, provisions the system, terminates and provisions the user in that order' {
        $script:Calls = [System.Collections.Generic.List[string]]::new()
        Mock -ModuleName ContributorBox Invoke-WslStream { $script:Calls.Add($ArgumentList -join ' '); 0 }
        Install-ContributorBox @script:Arguments | Out-Null
        $script:Calls.Count | Should -Be 4
        $script:Calls[0] | Should -Be '--install Ubuntu-26.04 --name box --no-launch'
        $script:Calls[1] | Should -BeLike '-d box -u root --exec bash /mnt/c/repo/scripts/contributor-box/provision.sh --wsl --stage system *'
        $script:Calls[2] | Should -Be '--terminate box'
        $script:Calls[3] | Should -BeLike '*--stage user*'
    }

    It 'returns the summary' {
        (Install-ContributorBox @script:Arguments) -join "`n" | Should -BeLike '*http://127.0.0.1:18080/*'
    }

    It 'names the step and the removal when a stage fails' {
        Mock -ModuleName ContributorBox Invoke-WslStream { if ($ArgumentList -contains 'system') { 3 } else { 0 } }
        { Install-ContributorBox @script:Arguments } | Should -Throw '*stage system failed (exit code 3)*wsl --unregister box*'
    }

    It 'throws without a removal hint when the install fails' {
        Mock -ModuleName ContributorBox Invoke-WslStream { 1 }
        { Install-ContributorBox @script:Arguments } | Should -Throw 'Installing Ubuntu-26.04 as box failed (exit code 1).'
    }

    It 'fails when wslpath cannot convert the folder' {
        Mock -ModuleName ContributorBox Invoke-WslCapture { New-WslResult 1 }
        { Install-ContributorBox @script:Arguments } | Should -Throw '*wslpath could not convert*'
    }
}

Describe 'New-ContributorBox.ps1' {
    It 'refuses to run outside Windows and points to provision.sh' -Skip:$IsWindows {
        $run = Invoke-ChildScript (Join-Path $script:Scripts 'New-ContributorBox.ps1')
        $run.ExitCode | Should -Be 2
        ($run.Line -join "`n") | Should -BeLike '*provision.sh*'
    }

    It 'rejects the value <Value> for -<Parameter>' -ForEach @(
        @{ Parameter = 'Name'; Value = 'a;b' }
        @{ Parameter = 'Distribution'; Value = '-x' }
        @{ Parameter = 'Repository'; Value = 'a;b' }
        @{ Parameter = 'UserName'; Value = 'a;b' }
        @{ Parameter = 'UserName'; Value = 'Contrib' }
        @{ Parameter = 'UserName'; Value = 'root' }
        @{ Parameter = 'WebPort'; Value = 80 }
    ) {
        $argument = @{ $Parameter = $Value }
        # The error ID and not the text, which PowerShell writes in the language of the machine
        { & (Join-Path $script:Scripts 'New-ContributorBox.ps1') @argument } | Should -Throw "*$Parameter*" -ErrorId 'ParameterArgumentValidationError,New-ContributorBox.ps1'
    }
}
