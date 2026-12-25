#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    # LocalCheckSteps finds the bash that runs the shell tests
    Import-ScriptModule 'LocalCheckSteps', 'ContributorBox'

    function script:New-WslResult
    {
        [CmdletBinding()]
        [OutputType([pscustomobject])]
        param([int]$ExitCode, [string[]]$Line = @())

        return [pscustomobject]@{ ExitCode = $ExitCode; Output = ($Line -join "`n"); Error = ''; Lines = $Line }
    }
}

Describe 'Get-WslDistributionName' {
    It 'returns the trimmed names of the listed distributions' {
        Mock -ModuleName ContributorBox Invoke-WslCapture { New-WslResult 0 @(' Ubuntu-24.04 ', 'docker-desktop') }
        Get-WslDistributionName | Should-BeCollection @('Ubuntu-24.04', 'docker-desktop')
    }

    It 'returns none when wsl.exe fails because nothing is installed' {
        Mock -ModuleName ContributorBox Invoke-WslCapture { New-WslResult 1 @('no distributions') }
        @(Get-WslDistributionName) | Should-BeCollection -Count 0
    }
}

Describe 'Get-ContributorBoxProvisionArgument' {
    It 'passes the stage and the options to provision.sh of the folder' {
        $box = @{ Stage = 'user'; UserName = 'contrib'; Repository = 'https://example.test/r.git'; WebPort = 18080 }
        $argument = Get-ContributorBoxProvisionArgument -FolderPath '/mnt/c/repo/scripts/contributor-box' @box
        $argument | Should-BeCollection @(
            # test-graph: allow-data - The path is an argument for the box, and the test does not read the file.
            'bash', '/mnt/c/repo/scripts/contributor-box/provision.sh', '--wsl', '--stage', 'user', '--user', 'contrib',
            '--repository', 'https://example.test/r.git', '--web-port', '18080')
    }
}

Describe 'Get-ContributorBoxSummary' {
    It 'names the entry, the Windows URL, the keep-alive, the next step and the removal' {
        $text = (Get-ContributorBoxSummary -Name box -WebPort 18090) -join "`n"
        $text | Should-BeLikeString -CaseSensitive '*wsl -d box*'
        $text | Should-BeLikeString -CaseSensitive '*http://127.0.0.1:18090/*'
        $text | Should-BeLikeString -CaseSensitive '*wsl -d box -- sleep infinity*'
        $text | Should-BeLikeString -CaseSensitive '*095-seed-the-server.md*'
        $text | Should-BeLikeString -CaseSensitive '*wsl --unregister box*'
    }
}

Describe 'Install-ContributorBox' {
    BeforeEach {
        Mock -ModuleName ContributorBox Test-LocalTcpPortInUse { $false }
        Mock -ModuleName ContributorBox Get-WslDistributionName { @('Ubuntu-24.04') }
        Mock -ModuleName ContributorBox Invoke-WslCapture { New-WslResult 0 @('/mnt/c/repo/scripts/contributor-box') }
        Mock -ModuleName ContributorBox Invoke-WslStream { 0 }
        Mock -ModuleName ContributorBox Write-Host { }
        $script:Arguments = @{
            Name = 'box'
            Distribution = 'Ubuntu-26.04'
            Repository = 'https://example.test/r.git'
            UserName = 'contrib'
            WebPort = 18080
        }
    }

    It 'refuses a name that a distribution has and installs nothing' {
        Mock -ModuleName ContributorBox Get-WslDistributionName { @('box') }
        { Install-ContributorBox @script:Arguments } | Should-Throw -ExceptionMessage '*named box exists*'
        Should-Invoke -ModuleName ContributorBox Invoke-WslStream -Times 0 -Exactly
    }

    It 'refuses a web port that is taken on this machine' {
        Mock -ModuleName ContributorBox Test-LocalTcpPortInUse { $true }
        { Install-ContributorBox @script:Arguments } | Should-Throw -ExceptionMessage '*Port 18080 is taken*'
        Should-Invoke -ModuleName ContributorBox Invoke-WslStream -Times 0 -Exactly
    }

    It 'installs, provisions the system, terminates and provisions the user in that order' {
        $script:Calls = [System.Collections.Generic.List[string]]::new()
        Mock -ModuleName ContributorBox Invoke-WslStream { $script:Calls.Add($ArgumentList -join ' '); 0 }
        $null = Install-ContributorBox @script:Arguments
        $script:Calls | Should-BeCollection -Count 4
        $script:Calls[0] | Should-BeString -CaseSensitive '--install Ubuntu-26.04 --name box --no-launch'
        $system = '-d box -u root --exec bash /mnt/c/repo/scripts/contributor-box/provision.sh --wsl --stage system *'
        $script:Calls[1] | Should-BeLikeString -CaseSensitive $system
        $script:Calls[2] | Should-BeString -CaseSensitive '--terminate box'
        $script:Calls[3] | Should-BeLikeString -CaseSensitive '*--stage user*'
    }

    It 'returns the summary' {
        $summary = (Install-ContributorBox @script:Arguments) -join "`n"
        $summary | Should-BeLikeString -CaseSensitive '*http://127.0.0.1:18080/*'
    }

    It 'names the step and the removal when a stage fails' {
        Mock -ModuleName ContributorBox Invoke-WslStream { if ($ArgumentList -contains 'system') { 3 } else { 0 } }
        { Install-ContributorBox @script:Arguments } |
            Should-Throw -ExceptionMessage '*stage system failed (exit code 3)*wsl --unregister box*'
    }

    It 'throws without a removal hint when the install fails' {
        Mock -ModuleName ContributorBox Invoke-WslStream { 1 }
        { Install-ContributorBox @script:Arguments } |
            Should-Throw -ExceptionMessage 'Installing Ubuntu-26.04 as box failed (exit code 1).'
    }

    It 'fails when wslpath cannot convert the folder' {
        Mock -ModuleName ContributorBox Invoke-WslCapture { New-WslResult 1 }
        { Install-ContributorBox @script:Arguments } | Should-Throw -ExceptionMessage '*wslpath could not convert*'
    }
}

