#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'PinnedModule'
}

Describe 'Get-PinnedModuleVersion' {
    It 'reads the version of <Name> from the tool pins' -ForEach @(@{ Name = 'PSScriptAnalyzer' }, @{ Name = 'Pester' }) {
        Get-PinnedModuleVersion -Name $Name | Should -Match '^\d+\.\d+\.\d+$'
    }

    It 'throws for a module without a pin' {
        { Get-PinnedModuleVersion -Name 'Example.Module' } | Should -Throw -ErrorId 'ToolUnknown'
    }
}

Describe 'Install-PinnedModule' {
    It 'installs nothing when the pinned version is there' {
        $version = Get-PinnedModuleVersion -Name PSScriptAnalyzer
        Mock -ModuleName PinnedModule Get-Module { 'installed' }
        Mock -ModuleName PinnedModule Install-PSResource { }
        Install-PinnedModule -Name PSScriptAnalyzer
        Should -Invoke -ModuleName PinnedModule Get-Module -Times 1 -Exactly -ParameterFilter { $FullyQualifiedName.Name -eq 'PSScriptAnalyzer' -and $FullyQualifiedName.RequiredVersion -eq $version }
        Should -Invoke -ModuleName PinnedModule Install-PSResource -Times 0 -Exactly
    }

    It 'installs the pinned version for the current user when it is missing' {
        $version = Get-PinnedModuleVersion -Name Pester
        Mock -ModuleName PinnedModule Get-Module { }
        Mock -ModuleName PinnedModule Install-PSResource { }
        Install-PinnedModule -Name Pester
        Should -Invoke -ModuleName PinnedModule Install-PSResource -Times 1 -Exactly -ParameterFilter { $Name -eq 'Pester' -and $Version -eq $version -and $Scope -eq 'CurrentUser' -and $Repository -eq 'PSGallery' }
    }

    It 'reports a failed install as a WebException that names it' {
        Mock -ModuleName PinnedModule Get-Module { }
        Mock -ModuleName PinnedModule Install-PSResource { throw 'offline' }
        { Install-PinnedModule -Name Pester } | Should -Throw -ExceptionType ([System.Net.WebException]) -ExpectedMessage 'The install of Pester * failed: offline'
    }
}
