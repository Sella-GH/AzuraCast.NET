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
        Select-LocalCheckJobPart -Definition $Definition -Part $Part -Needed $Needed | Should-BeCollection $Expected
    }

    It 'refuses a part that does not exist' {
        { Select-LocalCheckJobPart -Definition $Definition -Part 'debug', 'relase' -Needed @() } |
            Should-Throw -ExceptionMessage '*do not exist: relase.'
    }
}

Describe 'The jobs of pull-request.yml' {
    BeforeAll {
        $file = Join-Path $Root '.github/workflows/pull-request.yml'
        $script:Workflow = [System.IO.File]::ReadAllText($file).Replace("`r", '')
        $script:JobPart = [string[]]@([regex]::Matches($Workflow, '(?m)^ +part: (?<part>[a-z0-9,-]+)$') |
                ForEach-Object { $_.Groups['part'].Value })

        # The parts that the jobs run together for a change, and those that one run with auto,coverage would
        function script:Get-JobUnion
        {
            [CmdletBinding()]
            [OutputType([string])]
            param([string[]]$Needed)

            $run = foreach ($job in $JobPart)
            {
                $chosen = @(Select-LocalCheckJobPart -Definition $Definition -Part ($job -split ',') -Needed $Needed)
                Add-LocalCheckRequiredPart -Definition $Definition -Part $chosen
            }

            return Select-LocalCheckPart -Definition $Definition -Part @($run)
        }

        function script:Get-SingleRun
        {
            [CmdletBinding()]
            [OutputType([string])]
            param([string[]]$Needed)

            return Add-LocalCheckRequiredPart -Definition $Definition -Part @($Needed + 'coverage')
        }
    }

    It 'run together what one run with auto,coverage does, for no part, for all of them and for those of each path rule' {
        $needs = @(
            ''
            (Get-LocalCheckAutomaticPart -Definition $Definition) -join ','
            $Definition.Path | ForEach-Object { @($_.Part) -join ',' }
        ) | Select-Object -Unique
        foreach ($need in $needs)
        {
            $needed = @(Add-LocalCheckRequiredPart -Definition $Definition -Part @($need -split ',' | Where-Object { $_ }))
            Get-JobUnion $needed | Should-BeCollection @(Get-SingleRun $needed) -Because "the change needs '$need'"
        }
    }

    It 'run together what one run with auto,coverage does, for <_> alone' -ForEach 'docs', 'workflows', 'powershell',
    'shell', 'dockerfiles', 'pester', 'hooks', 'debug', 'build', 'package', 'linux', 'aot', 'site' {
        $needed = @(Add-LocalCheckRequiredPart -Definition $Definition -Part $_)
        Get-JobUnion $needed | Should-BeCollection @(Get-SingleRun $needed)
    }

    It 'name each part once' {
        $named = @($JobPart | ForEach-Object { $_ -split ',' })
        $named | Should-BeCollection @($named | Select-Object -Unique)
    }

    It 'end with the required check, which always runs and needs every other job' {
        $jobs = ($Workflow -split '(?m)^jobs:\n')[1]
        $job = [regex]::Matches($jobs, '(?ms)^  (?<id>[a-z-]+):\n(?<body>.*?)(?=^  [a-z-]+:\n|\z)')
        $other = @($job | Select-Object -SkipLast 1 | ForEach-Object { $_.Groups['id'].Value })
        $last = $job[-1].Groups['body'].Value
        $other.Count | Should-BeGreaterThan 0
        $last | Should-MatchString '(?m)^    name: Pull request check$' -CaseSensitive
        $last | Should-MatchString '(?m)^    if: always\(\)$' -CaseSensitive
        $last | Should-MatchString "(?m)^    needs: \[$($other -join ', ')\]$" -CaseSensitive
    }

    It 'only read the repository and get no secret' {
        [regex]::Matches($Workflow, '(?m)^ *permissions:') | Should-BeCollection -Count 1
        $Workflow | Should-MatchString '(?m)^permissions:\n  contents: read\n\n' -CaseSensitive
        $Workflow | Should-NotMatchString 'secrets\.|secrets\['
    }

    It 'give the token of the run, which only reads, to the step of the local check alone' {
        [regex]::Matches($Workflow, 'github\.token') | Should-BeCollection -Count 1
        $Workflow | Should-MatchString '(?m)^      - name: Run the local check\n(?: .*\n)*? {10}GH_TOKEN: \$\{\{ github\.token \}\}\n' -CaseSensitive
    }
}
