#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }
# test-graph: allow-file - The cases of the path rules use the names of real scripts.

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    . (Join-Path $PSScriptRoot '../LocalCheckTestHelpers.ps1')
    Import-ScriptModule 'LocalCheckDefinition', 'LocalCheckParts'

    $script:Definition = New-TestDefinition
    $script:Every = @('docs', 'workflows', 'powershell', 'shell', 'pester', 'hooks', 'build', 'package')

    # A small repository of scripts: modules, a script that imports one and a hook that runs the script, each with a test folder
    $script:ToolFile = @{
        'scripts/Lib.psm1' = 'function Get-Lib { }'
        'scripts/Other.psm1' = 'function Get-Other { }'
        'scripts/PathGlob.psm1' = 'function Get-Glob { }'
        'scripts/Test-Tool.ps1' = 'Import-Module (Join-Path $PSScriptRoot ''Lib.psm1'')'
        'tests/scripts/Lib/Lib.Tests.ps1' = 'Import-Module (Join-Path $script:Scripts ''Lib.psm1'')'
        'tests/scripts/Other/Other.Tests.ps1' = 'Import-Module (Join-Path $script:Scripts ''Other.psm1'')'
        'tests/scripts/PathGlob/PathGlob.Tests.ps1' = 'Import-Module (Join-Path $script:Scripts ''PathGlob.psm1'')'
        'tests/scripts/Test-Tool/Test-Tool.Tests.ps1' = '$script:Tool = Join-Path $script:Scripts ''Test-Tool.ps1'''
        '.githooks/pre-commit' = 'pwsh -NoProfile -File "${root}/scripts/Test-Tool.ps1"'
    }

    # A feature branch off main that changes the paths and writes the files, with origin holding main
    function script:New-ChangeRepository([string[]]$ChangedPath, [hashtable]$File = @{}, [string[]]$Deleted = @())
    {
        $repository = New-RepositoryWithOrigin 'parts' $script:ToolFile
        git -C $repository checkout --quiet -b feature
        foreach ($path in $Deleted)
        {
            git -C $repository rm --quiet $path
        }
        foreach ($key in $File.Keys)
        {
            Set-RepositoryFile $repository $key $File[$key]
        }
        Add-RepositoryCommit $repository $ChangedPath

        return $repository
    }

    function script:Get-Needed([string]$Repository, [string]$Base = 'main', $Definition = $script:Definition)
    {
        return Get-LocalCheckNeededPart -Definition $Definition -Path $Repository -Head (git -C $Repository rev-parse HEAD) -Base $Base
    }

    function script:Resolve-Request([string]$Repository, [string[]]$Name)
    {
        return Resolve-LocalCheckRequest -Definition $script:Definition -Path $Repository -Head (git -C $Repository rev-parse HEAD) -Base 'main' -Name $Name
    }
}

Describe 'Get-LocalCheckAutomaticPart' {
    It 'has every part but the one that waits for its name' {
        Get-LocalCheckAutomaticPart -Definition $Definition | Should -Be $Every
    }
}

Describe 'Select-LocalCheckPart' {
    It 'orders the parts of a run and drops a repeat and an unknown name' {
        Select-LocalCheckPart -Definition $Definition -Part 'slow', 'build', 'docs', 'build', 'other' | Should -Be @('docs', 'build', 'slow')
    }
}

Describe 'Add-LocalCheckRequiredPart' {
    It 'adds the parts that <Part> needs' -ForEach @(
        @{ Part = @('package'); Expected = @('build', 'package') }
        @{ Part = @('slow', 'docs'); Expected = @('docs', 'build', 'slow') }
        @{ Part = @('shell', 'docs'); Expected = @('docs', 'shell') }
        @{ Part = @(); Expected = @() }
    ) {
        Add-LocalCheckRequiredPart -Definition $Definition -Part $Part | Should -Be $Expected
    }

    It 'follows a need through another part, also in a circle' {
        $chain = New-TestDefinition @{ Part = @(@{ Name = 'a'; Needs = 'b' }, @{ Name = 'b'; Needs = 'c' }, @{ Name = 'c'; Needs = 'a' }); Path = @(); Step = @() }
        Add-LocalCheckRequiredPart -Definition $chain -Part 'a' | Should -Be @('a', 'b', 'c')
    }
}

