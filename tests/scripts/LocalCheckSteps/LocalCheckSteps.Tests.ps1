#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    . (Join-Path $PSScriptRoot '../LocalCheckTestHelpers.ps1')
    # The steps come first, because the definition takes the loaded module, which the mocks then reach
    Import-ScriptModule 'LocalCheckSteps', 'LocalCheckRun', 'LocalCheckDefinition'

    $script:Context = New-TestContext

    function script:New-RepositoryContext([hashtable]$File = @{}, [hashtable]$Project = @{})
    {
        return New-TestContext (New-TestDefinition $Project) (New-Repository 'steps' $File)
    }
}

Describe 'Invoke-GitleaksStep' {
    It 'runs over the history of the repository and fails on a finding' {
        Mock -ModuleName LocalCheckSteps Get-PinnedTool { 'the-gitleaks' }
        Mock -ModuleName LocalCheckSteps Invoke-Logged { 0 }
        $own = New-RepositoryContext
        (Invoke-GitleaksStep $own (New-LogFile)).Status | Should -Be 'PASS'
        Should -Invoke -ModuleName LocalCheckSteps Invoke-Logged -Times 1 -Exactly -ParameterFilter { $File -eq 'the-gitleaks' -and $Arguments[0] -eq 'git' -and '--config' -notin $Arguments }
        Mock -ModuleName LocalCheckSteps Invoke-Logged { 1 }
        (Invoke-GitleaksStep $own (New-LogFile)).Status | Should -Be 'FAIL'
    }

    It 'takes the configuration of the project' {
        Mock -ModuleName LocalCheckSteps Get-PinnedTool { 'the-gitleaks' }
        Mock -ModuleName LocalCheckSteps Invoke-Logged { 0 }
        $own = New-RepositoryContext @{ 'tools/gitleaks.toml' = 'x' } @{ GitleaksConfiguration = 'tools/gitleaks.toml' }
        $null = Invoke-GitleaksStep $own (New-LogFile)
        Should -Invoke -ModuleName LocalCheckSteps Invoke-Logged -Times 1 -Exactly -ParameterFilter { ($Arguments -join ' ') -like '*--config*gitleaks.toml*' }
    }

    It 'finds a planted secret' -Tag 'Network' {
        # In two halves, so that the scan of this repository does not find it here
        $secret = 'ghp_' + 'x9Kq2Lw7Rt5Yb3Nm8Vc1Zs6Df4Gh0JpQaWeR'
        $own = New-RepositoryContext @{ 'settings.txt' = "token = `"$secret`"" }
        Push-Location $own.Root
        try
        {
            (Invoke-GitleaksStep $own (New-LogFile)).Status | Should -Be 'FAIL'
        }
        finally
        {
            Pop-Location
        }
    }
}

Describe 'Invoke-DocsCheckStep' {
    It 'runs the check of the repository and fails on findings' {
        Mock -ModuleName LocalCheckSteps Invoke-Logged { 0 }
        (Invoke-DocsCheckStep $Context (New-LogFile)).Status | Should -Be 'PASS'
        Should -Invoke -ModuleName LocalCheckSteps Invoke-Logged -Times 1 -Exactly -ParameterFilter { ($Arguments -join ' ') -like '*Test-Documentation.ps1*' }
        Mock -ModuleName LocalCheckSteps Invoke-Logged { 1 }
        (Invoke-DocsCheckStep $Context (New-LogFile)).Status | Should -Be 'FAIL'
    }
}

Describe 'Invoke-DocsCoverageStep' {
    It 'counts and prints the findings without failing' {
        $repository = New-RepositoryWithOrigin 'coverage'
        $own = New-TestContext (New-TestDefinition) $repository
        Mock -ModuleName LocalCheckSteps Invoke-Logged {
            Add-Content -Path $Log -Value '> pwsh', 'documentation-coverage-check: docs/a.md: covers scripts/x.ps1', 'documentation-coverage-check: 1 finding(s).'
            0
        }
        $output = @(Invoke-DocsCoverageStep $own (New-LogFile) 6>&1)
        $output[-1].Status | Should -Be 'PASS'
        $output[-1].Detail | Should -BeLike '1 to settle before the merge*'
        "$($output[0])" | Should -BeLike '*docs/a.md: covers scripts/x.ps1'
    }

    It 'fails when the check itself fails' {
        $own = New-TestContext (New-TestDefinition) (New-RepositoryWithOrigin 'coverage')
        Mock -ModuleName LocalCheckSteps Invoke-Logged { 2 }
        (Invoke-DocsCoverageStep $own (New-LogFile)).Detail | Should -Be 'exit code 2'
    }
}

Describe 'the steps that compare with the base' {
    BeforeAll {
        $script:BaseStep = 'Invoke-DocsCoverageStep', 'Invoke-ConventionsStep'
    }

    It 'skip <_> in a clone with a remote and without origin/<Base>' -ForEach 'Invoke-DocsCoverageStep', 'Invoke-ConventionsStep' {
        $repository = New-RepositoryWithOrigin 'incomplete'
        git -C $repository branch lower
        $result = & $_ (New-TestContext (New-TestDefinition) $repository -Base 'lower') (New-LogFile)
        $result.Status | Should -Be 'SKIP'
        $result.Detail | Should -BeLike 'origin/lower not found*'
    }

    It 'skip <_> in a repository without a remote and without the branch' -ForEach 'Invoke-DocsCoverageStep', 'Invoke-ConventionsStep' {
        $result = & $_ (New-TestContext (New-TestDefinition) (New-Repository 'steps') -Base 'other') (New-LogFile)
        $result.Status | Should -Be 'SKIP'
        $result.Detail | Should -BeLike 'other not found*'
    }

    It 'pass over an empty change on the base branch of a repository without a remote' {
        $repository = New-Repository 'alone'
        Copy-Item -LiteralPath $script:Scripts -Destination $repository -Recurse
        git -C $repository add --all
        git -C $repository commit --quiet --message scripts
        $context = New-TestContext (New-TestDefinition) $repository
        Push-Location $repository
        try
        {
            foreach ($step in $script:BaseStep)
            {
                $log = New-LogFile
                (& $step $context $log).Status | Should -Be 'PASS' -Because ((Get-Content -LiteralPath $log) -join "`n")
            }
        }
        finally
        {
            Pop-Location
        }
    }
}

