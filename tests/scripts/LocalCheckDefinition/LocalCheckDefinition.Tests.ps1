#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    . (Join-Path $PSScriptRoot '../LocalCheckTestHelpers.ps1')
    Import-ScriptModule 'LocalCheckDefinition', 'LocalCheckParts'
}

Describe 'New-LocalCheckDefinition' {
    It 'puts the parts and steps of the project after the general ones' {
        $definition = New-TestDefinition
        $definition.Part.Name | Should -Be @('docs', 'workflows', 'powershell', 'shell', 'pester', 'hooks', 'build', 'package', 'slow')
        $definition.Step.Name[0] | Should -Be 'gitleaks'
        $definition.Step.Name[-3..-1] | Should -Be @('Build', 'Pack', 'Slow')
    }

    It 'takes a project that has only a name' {
        $definition = New-LocalCheckDefinition -Root $Root -Project @{ Name = 'small' }
        $definition.Part.Name | Should -Be @('docs', 'workflows', 'powershell', 'shell', 'pester', 'hooks')
        $definition.Trigger.Count | Should -Be 0
        $definition.GitleaksConfiguration | Should -Be ''
    }

    It 'keeps the reason why a step may be skipped, and gives the others none' {
        $definition = New-TestDefinition @{ Step = @(@{ Name = 'Smoke test'; Part = 'build'; MaySkip = 'it needs a device'; Action = { } }) }
        ($definition.Step | Where-Object Name -EQ 'Smoke test').MaySkip | Should -Be 'it needs a device'
        ($definition.Step | Where-Object Name -EQ 'Smoke test').LogName | Should -Be 'smoke-test.log'
        @($definition.Step | Where-Object { $_.Name -ne 'Smoke test' -and $_.MaySkip }) | Should -HaveCount 0
    }

    It 'gives the part all of a path every part that does not wait for its name' {
        $definition = New-TestDefinition @{ Path = @(@{ Pattern = 'every.txt'; Part = 'all' }) }
        $definition.Path[-1].Part | Should -Be @('docs', 'workflows', 'powershell', 'shell', 'pester', 'hooks', 'build', 'package')
    }

    It 'gives a path of the part <Part> with the tests <Test> the tests <Expected>' -ForEach @(
        @{ Part = 'pester'; Test = @(); Expected = @('All') }
        @{ Part = 'docs'; Test = @(); Expected = @('All') }
        @{ Part = 'all'; Test = @(); Expected = @('All') }
        @{ Part = 'all'; Test = @('None'); Expected = @('All') }
        @{ Part = 'tested'; Test = @(); Expected = @('All') }
        @{ Part = 'pester'; Test = @('Graph'); Expected = @('Graph') }
        @{ Part = 'shell'; Test = @(); Expected = @() }
    ) {
        $change = @{ Part = @(@{ Name = 'tested'; Needs = 'pester' }); Path = @(@{ Pattern = 'x'; Part = $Part; Test = $Test }); Step = @() }
        (New-TestDefinition $change).Path[-1].Test | Should -Be $Expected
    }

    It 'has the step Documentation coverage only in a repository with its script' {
        $without = New-TestDefinition -Root (New-Repository 'plain')
        $with = New-TestDefinition -Root (New-Repository 'coverage' @{ 'scripts/Test-DocumentationCoverage.ps1' = 'x' })
        $without.Step.Name | Should -Not -Contain 'Documentation coverage'
        $with.Step.Name | Should -Contain 'Documentation coverage'
    }

    It 'refuses <Case>' -ForEach @(
        @{ Case = 'an unknown key'; Change = @{ Steps = @() }; Message = '*unknown key Steps in a Project*' }
        @{ Case = 'an unknown key of a step'; Change = @{ Step = @(@{ Name = 'A'; Action = { }; Skip = 'x' }) }; Message = '*unknown key Skip in a Step*' }
        @{ Case = 'a name that cannot be a folder'; Change = @{ Name = 'a/b' }; Message = "*has the name 'a/b'*" }
        @{ Case = 'the part name auto'; Change = @{ Part = @(@{ Name = 'auto' }) }; Message = "*names a part 'auto'*" }
        @{ Case = 'the part name all'; Change = @{ Part = @(@{ Name = 'all' }) }; Message = "*names a part 'all'*" }
        @{ Case = 'a part that exists already'; Change = @{ Part = @(@{ Name = 'docs' }) }; Message = '*names the part docs, which exists already*' }
        @{ Case = 'a part that needs no part'; Change = @{ Part = @(@{ Name = 'build'; Needs = 'gone' }) }; Message = '*part build needs gone, which is no part*' }
        @{ Case = 'a path with an unknown part'; Change = @{ Path = @(@{ Pattern = 'a'; Part = 'gone' }) }; Message = '*gives the path a the part gone*' }
        @{ Case = 'a path with a part that waits for its name'; Change = @{ Path = @(@{ Pattern = 'a'; Part = 'slow' }) }; Message = '*gives the path a the part slow*' }
        @{ Case = 'a path without a pattern'; Change = @{ Path = @(@{ Part = 'build' }) }; Message = '*lacks the key Pattern in a Path*' }
        @{ Case = 'a path with other tests'; Change = @{ Path = @(@{ Pattern = 'a'; Test = 'tests/unit' }) }; Message = '*the tests tests/unit*' }
        @{ Case = 'a step of an unknown part'; Change = @{ Step = @(@{ Name = 'A'; Part = 'gone'; Action = { } }) }; Message = "*gives the step A to 'gone'*" }
        @{ Case = 'a step of two parts'; Change = @{ Step = @(@{ Name = 'A'; Part = 'build', 'package'; Action = { } }) }; Message = "*gives the step A to 'build, package'*" }
        @{ Case = 'two steps with one log'; Change = @{ Step = @(@{ Name = 'A b'; Action = { } }, @{ Name = 'a-B'; Action = { } }) }; Message = '*names two steps*' }
        @{ Case = 'the name of a general step'; Change = @{ Step = @(@{ Name = 'Pester'; Action = { } }) }; Message = '*names two steps*' }
        @{ Case = 'a step without a script block'; Change = @{ Step = @(@{ Name = 'A'; Action = 'dotnet build' }) }; Message = '*needs a script block as the action of the step A*' }
        @{ Case = 'a step that may be skipped without a reason'; Change = @{ Step = @(@{ Name = 'A'; Action = { }; MaySkip = $true }) }; Message = '*needs the reason as the text of MaySkip in the step A*' }
        @{ Case = 'triggers that are a list'; Change = @{ Trigger = @('push') }; Message = '*in Trigger*' }
    ) {
        { New-LocalCheckDefinition -Root $Root -Project (New-TestProject $Change) } | Should -Throw -ExpectedMessage $Message
    }

    It 'refuses a project that is no hashtable' {
        { New-LocalCheckDefinition -Root $Root -Project $null } | Should -Throw -ExpectedMessage '*needs a hashtable*'
    }
}

