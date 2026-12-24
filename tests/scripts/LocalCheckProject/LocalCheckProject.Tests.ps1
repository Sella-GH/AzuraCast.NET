#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'LocalCheckDefinition', 'LocalCheckParts', 'LocalCheckProject', 'LocalCheckWorkflowTrigger'

    $script:Definition = Get-LocalCheckDefinition -Root $Root
}

Describe 'The parts of this repository' {
    It 'are the general ones and those of the library, in the order of a run' {
        $Definition.Part.Name | Should -Be @('docs', 'workflows', 'powershell', 'shell', 'pester', 'hooks', 'restore', 'debug', 'build', 'package', 'aot', 'site', 'coverage', 'codeql')
        Get-LocalCheckAutomaticPart -Definition $Definition | Should -Be @('docs', 'workflows', 'powershell', 'shell', 'pester', 'hooks', 'restore', 'debug', 'build', 'package', 'aot', 'site')
    }

    It 'bring <Need> for <Name>' -ForEach @(
        @{ Name = 'debug'; Need = @('restore') }
        @{ Name = 'build'; Need = @('restore') }
        @{ Name = 'package'; Need = @('restore', 'build') }
        @{ Name = 'aot'; Need = @() }
        @{ Name = 'coverage'; Need = @('restore', 'build') }
    ) {
        Add-LocalCheckRequiredPart -Definition $Definition -Part $Name | Should -Be @($Need + $Name)
    }

    It 'have the steps in the order in which each one needs the result of another' {
        ($Definition.Step | Where-Object Part -In 'restore', 'debug', 'build', 'package', 'aot', 'site', 'coverage', 'codeql').Name | Should -Be @(
            'Restore', 'Build Debug', 'Build Release', 'Test Release', 'Coverage', 'Pack Release', 'Package', 'AOT check', 'Tool restore', 'Build library Release', 'API metadata', 'API site', 'CodeQL'
        )
    }

    It 'may not skip a step' {
        @($Definition.Step | Where-Object MaySkip) | Should -HaveCount 0
    }
}

Describe 'The path rules of this repository' {
    It 'give <Path> the parts <Part>' -ForEach @(
        @{ Path = 'tools/Update.ps1'; Part = @('powershell', 'debug', 'build') }
        @{ Path = 'tools/update.sh'; Part = @('shell', 'debug', 'build') }
        @{ Path = 'tests/githooks/test.sh'; Part = @('shell', 'hooks') }
        @{ Path = 'tests/scripts/X/X.Tests.ps1'; Part = @('powershell') }
        @{ Path = 'src/AzuraCast.NET/AzuraCastClient.cs'; Part = @('debug', 'build', 'package', 'aot', 'site') }
        @{ Path = 'src/CodeRules.Analyzers/A.cs'; Part = @('debug', 'build', 'package', 'aot', 'site') }
        @{ Path = 'samples/AzuraCast.NET.Samples.Console/Program.cs'; Part = @('debug', 'build', 'aot') }
        @{ Path = 'tests/AzuraCast.NET.AotCheck/Program.cs'; Part = @('debug', 'build', 'aot') }
        @{ Path = 'samples/AzuraCast.NET.Samples.Webhooks/Program.cs'; Part = @('debug', 'build') }
        @{ Path = 'tests/AzuraCast.NET.Tests/Client.cs'; Part = @('debug', 'build') }
        @{ Path = 'openapi/azuracast.json'; Part = @('debug', 'build') }
        @{ Path = 'tests/AzuraCast.NET.Tests/AzuraCast.NET.Tests.csproj'; Part = @('debug', 'build', 'package') }
        @{ Path = 'samples/AzuraCast.NET.Samples.Console/AzuraCast.NET.Samples.Console.csproj'; Part = @('debug', 'build', 'package', 'aot') }
        @{ Path = 'Directory.Build.props'; Part = @('debug', 'build', 'package', 'aot', 'site') }
        @{ Path = 'global.json'; Part = @('debug', 'build', 'package', 'aot', 'site') }
        @{ Path = 'AzuraCast.NET.slnx'; Part = @('debug', 'build', 'package', 'aot') }
        @{ Path = 'NuGet.Config'; Part = @('debug', 'build', 'package', 'aot') }
        @{ Path = 'BannedSymbols.txt'; Part = @('debug', 'build', 'package', 'aot') }
        @{ Path = 'src/.editorconfig'; Part = @('debug', 'build', 'package', 'aot') }
        @{ Path = '.config/dotnet-tools.json'; Part = @('package', 'site') }
        @{ Path = 'LICENSE'; Part = @('package') }
        @{ Path = 'docs/site/docfx.json'; Part = @('site') }
        @{ Path = 'docs/300-guides/x.md'; Part = @('debug', 'build', 'site') }
        @{ Path = 'docs/000-handbook/010-working-rules.md'; Part = @() }
        @{ Path = 'scripts/PackageSbom.psm1'; Part = @('powershell', 'package') } # test-graph: allow-data - The path is an argument, and the test does not read the file.
        @{ Path = 'scripts/PackageSuppression.psm1'; Part = @('powershell', 'package') } # test-graph: allow-data - The path is an argument, and the test does not read the file.
        @{ Path = 'scripts/PackageSymbol.psm1'; Part = @('powershell', 'package') } # test-graph: allow-data - The path is an argument, and the test does not read the file.
        @{ Path = 'scripts/DotnetCommand.psm1'; Part = @('powershell', 'package', 'aot') } # test-graph: allow-data - The path is an argument, and the test does not read the file.
    ) {
        $need = Get-LocalCheckPathNeed -Definition $Definition -Path $Path
        $need.Matched | Should -BeTrue
        $need.Part | Should -Be $Part
    }

    It 'starts the tests that read <Path>' -ForEach @(
        @{ Path = '.github/workflows/ci.yml'; Test = @('tests/scripts/LocalCheckProject') }
        @{ Path = '.github/workflows/pull-request.yml'; Test = @('tests/scripts/LocalCheckJob') }
        @{ Path = 'tests/code-coverage.xml'; Test = @('tests/scripts/LocalCheckCoverage') }
        @{ Path = '.github/codeql/codeql-config.yml'; Test = @('tests/scripts/LocalCheckCodeQL', 'tests/scripts/SarifFilter') }
        @{ Path = '.github/codeql/sarif-filter.txt'; Test = @('tests/scripts/LocalCheckCodeQL', 'tests/scripts/SarifFilter') }
    ) {
        (Get-LocalCheckPathNeed -Definition $Definition -Path $Path).Test | Should -Be $Test
    }
}