Describe 'Invoke-ConventionsStep' {
    It 'compares with the base of the run' {
        $repository = New-RepositoryWithOrigin 'conventions'
        git -C $repository push --quiet origin HEAD:refs/heads/lower 2> $null
        Mock -ModuleName LocalCheckSteps Invoke-Logged { 0 }
        (Invoke-ConventionsStep (New-TestContext (New-TestDefinition) $repository -Base 'lower') (New-LogFile)).Status | Should -Be 'PASS'
        Should -Invoke -ModuleName LocalCheckSteps Invoke-Logged -Times 1 -Exactly -ParameterFilter { ($Arguments -join ' ') -like '*Test-Conventions.ps1 -Path * -Base origin/lower' }
    }
}

Describe 'Invoke-WorkflowTriggersStep' {
    It 'allows the triggers of the project module and names every other one' {
        $own = New-RepositoryContext @{ '.github/workflows/ci.yml' = 'on: push'; '.github/workflows/other.yaml' = 'on: workflow_dispatch' }
        $result = Invoke-WorkflowTriggersStep $own (New-LogFile)
        $result.Status | Should -Be 'PASS'
        $result.Detail | Should -Be '2 workflows'
        Set-RepositoryFile $own.Root '.github/workflows/other.yaml' 'on: push'
        $result = Invoke-WorkflowTriggersStep $own (New-LogFile)
        $result.Status | Should -Be 'FAIL'
        $result.Detail | Should -Be 'other.yaml: push is not allowed'
    }
}