Describe 'Get-LocalCheckPathNeed' {
    It 'maps <Path> to the parts <Part> and the Pester folders by <Test>' -ForEach @(
        @{ Path = 'scripts/Test-Conventions.ps1'; Part = @('powershell'); Test = @('Graph') }
        @{ Path = 'tests/scripts/X/X.Tests.ps1'; Part = @('powershell'); Test = @('Graph') }
        @{ Path = 'scripts/checks.json'; Part = @(); Test = @('Graph') }
        @{ Path = 'PSScriptAnalyzerSettings.psd1'; Part = @('powershell'); Test = @('Graph') }
        @{ Path = 'scripts/box/lib.sh'; Part = @('shell'); Test = @('Graph') }
        @{ Path = '.githooks/pre-commit'; Part = @('shell', 'hooks'); Test = @() }
        @{ Path = 'tests/githooks/test.sh'; Part = @('shell', 'hooks'); Test = @() }
        @{ Path = 'scripts/tool-pins.json'; Part = @('workflows', 'powershell', 'shell'); Test = @('All', 'Graph') }
        @{ Path = 'scripts/tool-pins-project.json'; Part = @('workflows', 'powershell', 'shell'); Test = @('All', 'Graph') }
        @{ Path = '.github/workflows/ci.yml'; Part = @('workflows'); Test = @() }
        @{ Path = '.github/ISSUE_TEMPLATE/bug.yml'; Part = @(); Test = @() }
        @{ Path = 'DOCS/A.md'; Part = @(); Test = @() }
        @{ Path = '.gitleaks.toml'; Part = @(); Test = @() }
        @{ Path = '.devcontainer/Install.ps1'; Part = @('powershell'); Test = @() }
        @{ Path = 'src/A.cs'; Part = @('build'); Test = @() }
        @{ Path = 'src/Package.props'; Part = @('build', 'package'); Test = @() }
        @{ Path = 'src/run.ps1'; Part = @('powershell', 'build'); Test = @() }
    ) {
        $need = Get-LocalCheckPathNeed -Definition $Definition -Path $Path
        $need.Matched | Should -BeTrue
        $need.Part | Should -Be $Part
        $need.Test | Should -Be $Test
    }

    It 'maps <_> to every part and every Pester folder' -ForEach 'scripts/Invoke-LocalCheck.ps1', 'scripts/LocalCheckRun.psm1', 'scripts/LocalCheckProject.psm1', '.gitattributes', '.gitignore' {
        $need = Get-LocalCheckPathNeed -Definition $Definition -Path $_
        $need.Part | Should -Be $Every
        $need.Test | Should -Contain 'All'
    }

    It 'leaves out a path that the rule excludes' {
        $own = New-TestDefinition @{ Path = @(@{ Pattern = 'src/*'; Exclude = 'src/docs/*'; Part = 'build' }) }
        (Get-LocalCheckPathNeed -Definition $own -Path 'src/a.cs').Matched | Should -BeTrue
        (Get-LocalCheckPathNeed -Definition $own -Path 'src/docs/a.txt').Matched | Should -BeFalse
    }

    It 'matches no rule for an unknown path' {
        (Get-LocalCheckPathNeed -Definition $Definition -Path 'something/else.cs').Matched | Should -BeFalse
    }
}

Describe 'Get-LocalCheckHookScript' {
    It 'finds the scripts that the hooks run, and nothing without hooks' {
        Get-LocalCheckHookScript -Path (New-Repository 'hooks' $ToolFile) | Should -Be @('scripts/Test-Tool.ps1')
        Get-LocalCheckHookScript -Path (New-Repository 'plain') | Should -HaveCount 0
    }
}

