#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'ConventionFinding'
}

Describe 'New-ConventionFinding' {
    It 'holds the line, the rule and the message, with no path and no second line yet' {
        $finding = New-ConventionFinding -Line 4 -Rule 'a-rule' -Message 'a message'
        $finding.Line | Should -Be 4
        $finding.Rule | Should -Be 'a-rule'
        $finding.Message | Should -Be 'a message'
        $finding.Path | Should -Be ''
        $finding.AlsoLine | Should -Be 0
    }

    It 'holds the line above that may carry the waiver' {
        (New-ConventionFinding -Line 4 -Rule 'r' -Message 'm' -AlsoLine 3).AlsoLine | Should -Be 3
    }

    It 'refuses a missing rule' {
        { New-ConventionFinding -Line 1 -Rule '' -Message 'm' } | Should -Throw
    }
}
