#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'LocalCheckPush'

    # Takes the lease as the run does before its first step, runs the push and returns its exit code with the lines it printed
    function script:Invoke-Push([string]$Repository, $Lease = (Get-LocalCheckPushLease -Root $Repository), [string]$Commit = (git -C $Repository rev-parse HEAD))
    {
        $output = @(Invoke-LocalCheckPush -Root $Repository -Lease $Lease -Commit $Commit 6>&1)
        return [pscustomobject]@{
            ExitCode = [int]($output | Where-Object { $_ -is [int] } | Select-Object -Last 1)
            Text = (@($output | Where-Object { $_ -isnot [int] } | ForEach-Object { "$_" }) -join "`n")
        }
    }

    function script:Get-Problem([string]$Repository, [string]$Base = 'main')
    {
        return Get-LocalCheckPushProblem -Root $Repository -Lease (Get-LocalCheckPushLease -Root $Repository) -Base $Base
    }

    # A clone on the branch feature, which origin holds too
    function script:New-PushedRepository([string]$Name)
    {
        $repository = New-RepositoryWithOrigin $Name
        git -C $repository checkout --quiet -b feature
        Add-RepositoryCommit $repository @('docs/a.md')
        git -C $repository push --quiet origin feature 2> $null

        return $repository
    }

    # Someone else adds a commit to a branch of origin, and this clone fetches it
    function script:Add-ForeignCommit([string]$Repository, [string]$Branch = 'feature')
    {
        $other = "$Repository-other"
        git clone --quiet --branch $Branch (git -C $Repository remote get-url origin) $other 2> $null
        git -C $other config user.name other
        git -C $other config user.email other@example.test
        git -C $other config commit.gpgsign false
        Add-RepositoryCommit $other @('docs/theirs.md')
        git -C $other push --quiet origin $Branch 2> $null
        git -C $Repository fetch --quiet origin
    }

    function script:Get-OriginBranch([string]$Repository, [string]$Branch)
    {
        return git --git-dir (git -C $Repository remote get-url origin) rev-parse "refs/heads/$Branch"
    }
}

Describe 'Get-LocalCheckPushLease' {
    It 'names the branch and its commit on origin as this clone sees it' {
        $repository = New-RepositoryWithOrigin 'lease'
        git -C $repository checkout --quiet -b feature
        Add-RepositoryCommit $repository @('docs/a.md')
        (Invoke-Push $repository).ExitCode | Should -Be 0

        $lease = Get-LocalCheckPushLease -Root $repository

        $lease.Branch | Should -Be 'feature'
        $lease.RemoteHead | Should -Be (git -C $repository rev-parse 'origin/feature')
    }

    It 'leaves the remote head empty for a branch that origin does not hold' {
        $repository = New-RepositoryWithOrigin 'lease-new'
        git -C $repository checkout --quiet -b feature
        (Get-LocalCheckPushLease -Root $repository).RemoteHead | Should -Be ''
    }

    It 'leaves the branch empty for a detached HEAD' {
        $repository = New-RepositoryWithOrigin 'lease-detached'
        git -C $repository checkout --quiet --detach
        (Get-LocalCheckPushLease -Root $repository).Branch | Should -Be ''
    }
}

