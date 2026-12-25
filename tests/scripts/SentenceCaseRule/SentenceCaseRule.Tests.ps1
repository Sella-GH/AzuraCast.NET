#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    . (Join-Path $PSScriptRoot '../ConventionTestHelpers.ps1')
    Import-ScriptModule 'ConventionCheck', 'SentenceCaseRule'
}

Describe 'sentence-case' {
    It 'gives <Expected> for <Value>' -ForEach @(
        @{ Value = 'Check for updates'; Expected = $null }
        @{ Value = 'Check for Updates'; Expected = 'Check for updates' }
        @{ Value = 'check for updates'; Expected = 'Check for updates' }
        @{ Value = 'Every 2 Days'; Expected = 'Every 2 days' }
        @{ Value = 'Are You Sure You Want to Uninstall {0}?'; Expected = 'Are you sure you want to uninstall {0}?' }
        @{ Value = '{0} Download'; Expected = '{0} download' }
        @{ Value = 'Enable FPS Counter'; Expected = 'Enable FPS counter' }
        @{ Value = 'Auto-Update'; Expected = 'Auto-update' }
        @{ Value = 'Auto-update'; Expected = $null }
        @{ Value = 'What I changed'; Expected = $null }
        @{ Value = "What I'll change"; Expected = $null }
        @{ Value = 'Nothing was found. Try again?'; Expected = $null }
        @{ Value = 'Nothing was found. try again?'; Expected = 'Nothing was found. Try again?' }
        @{ Value = 'Warning: File missing'; Expected = $null }
        @{ Value = 'Warning: file missing'; Expected = $null }
        @{ Value = 'Click "Check for updates"'; Expected = $null }
        @{ Value = 'Enable radio (Disabling saves bandwidth)'; Expected = $null }
        @{ Value = 'Export | Import'; Expected = $null }
        @{ Value = 'iOS support'; Expected = $null }
        @{ Value = 'Open appsettings.json'; Expected = $null }
        @{ Value = '3D viewer'; Expected = $null }
        @{ Value = ''; Expected = $null }
    ) {
        Get-SentenceCaseForm -Text $Value | Should-Be $Expected
    }

    It 'keeps a name of the list: <Value> gives <Expected>' -ForEach @(
        @{ Value = 'Open Visual Studio'; Expected = $null }
        @{ Value = 'Open Visual Studio Settings'; Expected = 'Open Visual Studio settings' }
        @{ Value = 'Open the Visual Studios'; Expected = 'Open the visual studios' }
        @{ Value = 'Open the Studio'; Expected = 'Open the studio' }
        @{ Value = 'npm Packages'; Expected = 'npm packages' }
    ) {
        Get-SentenceCaseForm -Text $Value -KeptName 'Visual Studio', 'npm' | Should-Be $Expected
    }

    It 'reports a label of an English resw file and names the expected form' {
        $repository = New-RuleRepository 'sentence-case' 'resw' @{ 'src/Strings/en-gb/Controls.resw' = @(
                '<data name="Check.Content" xml:space="preserve">'
                '  <value>Check for Updates</value>'
                '</data>'
                '<data name="Note.Text" xml:space="preserve">'
                '  <value>check for updates</value>'
                '</data>'
                '<data name="Hint.Header" xml:space="preserve">'
                '  <value>This is a sentence.</value>'
                '</data>'
                '<data name="Fine.Title" xml:space="preserve">'
                '  <value>Check for updates</value>'
                '</data>'
            )
        }
        $found = @(Get-Finding $repository)
        $found.Count | Should-Be 1
        $found[0].Line | Should-Be 2
        $found[0].Rule | Should-BeString 'sentence-case'
        $found[0].Message | Should-BeLikeString '*Check.Content*"Check for updates"*' -CaseSensitive
    }

    It 'leaves a value alone that a no-translate comment keeps verbatim' {
        $repository = New-RuleRepository 'sentence-case' 'resw-verbatim' @{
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
        Get-Rule $repository | Should-BeCollection @('Strings/en/A.resw:6:sentence-case')
    }

    It 'leaves a value of another English file alone that its en-gb source marks no-translate' -ForEach @(
        @{ Source = 'Strings/en-gb/A.resw'; Copy = 'Strings/en-us/A.resw' }
        @{ Source = 'Strings/A.en-gb.resw'; Copy = 'Strings/A.en-us.resw' }
    ) {
        $repository = New-RuleRepository 'sentence-case' "resw-source-$($Copy.Length)" @{
            $Source = @(
                '<data name="Unit.Header" xml:space="preserve">', '  <value>ms</value>',
                '  <comment>no-translate</comment>', '</data>'
            )
            $Copy = @(
                '<data name="Unit.Header" xml:space="preserve">', '  <value>ms</value>', '</data>',
                '<data name="Other.Header" xml:space="preserve">', '  <value>no limit</value>', '</data>'
            )
        }
        Get-Rule $repository | Should-BeCollection @("${Copy}:5:sentence-case")
    }

    It 'reads the en-gb source of -Staged from the index, not from the working tree' {
        $repository = New-RuleRepository 'sentence-case' 'resw-source-staged'
        Set-RepositoryFile $repository 'Strings/en-gb/A.resw' @(
            '<data name="Unit.Header" xml:space="preserve">', '  <value>ms</value>', '</data>'
        )
        Set-RepositoryFile $repository 'Strings/en-us/A.resw' @(
            '<data name="Unit.Header" xml:space="preserve">', '  <value>ms</value>', '</data>'
        )
        git -C $repository add Strings
        Set-RepositoryFile $repository 'Strings/en-gb/A.resw' @(
            '<data name="Unit.Header" xml:space="preserve">', '  <value>ms</value>',
            '  <comment>no-translate</comment>', '</data>'
        )
        Get-Rule $repository @{ Staged = $true } | Should-BeCollection @('Strings/en-gb/A.resw:2:sentence-case', 'Strings/en-us/A.resw:2:sentence-case')
    }

    It 'reads the names of the project' {
        $repository = New-Repository 'names' @{ 'Page.xaml' = @('<Button Content="Join Our Discord" />') }
        Set-CheckConfigurationFile $repository @{ conventions = @{ rules = @('sentence-case'); names = @('Discord') } }
        (Get-Finding $repository).Message | Should-BeLikeString '*"Join our Discord"*' -CaseSensitive
    }

    It 'reads every label name' -ForEach @('Content', 'Header', 'Title', 'Label', 'OnContent', 'OffContent') {
        $repository = New-RuleRepository 'sentence-case' "resw-$_" @{
            'Strings/en/A.resw' = @("<data name=""X.$_"">", '  <value>all lower</value>', '</data>')
        }
        Get-Rule $repository | Should-BeCollection @('Strings/en/A.resw:2:sentence-case')
    }

    It 'checks an English resw file by its folder or suffix only' -ForEach @(
        @{ Path = 'Strings/en/A.resw'; Reported = $true }
        @{ Path = 'Strings/en-gb/A.resw'; Reported = $true }
        @{ Path = 'Strings/en-US/A.resw'; Reported = $true }
        @{ Path = 'Strings/A.en-gb.resw'; Reported = $true }
        @{ Path = 'Strings/de-de/A.resw'; Reported = $false }
        @{ Path = 'Strings/A.resw'; Reported = $false }
    ) {
        $repository = New-RuleRepository 'sentence-case' "resw-path-$($Path.Length)-$Reported" @{
            $Path = @('<data name="X.Content">', '  <value>all lower</value>', '</data>')
        }
        @(Get-Rule $repository).Count | Should-Be ([int]$Reported)
    }

    It 'reports a literal attribute of a XAML file and leaves markup extensions, sentences and other attributes' {
        $repository = New-RuleRepository 'sentence-case' 'xaml' @{ 'Page.xaml' = @(
                '<Button Content="check for updates" Header="{x:Bind Title}" />'
                '<TextBlock Text="all lower" ToolTipService.ToolTip="all lower" />'
                '<Button Content="Check for updates" />'
                '<TextBlock Label="This is a sentence." />'
                '<NavigationViewItem Content="Home Page" Title="Fine title" />'
                '<!-- <Button Content="all lower" /> -->'
            )
        }
        Get-Rule $repository | Should-BeCollection @('Page.xaml:1:sentence-case', 'Page.xaml:5:sentence-case')
    }
}

Describe 'Get-SourceVerbatimName' {
    It 'gives <Count> names of a source that marks as many' -ForEach @(
        @{ Count = 0 }
        @{ Count = 1 }
        @{ Count = 2 }
    ) {
        $source = foreach ($n in 1..2)
        {
            "<data name=""Unit$n.Header"">"
            if ($n -le $Count)
            {
                '  <comment>no-translate</comment>'
            }
            '</data>'
        }
        $repository = New-Repository "verbatim-$Count" @{ 'Strings/en-gb/A.resw' = $source }

        @(Get-SourceVerbatimName -Root $repository -RelativePath 'Strings/en-us/A.resw').Count | Should-Be $Count
    }
}
