#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    . (Join-Path $PSScriptRoot '../LocalCheckTestHelpers.ps1')
    Import-ScriptModule 'LocalCheckPester', 'LocalCheckRun'

    $script:Repository = Join-Path $TestDrive 'repository'
    foreach ($folder in 'DocsCheck', 'DocsCheckIndex', 'GitCommand', 'PathGlob')
    {
        New-Item -ItemType Directory -Path (Join-Path $Repository "tests/scripts/$folder") -Force | Out-Null
    }
    $script:DocsFolder = @('tests/scripts/DocsCheck', 'tests/scripts/DocsCheckIndex', 'tests/scripts/PathGlob')
}

Describe 'Get-LocalCheckDocsTestPath' {
    It 'names the folders of the documentation check that the repository has' {
        Get-LocalCheckDocsTestPath -Root $Repository | Should -Be $DocsFolder
        Get-LocalCheckDocsTestPath -Root $TestDrive | Should -HaveCount 0
    }
}

Describe 'Get-LocalCheckFolderPart' {
    It 'gives <Case> the parts <Expected>' -ForEach @(
        @{ Case = 'no folder'; Folder = @(); Expected = @() }
        @{ Case = 'a folder of the documentation check'; Folder = @('tests/scripts/PathGlob'); Expected = @('docs') }
        @{ Case = 'another folder'; Folder = @('tests/scripts/GitCommand'); Expected = @('pester') }
        @{ Case = 'both kinds'; Folder = @('tests/scripts/DocsCheck', 'tests/scripts/GitCommand'); Expected = @('docs', 'pester') }
        @{ Case = 'tests/scripts'; Folder = @('tests/scripts'); Expected = @('docs', 'pester') }
    ) {
        Get-LocalCheckFolderPart -Folder $Folder | Should -Be $Expected
    }
}

Describe 'Get-LocalCheckPesterPlan' {
    It 'plans <Case>' -ForEach @(
        @{ Case = 'all folders for both parts'; Part = @('docs', 'pester'); Folder = @('tests/scripts'); Docs = @('tests/scripts/DocsCheck', 'tests/scripts/DocsCheckIndex', 'tests/scripts/PathGlob'); Pester = @('tests/scripts'); Exclude = @('tests/scripts/DocsCheck', 'tests/scripts/DocsCheckIndex', 'tests/scripts/PathGlob'); Ran = @('tests/scripts') }
        @{ Case = 'all folders for the part pester'; Part = @('pester'); Folder = @('tests/scripts'); Docs = @(); Pester = @('tests/scripts'); Exclude = @(); Ran = @('tests/scripts') }
        @{ Case = 'all folders for the part docs'; Part = @('docs'); Folder = @('tests/scripts'); Docs = @('tests/scripts/DocsCheck', 'tests/scripts/DocsCheckIndex', 'tests/scripts/PathGlob'); Pester = @(); Exclude = @(); Ran = @('tests/scripts/DocsCheck', 'tests/scripts/DocsCheckIndex', 'tests/scripts/PathGlob') }
        @{ Case = 'some folders for both parts'; Part = @('docs', 'pester'); Folder = @('tests/scripts/PathGlob', 'tests/scripts/GitCommand'); Docs = @('tests/scripts/PathGlob'); Pester = @('tests/scripts/GitCommand'); Exclude = @(); Ran = @('tests/scripts/GitCommand', 'tests/scripts/PathGlob') }
        @{ Case = 'a folder of the documentation check for the part pester'; Part = @('pester'); Folder = @('tests/scripts/PathGlob'); Docs = @(); Pester = @('tests/scripts/PathGlob'); Exclude = @(); Ran = @('tests/scripts/PathGlob') }
        @{ Case = 'nothing for another part'; Part = @('build'); Folder = @('tests/scripts'); Docs = @(); Pester = @(); Exclude = @(); Ran = @() }
    ) {
        $plan = Get-LocalCheckPesterPlan -Root $Repository -Part $Part -Folder $Folder
        $plan.Docs | Should -Be $Docs
        $plan.Pester | Should -Be $Pester
        $plan.Exclude | Should -Be $Exclude
        $plan.Ran | Should -Be $Ran
    }
}

