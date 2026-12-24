#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    . (Join-Path $PSScriptRoot '../DocsCheckTestHelpers.ps1')
    Import-ScriptModule 'DocsCheck'

    function script:Get-AgentsText([int]$Count, [string]$After = '')
    {
        $rules = @(1..$Count | ForEach-Object { "$_. Rule." })

        return "# R`n`n## Hard rules`n`n$($rules -join "`n")`n$After"
    }
}

Describe 'hard-rules' {
    It 'allows AGENTS.md twelve rules and reports thirteen' {
        Get-DocsFindingKey (Get-DocsFile @{ 'AGENTS.md' = Get-AgentsText 12 }) | Should -BeNullOrEmpty
        Get-DocsFindingKey (Get-DocsFile @{ 'AGENTS.md' = Get-AgentsText 13 }) | Should -Be 'AGENTS.md:3: [hard-rules]'
        (Get-DocsFinding (Get-DocsFile @{ 'AGENTS.md' = Get-AgentsText 13 })).Message | Should -Be '*Hard rules* has 13 items, the limit is 12'
    }

    It 'does not count fences and other sections' {
        $after = "$($script:Fence)`n- not a rule`n$($script:Fence)`n`n## Review guidelines`n`n- A guideline.`n"
        Get-DocsFindingKey (Get-DocsFile @{ 'AGENTS.md' = Get-AgentsText 12 $after }) | Should -BeNullOrEmpty
    }

    It 'counts the rules below a fence in a list item' {
        $text = "# R`n`n## Hard rules`n`n- $($script:Fence)`n  code`n  $($script:Fence)`n$((1..13 | ForEach-Object { "- Rule $_" }) -join "`n")`n"
        Get-DocsFindingKey (Get-DocsFile @{ 'AGENTS.md' = $text }) | Should -Be 'AGENTS.md:3: [hard-rules]'
    }

    It 'counts the three bullet markers' {
        $text = "# R`n`n## Hard rules`n`n" + ((1..5 | ForEach-Object { "- Rule $_" }) -join "`n") + "`n" + ((1..4 | ForEach-Object { "* Rule $_" }) -join "`n") + "`n" + ((1..4 | ForEach-Object { "+ Rule $_" }) -join "`n") + "`n"
        Get-DocsFindingKey (Get-DocsFile @{ 'AGENTS.md' = $text }) | Should -Be 'AGENTS.md:3: [hard-rules]'
    }

    It 'applies only to AGENTS.md' {
        Get-DocsFindingKey (Get-DocsFile @{ 'NOTES.md' = Get-AgentsText 13 }) | Should -BeNullOrEmpty
    }

    It 'ignores a Hard rules heading inside a fence and an AGENTS.md without the section' {
        Get-DocsFindingKey (Get-DocsFile @{ 'AGENTS.md' = "# R`n`n$($script:Fence)`n## Hard rules`n$($script:Fence)`n`n" + ((1..13 | ForEach-Object { "- $_" }) -join "`n") + "`n" }) | Should -BeNullOrEmpty
        Get-DocsFindingKey (Get-DocsFile @{ 'AGENTS.md' = "# R`n" }) | Should -BeNullOrEmpty
    }
}