Describe 'Invoke-ActionlintStep' {
    It 'passes without a workflow and needs no tool' {
        Mock -ModuleName LocalCheckSteps Get-PinnedTool { throw 'not needed' }
        (Invoke-ActionlintStep (New-RepositoryContext) (New-LogFile)).Detail | Should -Be 'no workflow'
    }

    It 'gives the pinned ShellCheck to actionlint and turns pyflakes off' {
        Mock -ModuleName LocalCheckSteps Get-PinnedTool { "the $Name" }
        Mock -ModuleName LocalCheckSteps Invoke-Logged { 0 }
        $own = New-RepositoryContext @{ '.github/workflows/ci.yml' = 'on: push' }
        (Invoke-ActionlintStep $own (New-LogFile)).Status | Should -Be 'PASS'
        Should -Invoke -ModuleName LocalCheckSteps Invoke-Logged -Times 1 -Exactly -ParameterFilter {
            $File -eq 'the actionlint' -and ($Arguments -join '|') -eq '-shellcheck=the shellcheck|-pyflakes=' -and $Environment.Contains('SHELLCHECK_OPTS') -and $null -eq $Environment.SHELLCHECK_OPTS
        }
    }

    It 'gives a workflow with a script that does not fit into the pipe to actionlint without ShellCheck' {
        Mock -ModuleName LocalCheckSteps Get-PinnedTool { "the $Name" }
        Mock -ModuleName LocalCheckSteps Invoke-Logged { 0 }
        $long = @('jobs:', '  a:', '    steps:', '      - run: |') + @("          echo '$('x' * 90)'") * 700 + @('      - run: true')
        # Ten spaces before each line make this one longer than the pipe, but actionlint takes them away
        $short = @('jobs:', '  a:', '    steps:', '      - name: b', '        run: |') + @("          echo '$('x' * 20)'") * 140
        $own = New-RepositoryContext @{ '.github/workflows/long.yml' = $long; '.github/workflows/short.yml' = $short }
        $result = Invoke-ActionlintStep $own (New-LogFile)
        $result.Status | Should -Be 'PASS'
        $result.Detail | Should -BeLike 'without ShellCheck*: long.yml'
        Should -Invoke -ModuleName LocalCheckSteps Invoke-Logged -Times 1 -Exactly -ParameterFilter { $Arguments[0] -eq '-shellcheck=' -and $Arguments[-1] -like '*long.yml' -and $Arguments.Count -eq 3 }
        Should -Invoke -ModuleName LocalCheckSteps Invoke-Logged -Times 1 -Exactly -ParameterFilter { $Arguments[0] -eq '-shellcheck=the shellcheck' -and $Arguments[-1] -like '*short.yml' -and $Arguments.Count -eq 3 }

        Mock -ModuleName LocalCheckSteps Invoke-Logged { $Arguments[0] -eq '-shellcheck=' ? 1 : 0 }
        (Invoke-ActionlintStep $own (New-LogFile)).Status | Should -Be 'FAIL'
    }

    It 'ends with a script that does not fit into the pipe' -Tag 'Network' {
        $long = @('on: push', 'jobs:', '  a:', '    runs-on: ubuntu-latest', '    steps:', '      - run: |') + @("          echo '$('x' * 90)'") * 700
        $own = New-RepositoryContext @{ '.github/workflows/long.yml' = $long }
        (Invoke-ActionlintStep $own (New-LogFile)).Status | Should -Be 'PASS'
    }

    It 'fails on a ShellCheck finding in a run step' -Tag 'Network' {
        $own = New-RepositoryContext @{ '.github/workflows/planted.yml' = @('on: workflow_dispatch', 'jobs:', '  planted:', '    runs-on: ubuntu-latest', '    steps:', '      - run: cat $HOME/file') }
        $log = New-LogFile
        Push-Location $own.Root
        try
        {
            (Invoke-ActionlintStep $own $log).Status | Should -Be 'FAIL'
        }
        finally
        {
            Pop-Location
        }
        Get-Content -Raw $log | Should -Match 'planted\.yml.*SC2086'
    }
}

