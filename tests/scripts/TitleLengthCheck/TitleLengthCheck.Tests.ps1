#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'TitleLengthCheck'
    $script:Script = Join-Path $script:Scripts 'Test-TitleLength.ps1'
}

Describe 'Get-TitleLengthMaximum' {
    It 'shrinks the room for the title with the digits of the number' {
        Get-TitleLengthMaximum -Number '7' | Should -Be (72 - ' (#7)'.Length)
        Get-TitleLengthMaximum -Number '64' | Should -Be 66
        Get-TitleLengthMaximum -Number '1234' | Should -Be 64
    }
}

Describe 'Find-TitleLengthProblem' {
    It 'passes a title that fits and finds one that is a character longer' {
        Find-TitleLengthProblem -Title ('a' * 66) -Number '64' | Should -BeNullOrEmpty
        $findings = @(Find-TitleLengthProblem -Title ('a' * 67) -Number '64')
        $findings.Count | Should -Be 1
        $findings[0].Message | Should -Match '67 characters, but at most 66'
    }

    It 'counts the title as the reader sees it, without the white space around it and with a code point beyond the basic plane as one' {
        Find-TitleLengthProblem -Title "  $('a' * 66)  " -Number '64' | Should -BeNullOrEmpty
        Find-TitleLengthProblem -Title ([char]::ConvertFromUtf32(0x1F600) * 66) -Number '64' | Should -BeNullOrEmpty
    }

    It 'fails as a tool for the number <Number>' -ForEach @(
        @{ Number = '' }
        @{ Number = '#64' }
        @{ Number = '0' }
        @{ Number = "64`n" }
    ) {
        { Find-TitleLengthProblem -Title 'x' -Number $Number } | Should -Throw -ErrorId 'PullRequestCheckToolError'
    }
}

Describe 'Invoke-TitleLengthCheck' {
    It 'exempts only Dependabot' {
        (Invoke-TitleLengthCheck -ArgumentList @('--title', ('x' * 80), '--number', '5', '--author', 'dependabot[bot]') -Environment @{}).ExitCode | Should -Be 0
        (Invoke-TitleLengthCheck -ArgumentList @('--title', ('x' * 80), '--number', '5', '--author', 'example-owner') -Environment @{}).ExitCode | Should -Be 1
    }

    It 'reads the title and the number from PR_TITLE and PR_NUMBER' {
        $result = Invoke-TitleLengthCheck -Environment @{ PR_TITLE = ('x' * 80); PR_NUMBER = '5' }
        $result.ExitCode | Should -Be 1
        $result.Output[0] | Should -BeLike 'title-length-check: pull request title: the title has 80 characters, but at most 67 fit *'
    }
}

Describe 'Test-TitleLength.ps1' {
    It 'exits with <Code> for <Name>' -ForEach @(
        @{ Name = 'a short title'; Argument = @('--title', 'A short title', '--number', '5'); Code = 0 }
        @{ Name = 'a long title'; Argument = @('--title', ('x' * 80), '--number', '5'); Code = 1 }
        @{ Name = 'a title without a number'; Argument = @('--title', 'A short title'); Code = 2 }
    ) {
        (Invoke-ChildScript $script:Script $Argument).ExitCode | Should -Be $Code
    }
}
