#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'CommentText'
}

Describe 'Get-CommentExtension' {
    It 'gives <Extension> for <Path>' -ForEach @(
        @{ Path = 'src/A.CS'; Extension = '.cs' }
        @{ Path = 'web/a.tsx'; Extension = '.tsx' }
        @{ Path = '.editorconfig'; Extension = '.editorconfig' }
        @{ Path = '.githooks/pre-commit'; Extension = '.sh' }
    ) {
        Get-CommentExtension -RelativePath $Path | Should -BeExactly $Extension
    }

    It 'gives nothing for <_>' -ForEach 'README.md', 'bin/tool', 'logo.png' {
        Get-CommentExtension -RelativePath $_ | Should -BeNullOrEmpty
    }
}

Describe 'Get-CommentText' {
    It 'reads a line comment of a TypeScript file and nothing for code' {
        $text = Get-CommentText -Line @('var a = 1; // note', 'var b = 2;') -Extension '.ts'
        $text[0] | Should -Be ' note'
        $text[1] | Should -BeNullOrEmpty
    }

    It 'ignores a marker inside a string' {
        $text = Get-CommentText -Line @('var url = "http://x"; var c = ''//'';') -Extension '.ts'
        $text[0] | Should -BeNullOrEmpty
    }

    It 'does not end a string at an escaped quote' {
        $text = Get-CommentText -Line @('var s = "a\"// b"; // c') -Extension '.ts'
        $text[0] | Should -Be ' c'
    }

    It 'reads a block comment over several lines' {
        $text = Get-CommentText -Line @('a /* one', 'two', 'three */ b') -Extension '.ts'
        $text[0] | Should -Be ' one'
        $text[1] | Should -Be 'two'
        $text[2] | Should -Be 'three '
    }

    It 'reads a hash comment of a script only after whitespace or at the start' {
        $text = Get-CommentText -Line @('# first', 'echo a#b', 'echo c # d') -Extension '.sh'
        $text[0] | Should -Be ' first'
        $text[1] | Should -BeNullOrEmpty
        $text[2] | Should -Be ' d'
    }

    It 'reads a block comment of PowerShell' {
        $text = Get-CommentText -Line @('<#', 'text', '#>') -Extension '.ps1'
        $text[1] | Should -Be 'text'
    }

    It 'reads an HTML comment of a XAML file' {
        $text = Get-CommentText -Line @('<A><!-- note --></A>') -Extension '.xaml'
        $text[0] | Should -Be ' note '
    }

    It 'reads an HTML comment after an apostrophe in the text of a <_> file' -ForEach '.xaml', '.vue' {
        $text = Get-CommentText -Line @('<A>Don''t</A> <!-- note -->') -Extension $_
        $text[0] | Should -Be ' note '
    }

    It 'reads an MSBuild comment without reading a quote in the text around it' {
        $text = Get-CommentText -Line @('<A>It''s</A> <!-- note -->', '<B Value="x" />') -Extension '.props'
        $text[0] | Should -Be ' note '
        $text[1] | Should -BeNullOrEmpty
    }

    It 'reads a # comment of an EditorConfig file, a TOML file and an ignore file' -ForEach @('.editorconfig', '.toml', '.gitignore', '.psd1') {
        $text = Get-CommentText -Line @('key = value # note', '# whole line') -Extension $_
        $text[0] | Should -Be ' note'
        $text[1] | Should -Be ' whole line'
    }

    It 'reads no line of a PowerShell here-string as a comment' {
        $text = Get-CommentText -Line @('$a = @"', '# no', '<# no #>', '"@ # yes') -Extension '.ps1'
        $text[1] | Should -BeNullOrEmpty
        $text[2] | Should -BeNullOrEmpty
        $text[3] | Should -BeExactly ' yes'
    }

    It 'reads a comment in the code of a PowerShell string' {
        $text = Get-CommentText -Line @('$a = "$( 1 # note', ')"') -Extension '.ps1'
        $text[0] | Should -BeExactly ' note'
    }

    It 'reads the comments of a PowerShell file that does not parse' {
        $text = Get-CommentText -Line @('function { # one', '<# two') -Extension '.ps1'
        $text[0] | Should -BeExactly ' one'
        $text[1] | Should -BeExactly ' two'
    }

    It 'counts no line at a lone carriage return of a PowerShell file' {
        $text = Get-CommentText -Line @("`$a = 1`r`r # one", '# two') -Extension '.ps1'
        $text | Should -Be @(' one', ' two')
    }

    It 'joins two PowerShell comments of one line' {
        $text = Get-CommentText -Line @('<# a #> 1 # b') -Extension '.ps1'
        $text[0] | Should -BeExactly ' a  b'
    }

    It 'opens no YAML string at an apostrophe after a letter' {
        $text = Get-CommentText -Line @('name: Check the author''s text # note') -Extension '.yml'
        $text[0] | Should -BeExactly ' note'
    }

    It 'treats a backtick string of TypeScript as a string' {
        $text = Get-CommentText -Line @('const a = `// x`; // y') -Extension '.ts'
        $text[0] | Should -Be ' y'
    }

    It 'finds no comment in a file type it does not know' {
        $text = Get-CommentText -Line @('// not a comment') -Extension '.txt'
        $text[0] | Should -BeNullOrEmpty
    }

    It 'keeps one entry per line, also for no line' {
        $three = Get-CommentText -Line @('a', '', 'b') -Extension '.ts'
        $three.Count | Should -Be 3
        $none = Get-CommentText -Line @() -Extension '.ts'
        $none.Count | Should -Be 0
    }
}

