#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    . (Join-Path $PSScriptRoot '../LocalCheckTestHelpers.ps1')
    Import-ScriptModule 'LocalCheckDefinition', 'LocalCheckRun', 'LocalCheckStamp'

    $script:Every = @('docs', 'workflows', 'powershell', 'shell', 'pester', 'hooks', 'build', 'package')

    function script:New-ChangedRepository([string[]]$ChangedPath = @('docs/a.md'))
    {
        $repository = New-Repository 'stamp'
        git -C $repository update-ref refs/remotes/origin/main HEAD
        Add-RepositoryCommit $repository $ChangedPath

        return $repository
    }

    function script:New-Row([string]$Status = 'PASS', [string]$MaySkip = '')
    {
        return @(
            [pscustomobject]@{ Step = 'gitleaks'; Status = 'PASS'; MaySkip = '' }
            [pscustomobject]@{ Step = 'Smoke test'; Status = $Status; MaySkip = $MaySkip }
        )
    }

    # Writes the stamp of a run with these parts and rows, which are all that the run chose, and returns the message
    function script:Write-Stamp([string]$Repository, [object[]]$Row = (New-Row), [string[]]$Part = $script:Every, [string[]]$PesterFolder = @('tests/scripts'), [string]$Base = 'main', $Before = (Get-LocalCheckState -Path $Repository))
    {
        $context = New-TestContext (New-TestDefinition) $Repository $Part $PesterFolder $Base
        $context.StepName = $Row.Step

        return (Write-LocalCheckStamp -Context $context -Before $Before -Row $Row).Message
    }

    function script:Get-Stamp([string]$Repository)
    {
        return Get-LocalCheckStamp -Root $Repository -Commit (git -C $Repository rev-parse HEAD)
    }
}

Describe 'Get-LocalCheckState' {
    It 'reports HEAD, its tree and a clean working tree' {
        $repository = New-Repository 'state' @{ '.gitignore' = 'out/' }
        Set-RepositoryFile $repository 'out/a.txt' 'x'
        $state = Get-LocalCheckState -Path $repository
        $state.Head | Should -Be (git -C $repository rev-parse HEAD)
        $state.Tree | Should -Be (git -C $repository rev-parse 'HEAD^{tree}')
        $state.Clean | Should -BeTrue
    }

    It 'reports an untracked, a staged and a changed file as not clean' {
        $repository = New-Repository 'state'
        Set-RepositoryFile $repository 'new.txt' 'x'
        (Get-LocalCheckState -Path $repository).Clean | Should -BeFalse
        git -C $repository add new.txt
        (Get-LocalCheckState -Path $repository).Clean | Should -BeFalse
        git -C $repository commit --quiet --message two
        Set-RepositoryFile $repository 'new.txt' 'y'
        (Get-LocalCheckState -Path $repository).Clean | Should -BeFalse
    }

    It 'has no HEAD in a repository without a commit' {
        $path = Join-Path $TestDrive 'unborn'
        git init --quiet $path
        (Get-LocalCheckState -Path $path).Head | Should -Be ''
    }
}

