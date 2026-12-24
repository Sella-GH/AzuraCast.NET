#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    . (Join-Path $PSScriptRoot '../ConventionTestHelpers.ps1')
    Import-ScriptModule 'ConventionCheck', 'TitleCaseRule'
}

Describe 'title-case' {
    It 'gives <Expected> for <Value>' -ForEach @(
        @{ Value = 'Check for Updates'; Expected = $null }
        @{ Value = 'Check for updates'; Expected = 'Check for Updates' }
        @{ Value = 'Every 2 Days'; Expected = $null }
        @{ Value = 'Are You Sure You Want to Uninstall {0}?'; Expected = $null }
        @{ Value = 'enable FPS counter'; Expected = 'Enable FPS Counter' }
        @{ Value = 'Save and exit'; Expected = 'Save and Exit' }
        @{ Value = 'Log in'; Expected = 'Log In' }
        @{ Value = 'Show the logs'; Expected = 'Show the Logs' }
        @{ Value = 'the Logs'; Expected = 'The Logs' }
        @{ Value = 'Auto-update'; Expected = $null }
        @{ Value = 'auto-update'; Expected = 'Auto-update' }
        @{ Value = 'Remove {0}'; Expected = $null }
        @{ Value = 'No limit'; Expected = 'No Limit' }
        @{ Value = 'Enable Radio (Disabling saves bandwidth)'; Expected = $null }
        @{ Value = 'This is a sentence.'; Expected = $null }
        @{ Value = 'The preset exists!'; Expected = $null }
        @{ Value = 'Nothing was found. Try again?'; Expected = $null }
        @{ Value = 'iOS support'; Expected = 'iOS Support' }
        @{ Value = '3D Viewer Beta'; Expected = $null }
        @{ Value = ''; Expected = $null }
    ) {
        Get-TitleCaseForm -Value $Value | Should -Be $Expected
    }

    It 'reports a label of an English resw file and names the expected form' {
        $repository = New-RuleRepository 'title-case' 'resw' @{ 'src/Strings/en-gb/Controls.resw' = @(
                '<data name="Check.Content" xml:space="preserve">'
                '  <value>Check for updates</value>'
                '</data>'
                '<data name="Note.Text" xml:space="preserve">'
                '  <value>check for updates</value>'
                '</data>'
                '<data name="Hint.Header" xml:space="preserve">'
                '  <value>This is a sentence.</value>'
                '</data>'
                '<data name="Fine.Title" xml:space="preserve">'
                '  <value>Check for Updates</value>'
                '</data>'
            )
        }
        $found = Get-Finding $repository
        $found.Count | Should -Be 1
        $found[0].Line | Should -Be 2
        $found[0].Rule | Should -Be 'title-case'
        $found[0].Message | Should -BeLike '*Check.Content*"Check for Updates"*'
    }

    It 'leaves a value alone that a no-translate comment keeps verbatim' {
        $repository = New-RuleRepository 'title-case' 'resw-verbatim' @{
            'Strings/en/A.resw' = @(
                '<data name="Unit.Header" xml:space="preserve">'
                '  <value>ms</value>'
                '  <comment>no-translate</comment>'
                '</data>'
                '<data name="Other.Header" xml:space="preserve">'
                '  <value>no limit</value>'
                '  <comment>a note for translators</comment>'
                '</data>'
            )
        }
        Get-Rule $repository | Should -Be @('Strings/en/A.resw:6:title-case')
    }

    It 'leaves a value of another English file alone that its en-gb source marks no-translate' -ForEach @(
        @{ Source = 'Strings/en-gb/A.resw'; Copy = 'Strings/en-us/A.resw' }
        @{ Source = 'Strings/A.en-gb.resw'; Copy = 'Strings/A.en-us.resw' }
    ) {
        $repository = New-RuleRepository 'title-case' "resw-source-$($Copy.Length)" @{
            $Source = @('<data name="Unit.Header" xml:space="preserve">', '  <value>ms</value>', '  <comment>no-translate</comment>', '</data>')
            $Copy = @('<data name="Unit.Header" xml:space="preserve">', '  <value>ms</value>', '</data>', '<data name="Other.Header" xml:space="preserve">', '  <value>no limit</value>', '</data>')
        }
        Get-Rule $repository | Should -Be @("${Copy}:5:title-case")
    }

    It 'reads the en-gb source of -Staged from the index, not from the working tree' {
        $repository = New-RuleRepository 'title-case' 'resw-source-staged'
        Set-RepositoryFile $repository 'Strings/en-gb/A.resw' @('<data name="Unit.Header" xml:space="preserve">', '  <value>ms</value>', '</data>')
        Set-RepositoryFile $repository 'Strings/en-us/A.resw' @('<data name="Unit.Header" xml:space="preserve">', '  <value>ms</value>', '</data>')
        git -C $repository add Strings
        Set-RepositoryFile $repository 'Strings/en-gb/A.resw' @('<data name="Unit.Header" xml:space="preserve">', '  <value>ms</value>', '  <comment>no-translate</comment>', '</data>')
        Get-Rule $repository @{ Staged = $true } | Should -Be @('Strings/en-gb/A.resw:2:title-case', 'Strings/en-us/A.resw:2:title-case')
    }

    It 'reads every label name' -ForEach @('Content', 'Header', 'Title', 'Label', 'OnContent', 'OffContent') {
        $repository = New-RuleRepository 'title-case' "resw-$_" @{ 'Strings/en/A.resw' = @("<data name=""X.$_"">", '  <value>all lower</value>', '</data>') }
        Get-Rule $repository | Should -Be @('Strings/en/A.resw:2:title-case')
    }

    It 'checks an English resw file by its folder or suffix only' -ForEach @(
        @{ Path = 'Strings/en/A.resw'; Reported = $true }
        @{ Path = 'Strings/en-gb/A.resw'; Reported = $true }
        @{ Path = 'Strings/en-US/A.resw'; Reported = $true }
        @{ Path = 'Strings/A.en-gb.resw'; Reported = $true }
        @{ Path = 'Strings/de-de/A.resw'; Reported = $false }
        @{ Path = 'Strings/A.resw'; Reported = $false }
    ) {
        $repository = New-RuleRepository 'title-case' "resw-path-$($Path.Length)-$Reported" @{ $Path = @('<data name="X.Content">', '  <value>all lower</value>', '</data>') }
        (Get-Rule $repository).Count | Should -Be ([int]$Reported)
    }

    It 'reports a literal attribute of a XAML file and leaves markup extensions, sentences and other attributes' {
        $repository = New-RuleRepository 'title-case' 'xaml' @{ 'Page.xaml' = @(
                '<Button Content="check for updates" Header="{x:Bind Title}" />'
                '<TextBlock Text="all lower" ToolTipService.ToolTip="all lower" />'
                '<Button Content="Check for Updates" />'
                '<TextBlock Label="This is a sentence." />'
                '<NavigationViewItem Content="Home page" Title="Fine Title" />'
                '<!-- <Button Content="all lower" /> -->'
            )
        }
        Get-Rule $repository | Should -Be @('Page.xaml:1:title-case', 'Page.xaml:5:title-case')
    }
}
