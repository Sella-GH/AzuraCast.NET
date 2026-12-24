#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'PackageSbom'

    $script:Nuspec = @'
<package xmlns="http://schemas.microsoft.com/packaging/2013/05/nuspec.xsd"><metadata><id>Test.Package</id><dependencies>
<group targetFramework="net10.0"><dependency id="Some.Library" version="10.0.1" /></group>
<group targetFramework="net11.0"><dependency id="Some.Library" version="11.0.1" /></group>
</dependencies></metadata></package>
'@

    function script:New-Sbom([string]$Name = 'Test.Package', [string]$Version = '1.2.3', [object[]]$Component = @(
            @{ name = 'Some.Library'; version = '10.0.1'; scope = 'required' }
            @{ name = 'Some.Library'; version = '11.0.1' }
        ))
    {
        return @{ bomFormat = 'CycloneDX'; metadata = @{ component = @{ name = $Name; version = $Version } }; components = $Component } | ConvertTo-Json -Depth 5
    }

    # A package with the files of the table, by their paths inside it
    function script:New-Package([hashtable]$File)
    {
        $path = Join-Path $TestDrive "$([guid]::NewGuid().ToString('N')).nupkg"
        $archive = [System.IO.Compression.ZipFile]::Open($path, 'Create')
        try
        {
            foreach ($name in $File.Keys)
            {
                $writer = [System.IO.StreamWriter]::new($archive.CreateEntry($name).Open())
                try { $writer.Write($File[$name]) } finally { $writer.Dispose() }
            }
        }
        finally
        {
            $archive.Dispose()
        }

        return $path
    }

    function script:Get-Problem([hashtable]$File)
    {
        return @(Get-PackageSbomProblem -Path (New-Package $File) -Id 'Test.Package' -Version '1.2.3')
    }
}

Describe 'Get-PackageSbomProblem' {
    It 'finds nothing in an SBOM that names the package and every dependency of both frameworks' {
        Get-Problem @{ 'Test.Package.nuspec' = $script:Nuspec; 'sbom/Test.Package.cdx.json' = (New-Sbom) } | Should -BeNullOrEmpty
    }

    It 'reports a package without an SBOM' {
        Get-Problem @{ 'Test.Package.nuspec' = $script:Nuspec } | Should -Be 'sbom/Test.Package.cdx.json missing in the package'
    }

    It 'reports a package without a nuspec' {
        Get-Problem @{ 'sbom/Test.Package.cdx.json' = (New-Sbom) } | Should -Be 'Test.Package.nuspec missing in the package'
    }

    It 'reports an SBOM that <Case>' -ForEach @(
        @{ Case = 'is not JSON'; Text = '{ no'; Problem = 'the SBOM is not JSON' }
        @{ Case = 'is empty JSON'; Text = '{}'; Problem = 'the SBOM is not in the CycloneDX format' }
        @{ Case = 'has another format'; Text = '{ "spdxVersion": "SPDX-2.2" }'; Problem = 'the SBOM is not in the CycloneDX format' }
    ) {
        Get-Problem @{ 'Test.Package.nuspec' = $script:Nuspec; 'sbom/Test.Package.cdx.json' = $Text } | Should -Be $Problem
    }

    It 'reports the SBOM of another <Case>' -ForEach @(
        @{ Case = 'version'; Name = 'Test.Package'; Version = '1.2.2' }
        @{ Case = 'package'; Name = 'Other.Package'; Version = '1.2.3' }
    ) {
        Get-Problem @{ 'Test.Package.nuspec' = $script:Nuspec; 'sbom/Test.Package.cdx.json' = (New-Sbom -Name $Name -Version $Version) } | Should -Be "the SBOM describes '$Name $Version'"
    }

    It 'reports a dependency whose version of one framework is excluded' {
        $sbom = New-Sbom -Component @{ name = 'Some.Library'; version = '10.0.1'; scope = 'required' }, @{ name = 'Some.Library'; version = '11.0.1'; scope = 'excluded' }
        Get-Problem @{ 'Test.Package.nuspec' = $script:Nuspec; 'sbom/Test.Package.cdx.json' = $sbom } | Should -Be 'the SBOM lacks the dependency Some.Library 11.0.1'
    }

    It 'reports every dependency when the SBOM lists no component' {
        Get-Problem @{ 'Test.Package.nuspec' = $script:Nuspec; 'sbom/Test.Package.cdx.json' = (New-Sbom -Component @()) } | Should -HaveCount 2
    }
}
