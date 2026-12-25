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

    function script:New-Sbom
    {
        [CmdletBinding()]
        [OutputType([string])]
        param(
            [string]$Name = 'Test.Package',
            [string]$Version = '1.2.3',
            [object[]]$Component = @(
                @{ name = 'Some.Library'; version = '10.0.1'; scope = 'required' }
                @{ name = 'Some.Library'; version = '11.0.1' }
            )
        )

        $metadata = @{ component = @{ name = $Name; version = $Version } }

        return @{ bomFormat = 'CycloneDX'; metadata = $metadata; components = $Component } | ConvertTo-Json -Depth 5
    }

    # A package with the files of the table, by their paths inside it
    function script:New-Package
    {
        [CmdletBinding()]
        [OutputType([string])]
        param([hashtable]$File)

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

    function script:Get-Problem
    {
        [CmdletBinding()]
        [OutputType([object[]])]
        param([hashtable]$File)

        return @(Get-PackageSbomProblem -Path (New-Package $File) -Id 'Test.Package' -Version '1.2.3')
    }
}

Describe 'Get-PackageSbomProblem' {
    It 'finds nothing in an SBOM that names the package and every dependency of both frameworks' {
        $files = @{ 'Test.Package.nuspec' = $script:Nuspec; 'sbom/Test.Package.cdx.json' = (New-Sbom) }
        Get-Problem $files | Should-BeCollection @()
    }

    It 'reports a package without an SBOM' {
        $expected = 'sbom/Test.Package.cdx.json missing in the package'
        Get-Problem @{ 'Test.Package.nuspec' = $script:Nuspec } | Should-BeCollection @($expected)
    }

    It 'reports a package without a nuspec' {
        $expected = 'Test.Package.nuspec missing in the package'
        Get-Problem @{ 'sbom/Test.Package.cdx.json' = (New-Sbom) } | Should-BeCollection @($expected)
    }

    It 'reports an SBOM that <Case>' -ForEach @(
        @{ Case = 'is not JSON'; Text = '{ no'; Problem = 'the SBOM is not JSON' }
        @{ Case = 'is empty JSON'; Text = '{}'; Problem = 'the SBOM is not in the CycloneDX format' }
        @{ Case = 'has another format'; Text = '{ "spdxVersion": "SPDX-2.2" }'; Problem = 'the SBOM is not in the CycloneDX format' }
    ) {
        $files = @{ 'Test.Package.nuspec' = $script:Nuspec; 'sbom/Test.Package.cdx.json' = $Text }
        Get-Problem $files | Should-BeCollection @($Problem)
    }

    It 'reports the SBOM of another <Case>' -ForEach @(
        @{ Case = 'version'; Name = 'Test.Package'; Version = '1.2.2' }
        @{ Case = 'package'; Name = 'Other.Package'; Version = '1.2.3' }
    ) {
        $sbom = New-Sbom -Name $Name -Version $Version
        $files = @{ 'Test.Package.nuspec' = $script:Nuspec; 'sbom/Test.Package.cdx.json' = $sbom }
        Get-Problem $files | Should-BeCollection @("the SBOM describes '$Name $Version'")
    }

    It 'reports a dependency whose version of one framework is excluded' {
        $component = @(
            @{ name = 'Some.Library'; version = '10.0.1'; scope = 'required' }
            @{ name = 'Some.Library'; version = '11.0.1'; scope = 'excluded' }
        )
        $sbom = New-Sbom -Component $component
        $files = @{ 'Test.Package.nuspec' = $script:Nuspec; 'sbom/Test.Package.cdx.json' = $sbom }
        Get-Problem $files | Should-BeCollection @('the SBOM lacks the dependency Some.Library 11.0.1')
    }

    It 'reports every dependency when the SBOM lists no component' {
        $sbom = New-Sbom -Component @()
        $files = @{ 'Test.Package.nuspec' = $script:Nuspec; 'sbom/Test.Package.cdx.json' = $sbom }
        Get-Problem $files | Should-BeCollection -Count 2
    }
}
