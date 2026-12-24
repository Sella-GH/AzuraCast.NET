#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    . (Join-Path $PSScriptRoot '../LocalCheckTestHelpers.ps1')
    $script:Command = Get-Command (Join-Path $script:Scripts 'Invoke-LocalCheck.ps1')

    # A clone of its own with the scripts of this repository, whose general steps are replaced by the steps Own and Slow of the project
    # The step Own runs the script block of Action, or returns Result, and the part of the step Slow waits for its name
    function script:New-CheckRepository([string]$Result = 'PASS', [string]$MaySkip = '', [string]$Action = "[pscustomobject]@{ Status = '$Result'; Detail = '' }")
    {
        $repository = New-RepositoryWithOrigin 'entry'
        New-Item -ItemType Directory -Path (Join-Path $repository 'scripts') | Out-Null
        Get-ChildItem -LiteralPath $script:Scripts -File | Copy-Item -Destination (Join-Path $repository 'scripts')
        Set-RepositoryFile $repository 'scripts/LocalCheckSteps.psm1' 'function Get-LocalCheckGeneralStep { param($Root) }'
        Set-RepositoryFile $repository 'scripts/LocalCheckProject.psm1' @"
function Get-LocalCheckProject
{
    return @{
        Name = 'entry'
        Part = @(@{ Name = 'slow'; OnRequest = `$true })
        Path = @(@{ Pattern = '*' })
        Step = @(
            @{ Name = 'Own'; MaySkip = '$MaySkip'; Action = { $Action } }
            @{ Name = 'Slow'; Part = 'slow'; Action = { [pscustomobject]@{ Status = 'PASS'; Detail = '' } } }
        )
    }
}
"@
        git -C $repository checkout --quiet -b feature
        git -C $repository add --all
        git -C $repository commit --quiet --message check

        return $repository
    }

    function script:Invoke-Check([string]$Repository, [string[]]$Argument = @(), [string]$WorkingDirectory = $TestDrive)
    {
        $saved = $env:LOCAL_CHECK_ROOT
        $env:LOCAL_CHECK_ROOT = Join-Path $TestDrive 'storage'
        try
        {
            $run = Invoke-ChildScript (Join-Path $Repository 'scripts/Invoke-LocalCheck.ps1') $Argument $WorkingDirectory
        }
        finally
        {
            $env:LOCAL_CHECK_ROOT = $saved
        }

        return [pscustomobject]@{ ExitCode = $run.ExitCode; Text = ($run.Line -join "`n") -replace '\x1b\[[0-9;]*m', '' }
    }

    function script:Test-Pushed([string]$Repository)
    {
        return [bool](git -C $Repository ls-remote origin refs/heads/feature)
    }
}

Describe 'The parameters of Invoke-LocalCheck.ps1' {
    It 'are the documented ones' {
        $own = $Command.Parameters.Keys | Where-Object { $_ -notin [System.Management.Automation.PSCmdlet]::CommonParameters }
        @($own | Sort-Object) | Should -Be @('Base', 'Part', 'PostStatus', 'Push', 'Strict')
    }

    It 'refuse -Push with -PostStatus' {
        { & $Command.Path -PostStatus -Push } | Should -Throw -ErrorId 'AmbiguousParameterSet,Invoke-LocalCheck.ps1'
    }

    It 'take no list of parts with a space, which pwsh -File splits' {
        # The error ID and not the text, which PowerShell writes in the language of the machine
        { & $Command.Path -Part 'docs,' 'shell' } | Should -Throw -ErrorId 'PositionalParameterNotFound,Invoke-LocalCheck.ps1'
    }
}

Describe 'A run of Invoke-LocalCheck.ps1' {
    It 'refuses an unknown part before it runs a step' {
        $run = Invoke-Check (New-CheckRepository) @('-Part', 'auto,everything')
        $run.ExitCode | Should -Be 1
        $run.Text | Should -BeLike '*-Part takes the parts*'
        $run.Text | Should -Not -BeLike '*==>*'
    }

    It 'writes a stamp and pushes the branch after a passed run' {
        $repository = New-CheckRepository
        $run = Invoke-Check $repository @('-Push')
        $run.ExitCode | Should -Be 0 -Because $run.Text
        $run.Text | Should -BeLike '*Local check OK.*Stamp written: *Pushed * to feature on origin.*'
        Test-Pushed $repository | Should -BeTrue
    }

    It 'pushes nothing and leaves no stamp after a skip that the project does not allow' {
        $repository = New-CheckRepository 'SKIP'
        $run = Invoke-Check $repository @('-Push')
        $run.ExitCode | Should -Be 1
        $run.Text | Should -BeLike '*1 step(s) did not run: Own.*No stamp: 1 step(s) did not pass: Own.*Not pushed: the run wrote no stamp.*'
        Test-Pushed $repository | Should -BeFalse
        Test-Path -LiteralPath (Join-Path $repository '.git/local-check') | Should -BeFalse
        (Invoke-Check $repository @('-PostStatus')).Text | Should -BeLike '*No status posted: the local check has not passed*'
    }

    It 'pushes after a skip that the project allows, and names the step' {
        $repository = New-CheckRepository 'SKIP' 'it needs a device'
        $run = Invoke-Check $repository @('-Push')
        $run.ExitCode | Should -Be 0 -Because $run.Text
        $run.Text | Should -BeLike '*1 step(s) did not run: Own.*Skipped, so name it in the pull request: Own.*'
        Test-Pushed $repository | Should -BeTrue
    }

    It 'fails with -Strict on a skip that the project allows' {
        $run = Invoke-Check (New-CheckRepository 'SKIP' 'it needs a device') @('-Strict')
        $run.ExitCode | Should -Be 1
        $run.Text | Should -BeLike '*Local check FAILED: 1 step(s): Own.*'
    }

    It 'pushes nothing after a failure and removes the stamp of an earlier run' {
        $repository = New-CheckRepository
        (Invoke-Check $repository).ExitCode | Should -Be 0
        @(Get-ChildItem -LiteralPath (Join-Path $repository '.git/local-check')) | Should -HaveCount 1
        Set-RepositoryFile $repository 'left.txt' 'x'
        Set-RepositoryFile $repository 'scripts/LocalCheckSteps.psm1' 'function Get-LocalCheckGeneralStep { param($Root) @{ Name = ''Broken''; Action = { throw ''it broke'' } } }'
        $run = Invoke-Check $repository @('-Push')
        $run.ExitCode | Should -Be 1
        @(Get-ChildItem -LiteralPath (Join-Path $repository '.git/local-check')) | Should -HaveCount 0
        Test-Pushed $repository | Should -BeFalse
    }

    It 'fails and pushes nothing when an action ends the run with <Name>' -ForEach @(
        @{ Name = 'exit 0'; Action = 'exit 0' }
        @{ Name = 'a break to a label'; Action = 'break outer' }
    ) {
        $repository = New-CheckRepository -Action $Action
        $run = Invoke-Check $repository @('-Push')
        $run.ExitCode | Should -Be 1 -Because $run.Text
        $run.Text | Should -BeLike '*Local check FAILED: the last step ended the whole run*'
        Test-Pushed $repository | Should -BeFalse
        Test-Path -LiteralPath (Join-Path $repository '.git/local-check') | Should -BeFalse
    }

    It 'refuses to push <Case> before it runs a step' -ForEach @(
        @{ Case = 'the base branch'; Prepare = { git -C $repository checkout --quiet main; git -C $repository merge --quiet feature }; Message = 'main is the branch that the change is compared with' }
        @{ Case = 'a detached HEAD'; Prepare = { git -C $repository checkout --quiet --detach }; Message = 'HEAD is detached' }
    ) {
        $repository = New-CheckRepository
        . $Prepare
        $main = git -C $repository rev-parse origin/main
        $run = Invoke-Check $repository @('-Push')
        $run.ExitCode | Should -Be 1
        $run.Text | Should -BeLike "*Not pushed: $Message*"
        $run.Text | Should -Not -BeLike '*==>*'
        @(git -C $repository ls-remote origin refs/heads/main)[0] | Should -BeLike "$main*"
    }

    It 'pushes nothing when only a run in another worktree wrote a stamp for the commit' {
        $repository = New-CheckRepository -Action @'
$folder = Join-Path $Context.Root '.git/local-check'
        $null = New-Item -ItemType Directory -Path $folder -Force
        $head = git -C $Context.Root rev-parse HEAD
        @{ tree = 'x'; head = $head; base = 'main'; parts = @(); pester = @(); skipped = @(); passedAt = '2026-01-02T03:04:05+00:00'; steps = @() } | ConvertTo-Json | Set-Content (Join-Path $folder "$head.json")
        [pscustomobject]@{ Status = 'SKIP'; Detail = '' }
'@.Insert(0, 'param($Context) ')
        $run = Invoke-Check $repository @('-Push')
        $run.ExitCode | Should -Be 1
        $run.Text | Should -BeLike '*Not pushed: the run wrote no stamp.*'
        Test-Pushed $repository | Should -BeFalse
        # A failed run says that the commit is bad, so it takes that stamp away too
        (Invoke-Check $repository @('-Strict')).ExitCode | Should -Be 1
        @(Get-ChildItem -LiteralPath (Join-Path $repository '.git/local-check')) | Should -HaveCount 0
    }

    It 'passes on the base branch and on another one in a repository without a remote, and refuses -Push and -PostStatus' {
        $repository = New-CheckRepository
        git -C $repository remote remove origin
        foreach ($branch in 'feature', 'main')
        {
            git -C $repository checkout --quiet $branch
            if ($branch -eq 'main')
            {
                git -C $repository merge --quiet feature
            }
            $run = Invoke-Check $repository
            $run.ExitCode | Should -Be 0 -Because $run.Text
            $run.Text | Should -BeLike '*against main*Local check OK.*Stamp written: *'
        }
        $push = Invoke-Check $repository @('-Push')
        $push.ExitCode | Should -Be 1
        $push.Text | Should -BeLike '*Not pushed: the repository has no remote*'
        $push.Text | Should -Not -BeLike '*==>*'
        $status = Invoke-Check $repository @('-PostStatus')
        $status.ExitCode | Should -Be 1
        $status.Text | Should -BeLike '*No status posted: the repository has no remote*'
    }

    It 'refuses to start from a folder of another repository, also with -PostStatus' {
        $repository = New-CheckRepository
        $other = New-Repository 'caller'
        foreach ($argument in @(), @('-PostStatus'))
        {
            $run = Invoke-Check $repository $argument $other
            $run.ExitCode | Should -Be 1
            $run.Text | Should -BeLike "*Nothing was checked: this script checks the repository *$(Split-Path -Leaf $repository), but the current folder belongs to *$(Split-Path -Leaf $other).*"
            $run.Text | Should -Not -BeLike '*==>*'
        }
        (Invoke-Check $repository @() $repository).ExitCode | Should -Be 0
    }

    It 'reads its modules again in a second run of the same session' {
        $repository = New-CheckRepository
        $session = Join-Path $TestDrive 'session.ps1'
        # Between the two runs the general steps get one that fails
        Set-Content -LiteralPath $session -Value @'
param($Repository)
& "$Repository/scripts/Invoke-LocalCheck.ps1"
"first: $LASTEXITCODE"
Set-Content "$Repository/scripts/LocalCheckSteps.psm1" 'function Get-LocalCheckGeneralStep { param($Root) @{ Name = "New"; Action = { throw "it broke" } } }'
& "$Repository/scripts/Invoke-LocalCheck.ps1"
"second: $LASTEXITCODE"
'@
        $saved = $env:LOCAL_CHECK_ROOT
        $env:LOCAL_CHECK_ROOT = Join-Path $TestDrive 'storage'
        try
        {
            $text = (Invoke-ChildScript $session @($repository)).Line -join "`n"
        }
        finally
        {
            $env:LOCAL_CHECK_ROOT = $saved
        }
        $text | Should -BeLike '*first: 0*FAILED: 1 step(s): New.*second: 1*'
    }

    It 'runs a part that waits for its name next to those of the change' {
        $repository = New-CheckRepository
        (Invoke-Check $repository).Text | Should -Not -BeLike '*==> Slow*'
        (Invoke-Check $repository @('-Part', 'auto,slow')).Text | Should -BeLike '*==> Own*==> Slow*'
    }
}
