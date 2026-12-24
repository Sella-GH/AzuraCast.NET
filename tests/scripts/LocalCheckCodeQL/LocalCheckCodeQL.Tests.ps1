#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    . (Join-Path $PSScriptRoot '../LocalCheckTestHelpers.ps1')
    Import-ScriptModule 'LocalCheckCommon', 'LocalCheckTools', 'LocalCheckCodeQL'
}

Describe 'Read-CodeQLPack' {
    It 'reads the packs of every language as name@version and leaves out the other keys' {
        $path = Join-Path $TestDrive 'config.yml'
        Set-Content -Path $path -Value @('name: "x"', '', 'packs:', '  csharp:', '    - a/b@1.2.3', '    - c/d@~2.0.0:path/to/queries', '', 'threat-models: [ local ]', 'paths:', '  - src')
        Read-CodeQLPack -Path $path | Should -Be @('a/b@1.2.3', 'c/d@~2.0.0:path/to/queries')
    }

    It 'reads past the comments and the quotation marks of the file' {
        $path = Join-Path $TestDrive 'config.yml'
        Set-Content -Path $path -Value @('packs: # pinned', '  csharp:', '    - a/b@1.2.3 # why', '# a comment at the start of the line', '    # - e/f@3.0.0', "    - 'c/d@2.0.0'", '    - "g/h@4.0.0"')
        Read-CodeQLPack -Path $path | Should -Be @('a/b@1.2.3', 'c/d@2.0.0', 'g/h@4.0.0')
    }

    It 'refuses a pack without a version: <Pack>' -ForEach @(
        @{ Pack = 'a/b' }
        @{ Pack = 'a/b # why' }
        @{ Pack = 'a/b:path/to/queries' }
    ) {
        $path = Join-Path $TestDrive 'config.yml'
        Set-Content -Path $path -Value @('packs:', '  csharp:', '    - a/b@1.2.3', "    - $Pack")
        { Read-CodeQLPack -Path $path } | Should -Throw "The pack $(($Pack -split ' ')[0]) in * has no version*"
    }

    It 'finds the three pinned packs in the configuration of the repository' {
        Read-CodeQLPack -Path (Join-Path $PSScriptRoot '../../../.github/codeql/codeql-config.yml') | Should -HaveCount 3
    }
}