Describe 'Get-LocalCheckPushProblem' {
    It 'finds none for a new branch, a branch with new commits and a rebased one' {
        $repository = New-RepositoryWithOrigin 'fine'
        git -C $repository checkout --quiet -b feature
        Get-Problem $repository | Should -Be ''
        $repository = New-PushedRepository 'fine'
        Add-RepositoryCommit $repository @('docs/b.md')
        Get-Problem $repository | Should -Be ''
        git -C $repository push --quiet origin feature 2> $null
        git -C $repository commit --quiet --amend --message rewritten
        Get-Problem $repository | Should -Be ''
    }

    It 'refuses a detached HEAD' {
        $repository = New-RepositoryWithOrigin 'detached'
        git -C $repository checkout --quiet --detach
        Get-Problem $repository | Should -BeLike 'HEAD is detached.*'
    }

    It 'refuses the base branch and the default branch of origin' {
        $repository = New-RepositoryWithOrigin 'main'
        git --git-dir (git -C $repository remote get-url origin) symbolic-ref HEAD refs/heads/main
        Get-Problem $repository | Should -BeLike 'main is the branch that the change is compared with.*'
        Get-Problem $repository 'lower' | Should -BeLike 'main is the default branch of origin.*'
    }

    It 'refuses a branch on which origin has a commit of someone else that was only fetched' {
        $repository = New-PushedRepository 'foreign'
        Add-ForeignCommit $repository
        Add-RepositoryCommit $repository @('docs/mine.md')
        $theirs = Get-OriginBranch $repository 'feature'
        Get-Problem $repository | Should -BeLike "origin/feature is at $($theirs.Substring(0, 12)), which this branch never held*"
        git -C $repository config core.logAllRefUpdates false
        Get-Problem $repository | Should -BeLike 'origin/feature is at*'
    }

    It 'accepts the commit of someone else once the branch took it over, also after a rebase dropped its merge' {
        $repository = New-PushedRepository 'merged'
        Add-RepositoryCommit $repository @('docs/mine.md')
        Add-ForeignCommit $repository
        git -C $repository merge --quiet --no-edit origin/feature
        Get-Problem $repository | Should -Be ''
        git -C $repository reset --quiet --hard 'HEAD~1'
        git -C $repository merge-base --is-ancestor origin/feature HEAD
        $LASTEXITCODE | Should -Be 1
        Get-Problem $repository | Should -Be ''
    }

    It 'refuses when origin does not answer' {
        $repository = New-RepositoryWithOrigin 'silent'
        git -C $repository checkout --quiet -b feature
        git -C $repository remote set-url origin (Join-Path $TestDrive 'does-not-exist.git')
        Get-Problem $repository | Should -BeLike 'origin did not name its default branch*'
    }
}

