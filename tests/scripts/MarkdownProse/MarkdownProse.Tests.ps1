#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'MarkdownProse'
}

Describe 'Hide-MarkdownCode' {
    It 'blanks out the code spans and keeps the length' {
        Hide-MarkdownCode 'a `[x](y)` b' | Should -Be ('a' + (' ' * 10) + 'b')
        Hide-MarkdownCode 'a ``x ` y`` b' | Should -Be ('a' + (' ' * 11) + 'b')
    }

    It 'leaves a line without a closed span as it is' {
        Hide-MarkdownCode 'a `b' | Should -Be 'a `b'
        Hide-MarkdownCode 'plain' | Should -Be 'plain'
    }
}

Describe 'Get-MarkdownProseLine' {
    BeforeAll {
        $script:Text = (@('one', '```', 'skipped', '```', 'two <!-- hidden', 'hidden -->three') -join "`n") + "`r`nfour"
    }

    It 'skips fenced code' {
        (Get-MarkdownProseLine -Text $script:Text).Number | Should -Be @(1, 5, 6, 7)
    }

    It 'cuts out HTML comments on request, also across lines' {
        (Get-MarkdownProseLine -Text $script:Text -CutComment).Text | Should -Be @('one', 'two ', 'three', 'four')
    }

    It 'starts no comment in inline code and ends an empty one' {
        (Get-MarkdownProseLine -Text "Strips ``<!--`` markers.`nnext" -CutComment).Text | Should -Be @('Strips `<!--` markers.', 'next')
        (Get-MarkdownProseLine -Text "a<!-->b`nc<!--->d`ne<!---->f" -CutComment).Text | Should -Be @('ab', 'cd', 'ef')
    }

    It 'keeps fenced code on request' {
        (Get-MarkdownProseLine -Text (@('a', '```', 'b') -join "`n") -KeepFence).Number | Should -Be @(1, 2, 3)
    }

    It 'reads $null as one empty line' {
        $lines = @(Get-MarkdownProseLine -Text $null)
        $lines.Count | Should -Be 1
        $lines[0].Text | Should -Be ''
    }

    It 'closes a longer fence only with an equal or longer one' {
        (Get-MarkdownProseLine -Text (@('````', '```', 'x', '````', 'y') -join "`n")).Text | Should -Be @('y')
    }

    It 'reads a line that starts with a code span of three backticks as prose' {
        (Get-MarkdownProseLine -Text "``````x`````` is a span.`nafter").Text | Should -Be @('```x``` is a span.', 'after')
    }

    It 'closes a fence only with its own character' {
        (Get-MarkdownProseLine -Text (@('~~~', '```', 'x', '~~~', 'y') -join "`n")).Text | Should -Be @('y')
    }
}
