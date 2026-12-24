#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    . (Join-Path $PSScriptRoot '../DocsCheckTestHelpers.ps1')
    Import-ScriptModule 'DocsCheckMarkdown'
}

Describe 'ConvertTo-DocsCheckSlug' {
    It 'follows the GitHub rules' {
        ConvertTo-DocsCheckSlug 'Hello, World!' | Should -Be 'hello-world'
        ConvertTo-DocsCheckSlug 'Analysers, nullable and warnings' | Should -Be 'analysers-nullable-and-warnings'
        ConvertTo-DocsCheckSlug 'A - B' | Should -Be 'a---b'
        ConvertTo-DocsCheckSlug 'The `code` and [link](x.md)' | Should -Be 'the-code-and-link'
        ConvertTo-DocsCheckSlug 'Snake_case.NET' | Should -Be 'snake_casenet'
    }

    It 'keeps letters, numbers and marks of any script and lowers the case without the culture' {
        ConvertTo-DocsCheckSlug "Gr$([char]0x00FC)n und $([char]0x00C4)hnlich" | Should -Be "gr$([char]0x00FC)n-und-$([char]0x00E4)hnlich"
        ConvertTo-DocsCheckSlug 'Step 2: <b>bold</b> ![img](a.png)' | Should -Be 'step-2-bold-img'
    }

    It 'keeps what looks like a tag inside a code span and drops a tag outside one' {
        ConvertTo-DocsCheckSlug 'The `List<T>` type' | Should -Be 'the-listt-type'
        ConvertTo-DocsCheckSlug '``a`<b>`` and <i>c</i>' | Should -Be 'ab-and-c'
    }

    It 'keeps a letter outside the basic plane and drops an emoji' {
        $letter = [char]::ConvertFromUtf32(0x1D400)
        ConvertTo-DocsCheckSlug "${letter}bc Heading" | Should -Be "${letter}bc-heading"
        ConvertTo-DocsCheckSlug "Smile $($script:Emoji)" | Should -Be 'smile-'
    }
}

Describe 'Measure-DocsCheckCharacter' {
    It 'counts code points, so an emoji is one character' {
        Measure-DocsCheckCharacter ($script:Emoji * 5) | Should -Be 5
        Measure-DocsCheckCharacter 'abc' | Should -Be 3
        Measure-DocsCheckCharacter '' | Should -Be 0
    }
}

Describe 'ConvertTo-DocsCheckDocument' {
    It 'reads CRLF and LF as line ends and drops one byte order mark' {
        $document = ConvertTo-DocsCheckDocument -Path 'a.md' -Text "$([char]0xFEFF)# T`r`ntext`nmore"
        $document.Lines | Should -Be @('# T', 'text', 'more')
    }

    It 'takes the byte count of the caller, or the UTF-8 size of the text' {
        (ConvertTo-DocsCheckDocument -Path 'a.md' -Text "$($script:EmDash)" -ByteCount 99).Bytes | Should -Be 99
        (ConvertTo-DocsCheckDocument -Path 'a.md' -Text "$($script:EmDash)").Bytes | Should -Be 3
    }

    It 'finds the front matter and starts the body after it' {
        $document = ConvertTo-DocsCheckDocument -Path 'a.md' -Text "---`nk: v`n---`n# T"
        $document.HasFrontMatter | Should -BeTrue
        $document.FrontMatterEnd | Should -Be 2
        $document.BodyStart | Should -Be 3
    }

    It 'reports front matter that is not closed, or absent' {
        $open = ConvertTo-DocsCheckDocument -Path 'a.md' -Text "---`nk: v`n# T"
        $open.HasFrontMatter | Should -BeTrue
        $open.FrontMatterEnd | Should -Be -1
        $open.BodyStart | Should -Be 0
        (ConvertTo-DocsCheckDocument -Path 'a.md' -Text '# T').HasFrontMatter | Should -BeFalse
    }

    It 'marks the fenced lines, the fence lines included' {
        $document = ConvertTo-DocsCheckDocument -Path 'a.md' -Text ((@('a', $script:Fence, 'b', $script:Fence, 'c')) -join "`n")
        $document.Kind | Should -Be @('text', 'fence', 'fence', 'fence', 'text')
    }

    It 'numbers the duplicate headings and finds the explicit anchors' {
        $text = (@('# Title', '', '## Same', '## Same', '## Same', '', $script:Fence, '## Hidden', $script:Fence, '<a id="Explicit"></a>', '`<a id="coded">`') -join "`n")
        $document = ConvertTo-DocsCheckDocument -Path 'a.md' -Text $text
        $document.Anchors | Should -Contain 'same'
        $document.Anchors | Should -Contain 'same-1'
        $document.Anchors | Should -Contain 'same-2'
        $document.Anchors | Should -Contain 'explicit'
        $document.Anchors | Should -Not -Contain 'hidden'
        $document.Anchors | Should -Not -Contain 'coded'
    }

    It 'reads no anchor in <Name>' -ForEach @(
        @{ Name = 'a fence behind a block quote'; Line = '> ```', '> <a id="coded">', '> ```' }
        @{ Name = 'a fence behind a list marker'; Line = '- ```', '  <a id="coded">', '  ```' }
        @{ Name = 'indented code'; Line = 'a', '', '    <a id="coded">' }
        @{ Name = 'a heading of a fence in a list item'; Line = '- ```', '  ## Hidden', '  ```' }
    ) {
        $document = ConvertTo-DocsCheckDocument -Path 'a.md' -Text ((@($Line) + '' + '<a id="seen">' + '## Hidden') -join "`n")
        $document.Anchors | Should -Be @('seen', 'hidden')
        $document.Headings.Count | Should -Be 1
    }

    It 'lists the headings with line, level and trimmed text' {
        $document = ConvertTo-DocsCheckDocument -Path 'a.md' -Text "# One ##`n`n  ### Three  "
        $document.Headings.Count | Should -Be 2
        $document.Headings[0].Line | Should -Be 1
        $document.Headings[0].Level | Should -Be 1
        $document.Headings[0].Text | Should -Be 'One'
        $document.Headings[1].Line | Should -Be 3
        $document.Headings[1].Level | Should -Be 3
        $document.Headings[1].Text | Should -Be 'Three'
    }
}