Describe 'The jobs of ci.yml' {
    BeforeAll {
        $script:Workflow = [System.IO.File]::ReadAllText((Join-Path $Root '.github/workflows/ci.yml'))
        $script:JobPart = [string[]]@([regex]::Matches($Workflow, '(?m)^ +part: (?<part>[a-z0-9,-]+)\r?$') | ForEach-Object { $_.Groups['part'].Value })
        $script:NamedPart = [string[]]@($JobPart | ForEach-Object { $_ -split ',' })
    }

    It 'run together every part of all, and no other' {
        Add-LocalCheckRequiredPart -Definition $Definition -Part $NamedPart | Should -Be (Get-LocalCheckAutomaticPart -Definition $Definition)
        $NamedPart | Should -BeIn $Definition.Part.Name
    }

    It 'pack in one job, and only that one uploads the package' {
        @($NamedPart | Where-Object { $_ -eq 'package' }) | Should -HaveCount 1
        $Workflow | Should -Match "if: contains\(matrix\.part, 'package'\)\r?\n +uses: actions/upload-artifact@"
        [regex]::Matches($Workflow, 'actions/upload-artifact@') | Should -HaveCount 1
    }
}

Describe 'The workflow triggers of this repository' {
    It 'let <Name> start on <Event>, and no workflow without an entry' -ForEach @(
        @{ Name = 'backports.yml'; Event = 'issue_comment' }
        @{ Name = 'ci.yml'; Event = 'push' }
        @{ Name = 'codeql.yml'; Event = 'schedule' }
        @{ Name = 'openapi-snapshot.yml'; Event = 'schedule' }
        @{ Name = 'pull-request.yml'; Event = 'pull_request' }
        @{ Name = 'pull-request-text.yml'; Event = 'pull_request' }
    ) {
        $files = foreach ($file in $Name, 'other.yml')
        {
            $path = Join-Path $TestDrive $file
            Set-Content -LiteralPath $path -Value 'on:', "  ${Event}:"
            Get-Item -LiteralPath $path
        }
        Get-WorkflowTriggerProblem -File $files -Allowed $Definition.Trigger | Should -Be "other.yml: $Event is not allowed"
    }

    It 'refuse pull_request_target in <_>, which would give the code of a fork the secrets' -ForEach 'pull-request.yml', 'pull-request-text.yml' {
        $path = Join-Path $TestDrive $_
        Set-Content -LiteralPath $path -Value 'on:', '  pull_request_target:'
        Get-WorkflowTriggerProblem -File (Get-Item -LiteralPath $path) -Allowed $Definition.Trigger | Should -Be "${_}: pull_request_target is not allowed"
    }

    It 'name six workflows and no more' {
        $Definition.Trigger.Keys | Should -HaveCount 6
    }
}
