#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'LocalCheckStorage', 'LocalCheckTools', 'ToolPin'
    $script:Command = Join-Path $script:Scripts 'Update-ToolPin.ps1'
    $script:Pinned = (Get-ToolPin -Name 'gitleaks').version

    $script:PinPaths = InModuleScope LocalCheckTools { $script:GeneralPinPath, $script:ProjectPinPath }
    $project = Join-Path $TestDrive 'tool-pins-project.json'
    Set-Content -Path $project -Value '{ "own": { "version": "1.0.0", "repository": "example/own", "tag": "v{0}" }, "server": { "version": "3.0.0", "image": "example/server" } }'
    InModuleScope LocalCheckTools -Parameters @{ ProjectPath = $project } { $script:ProjectPinPath = $ProjectPath }
}

AfterAll {
    # A later test file of the same session may reuse this module
    InModuleScope LocalCheckTools -Parameters @{ Paths = $script:PinPaths } { $script:GeneralPinPath, $script:ProjectPinPath = $Paths }
}

Describe 'Update-ToolPin.ps1' {
    BeforeEach {
        Mock Get-LocalCheckWorkDirectory { Join-Path $TestDrive 'work' }
        Mock Set-ToolPin {}
        Mock Get-ToolPinTarget { if ($Tool -eq 'server') { throw 'names no repository' }; '99.0.0' }
    }

    It 'lists with -Check the outdated pins, marks the general ones, names those that it cannot check and writes nothing' {
        Mock Get-OutdatedToolPin {
            [pscustomobject]@{ Tool = 'gitleaks'; Pinned = '1.0.0'; Target = '1.1.0'; Uri = 'https://example.test/v1.1.0'; General = $true }
            [pscustomobject]@{ Tool = 'own'; Pinned = '1.0.0'; Target = '2.0.0'; Uri = 'https://example.test/v2.0.0'; General = $false }
        }
        $output = @(& $script:Command -Check 6>&1 | ForEach-Object { "$_" })
        $LASTEXITCODE | Should -Be 0
        $output[0] | Should -BeLike 'gitleaks (general): 1.0.0*1.1.0*https://example.test/v1.1.0*'
        $output[1] | Should -BeLike 'own: 1.0.0*2.0.0*'
        $output[2] | Should -BeLike 'server: 3.0.0 is pinned, not checked*'
        $output[3] | Should -BeLike '2 of 6 checked pins out of date.'
        $output.Count | Should -Be 4
        Should -Not -Invoke Set-ToolPin
    }

    It 'fails with -Check when a release cannot be read' {
        Mock Get-OutdatedToolPin { throw 'offline' }
        & $script:Command -Check 6> $null
        $LASTEXITCODE | Should -Be 1
    }

    It 'moves a pin of the project to the target without -Version and removes its work folder' {
        Mock Set-ToolPin { Test-Path $DownloadDirectory | Should -BeTrue }
        & $script:Command -Tool 'OWN' 6> $null
        $LASTEXITCODE | Should -Be 0
        Should -Invoke Set-ToolPin -Times 1 -Exactly -ParameterFilter { $Tool -ceq 'own' -and $Version -eq '99.0.0' }
        Get-ChildItem (Join-Path $TestDrive 'work') | Should -BeNullOrEmpty
    }

    It 'refuses a general pin without -General and says so' {
        $output = @(& $script:Command -Tool 'gitleaks' -Version '9.8.7' 6>&1 | ForEach-Object { "$_" })
        $LASTEXITCODE | Should -Be 1
        $output | Should -BeLike 'Failed: the pin of gitleaks is in scripts/tool-pins.json. It moves only with -General.'
        Should -Not -Invoke Set-ToolPin
        Should -Not -Invoke Get-ToolPinTarget
    }

    It 'moves a general pin with -General' {
        & $script:Command -Tool 'GitLeaks' -General 6> $null
        $LASTEXITCODE | Should -Be 0
        Should -Invoke Set-ToolPin -Times 1 -Exactly -ParameterFilter { $Tool -ceq 'gitleaks' -and $Version -eq '99.0.0' }
    }

    It 'does nothing without -Version when the pin has the target version' {
        Mock Get-ToolPinTarget { $script:Pinned }
        & $script:Command -Tool 'gitleaks' -General 6> $null
        $LASTEXITCODE | Should -Be 0
        Should -Not -Invoke Set-ToolPin
    }

    It 'takes the given version without a look at the newest one, also when it is pinned' {
        & $script:Command -Tool 'gitleaks' -Version $script:Pinned -General 6> $null
        $LASTEXITCODE | Should -Be 0
        Should -Invoke Set-ToolPin -Times 1 -Exactly -ParameterFilter { $Version -eq $script:Pinned }
        Should -Not -Invoke Get-ToolPinTarget
    }

    It 'exits with 1 and removes its work folder when the pin cannot be written' {
        Mock Set-ToolPin { throw 'mismatch' }
        & $script:Command -Tool 'own' 6> $null
        $LASTEXITCODE | Should -Be 1
        Get-ChildItem (Join-Path $TestDrive 'work') | Should -BeNullOrEmpty
    }

    It 'exits with 1 for a tool without a pin' {
        & $script:Command -Tool 'other' 6> $null
        $LASTEXITCODE | Should -Be 1
        Should -Not -Invoke Set-ToolPin
    }

    It 'exits with 1 for a pin without repository' {
        $output = @(& $script:Command -Tool 'server' 6>&1 | ForEach-Object { "$_" })
        $LASTEXITCODE | Should -Be 1
        $output | Should -BeLike 'Failed: names no repository'
        Should -Not -Invoke Set-ToolPin
    }

    It 'refuses a version that is not three numbers' {
        { & $script:Command -Tool 'gitleaks' -Version 'v1.2.3' } | Should -Throw -ErrorId 'ParameterArgumentValidationError,Update-ToolPin.ps1'
    }

    It 'refuses -Check together with -Tool' {
        { & $script:Command -Check -Tool 'gitleaks' } | Should -Throw -ErrorId 'AmbiguousParameterSet,Update-ToolPin.ps1'
    }
}