Describe 'Invoke-CodeQLStep' {
    BeforeEach {
        Mock -ModuleName LocalCheckCodeQL Get-LocalCheckWorkDirectory { $TestDrive }
        Mock -ModuleName LocalCheckCodeQL Get-LocalCheckStorageRoot { $null }
        # The step reads its configuration by paths from the root of the repository
        Push-Location (Join-Path $PSScriptRoot '../../..')
    }

    AfterEach {
        Pop-Location
    }

    It 'skips on a platform without a pinned download' {
        Mock -ModuleName LocalCheckCodeQL Get-PinnedTool { throw [System.NotSupportedException]::new('no pinned download') }
        (Invoke-CodeQLStep (New-TestContext) (New-LogFile)).Status | Should -Be 'SKIP'
    }

    It 'fails on any other error of the tool lookup' {
        Mock -ModuleName LocalCheckCodeQL Get-PinnedTool { throw 'checksum mismatch' }
        $result = Invoke-CodeQLStep (New-TestContext) (New-LogFile)
        $result.Status | Should -Be 'FAIL'
        $result.Detail | Should -Be 'checksum mismatch'
    }

    It 'fails before any download when the configuration has a pack without a version' {
        Mock -ModuleName LocalCheckCodeQL Get-PinnedTool { 'codeql' }
        Mock -ModuleName LocalCheckCodeQL Invoke-Logged { 0 }
        $repository = Join-Path $TestDrive 'unpinned'
        $null = New-Item -ItemType Directory -Path (Join-Path $repository '.github/codeql')
        Copy-Item -Path (Join-Path $PSScriptRoot '../../../.github/codeql/sarif-filter.txt') -Destination (Join-Path $repository '.github/codeql')
        Set-Content -Path (Join-Path $repository '.github/codeql/codeql-config.yml') -Value @('packs:', '  csharp:', '    - a/b')
        Push-Location $repository
        try
        {
            $result = Invoke-CodeQLStep (New-TestContext) (New-LogFile)
        }
        finally
        {
            Pop-Location
        }

        $result.Status | Should -Be 'FAIL'
        $result.Detail | Should -BeLike '*a/b*has no version*'
        Should -Invoke -ModuleName LocalCheckCodeQL Get-PinnedTool -Times 0 -Exactly
        Should -Invoke -ModuleName LocalCheckCodeQL Invoke-Logged -Times 0 -Exactly
    }

    It 'fails when the database of the workflows cannot be created, and allows scripts only for that call' {
        Mock -ModuleName LocalCheckCodeQL Get-PinnedTool { 'codeql' }
        Mock -ModuleName LocalCheckCodeQL Invoke-Logged {
            if ($Arguments -contains '--language=actions')
            {
                $script:PolicyOfTheActionsCall = $Environment.PSExecutionPolicyPreference
                return 1
            }
            $script:PolicyOfOtherCalls += @($Environment.PSExecutionPolicyPreference)
            if ($Arguments -contains '--language=csharp')
            {
                $script:EnvironmentOfTheBuild = $Environment
                $script:TemporaryFolderExisted = Test-Path -LiteralPath $Environment.TMP -PathType Container
            }
            return 0
        }
        $script:PolicyOfOtherCalls = @()
        $script:EnvironmentOfTheBuild = @{}
        $script:TemporaryFolderExisted = $false
        $context = New-TestContext
        $result = Invoke-CodeQLStep $context (New-LogFile)

        $result.Status | Should -Be 'FAIL'
        $result.Detail | Should -Be 'database create for actions failed (exit code 1)'
        $script:PolicyOfTheActionsCall | Should -Be 'Bypass'
        $script:PolicyOfOtherCalls | Should -Not -Contain 'Bypass'
        $script:EnvironmentOfTheBuild.Keys | Sort-Object | Should -Be @('MSBUILDDISABLENODEREUSE', 'TEMP', 'TMP', 'TMPDIR')
        $script:EnvironmentOfTheBuild.MSBUILDDISABLENODEREUSE | Should -Be '1'
        $script:EnvironmentOfTheBuild.TMP | Should -BeLike '*azuracast-net-codeql-*temp'
        $script:EnvironmentOfTheBuild.TEMP | Should -Be $script:EnvironmentOfTheBuild.TMP
        $script:EnvironmentOfTheBuild.TMPDIR | Should -Be $script:EnvironmentOfTheBuild.TMP
        $script:TemporaryFolderExisted | Should -BeTrue
        Should -Invoke -ModuleName LocalCheckCodeQL Get-LocalCheckWorkDirectory -Times 1 -Exactly
        Get-ChildItem -Path $TestDrive -Filter 'azuracast-net-codeql-*' | Should -BeNullOrEmpty
        Should -Invoke -ModuleName LocalCheckCodeQL Invoke-Logged -ParameterFilter { $Arguments -contains 'githubsecuritylab/codeql-csharp-queries@0.9.2' }
    }

    It 'keeps the caches of the CLI <Where>' -ForEach @(
        @{ Where = 'in its default folder without a storage root'; WithRoot = $false }
        @{ Where = 'under the storage root in every call'; WithRoot = $true }
    ) {
        $root = Join-Path $TestDrive 'storage'
        if ($WithRoot)
        {
            Mock -ModuleName LocalCheckCodeQL Get-LocalCheckStorageRoot { $root }.GetNewClosure()
        }
        Mock -ModuleName LocalCheckCodeQL Get-PinnedTool { 'codeql' }
        $script:CodeQLCalls = [System.Collections.Generic.List[string]]::new()
        Mock -ModuleName LocalCheckCodeQL Invoke-Logged {
            $script:CodeQLCalls.Add($Arguments -join ' ')
            $output = $Arguments | Where-Object { $_ -like '--output=*' }
            if ($output)
            {
                Set-Content -Path $output.Substring('--output='.Length) -Value '{ "runs": [] }'
            }
            return 0
        }
        $context = New-TestContext
        $null = Invoke-CodeQLStep $context (New-LogFile)

        $script:CodeQLCalls | Should -HaveCount 7
        $option = "--common-caches=$(Join-Path $root 'tools/codeql-caches')"
        @($script:CodeQLCalls | Where-Object { $_.Contains('--common-caches') }) | Should -HaveCount ($WithRoot ? 7 : 0)
        @($script:CodeQLCalls | Where-Object { $_.Contains($option) }) | Should -HaveCount ($WithRoot ? 7 : 0)
    }
}