Describe 'Invoke-ShellCheckStep' {
    BeforeEach {
        $script:Shell = New-RepositoryContext @{ 'scripts/a.sh' = 'true'; 'scripts/a.ps1' = 'x'; '.githooks/pre-commit' = 'true'; 'gone.sh' = 'true'; '.gitignore' = 'ignored.sh' }
        Push-Location $Shell.Root
    }

    AfterEach {
        Pop-Location
    }

    It 'reads the tracked and untracked scripts and the hooks, and no ignored, deleted or other file' {
        Remove-Item 'gone.sh'
        Set-Content 'ignored.sh' 'true'
        Set-Content 'new.sh' 'true'
        Mock -ModuleName LocalCheckSteps Get-PinnedTool { 'the-shellcheck' }
        Mock -ModuleName LocalCheckSteps Invoke-Logged { 0 }
        $result = Invoke-ShellCheckStep $Shell (New-LogFile)
        $result.Detail | Should -Be '3 scripts'
        Should -Invoke -ModuleName LocalCheckSteps Invoke-Logged -Times 1 -Exactly -ParameterFilter {
            $File -eq 'the-shellcheck' -and ($Arguments -join ' ') -eq '--norc --external-sources --source-path=SCRIPTDIR --format=gcc .githooks/pre-commit new.sh scripts/a.sh' -and $null -eq $Environment.SHELLCHECK_OPTS
        }
    }

    It 'fails on a finding in <_>' -Tag 'Network' -ForEach 'scripts/planted.sh', '.githooks/planted' {
        Set-RepositoryFile $Shell.Root $_ @('#!/bin/sh', 'cat $1')
        $log = New-LogFile
        (Invoke-ShellCheckStep $Shell $log).Status | Should -Be 'FAIL'
        Get-Content -Raw $log | Should -Match "$([regex]::Escape($_)):2:5: .*SC2086"
    }
}

Describe 'Invoke-ExecutableBitStep' {
    It 'fails for a script and a hook without the mode in the index, and passes once they have it' {
        $own = New-RepositoryContext @{ 'a.sh' = 'true'; '.githooks/pre-commit' = 'true'; 'b.ps1' = 'x' }
        $result = Invoke-ExecutableBitStep $own (New-LogFile)
        $result.Status | Should -Be 'FAIL'
        $result.Detail | Should -Be 'not executable in the index: .githooks/pre-commit, a.sh'
        git -C $own.Root update-index --chmod=+x a.sh .githooks/pre-commit
        $result = Invoke-ExecutableBitStep $own (New-LogFile)
        $result.Status | Should -Be 'PASS'
        $result.Detail | Should -Be '2 scripts'
    }
}

Describe 'Invoke-ScriptAnalyzerStep' {
    It 'runs the PowerShell check and fails on findings' {
        Mock -ModuleName LocalCheckSteps Install-PinnedModule { }
        Mock -ModuleName LocalCheckSteps Invoke-Logged { 1 }
        (Invoke-ScriptAnalyzerStep $Context (New-LogFile)).Status | Should -Be 'FAIL'
        Should -Invoke -ModuleName LocalCheckSteps Invoke-Logged -Times 1 -Exactly -ParameterFilter { ($Arguments -join ' ') -like '*Test-PowerShell.ps1*' }
    }
}

Describe 'Invoke-GitHookTestsStep' {
    It 'skips without bash and fails when a test failed' {
        Mock -ModuleName LocalCheckSteps Find-Bash { $null }
        (Invoke-GitHookTestsStep $Context (New-LogFile)).Status | Should -Be 'SKIP'
        Mock -ModuleName LocalCheckSteps Find-Bash { 'bash' }
        Mock -ModuleName LocalCheckSteps Invoke-Logged { 1 }
        (Invoke-GitHookTestsStep $Context (New-LogFile)).Status | Should -Be 'FAIL'
    }
}

