#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'LocalCheckDefinition', 'LocalCheckJob', 'LocalCheckParts'

    $script:Definition = Get-LocalCheckDefinition -Root $Root
}

Describe 'Select-LocalCheckJobPart' {
    It 'keeps <Expected> of <Part> when the change needs <Needed>' -ForEach @(
        @{ Part = @('docs', 'pester'); Needed = @('pester', 'build'); Expected = @('pester') }
        @{ Part = @('debug'); Needed = @('restore', 'debug', 'build'); Expected = @('debug') }
        @{ Part = @('debug'); Needed = @('restore', 'build'); Expected = @() }
        @{ Part = @('build', 'package', 'coverage'); Needed = @(); Expected = @('coverage') }
        @{ Part = @('build', 'package', 'coverage'); Needed = @('build'); Expected = @('build', 'coverage') }
    ) {
        Select-LocalCheckJobPart -Definition $Definition -Part $Part -Needed $Needed | Should -Be $Expected
    }

    It 'refuses a part that does not exist' {
        { Select-LocalCheckJobPart -Definition $Definition -Part 'debug', 'relase' -Needed @() } | Should -Throw -ExpectedMessage '*do not exist: relase.'
    }
}

Describe 'The jobs of pull-request.yml' {
    BeforeAll {
        $script:Workflow = [System.IO.File]::ReadAllText((Join-Path $Root '.github/workflows/pull-request.yml')).Replace("`r", '')
        $script:JobPart = [string[]]@([regex]::Matches($Workflow, '(?m)^ +part: (?<part>[a-z0-9,-]+)$') | ForEach-Object { $_.Groups['part'].Value })

        # The parts that the jobs run together for a change, and those that one run with auto,coverage would
        function script:Get-JobUnion([string[]]$Needed)
        {
            $run = foreach ($job in $JobPart)
            {
                $chosen = @(Select-LocalCheckJobPart -Definition $Definition -Part ($job -split ',') -Needed $Needed)
                Add-LocalCheckRequiredPart -Definition $Definition -Part $chosen
            }

            return Select-LocalCheckPart -Definition $Definition -Part @($run)
        }

        function script:Get-SingleRun([string[]]$Needed)
        {
            return Add-LocalCheckRequiredPart -Definition $Definition -Part @($Needed + 'coverage')
        }
    }

    It 'run together what one run with auto,coverage does, for no part, for all of them and for those of each path rule' {
        $needs = @('') + @((Get-LocalCheckAutomaticPart -Definition $Definition) -join ',') + @($Definition.Path | ForEach-Object { @($_.Part) -join ',' }) | Select-Object -Unique
        foreach ($need in $needs)
        {
            $needed = @(Add-LocalCheckRequiredPart -Definition $Definition -Part @($need -split ',' | Where-Object { $_ }))
            Get-JobUnion $needed | Should -Be (Get-SingleRun $needed) -Because "the change needs '$need'"
        }
    }

    It 'run together what one run with auto,coverage does, for <_> alone' -ForEach 'docs', 'workflows', 'powershell', 'shell', 'pester', 'hooks', 'debug', 'build', 'package', 'aot', 'site' {
        $needed = @(Add-LocalCheckRequiredPart -Definition $Definition -Part $_)
        Get-JobUnion $needed | Should -Be (Get-SingleRun $needed)
    }

    It 'name each part once' {
        $named = @($JobPart | ForEach-Object { $_ -split ',' })
        $named | Should -Be @($named | Select-Object -Unique)
    }

    It 'end with the required check, which always runs and needs every other job' {
        $job = [regex]::Matches(($Workflow -split '(?m)^jobs:\n')[1], '(?ms)^  (?<id>[a-z-]+):\n(?<body>.*?)(?=^  [a-z-]+:\n|\z)')
        $other = @($job | Select-Object -SkipLast 1 | ForEach-Object { $_.Groups['id'].Value })
        $last = $job[-1].Groups['body'].Value
        $other.Count | Should -BeGreaterThan 0
        $last | Should -Match '(?m)^    name: Pull request check$'
        $last | Should -Match '(?m)^    if: always\(\)$'
        $last | Should -Match "(?m)^    needs: \[$($other -join ', ')\]$"
    }

    It 'only read the repository and get no secret' {
        [regex]::Matches($Workflow, '(?m)^ *permissions:') | Should -HaveCount 1
        $Workflow | Should -Match '(?m)^permissions:\n  contents: read\n\n'
        $Workflow | Should -Not -Match 'secrets\.|secrets\[|github\.token'
    }
}