Describe 'Get-CommentText in the other languages' {
    It 'reads <Text> of <Line> in a <Extension> file' -ForEach @(
        @{ Extension = '.tsx'; Line = 'a // note'; Text = ' note' }
        @{ Extension = '.cpp'; Line = 'int a = 1; // note'; Text = ' note' }
        @{ Extension = '.hpp'; Line = '/** note */ int a;'; Text = '* note ' }
        @{ Extension = '.cpp'; Line = 'auto a = "\"// b"; // note'; Text = ' note' }
        @{ Extension = '.cpp'; Line = 'auto a = R"x(")// b)x"; // note'; Text = ' note' }
        @{ Extension = '.cpp'; Line = 'auto a = 5''000; // note'; Text = ' note' }
        @{ Extension = '.cpp'; Line = 'auto a = 0xFF''FFull + u8''"''; // note'; Text = ' note' }
        @{ Extension = '.css'; Line = 'a // b /* note */'; Text = ' note ' }
        @{ Extension = '.uss'; Line = '/* note */'; Text = ' note ' }
        @{ Extension = '.scss'; Line = 'a; // note'; Text = ' note' }
        @{ Extension = '.sql'; Line = "SELECT '--' -- note"; Text = ' note' }
        @{ Extension = '.py'; Line = 'a = "#"# note'; Text = ' note' }
        @{ Extension = '.uxml'; Line = '<A><!-- note --></A>'; Text = ' note ' }
        @{ Extension = '.env'; Line = 'A=it''s # note'; Text = ' note' }
    ) {
        (Get-CommentText -Line @($Line) -Extension $Extension)[0] | Should -BeExactly $Text
    }

    It 'reads no line of a raw string of C++ and the comment after it' {
        $text = Get-CommentText -Line @('auto a = R"(one', '// no', '/* no )" ;', 'int b; // yes') -Extension '.cpp'
        $text[0] | Should -BeNullOrEmpty
        $text[1] | Should -BeNullOrEmpty
        $text[2] | Should -BeNullOrEmpty
        $text[3] | Should -BeExactly ' yes'
    }

    It 'reads a Python docstring over lines and no line of a string' {
        $text = Get-CommentText -Line @('def f():', '    """One', '    two', '    """', '    x = """', '    # no', '    """  # yes') -Extension '.py'
        $text[1] | Should -BeExactly 'One'
        $text[2] | Should -BeExactly '    two'
        $text[5] | Should -BeNullOrEmpty
        $text[6] | Should -BeExactly ' yes'
    }

    It 'does not take a string after a docstring for a docstring' {
        $text = Get-CommentText -Line @('def f():', '    """Doc."""', '    g(', '        """no""",', '    )') -Extension '.py'
        $text[1] | Should -BeExactly 'Doc.'
        $text[3] | Should -BeNullOrEmpty
    }
}