Describe 'the general steps in a run' {
    It 'skip <Step> without a network and fail it on a wrong checksum' -ForEach @(
        @{ Step = 'gitleaks' }, @{ Step = 'actionlint' }, @{ Step = 'ShellCheck' }
    ) {
        $own = New-RepositoryContext @{ '.github/workflows/ci.yml' = 'on: push'; 'a.sh' = 'true' }
        $entry = $own.Definition.Step | Where-Object Name -EQ $Step
        Mock -ModuleName LocalCheckSteps Get-PinnedTool { throw [System.Net.WebException]::new('offline') }
        (Invoke-LocalCheckStep -Context $own -Step $entry 6> $null).Status | Should -Be 'SKIP'
        Mock -ModuleName LocalCheckSteps Get-PinnedTool { throw 'checksum mismatch' }
        (Invoke-LocalCheckStep -Context $own -Step $entry 6> $null).Status | Should -Be 'FAIL'
    }

    It 'belong to the parts that the documentation names' {
        $steps = $Context.Definition.Step
        ($steps | Where-Object { -not $_.Part }).Name | Where-Object { $_ -ne 'Documentation coverage' } | Should -Be @('gitleaks', 'Documentation check', 'Conventions check')
        ($steps | Where-Object Part -EQ 'docs').Name | Should -Be 'Documentation check tests'
        ($steps | Where-Object Part -EQ 'workflows').Name | Should -Be @('Workflow triggers', 'actionlint')
        ($steps | Where-Object Part -EQ 'powershell').Name | Should -Be 'PSScriptAnalyzer'
        ($steps | Where-Object Part -EQ 'shell').Name | Should -Be @('ShellCheck', 'Executable bits')
        ($steps | Where-Object Part -EQ 'pester').Name | Should -Be 'Pester'
        ($steps | Where-Object Part -EQ 'hooks').Name | Should -Be 'Git hook tests'
    }
}

Describe 'Find-Bash' {
    It 'does not take a function of the session for the program' {
        $expected = Find-Bash
        function global:git { }
        function global:bash { }
        try
        {
            Find-Bash | Should -Be $expected
        }
        finally
        {
            Remove-Item -Path Function:git, Function:bash
        }
    }

    # Find-Bash branches on the read-only $IsWindows, so each platform runs its own branch.
    Context 'on Windows' -Skip:(-not $IsWindows) {
        BeforeEach {
            $script:Wsl = Join-Path $TestDrive 'System32/bash.exe'
            Mock -ModuleName LocalCheckSteps Get-Command { [pscustomobject]@{ Source = $script:Wsl } } -ParameterFilter { $Name -eq 'bash' }
        }

        It 'finds the bash of Git for Windows next to <Git>/cmd/git.exe and not the one of WSL' {
            $bash = Join-Path $TestDrive 'GitCmd/bin/bash.exe'
            New-Item -ItemType File -Path $bash -Force | Out-Null
            $git = Join-Path $TestDrive 'GitCmd/cmd/git.exe'
            Mock -ModuleName LocalCheckSteps Get-Command { [pscustomobject]@{ Source = $git } } -ParameterFilter { $Name -eq 'git' }
            Find-Bash | Should -Be (Resolve-Path $bash).Path
        }

        It 'finds the bash of Git for Windows next to <Git>/mingw64/bin/git.exe' {
            $bash = Join-Path $TestDrive 'GitMingw/bin/bash.exe'
            New-Item -ItemType File -Path $bash -Force | Out-Null
            $git = Join-Path $TestDrive 'GitMingw/mingw64/bin/git.exe'
            Mock -ModuleName LocalCheckSteps Get-Command { [pscustomobject]@{ Source = $git } } -ParameterFilter { $Name -eq 'git' }
            Find-Bash | Should -Be (Resolve-Path $bash).Path
        }

        It 'finds none when git has no bash next to it, even with the one of WSL on PATH' {
            $git = Join-Path $TestDrive 'GitBare/cmd/git.exe'
            New-Item -ItemType File -Path $git -Force | Out-Null
            Mock -ModuleName LocalCheckSteps Get-Command { [pscustomobject]@{ Source = $git } } -ParameterFilter { $Name -eq 'git' }
            Find-Bash | Should -BeNullOrEmpty
        }

        It 'finds none without git' {
            Mock -ModuleName LocalCheckSteps Get-Command { $null } -ParameterFilter { $Name -eq 'git' }
            Find-Bash | Should -BeNullOrEmpty
        }
    }

    Context 'off Windows' -Skip:$IsWindows {
        It 'takes the bash on PATH' {
            Mock -ModuleName LocalCheckSteps Get-Command { [pscustomobject]@{ Source = '/usr/bin/bash' } } -ParameterFilter { $Name -eq 'bash' }
            Find-Bash | Should -Be '/usr/bin/bash'
        }

        It 'finds none without a bash on PATH' {
            Mock -ModuleName LocalCheckSteps Get-Command { $null } -ParameterFilter { $Name -eq 'bash' }
            Find-Bash | Should -BeNullOrEmpty
        }
    }
}