Describe 'Get-LocalCheckNeededPart' {
    It 'needs nothing beyond the steps that always run for documents alone' {
        $needed = Get-Needed (New-ChangeRepository @('docs/a.md', 'README.md'))
        $needed.Part | Should -HaveCount 0
        $needed.Pester | Should -HaveCount 0
        $needed.Source | Should -Be 'the change against origin/main'
    }

    It 'needs the parts of the project in the order of a run' {
        $needed = Get-Needed (New-ChangeRepository @('src/Package.props', '.github/workflows/ci.yml', 'scripts/Other.psm1'))
        $needed.Part | Should -Be @('workflows', 'powershell', 'pester', 'build', 'package')
        $needed.Pester | Should -Be @('tests/scripts/Other')
    }

    It 'needs the folders of a script and of the scripts that import it, and the hooks that run it' {
        $needed = Get-Needed (New-ChangeRepository @('scripts/Lib.psm1'))
        $needed.Part | Should -Be @('powershell', 'pester', 'hooks')
        $needed.Pester | Should -Be @('tests/scripts/Lib', 'tests/scripts/Test-Tool')
    }

    It 'needs no hooks for a script that no hook depends on' {
        (Get-Needed (New-ChangeRepository @('scripts/Other.psm1', 'tests/scripts/Lib/Lib.Tests.ps1'))).Part | Should -Not -Contain 'hooks'
    }

    It 'gives a folder of the documentation check to the part docs' {
        $needed = Get-Needed (New-ChangeRepository @('scripts/PathGlob.psm1'))
        $needed.Part | Should -Be @('docs', 'powershell')
        $needed.Pester | Should -Be @('tests/scripts/PathGlob')
    }

    It 'takes the folders that a rule of the project names' {
        $own = New-TestDefinition @{ Path = @(@{ Pattern = 'data/*'; Test = 'tests/scripts/Other' }) }
        $needed = Get-Needed (New-ChangeRepository @('data/a.json')) 'main' $own
        $needed.Part | Should -Be @('pester')
        $needed.Pester | Should -Be @('tests/scripts/Other')
    }

    It 'needs every Pester folder for the pins of the tools' {
        $needed = Get-Needed (New-ChangeRepository @('scripts/tool-pins.json'))
        $needed.Part | Should -Be @('docs', 'workflows', 'powershell', 'shell', 'pester')
        $needed.Pester | Should -Be @('tests/scripts')
    }

    It 'needs every part and every folder for <Case>' -ForEach @(
        @{ Case = 'the local check itself'; Path = 'scripts/LocalCheckRun.psm1' }
        @{ Case = 'the project module'; Path = 'scripts/LocalCheckProject.psm1' }
        @{ Case = 'a path of no rule'; Path = 'unknown/x.dat' }
    ) {
        $needed = Get-Needed (New-ChangeRepository @('docs/a.md', $Path))
        $needed.Part | Should -Be $Every
        $needed.Pester | Should -Be @('tests/scripts')
    }

    It 'needs every Pester folder and the hooks when a script does not parse' {
        $needed = Get-Needed (New-ChangeRepository @('scripts/Other.psm1') @{ 'scripts/Broken.psm1' = 'function {' })
        $needed.Part | Should -Be @('docs', 'powershell', 'pester', 'hooks')
        $needed.Pester | Should -Be @('tests/scripts')
    }

    It 'reaches the files that name a deleted script' {
        $needed = Get-Needed (New-ChangeRepository @() @{} @('scripts/Lib.psm1'))
        $needed.Part | Should -Be @('powershell', 'pester', 'hooks')
        $needed.Pester | Should -Be @('tests/scripts/Lib', 'tests/scripts/Test-Tool')
    }

    It 'does not need the folder of a deleted test file that no longer exists' {
        (Get-Needed (New-ChangeRepository @() @{} @('tests/scripts/Other/Other.Tests.ps1'))).Pester | Should -HaveCount 0
    }

    It 'needs every part for an empty change' {
        $needed = Get-Needed (New-RepositoryWithOrigin 'empty')
        $needed.Part | Should -Be $Every
        $needed.Pester | Should -Be @('tests/scripts')
        $needed.Source | Should -Be 'the commit changes nothing against origin/main'
    }

    It 'needs every part without origin/<Base>' {
        $needed = Get-Needed (New-ChangeRepository @('docs/a.md')) 'lower'
        $needed.Part | Should -Be $Every
        $needed.Source | Should -Be 'origin/lower or the merge base with it was not found'
    }

    It 'needs every part in a repository without a commit' {
        $needed = Get-LocalCheckNeededPart -Definition $Definition -Path (New-Repository 'plain') -Head '' -Base 'main'
        $needed.Part | Should -Be $Every
        $needed.Pester | Should -Be @('tests/scripts')
    }

    It 'judges the change against the base of a stacked layer' {
        $repository = New-ChangeRepository @('src/Lower.cs')
        git -C $repository push --quiet origin HEAD:refs/heads/lower 2> $null
        Add-RepositoryCommit $repository @('docs/top.md')

        (Get-Needed $repository).Part | Should -Be @('build')
        (Get-Needed $repository 'lower').Part | Should -HaveCount 0
    }

    It 'counts a submodule that moved, also when .gitmodules ignores it' {
        $repository = New-RepositoryWithOrigin 'submodule'
        Add-IgnoredSubmodule $repository
        git -C $repository push --quiet origin main 2> $null
        git -C (Join-Path $repository 'sub') -c user.name=test -c user.email=test@example.test -c commit.gpgsign=false commit --quiet --allow-empty --message two
        git -C $repository -c submodule.sub.ignore=none add --force sub
        git -C $repository -c submodule.sub.ignore=none commit --quiet --message move
        git -C $repository rev-parse HEAD | Should -Not -Be (git -C $repository rev-parse origin/main)

        (Get-Needed $repository).Source | Should -Be 'the change against origin/main'
    }

    It 'counts both paths of a rename' {
        $repository = New-RepositoryWithOrigin 'rename'
        Add-RepositoryCommit $repository @('src/Old.cs')
        git -C $repository push --quiet origin main 2> $null
        New-Item -ItemType Directory -Path (Join-Path $repository 'docs') | Out-Null
        git -C $repository mv src/Old.cs docs/Old.md
        git -C $repository commit --quiet --message rename

        (Get-Needed $repository).Part | Should -Be @('build')
    }
}