Describe 'New-ContributorBox.ps1' {
    It 'refuses to run outside Windows and points to provision.sh' -Skip:$IsWindows {
        $run = Invoke-ChildScript (Join-Path $script:Scripts 'New-ContributorBox.ps1')
        $run.ExitCode | Should-Be 2
        ($run.Line -join "`n") | Should-BeLikeString -CaseSensitive '*provision.sh*'
    }

    It 'names the box and installs nothing with -WhatIf' -Skip:(-not $IsWindows) {
        $run = Invoke-ChildScript (Join-Path $script:Scripts 'New-ContributorBox.ps1') @('-Name', 'my-box', '-WhatIf')
        $run.ExitCode | Should-Be 0
        $run.Line | Should-BeCollection -Count 1
        $run.Line[0] | Should-MatchString -CaseSensitive 'WSL distribution my-box'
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
        $refusal = 'ParameterArgumentValidationError,New-ContributorBox.ps1'
        { & (Join-Path $script:Scripts 'New-ContributorBox.ps1') @argument } |
            Should-Throw -ExceptionMessage "*$Parameter*" -FullyQualifiedErrorId $refusal
    }
}

Describe 'The provisioning scripts of the box' {
    BeforeAll {
        $script:Bash = Find-Bash

        # Runs a script of the box with stand-ins first on PATH and a home folder of its own
        function script:Invoke-BoxScript
        {
            [CmdletBinding()]
            [OutputType([pscustomobject])]
            param([string]$Path, [hashtable]$Program)

            $name = [guid]::NewGuid().ToString('N')
            $folder = (New-Item -ItemType Directory -Path (Join-Path $TestDrive $name)).FullName
            foreach ($name in $Program.Keys)
            {
                [System.IO.File]::WriteAllText((Join-Path $folder $name), "#!/bin/sh`n$($Program[$name])`n")
            }

            # pwd gives the folder in the form that bash takes on PATH, on Windows too
            $start = 'cd "$1" && chmod +x ./* && HOME="$PWD" PATH="$PWD:$PATH" BOX_USER=contrib BOX_WEB_PORT=18080 exec bash "$2" 2>&1'
            $output = & $script:Bash -c $start box $folder.Replace('\', '/') $Path.Replace('\', '/')
            return [pscustomobject]@{ ExitCode = $LASTEXITCODE; Text = $output -join "`n"; Folder = $folder }
        }
    }

    It 'keeps no secrets file when openssl makes no <Value>' -ForEach @(
        @{ Value = 'password'; OpenSsl = 'exit 1' }
        @{ Value = 'API key'; OpenSsl = '[ "$3" = 8 ] && exit 1; echo 0123456789abcdef' }
    ) {
        $path = Join-Path $script:Scripts 'contributor-box/80-test-data.sh'
        $run = Invoke-BoxScript $path @{ openssl = $OpenSsl; docker = 'echo reached docker; exit 9' }
        $run.ExitCode | Should-Be 1
        Test-Path -LiteralPath (Join-Path $run.Folder 'azuracast-secrets.env') | Should-BeFalse
        $run.Text | Should-NotBeLikeString '*reached docker*'
    }

    It 'installs nothing when the web port <Case>' -ForEach @(
        @{ Case = 'cannot be checked'; Ss = 'exit 1'; Message = '*ss could not list the ports of the WSL network*' }
        @{ Case = 'is taken'; Ss = 'echo LISTEN'; Message = '*Port 18080 is taken in the WSL network*' }
    ) {
        $path = Join-Path $script:Scripts 'contributor-box/40-network.sh'
        $program = @{ systemctl = 'exit 3'; ss = $Ss; 'apt-get' = 'echo reached apt-get; exit 9' }
        $run = Invoke-BoxScript $path $program
        $run.ExitCode | Should-Be 1
        $run.Text | Should-BeLikeString -CaseSensitive $Message
        $run.Text | Should-NotBeLikeString '*reached apt-get*'
    }
}