Describe 'Get-LocalCheckMissingFolder' {
    It 'finds <Missing> missing for the folders <Folder> and the need <Needed>' -ForEach @(
        @{ Folder = @('tests/scripts/B', 'tests/scripts/A'); Needed = @('tests/scripts/A'); Missing = @() }
        @{ Folder = @('tests/scripts/B'); Needed = @('tests/scripts/A'); Missing = @('tests/scripts/A') }
        @{ Folder = @('tests/scripts'); Needed = @('tests/scripts/A', 'tests/scripts/B'); Missing = @() }
        @{ Folder = @('tests/scripts/A'); Needed = @('tests/scripts/A/sub'); Missing = @() }
        @{ Folder = @('tests/scripts/A'); Needed = @('tests/scripts/AB'); Missing = @('tests/scripts/AB') }
        @{ Folder = @('tests/scripts/A', 'tests/scripts/B'); Needed = @('tests/scripts'); Missing = @('tests/scripts') }
        @{ Folder = @('tests/scripts'); Needed = @('tests/scripts'); Missing = @() }
        @{ Folder = @(); Needed = @(); Missing = @() }
        @{ Folder = @(); Needed = @('tests/scripts/A'); Missing = @('tests/scripts/A') }
    ) {
        Get-LocalCheckMissingFolder -Folder $Folder -Needed $Needed | Should -Be $Missing
    }
}

Describe 'Invoke-LocalCheckPester' {
    BeforeAll {
        $script:Context = New-TestContext
        Mock -ModuleName LocalCheckPester Install-PinnedModule { }
        Mock -ModuleName LocalCheckPester Invoke-Logged { 0 }
    }

    It 'gives Pester the full paths of the folders and of those it leaves out' {
        (Invoke-LocalCheckPester $Context (New-LogFile) @('tests/scripts') @('tests/scripts/PathGlob', "tests/scripts/it's")).Status | Should -Be 'PASS'
        $folder = $Context.Root
        Should -Invoke -ModuleName LocalCheckPester Invoke-Logged -Times 1 -Exactly -ParameterFilter {
            $Arguments[2] -like "*`$c.Run.Path = @('$(Join-Path $folder 'tests/scripts')');*" -and
            $Arguments[2] -like "*`$c.Run.ExcludePath = @('$(Join-Path $folder 'tests/scripts/PathGlob')', '$((Join-Path $folder "tests/scripts/it's").Replace("'", "''"))');*"
        }
    }

    It 'gives Pester an empty list when it leaves nothing out' {
        $null = Invoke-LocalCheckPester $Context (New-LogFile) @('tests/scripts')
        Should -Invoke -ModuleName LocalCheckPester Invoke-Logged -Times 1 -Exactly -ParameterFilter { $Arguments[2] -like '*$c.Run.ExcludePath = @();*' }
    }

    It 'passes without a folder and starts no Pester' {
        $result = Invoke-LocalCheckPester $Context (New-LogFile) @()
        $result.Status | Should -Be 'PASS'
        $result.Detail | Should -Be 'no test'
        Should -Not -Invoke -ModuleName LocalCheckPester Invoke-Logged
    }

    It 'gives the child the exit code <Code> for <Count> failed test(s)' -ForEach @(
        @{ Count = 0; Code = 0 }
        @{ Count = 1; Code = 1 }
        # As an exit code of its own this number is 0 on Linux and macOS
        @{ Count = 256; Code = 1 }
    ) {
        $script:Command = ''
        Mock -ModuleName LocalCheckPester Invoke-Logged { $script:Command = $Arguments[2]; 0 }
        $null = Invoke-LocalCheckPester $Context (New-LogFile) @('tests/scripts')
        $folder = Join-Path $TestDrive "failed-$Count"
        New-Item -ItemType Directory -Path $folder | Out-Null
        $failing = if ($Count -gt 0) { "It 'fails' -ForEach @(1..$Count) { throw ('x' + [char]10 + 'y') }" } else { '' }
        Set-Content -LiteralPath (Join-Path $folder 'a.Tests.ps1') -Value "Describe 'a' { It 'passes' { }; $failing }"
        $command = $script:Command.Replace("'$(Join-Path $Context.Root 'tests/scripts')'", "'$folder'")
        $output = @(& ([System.Environment]::ProcessPath) -NoProfile -Command $command)
        $LASTEXITCODE | Should -Be $Code
        @($output -like 'Failed: *') | Should -HaveCount ([System.Math]::Min($Count, 10))
        $output[-1] -ceq 'Failed: a.fails - x' | Should -Be ($Count -gt 0)
    }

    It 'fails when a test failed' {
        Mock -ModuleName LocalCheckPester Invoke-Logged { 1 }
        (Invoke-LocalCheckPester $Context (New-LogFile) @('tests/scripts')).Status | Should -Be 'FAIL'
    }
}
