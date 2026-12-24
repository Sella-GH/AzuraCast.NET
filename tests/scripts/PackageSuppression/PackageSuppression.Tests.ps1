#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'PackageSuppression'

    # The problems of a suppression file with one entry for each pair of an ID and a target
    function script:Get-Problem([object[]]$Entry, [string]$Version = '1.2.3.1', [string]$Baseline = '1.2.3')
    {
        $suppression = foreach ($pair in $Entry)
        {
            $target = $pair[1] ? "<Target>$($pair[1])</Target>" : ''
            "<Suppression><DiagnosticId>$($pair[0])</DiagnosticId>$target<IsBaselineSuppression>true</IsBaselineSuppression></Suppression>"
        }
        $path = Join-Path $TestDrive 'CompatibilitySuppressions.xml'
        [System.IO.File]::WriteAllText($path, "<?xml version=""1.0"" encoding=""utf-8""?>`n<Suppressions>$($suppression -join '')</Suppressions>")

        return @(Get-PackageSuppressionProblem -Path $path -Version $Version -Baseline $Baseline)
    }

    $script:Removed = 'M:AzuraCast.Api.AzuraCastConnection.get_ApiKey'
    $script:Added = 'M:AzuraCast.Api.Account.IAzuraCastAccountApi.NewAsync'
    $script:Resolver = 'M:AzuraCast.Api.IAzuraCastConnectionResolver.NewAsync'
}

Describe 'Get-PackageSuppressionProblem' {
    It 'finds nothing without a suppression file' {
        Get-PackageSuppressionProblem -Path (Join-Path $TestDrive 'missing.xml') -Version '1.2.3' -Baseline '1.2.3' | Should -BeNullOrEmpty
    }

    It 'finds nothing in a file without an entry' {
        Get-Problem @() | Should -BeNullOrEmpty
    }

    It 'allows a new member of an interface within one AzuraCast version' {
        Get-Problem @(, @('CP0006', $script:Added)) | Should -BeNullOrEmpty
    }

    It 'names a removed member once for both frameworks, from <Baseline> to <Version>' -ForEach @(
        @{ Version = '1.2.3'; Baseline = '1.2.3' }
        @{ Version = '1.2.3.1'; Baseline = '1.2.3' }
        @{ Version = '1.2.3.2'; Baseline = '1.2.3.1' }
    ) {
        $problem = Get-Problem @(@('CP0002', $script:Removed), @('CP0002', $script:Removed)) $Version $Baseline
        $problem | Should -Be @("CompatibilitySuppressions.xml hides a break within 1.2.3 (CP0002 $script:Removed)")
    }

    It 'names a new member of the connection resolver, which applications implement' {
        Get-Problem @(@('CP0006', $script:Resolver), @('CP0006', $script:Added)) | Should -Be @("CompatibilitySuppressions.xml hides a break within 1.2.3 (CP0006 $script:Resolver)")
    }

    It 'names an entry without a target, which hides its error everywhere' {
        Get-Problem @(, @('CP0006', '')) | Should -Be @('CompatibilitySuppressions.xml hides a break within 1.2.3 (CP0006)')
    }

    It 'allows every break for a new AzuraCast version, from <Baseline> to <Version>' -ForEach @(
        @{ Version = '1.2.4'; Baseline = '1.2.3' }
        @{ Version = '1.2.4'; Baseline = '1.2.3.1' }
        @{ Version = '1.3.0'; Baseline = '1.2.3' }
    ) {
        Get-Problem @(@('CP0002', $script:Removed), @('CP0006', $script:Resolver)) $Version $Baseline | Should -BeNullOrEmpty
    }
}
