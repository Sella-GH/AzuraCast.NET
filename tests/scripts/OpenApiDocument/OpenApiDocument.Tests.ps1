#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'OpenApiDocument'
}

Describe 'Get-VersionPrefix' {
    It 'reads <Version>' -ForEach @(
        @{ Version = '0.24.1' }
        @{ Version = '0.24.1.2' }
    ) {
        $path = Join-Path $TestDrive 'Directory.Build.props'
        [System.IO.File]::WriteAllText($path, "<Project><PropertyGroup><VersionPrefix>$Version</VersionPrefix></PropertyGroup></Project>")

        Get-VersionPrefix -Path $path | Should-BeString $Version -CaseSensitive
    }

    It 'throws when the file has no VersionPrefix' {
        $path = Join-Path $TestDrive 'none.props'
        [System.IO.File]::WriteAllText($path, '<Project />')

        { Get-VersionPrefix -Path $path } | Should-Throw -ExceptionMessage '*no VersionPrefix*'
    }
}

Describe 'Set-VersionPrefix' {
    It 'sets <Old> to <New>' -ForEach @(
        @{ Old = '0.24.1'; New = '0.25.0' }
        @{ Old = '0.24.1.2'; New = '0.25.0' }
        @{ Old = '0.24.1.0'; New = '0.24.1' }
    ) {
        $path = Join-Path $TestDrive 'Directory.Build.props'
        [System.IO.File]::WriteAllText($path, "<Project><PropertyGroup><VersionPrefix>$Old</VersionPrefix></PropertyGroup></Project>")

        Set-VersionPrefix -Path $path -Version $New

        $expected = "<Project><PropertyGroup><VersionPrefix>$New</VersionPrefix></PropertyGroup></Project>"
        [System.IO.File]::ReadAllText($path) | Should-BeString $expected -CaseSensitive
    }

    It 'keeps the byte order mark of the file' {
        $path = Join-Path $TestDrive 'bom.props'
        $withMark = [System.Text.UTF8Encoding]::new($true)
        [System.IO.File]::WriteAllText($path, '<VersionPrefix>1.2.3.4</VersionPrefix>', $withMark)

        Set-VersionPrefix -Path $path -Version '1.3.0'

        [System.IO.File]::ReadAllBytes($path)[0..2] | Should-BeCollection ([object[]]@(0xEF, 0xBB, 0xBF))
    }

    It 'refuses a version without three numbers and a file without a VersionPrefix' {
        $path = Join-Path $TestDrive 'none.props'
        [System.IO.File]::WriteAllText($path, '<Project />')

        { Set-VersionPrefix -Path $path -Version '1.2' } | Should-Throw -ExceptionMessage '*three numbers*'
        { Set-VersionPrefix -Path $path -Version '1.2.3' } | Should-Throw -ExceptionMessage '*no VersionPrefix*'
    }
}
