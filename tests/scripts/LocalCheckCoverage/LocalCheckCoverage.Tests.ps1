#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    . (Join-Path $PSScriptRoot '../LocalCheckTestHelpers.ps1')
    Import-ScriptModule 'LocalCheckCommon', 'LocalCheckCoverage'

    # A report as the coverage extension writes it: absolute paths and no sources
    function script:New-CoverageXml([string[]]$File, [int]$Valid = 1000, [string]$Rate = '0.98765')
    {
        $classes = $File | ForEach-Object { "<class line-rate=`"1`" name=`"C`" filename=`"$_`"><methods /><lines><line number=`"3`" hits=`"1`" branch=`"False`" /></lines></class>" }
        return "<?xml version=`"1.0`" encoding=`"utf-8`"?><coverage line-rate=`"$Rate`" lines-valid=`"$Valid`"><packages><package name=`"AzuraCast.NET`"><classes>$($classes -join '')</classes></package></packages></coverage>"
    }
}

Describe 'ConvertTo-RepositoryCoverageReport' {
    BeforeEach {
        $script:Repository = Join-Path $TestDrive ([guid]::NewGuid().ToString('N'))
        $script:Source = Join-Path $script:Repository 'in.xml'
        $script:Destination = Join-Path $script:Repository 'artifacts/coverage/out.xml'
    }

    It 'writes paths relative to the repository with forward slashes and returns the share of the covered lines' {
        $files = @('src/AzuraCast.NET/A.cs', 'src/AzuraCast.NET/Admin/B.g.cs')
        Set-RepositoryFile $script:Repository 'in.xml' (New-CoverageXml @($files | ForEach-Object { [System.IO.Path]::GetFullPath((Join-Path $script:Repository $_)) }))
        ConvertTo-RepositoryCoverageReport -Root $script:Repository -Path $script:Source -Destination $script:Destination | Should -Be 0.98765
        $report = [xml](Get-Content -LiteralPath $script:Destination -Raw)
        @($report.SelectNodes('//class') | ForEach-Object { $_.GetAttribute('filename') }) | Should -Be $files
        $report.coverage.FirstChild.Name | Should -Be 'sources'
        $report.coverage.sources.source | Should -Be '.'
        @($report.SelectNodes('//line')).Count | Should -Be 2
    }

    It 'refuses a file outside the repository' {
        Set-RepositoryFile $script:Repository 'in.xml' (New-CoverageXml @(Join-Path $TestDrive 'elsewhere/A.cs'))
        { ConvertTo-RepositoryCoverageReport -Root $script:Repository -Path $script:Source -Destination $script:Destination } | Should -Throw '*outside the repository*A.cs'
        Test-Path $script:Destination | Should -BeFalse
    }

    It 'refuses a report without a line' {
        Set-RepositoryFile $script:Repository 'in.xml' (New-CoverageXml @() -Valid 0)
        { ConvertTo-RepositoryCoverageReport -Root $script:Repository -Path $script:Source -Destination $script:Destination } | Should -Throw '*no line of the library*'
        Test-Path $script:Destination | Should -BeFalse
    }
}

Describe 'Invoke-CoverageStep' {
    BeforeEach {
        $script:Context = New-TestContext
        $script:Context.Root = Join-Path $TestDrive ([guid]::NewGuid().ToString('N'))
        $script:Report = Join-Path $script:Context.Root 'artifacts/coverage/coverage.cobertura.xml'
        Set-RepositoryFile $script:Context.Root 'artifacts/coverage/coverage.cobertura.xml' 'the report of an earlier run'

        # Writes what dotnet test leaves in the results folder: a report of each framework and the merged ones
        function script:Set-MergedReport([int]$Count)
        {
            $xml = New-CoverageXml @(Join-Path $script:Context.Root 'src/AzuraCast.NET/A.cs')
            Set-RepositoryFile $script:Context.LogDirectory 'coverage/one.cobertura.xml' $xml
            for ($i = 0; $i -lt $Count; $i++)
            {
                Set-RepositoryFile $script:Context.LogDirectory "coverage/merged/merged-$i.cobertura.xml" $xml
            }
        }
    }

    It 'runs the library tests without the allocation tests and writes the merged report' {
        Mock -ModuleName LocalCheckCoverage Invoke-Logged { 0 }
        Set-MergedReport 1
        $result = Invoke-CoverageStep $script:Context (New-LogFile)
        $result.Status | Should -Be 'PASS'
        $result.Detail | Should -Be '98.8 % of the lines covered, artifacts/coverage/coverage.cobertura.xml'
        ([xml](Get-Content -LiteralPath $script:Report -Raw)).SelectSingleNode('//class').GetAttribute('filename') | Should -Be 'src/AzuraCast.NET/A.cs'
        Should -Invoke -ModuleName LocalCheckCoverage Invoke-Logged -Times 1 -Exactly -ParameterFilter {
            $File -eq 'dotnet' -and ($Arguments -join ' ') -eq "test --project tests/AzuraCast.NET.Tests/AzuraCast.NET.Tests.csproj -c Release --no-build --filter-not-trait Category=Allocation --results-directory $(Join-Path $script:Context.LogDirectory 'coverage') --coverage --coverage-output-format cobertura --coverage-settings $(Join-Path $script:Context.Root 'tests/code-coverage.xml')"
        }
    }

    It 'fails with the tests and leaves no old report behind' {
        Mock -ModuleName LocalCheckCoverage Invoke-Logged { 2 }
        Set-MergedReport 1
        $result = Invoke-CoverageStep $script:Context (New-LogFile)
        $result.Status | Should -Be 'FAIL'
        $result.Detail | Should -Be 'exit code 2'
        Test-Path $script:Report | Should -BeFalse
    }

    It 'fails when the run left <Count> merged reports' -ForEach @(@{ Count = 0 }, @{ Count = 2 }) {
        Mock -ModuleName LocalCheckCoverage Invoke-Logged { 0 }
        Set-MergedReport $Count
        $result = Invoke-CoverageStep $script:Context (New-LogFile)
        $result.Status | Should -Be 'FAIL'
        $result.Detail | Should -BeLike "*found $Count"
        Test-Path $script:Report | Should -BeFalse
    }
}

Describe 'tests/code-coverage.xml' {
    BeforeAll {
        $settings = [xml](Get-Content -LiteralPath (Join-Path $script:Root 'tests/code-coverage.xml') -Raw)
        $script:Module = $settings.Configuration.CodeCoverage.ModulePaths.Include.ModulePath
        $script:LeftOut = $settings.Configuration.CodeCoverage.Sources.Exclude.Source
    }

    It 'measures the library alone' {
        foreach ($folder in 'C:\bin\', '/bin/')
        {
            "${folder}AzuraCast.NET.dll" | Should -Match $script:Module
            "${folder}AzuraCast.NET.Testing.dll" | Should -Not -Match $script:Module
            "${folder}AzuraCast.NET.Tests.dll" | Should -Not -Match $script:Module
        }
    }

    It 'leaves out the output of the source generators and keeps the committed generated files' {
        'C:\src\AzuraCast.NET\artifacts\obj\AzuraCast.NET\release_net11.0\G\Json.g.cs' | Should -Match $script:LeftOut
        '/src/AzuraCast.NET/artifacts/obj/AzuraCast.NET/release_net11.0/G/Json.g.cs' | Should -Match $script:LeftOut
        '/src/AzuraCast.NET/src/AzuraCast.NET/AzuraCastError.g.cs' | Should -Not -Match $script:LeftOut
    }
}