Describe 'Get-LocalCheckStampPath' {
    It 'is in the Git directory that the worktrees of a clone share' {
        $repository = New-Repository 'general'
        $head = git -C $repository rev-parse HEAD
        $worktree = "$repository-worktree"
        git -C $repository worktree add --quiet --detach $worktree 2> $null
        $path = Get-LocalCheckStampPath -Root $repository -Commit $head
        [System.IO.Path]::GetFullPath($path) | Should -Be ([System.IO.Path]::GetFullPath((Get-LocalCheckStampPath -Root $worktree -Commit $head)))
        $path.Replace('\', '/') | Should -BeLike "*/.git/local-check/$head.json" # test-graph: allow-data - The stamp is in the Git directory.
    }

    It 'refuses <_>, which is no full commit name' -ForEach 'HEAD', '../x', 'abc123' {
        { Get-LocalCheckStampPath -Root $Root -Commit $_ } | Should -Throw -ExpectedMessage '*not a full commit name*'
    }
}

Describe 'Write-LocalCheckStamp' {
    It 'writes what a passed run checked' {
        $repository = New-ChangedRepository
        Write-Stamp $repository | Should -BeLike 'Stamp written: *'
        $stamp = Get-Stamp $repository
        $stamp.tree | Should -Be (git -C $repository rev-parse 'HEAD^{tree}')
        $stamp.head | Should -Be (git -C $repository rev-parse HEAD)
        $stamp.base | Should -Be 'main'
        $stamp.parts | Should -Be $Every
        $stamp.pester | Should -Be @('tests/scripts')
        @($stamp.skipped) | Should -HaveCount 0
        $stamp.passedAt | Should -BeOfType ([System.DateTimeOffset])
        @($stamp.steps)[1].step | Should -Be 'Smoke test'
        (Get-LocalCheckState -Path $repository).Clean | Should -BeTrue
    }

    It 'writes no stamp when a step ended with <_>' -ForEach 'FAIL', 'SKIP' {
        $repository = New-ChangedRepository
        Write-Stamp $repository (New-Row $_) | Should -Be 'No stamp: 1 step(s) did not pass: Smoke test.'
        Get-Stamp $repository | Should -BeNullOrEmpty
    }

    It 'writes a stamp that names the step when the project allows the skip' {
        $repository = New-ChangedRepository
        Write-Stamp $repository (New-Row 'SKIP' 'it needs a device') | Should -BeLike "Stamp written: *`nSkipped, so name it in the pull request: Smoke test."
        (Get-Stamp $repository).skipped | Should -Be @('Smoke test')
    }

    It 'says whether it wrote the stamp, also when a run in another worktree wrote one for the commit' {
        $repository = New-ChangedRepository
        $context = New-TestContext (New-TestDefinition) $repository
        $context.StepName = (New-Row).Step
        $before = Get-LocalCheckState -Path $repository
        (Write-LocalCheckStamp -Context $context -Before $before -Row (New-Row)).Written | Should -BeTrue
        (Write-LocalCheckStamp -Context $context -Before $before -Row (New-Row 'SKIP')).Written | Should -BeFalse
        Get-Stamp $repository | Should -Not -BeNullOrEmpty
    }

    It 'writes no stamp when a step of the run left no row' {
        $repository = New-ChangedRepository
        $context = New-TestContext (New-TestDefinition) $repository
        $context.StepName = @('gitleaks', 'Lost', 'Smoke test', 'Clean working tree')
        $stamp = Write-LocalCheckStamp -Context $context -Before (Get-LocalCheckState -Path $repository) -Row (New-Row)
        $stamp.Written | Should -BeFalse
        $stamp.Message | Should -Be 'No stamp: 2 step(s) left no result: Lost, Clean working tree.'
        Get-Stamp $repository | Should -BeNullOrEmpty
    }

    It 'writes no stamp for a failed step that may be skipped' {
        Write-Stamp (New-ChangedRepository) (New-Row 'FAIL' 'it needs a device') | Should -BeLike 'No stamp: 1 step(s)*'
    }

    It 'writes no stamp when <Case>' -ForEach @(
        @{ Case = 'the working tree was not clean before the run'; Early = $true; Message = 'No stamp: the working tree held uncommitted changes*' }
        @{ Case = 'the run left a file behind'; Early = $false; Message = 'No stamp: the working tree or HEAD changed during the run*' }
    ) {
        $repository = New-ChangedRepository
        $clean = Get-LocalCheckState -Path $repository
        Set-RepositoryFile $repository 'new.txt' 'x'
        $before = if ($Early) { Get-LocalCheckState -Path $repository } else { $clean }
        Write-Stamp $repository -Before $before | Should -BeLike $Message
        Get-Stamp $repository | Should -BeNullOrEmpty
    }

    It 'writes no stamp when HEAD moved during the run' {
        $repository = New-ChangedRepository
        $before = Get-LocalCheckState -Path $repository
        Add-RepositoryCommit $repository @('docs/b.md')
        Write-Stamp $repository -Before $before | Should -BeLike 'No stamp: the working tree or HEAD changed during the run*'
    }

    It 'names the parts that the change needs and the run did not have' {
        $repository = New-ChangedRepository @('src/a.cs', 'scripts/a.json')
        $message = Write-Stamp $repository -Part 'docs' -PesterFolder 'tests/scripts/PathGlob'
        $message | Should -BeLike "Stamp written: *`nThe run does not cover the change yet. Missing: parts build (the change against origin/main)."
        Write-Stamp $repository | Should -Not -BeLike '*Missing*'
    }

    It 'judges the change against the base of a stacked layer' {
        $repository = New-ChangedRepository @('src/lower.cs')
        git -C $repository update-ref refs/remotes/origin/lower HEAD
        Add-RepositoryCommit $repository @('docs/top.md')
        Write-Stamp $repository -Part @() | Should -BeLike '*Missing: parts build*'
        Write-Stamp $repository -Part @() -Base 'lower' | Should -Not -BeLike '*Missing*'
        (Get-Stamp $repository).base | Should -Be 'lower'
    }

    It 'keeps the newest 50 stamps' {
        $repository = New-ChangedRepository
        $folder = Split-Path -Parent (Get-LocalCheckStampPath -Root $repository -Commit (git -C $repository rev-parse HEAD))
        New-Item -ItemType Directory -Path $folder | Out-Null
        foreach ($i in 1..55)
        {
            $old = Join-Path $folder ('{0:d40}.json' -f $i)
            Set-Content -LiteralPath $old -Value '{}'
            (Get-Item -LiteralPath $old).LastWriteTimeUtc = [System.TimeProvider]::System.GetUtcNow().AddDays(-$i).UtcDateTime
        }
        $null = Write-Stamp $repository
        @(Get-ChildItem -LiteralPath $folder) | Should -HaveCount 50
        Get-Stamp $repository | Should -Not -BeNullOrEmpty
    }
}

Describe 'Remove-LocalCheckStamp' {
    It 'deletes the stamp of the commit alone and accepts that there is none' {
        $repository = New-ChangedRepository
        $null = Write-Stamp $repository
        $first = git -C $repository rev-parse HEAD
        Add-RepositoryCommit $repository @('docs/b.md')
        $null = Write-Stamp $repository
        Remove-LocalCheckStamp -Root $repository -Commit $first
        Get-LocalCheckStamp -Root $repository -Commit $first | Should -BeNullOrEmpty
        Get-Stamp $repository | Should -Not -BeNullOrEmpty
        { Remove-LocalCheckStamp -Root $repository -Commit $first; Remove-LocalCheckStamp -Root $repository -Commit '' } | Should -Not -Throw
    }
}

Describe 'Get-LocalCheckStamp' {
    BeforeEach {
        $script:Repository = New-ChangedRepository
        $null = Write-Stamp $Repository
        $script:File = Get-LocalCheckStampPath -Root $Repository -Commit (git -C $Repository rev-parse HEAD)
    }

    It 'finds nothing in a file with the text <_>' -ForEach 'not json', '{ "tree": "x" }', 'null', '' {
        Set-Content -LiteralPath $File -Value $_
        Get-Stamp $Repository | Should -BeNullOrEmpty
    }

    It 'finds nothing in a stamp without the key <_>' -ForEach 'tree', 'head', 'base', 'parts', 'pester', 'skipped', 'passedAt', 'steps' {
        $stamp = Get-Content -Raw -LiteralPath $File | ConvertFrom-Json
        $stamp.PSObject.Properties.Remove($_)
        $stamp | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath $File
        Get-Stamp $Repository | Should -BeNullOrEmpty
    }

    It 'reads the time of the run' {
        ((Get-Stamp $Repository).passedAt - [System.TimeProvider]::System.GetUtcNow()).Duration() | Should -BeLessThan ([timespan]::FromMinutes(5))
    }

    It 'finds nothing in a stamp whose time is no time' {
        $stamp = Get-Content -Raw -LiteralPath $File | ConvertFrom-Json
        $stamp.passedAt = 'yesterday'
        $stamp | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath $File
        Get-Stamp $Repository | Should -BeNullOrEmpty
    }

    It 'takes no parameter of ConvertFrom-Json that PowerShell 7.4 lacks' {
        $read = Get-Stamp $Repository
        Mock -ModuleName LocalCheckStamp ConvertFrom-Json { $read }
        Get-Stamp $Repository | Should -Not -BeNullOrEmpty
        Should -Not -Invoke -ModuleName LocalCheckStamp ConvertFrom-Json -ParameterFilter { $null -ne $DateKind }
    }

    It 'hides no error but that of a broken file' {
        Mock -ModuleName LocalCheckStamp ConvertFrom-Json { throw [System.InvalidOperationException]::new('a defect') }
        { Get-Stamp $Repository } | Should -Throw -ExpectedMessage 'a defect'
    }

    It 'finds nothing in the stamp of another commit' {
        Add-RepositoryCommit $Repository @('docs/b.md')
        Copy-Item -LiteralPath $File -Destination (Get-LocalCheckStampPath -Root $Repository -Commit (git -C $Repository rev-parse HEAD))
        Get-Stamp $Repository | Should -BeNullOrEmpty
    }
}