Describe 'Resolve-LocalCheckRequest' {
    BeforeAll {
        $script:Changed = New-ChangeRepository @('scripts/Other.psm1')
    }

    It 'reads <Case>' -ForEach @(
        @{ Case = 'one part'; Name = @('shell'); Part = @('shell') }
        @{ Case = 'the one string that pwsh -File passes for a list'; Name = @('docs,pester'); Part = @('docs', 'pester') }
        @{ Case = 'the array of a call from PowerShell'; Name = @('pester', 'docs'); Part = @('docs', 'pester') }
        @{ Case = 'a quoted list with spaces and a repeat'; Name = @('powershell, docs,docs'); Part = @('docs', 'powershell') }
        @{ Case = 'a part that brings another'; Name = @('package'); Part = @('build', 'package') }
        @{ Case = 'a part that waits for its name'; Name = @('slow'); Part = @('build', 'slow') }
        @{ Case = 'all'; Name = @('all'); Part = @('docs', 'workflows', 'powershell', 'shell', 'pester', 'hooks', 'build', 'package') }
        @{ Case = 'all with the part that waits'; Name = @('all,slow'); Part = @('docs', 'workflows', 'powershell', 'shell', 'pester', 'hooks', 'build', 'package', 'slow') }
    ) {
        (Resolve-Request $Changed $Name).Part | Should -Be $Part
    }

    It 'takes what the change needs for auto' {
        $request = Resolve-Request $Changed 'auto'
        $request.Part | Should -Be @('powershell', 'pester')
        $request.Pester | Should -Be @('tests/scripts/Other')
        $request.Source | Should -Be 'the change against origin/main'
    }

    It 'starts everything that auto alone starts when another part is named with it' {
        $auto = Resolve-Request $Changed 'auto'
        $both = Resolve-Request $Changed 'auto,slow'
        $both.Part | Should -Be @('powershell', 'pester', 'build', 'slow')
        @($auto.Part | Where-Object { $_ -notin $both.Part }) | Should -HaveCount 0
        $both.Pester | Should -Be $auto.Pester
        $both.Source | Should -Be 'the change against origin/main, and slow named with -Part'
    }

    It 'runs every Pester folder for a named <_>, also next to auto' -ForEach 'docs', 'pester', 'all', 'auto,pester' {
        (Resolve-Request $Changed $_).Pester | Should -Be @('tests/scripts')
    }

    It 'refuses <Case>' -ForEach @(
        @{ Case = 'an unknown name'; Name = @('everything') }
        @{ Case = 'auto with an unknown name'; Name = @('auto,everything') }
        @{ Case = 'all with an unknown name'; Name = @('all,everything') }
        @{ Case = 'only commas'; Name = @(',') }
        @{ Case = 'no name'; Name = @() }
    ) {
        { Resolve-Request $Changed $Name } | Should -Throw -ExpectedMessage '-Part takes the parts docs, workflows, powershell, shell, pester, hooks, build, package, slow, auto for what the change needs, or all for every part but slow*'
    }
}

Describe 'Get-LocalCheckMissingPart' {
    It 'finds <Missing> missing for the parts <Part> and the need <Needed>' -ForEach @(
        @{ Part = @('docs', 'build'); Needed = @('docs', 'build'); Missing = @() }
        @{ Part = @('build', 'slow'); Needed = @('build'); Missing = @() }
        @{ Part = @('docs'); Needed = @('build', 'docs'); Missing = @('build') }
        @{ Part = @(); Needed = @('build', 'docs'); Missing = @('docs', 'build') }
    ) {
        Get-LocalCheckMissingPart -Definition $Definition -Part $Part -Needed $Needed | Should -Be $Missing
    }
}

Describe 'Format-LocalCheckScope' {
    It 'says <Expected>' -ForEach @(
        @{ Part = @('docs', 'build'); Folder = @(); Expected = 'parts docs, build' }
        @{ Part = @(); Folder = @('tests/scripts/A'); Expected = 'Pester folders tests/scripts/A' }
        @{ Part = @('pester'); Folder = @('tests/scripts/A', 'tests/scripts/B'); Expected = 'parts pester and Pester folders tests/scripts/A, tests/scripts/B' }
        @{ Part = @(); Folder = @(); Expected = 'nothing' }
    ) {
        Format-LocalCheckScope -Part $Part -Folder $Folder | Should -Be $Expected
    }
}