Describe 'Get-LocalCheckDefinition' {
    It 'refuses a repository without a project module' {
        { Get-LocalCheckDefinition -Root (New-Repository 'none') } | Should -Throw -ExpectedMessage '*scripts/LocalCheckProject.psm1 is missing*'
    }

    It 'refuses a project module without the function' {
        $repository = New-Repository 'empty' @{ 'scripts/LocalCheckProject.psm1' = 'function Get-Other { }' }
        { Get-LocalCheckDefinition -Root $repository } | Should -Throw -ExpectedMessage '*exports no function Get-LocalCheckProject*'
    }

    It 'reads the project module of a repository' {
        $repository = New-Repository 'own' @{ 'scripts/LocalCheckProject.psm1' = "function Get-LocalCheckProject { return @{ Name = 'own' } }" }
        (Get-LocalCheckDefinition -Root $repository).Name | Should -Be 'own'
    }
}

Describe 'The project module of this repository' {
    It 'has a rule for every path that git tracks, so that no known path falls back to every part' {
        $definition = Get-LocalCheckDefinition -Root $Root
        $unmatched = @(git -C $Root ls-files | Where-Object { -not (Get-LocalCheckPathNeed -Definition $definition -Path $_).Matched })
        $unmatched | Should -BeNullOrEmpty
    }
}
