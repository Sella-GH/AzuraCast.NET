#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'PullRequestCheck'
}

Describe 'Read-PullRequestCheckArgument' {
    It 'lets a flag win over its environment variable' {
        $arguments = Read-PullRequestCheckArgument -ArgumentList @('--title', 'T', '--author', 'a') -Environment @{ PR_TITLE = 'E'; PR_BODY = 'B'; PR_AUTHOR = 'e' }
        $arguments.Title | Should -BeExactly 'T'
        $arguments.Body | Should -BeExactly 'B'
        $arguments.Author | Should -BeExactly 'a'
    }

    It 'throws the error of the tool for <Name>' -ForEach @(
        @{ Name = 'an unknown flag'; Argument = @('--nope') }
        @{ Name = 'a flag in another letter case'; Argument = @('--TITLE', 'T') }
        @{ Name = 'a flag without a value'; Argument = @('--title') }
        @{ Name = 'a commit that starts with a dash'; Argument = @('--base', '--evil') }
        @{ Name = 'an empty commit'; Argument = @('--head', '') }
    ) {
        { Read-PullRequestCheckArgument -ArgumentList $Argument -Environment @{} } | Should -Throw -ErrorId 'PullRequestCheckToolError'
    }

    It 'reads the text of --body-file relative to the location' {
        Set-RepositoryFile $TestDrive 'body.md' @('Line one', 'Line two')
        Push-Location $TestDrive
        try
        {
            (Read-PullRequestCheckArgument -ArgumentList @('--body-file', 'body.md') -Environment @{}).Body | Should -BeExactly "Line one`nLine two`n"
        }
        finally
        {
            Pop-Location
        }
    }

    It 'takes the root from PR_CHECK_ROOT, else from the location' {
        (Read-PullRequestCheckArgument -Environment @{ PR_CHECK_ROOT = $TestDrive }).Root | Should -Be $TestDrive
        Push-Location $TestDrive
        try
        {
            (Read-PullRequestCheckArgument -Environment @{}).Root | Should -Be $TestDrive
        }
        finally
        {
            Pop-Location
        }
    }
}

Describe 'Test-PullRequestCheckExempt' {
    It 'exempts <Author>' -ForEach @(
        @{ Author = 'dependabot[bot]' }
        @{ Author = ' Dependabot[bot] ' }
    ) {
        Test-PullRequestCheckExempt -Author $Author | Should -BeTrue
    }

    It 'does not exempt <Author>' -ForEach @(
        @{ Author = '' }
        @{ Author = 'example-owner' }
        @{ Author = 'dependabot' }
    ) {
        Test-PullRequestCheckExempt -Author $Author | Should -BeFalse
    }
}

Describe 'ConvertFrom-PullRequestCheckNameStatus' {
    It 'names both paths of a rename or a copy and one of every other change' {
        $entries = @(ConvertFrom-PullRequestCheckNameStatus -Output "M`0a`0R090`0b`0c`0C100`0d`0e`0D`0f`0")
        $entries.Status | Should -Be 'M', 'R', 'C', 'D'
        $entries.ForEach({ $_.Path -join ' ' }) | Should -Be 'a', 'b c', 'd e', 'f'
    }

    It 'returns nothing for an empty output' {
        ConvertFrom-PullRequestCheckNameStatus -Output '' | Should -BeNullOrEmpty
    }
}

Describe 'Test-PullRequestCheckText' {
    It 'takes <_> for no text' -ForEach '', '  -  ', '<reason>', 'TODO', 'n/a', '(none)', 'What?', '"why"', 'reason.' {
        Test-PullRequestCheckText -Text $_ | Should -BeFalse
    }

    It 'takes <_> for a text' -ForEach 'moved only', 'what the parser does', '<hint> and more' {
        Test-PullRequestCheckText -Text $_ | Should -BeTrue
    }
}