Describe 'Invoke-LocalCheckPush' {
    It 'pushes a new branch and sets its upstream' {
        $repository = New-RepositoryWithOrigin 'push'
        git -C $repository checkout --quiet -b feature
        Add-RepositoryCommit $repository @('docs/a.md')

        $run = Invoke-Push $repository

        $run.ExitCode | Should -Be 0
        $run.Text | Should -Be "Pushed $((git -C $repository rev-parse HEAD).Substring(0, 12)) to feature on origin."
        git -C $repository rev-parse 'origin/feature' | Should -Be (git -C $repository rev-parse HEAD)
        git -C $repository config branch.feature.remote | Should -Be 'origin'
        git -C $repository config branch.feature.merge | Should -Be 'refs/heads/feature'
    }

    It 'moves only the branch of the same name when the branch tracks main and push.default is upstream' {
        $repository = New-RepositoryWithOrigin 'tracking'
        git -C $repository config push.default upstream
        git -C $repository checkout --quiet -b feature --track origin/main
        $main = Get-OriginBranch $repository 'main'
        Add-RepositoryCommit $repository @('docs/a.md')

        (Invoke-Push $repository).ExitCode | Should -Be 0

        Get-OriginBranch $repository 'main' | Should -Be $main
        Get-OriginBranch $repository 'feature' | Should -Be (git -C $repository rev-parse HEAD)
        git -C $repository config branch.feature.merge | Should -Be 'refs/heads/feature'
    }

    It 'pushes no tag, even with push.followTags' {
        $repository = New-RepositoryWithOrigin 'tags'
        git -C $repository config push.followTags true
        git -C $repository checkout --quiet -b feature
        Add-RepositoryCommit $repository @('docs/a.md')
        git -C $repository tag --annotate v1.0.0 --message 'Not to be published'

        (Invoke-Push $repository).ExitCode | Should -Be 0

        git -C $repository ls-remote --tags origin | Should -BeNullOrEmpty
    }

    It 'pushes the checked commit and not a later one' {
        $repository = New-RepositoryWithOrigin 'later'
        git -C $repository checkout --quiet -b feature
        Add-RepositoryCommit $repository @('docs/a.md')
        $checked = git -C $repository rev-parse HEAD
        Add-RepositoryCommit $repository @('docs/unchecked.md')

        (Invoke-Push $repository -Commit $checked).ExitCode | Should -Be 0

        Get-OriginBranch $repository 'feature' | Should -Be $checked
    }

    It 'accepts a branch that origin already holds' {
        $repository = New-RepositoryWithOrigin 'again'
        git -C $repository checkout --quiet -b feature
        Add-RepositoryCommit $repository @('docs/a.md')
        (Invoke-Push $repository).ExitCode | Should -Be 0
        Add-RepositoryCommit $repository @('docs/b.md')

        (Invoke-Push $repository).ExitCode | Should -Be 0

        git -C $repository rev-parse 'origin/feature' | Should -Be (git -C $repository rev-parse HEAD)
    }

    It 'pushes a branch that a rebase rewrote' {
        $repository = New-RepositoryWithOrigin 'rewritten'
        git -C $repository checkout --quiet -b feature
        Add-RepositoryCommit $repository @('docs/a.md', 'docs/b.md')
        (Invoke-Push $repository).ExitCode | Should -Be 0
        git -C $repository commit --quiet --amend --message rewritten

        $run = Invoke-Push $repository

        $run.ExitCode | Should -Be 0
        Get-OriginBranch $repository 'feature' | Should -Be (git -C $repository rev-parse HEAD)
    }

    It 'refuses to replace a branch that someone else pushed to, also after a fetch in the background' {
        $repository = New-RepositoryWithOrigin 'other'
        git -C $repository checkout --quiet -b feature
        Add-RepositoryCommit $repository @('docs/a.md')
        (Invoke-Push $repository).ExitCode | Should -Be 0
        $lease = Get-LocalCheckPushLease -Root $repository
        $theirs = git -C $repository rev-parse 'HEAD~1'
        git --git-dir (git -C $repository remote get-url origin) update-ref 'refs/heads/feature' $theirs
        git -C $repository fetch --quiet origin
        git -C $repository commit --quiet --amend --message rewritten

        $run = Invoke-Push $repository $lease

        $run.ExitCode | Should -Be 1
        $run.Text | Should -BeLike "Not pushed: git push of feature failed with exit code *expected origin still at $($lease.RemoteHead.Substring(0, 12))*fetch, look at their commits and take them over, then run the check again.*"
        Get-OriginBranch $repository 'feature' | Should -Be $theirs
    }

    It 'refuses a first push when origin got the branch in the meantime' {
        $repository = New-RepositoryWithOrigin 'meantime'
        git -C $repository checkout --quiet -b feature
        Add-RepositoryCommit $repository @('docs/a.md')
        $lease = Get-LocalCheckPushLease -Root $repository
        $theirs = git -C $repository rev-parse 'HEAD~1'
        git --git-dir (git -C $repository remote get-url origin) update-ref 'refs/heads/feature' $theirs

        $run = Invoke-Push $repository $lease

        $run.ExitCode | Should -Be 1
        $run.Text | Should -BeLike '*expected origin without the branch*'
        Get-OriginBranch $repository 'feature' | Should -Be $theirs
    }

    It 'refuses a HEAD that was detached during the run' {
        $repository = New-RepositoryWithOrigin 'detached'
        git -C $repository checkout --quiet -b feature
        $lease = Get-LocalCheckPushLease -Root $repository
        git -C $repository checkout --quiet --detach
        $run = Invoke-Push $repository $lease
        $run.ExitCode | Should -Be 1
        $run.Text | Should -BeLike "Not pushed: the run started on branch 'feature', but HEAD is detached now.*"
    }

    It 'refuses another branch than the one the run started on' {
        $repository = New-RepositoryWithOrigin 'switched'
        git -C $repository checkout --quiet -b feature
        $lease = Get-LocalCheckPushLease -Root $repository
        git -C $repository checkout --quiet -b other

        $run = Invoke-Push $repository $lease

        $run.ExitCode | Should -Be 1
        $run.Text | Should -BeLike "Not pushed: the run started on branch 'feature', but other is checked out now.*"
    }

    It 'fails when origin is not reachable' {
        $repository = New-RepositoryWithOrigin 'gone'
        git -C $repository checkout --quiet -b feature
        git -C $repository remote set-url origin (Join-Path $TestDrive 'does-not-exist.git')
        $run = Invoke-Push $repository
        $run.ExitCode | Should -Be 1
        $run.Text | Should -BeLike 'Not pushed: git push of feature failed*'
    }

    It 'leaves the environment of git as it was' {
        $savedPrompt = $env:GIT_TERMINAL_PROMPT
        $savedInteractive = $env:GCM_INTERACTIVE
        try
        {
            $env:GIT_TERMINAL_PROMPT = 'keep'
            Remove-Item Env:GCM_INTERACTIVE -ErrorAction SilentlyContinue
            $repository = New-RepositoryWithOrigin 'env'
            git -C $repository checkout --quiet -b feature
            $null = Invoke-Push $repository
            $env:GIT_TERMINAL_PROMPT | Should -Be 'keep'
            Test-Path Env:GCM_INTERACTIVE | Should -BeFalse
        }
        finally
        {
            $env:GIT_TERMINAL_PROMPT = $savedPrompt
            $env:GCM_INTERACTIVE = $savedInteractive
        }
    }
}
