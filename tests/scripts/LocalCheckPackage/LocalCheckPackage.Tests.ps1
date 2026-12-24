#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    . (Join-Path $PSScriptRoot '../LocalCheckTestHelpers.ps1')
    Import-ScriptModule 'LocalCheckPackage'

    $script:Context = New-TestContext
}

Describe 'Invoke-PackStep' {
    It 'removes the packages of an earlier run before it packs' {
        $repository = New-Repository 'pack' @{ 'artifacts/package/release/old.nupkg' = 'x' }
        Mock -ModuleName LocalCheckPackage Invoke-CommandStep { [pscustomobject]@{ Status = (Test-Path 'artifacts/package/release') ? 'FAIL' : 'PASS'; Detail = '' } }
        Push-Location $repository
        try
        {
            (Invoke-PackStep (New-LogFile) 'All.slnx').Status | Should -Be 'PASS'
        }
        finally
        {
            Pop-Location
        }
        Should -Invoke -ModuleName LocalCheckPackage Invoke-CommandStep -Times 1 -Exactly -ParameterFilter { ($Arguments -join ' ') -eq 'pack All.slnx -c Release --no-build' }
    }
}

Describe 'Invoke-PackageStep' {
    BeforeAll {
        Mock -ModuleName LocalCheckPackage Get-MSBuildProperty { $Name -eq 'Version' ? '1.2.3' : '1.2.2' }
        Mock -ModuleName LocalCheckPackage Get-PackageSymbolProblem { }
    }

    It 'fails when the packages are missing' {
        Push-Location (New-Repository 'no-packages')
        try
        {
            $result = Invoke-PackageStep $Context (New-LogFile) 'Library.csproj'
        }
        finally
        {
            Pop-Location
        }
        $result.Status | Should -Be 'FAIL'
        $result.Detail | Should -Match 'AzuraCast.NET.1.2.3.nupkg missing'
    }

    It 'checks the SBOM of the .nupkg alone and ends with <Status>' -ForEach @(
        @{ Problem = @(); Status = 'PASS'; Detail = 'AzuraCast.NET 1.2.3' }
        @{ Problem = @('one', 'two'); Status = 'FAIL'; Detail = 'one, two' }
    ) {
        $found = $Problem
        Mock -ModuleName LocalCheckPackage Get-PackageSbomProblem { $found }
        Push-Location (New-Repository 'packages' @{ 'artifacts/package/release/AzuraCast.NET.1.2.3.nupkg' = 'x'; 'artifacts/package/release/AzuraCast.NET.1.2.3.snupkg' = 'x' })
        try
        {
            $result = Invoke-PackageStep $Context (New-LogFile) 'Library.csproj'
        }
        finally
        {
            Pop-Location
        }
        $result.Status | Should -Be $Status
        $result.Detail | Should -Be $Detail
        Should -Invoke -ModuleName LocalCheckPackage Get-PackageSbomProblem -Times 1 -Exactly -ParameterFilter { $Path -like '*AzuraCast.NET.1.2.3.nupkg' -and $Id -eq 'AzuraCast.NET' -and $Version -eq '1.2.3' }
    }

    It 'checks the symbols once and fails for a broken link' {
        Mock -ModuleName LocalCheckPackage Get-PackageSbomProblem { }
        Mock -ModuleName LocalCheckPackage Get-PackageSymbolProblem { 'no link' }
        Push-Location (New-Repository 'symbols' @{ 'artifacts/package/release/AzuraCast.NET.1.2.3.nupkg' = 'x'; 'artifacts/package/release/AzuraCast.NET.1.2.3.snupkg' = 'x' })
        try
        {
            $result = Invoke-PackageStep $Context (New-LogFile) 'Library.csproj'
        }
        finally
        {
            Pop-Location
        }
        $result.Status | Should -Be 'FAIL'
        $result.Detail | Should -Be 'no link'
        Should -Invoke -ModuleName LocalCheckPackage Get-PackageSymbolProblem -Times 1 -Exactly -ParameterFilter { $Path -like '*AzuraCast.NET.1.2.3.nupkg' }
    }

    It 'fails for a suppression file that hides a forbidden break' {
        Mock -ModuleName LocalCheckPackage Get-PackageSbomProblem { }
        Mock -ModuleName LocalCheckPackage Get-PackageSuppressionProblem { 'hidden' }
        Push-Location (New-Repository 'suppressed' @{ 'artifacts/package/release/AzuraCast.NET.1.2.3.nupkg' = 'x'; 'artifacts/package/release/AzuraCast.NET.1.2.3.snupkg' = 'x' })
        try
        {
            $result = Invoke-PackageStep $Context (New-LogFile) 'src/Library/Library.csproj'
        }
        finally
        {
            Pop-Location
        }
        $result.Status | Should -Be 'FAIL'
        $result.Detail | Should -Be 'hidden'
        $file = Join-Path 'src/Library' 'CompatibilitySuppressions.xml'
        Should -Invoke -ModuleName LocalCheckPackage Get-PackageSuppressionProblem -Times 1 -Exactly -ParameterFilter { $Path -eq $file -and $Version -eq '1.2.3' -and $Baseline -eq '1.2.2' }
    }

    It 'fails for a package that this run did not write and for one of another project' {
        $repository = New-Repository 'old-packages' @{ 'artifacts/package/release/AzuraCast.NET.1.2.3.nupkg' = 'x'; 'artifacts/package/release/AzuraCast.NET.1.2.3.snupkg' = 'x'; 'artifacts/package/release/Other.1.0.0.nupkg' = 'x' }
        (Get-Item (Join-Path $repository 'artifacts/package/release/AzuraCast.NET.1.2.3.nupkg')).LastWriteTimeUtc = [System.TimeProvider]::System.GetUtcNow().AddDays(-1).UtcDateTime
        Push-Location $repository
        try
        {
            $result = Invoke-PackageStep $Context (New-LogFile) 'Library.csproj'
        }
        finally
        {
            Pop-Location
        }
        $result.Detail | Should -Be 'AzuraCast.NET.1.2.3.nupkg not written by this run, unexpected package Other.1.0.0.nupkg'
    }
}