Describe 'Resolve-PullRequestCheckRange' {
    BeforeAll {
        $script:Repository = New-RepositoryWithOrigin 'range'
        Add-RepositoryCommit $script:Repository @('b.txt')
    }

    It 'takes the head from HEAD and the base from the merge base with origin/main' {
        $range = Resolve-PullRequestCheckRange -Argument ([pscustomobject]@{ Root = $script:Repository; Base = $null; Head = $null })
        $range.Head | Should -Be 'HEAD'
        $range.Base | Should -Be (git -C $script:Repository rev-parse origin/main)
    }

    It 'throws the error of the tool for a commit that does not exist' {
        { Resolve-PullRequestCheckRange -Argument ([pscustomobject]@{ Root = $script:Repository; Base = 'does-not-exist'; Head = $null }) } | Should -Throw -ErrorId 'PullRequestCheckToolError'
    }

    It 'takes the local main in a repository without a remote' {
        $alone = New-Repository 'alone'
        $range = Resolve-PullRequestCheckRange -Argument ([pscustomobject]@{ Root = $alone; Base = $null; Head = $null })
        $range.Base | Should -Be (git -C $alone rev-parse main)
    }

    It 'throws the error of the tool in a clone with a remote and without origin/main' {
        $incomplete = New-RepositoryWithOrigin 'incomplete'
        git -C $incomplete update-ref -d refs/remotes/origin/main
        { Resolve-PullRequestCheckRange -Argument ([pscustomobject]@{ Root = $incomplete; Base = $null; Head = $null }) } | Should -Throw 'Cannot find the merge base with origin/main. Pass --base.'
    }

    It 'throws the error of the tool outside a repository' {
        $folder = Join-Path $TestDrive 'no-repository'
        New-Item -ItemType Directory -Path $folder | Out-Null
        { Resolve-PullRequestCheckRange -Argument ([pscustomobject]@{ Root = $folder; Base = 'HEAD'; Head = $null }) } | Should -Throw -ErrorId 'PullRequestCheckToolError'
    }
}

Describe 'Format-PullRequestCheckQuote' {
    It 'keeps a line of 160 characters and cuts a longer one to 157 and three dots' {
        Format-PullRequestCheckQuote -Text ('a' * 160) | Should -BeExactly ('a' * 160)
        Format-PullRequestCheckQuote -Text ('a' * 161) | Should -BeExactly (('a' * 157) + '...')
    }
}

Describe 'Invoke-PullRequestCheck' {
    It 'reports each finding and the count, with the exit code <Code>' -ForEach @(
        @{ Finding = @(); Code = 0; Expected = @('x: 0 finding(s).') }
        @{ Finding = @([pscustomobject]@{ Where = 'w'; Message = 'm' }); Code = 1; Expected = @('x: w: m', 'x: 1 finding(s).') }
    ) {
        $finding = $Finding
        $result = Invoke-PullRequestCheck -Name 'x' -Environment @{} -Check { $finding }.GetNewClosure()
        $result.ExitCode | Should -Be $Code
        $result.Output | Should -Be $Expected
        $result.Error | Should -BeNullOrEmpty
    }

    It 'does not run the check for dependabot[bot]' {
        $result = Invoke-PullRequestCheck -Name 'x' -ArgumentList @('--author', 'dependabot[bot]') -Environment @{} -Check { throw 'not run' }
        $result.ExitCode | Should -Be 0
        $result.Output | Should -Be @('x: the pull request is by dependabot[bot], nothing to check.', 'x: 0 finding(s).')
    }

    It 'fails with the exit code 2 and the message of the tool' {
        $result = Invoke-PullRequestCheck -Name 'x' -ArgumentList @('--nope') -Environment @{} -Check { @() }
        $result.ExitCode | Should -Be 2
        $result.Output | Should -Be @('x: failed: Unknown argument: --nope')
        $result.Error | Should -BeNullOrEmpty
    }

    It 'leaves the stack trace of an unexpected error for the standard error' {
        $result = Invoke-PullRequestCheck -Name 'x' -Environment @{} -Check { throw 'boom' }
        $result.ExitCode | Should -Be 2
        $result.Output | Should -Be @('x: failed: boom')
        $result.Error | Should -Not -BeNullOrEmpty
    }
}
