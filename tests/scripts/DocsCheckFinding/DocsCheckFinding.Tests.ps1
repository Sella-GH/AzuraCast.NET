#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'DocsCheckFinding'
}

Describe 'New-DocsCheckFinding' {
    It 'holds the path, the line, the rule and the message' {
        $finding = New-DocsCheckFinding -Path 'docs/a.md' -Line 3 -Rule 'links' -Message 'text'
        $finding.Path | Should -Be 'docs/a.md'
        $finding.Line | Should -Be 3
        $finding.Line | Should -BeOfType [int]
        $finding.Rule | Should -Be 'links'
        $finding.Message | Should -Be 'text'
    }
}
