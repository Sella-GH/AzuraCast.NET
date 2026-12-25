#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'ViewStyleRule'
}

Describe 'Find-ViewStyleFinding' {
    It 'reports <Case>' -ForEach @(
        @{ Case = 'a Binding'; Line = '<TextBlock Text="{Binding Title}" />'; Text = 'A Binding finds *' }
        @{ Case = 'an italic element'; Line = '<Italic>a</Italic>'; Text = 'Bold and italic text *' }
        @{ Case = 'a bold weight'; Line = '<Run FontWeight="Bold" />'; Text = 'Bold and italic text *' }
        @{ Case = 'an italic style'; Line = '<Run FontStyle="Italic" />'; Text = 'Bold and italic text *' }
        @{ Case = 'a radius as a number'; Line = '<Border CornerRadius="4" />'; Text = 'A corner takes *' }
        @{ Case = 'a radius as four numbers'; Line = '<Border CornerRadius="0,0,4,4" />'; Text = 'A corner takes *' }
        @{ Case = 'a small text'; Line = '<TextBlock FontSize="11.5" />'; Text = '*this one has 11.5.' }
        @{ Case = 'a small text in semibold'; Line = '<TextBlock FontSize="12" FontWeight="SemiBold" />'; Text = '*this one has 12.' }
        @{ Case = 'a style without BasedOn'; Line = '<Style TargetType="Button">'; Text = 'The style of Button *' }
        @{
            Case = 'theme dictionaries without HighContrast'
            Line = '<ResourceDictionary.ThemeDictionaries><ResourceDictionary x:Key="Light" /></ResourceDictionary.ThemeDictionaries>'
            Text = 'The theme dictionaries *'
        }
    ) {
        $found = @(Find-ViewStyleFinding -Lines '<Page>', $Line)

        $found.Count | Should-Be 1
        $found[0].Line | Should-Be 2
        $found[0].Rule | Should-BeString 'view-style'
        $found[0].Message | Should-BeLikeString $Text -CaseSensitive
    }

    It 'allows <Case>' -ForEach @(
        @{ Case = 'an x:Bind'; Line = , '<TextBlock Text="{x:Bind Title, Mode=OneWay}" />' }
        @{ Case = 'a semibold text of 14 pixels'; Line = , '<TextBlock FontSize="14" FontWeight="SemiBold" />' }
        @{ Case = 'a text of 12 pixels'; Line = , '<TextBlock FontSize="12" />' }
        @{ Case = 'a small icon'; Line = , '<FontIcon FontSize="10" Glyph="a" />' }
        @{ Case = 'a small source of an icon'; Line = , '<FontIconSource FontSize="10" Glyph="a" />' }
        @{ Case = 'a small icon of a library'; Line = , '<controls:SymbolIcon FontSize="10" />' }
        @{ Case = 'a radius from a resource'; Line = , '<Border CornerRadius="{ThemeResource ControlCornerRadius}" />' }
        @{ Case = 'a corner without a radius'; Line = , '<Border CornerRadius="0" />' }
        @{ Case = 'a style with BasedOn'; Line = '<Style TargetType="Button"', '    BasedOn="{StaticResource DefaultButtonStyle}">' }
        @{ Case = 'a style of an element without a default'; Line = , '<Style TargetType="StackPanel">' }
        @{ Case = 'a style of a control of our own'; Line = , '<Style TargetType="local:Card">' }
        @{
            Case = 'theme dictionaries with HighContrast'
            Line = '<ResourceDictionary.ThemeDictionaries>', '<ResourceDictionary x:Key="HighContrast" />', '</ResourceDictionary.ThemeDictionaries>'
        }
        @{ Case = 'a comment'; Line = , '<!-- <Italic>a</Italic> -->' }
        @{ Case = 'an empty file'; Line = @() }
    ) {
        Find-ViewStyleFinding -Lines $Line | Should-BeCollection @()
    }
}
