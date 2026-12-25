#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'ReleaseBranch'
}

Describe 'Test-NewestReleaseBranch' {
    It 'is true for the only release branch' {
        Test-NewestReleaseBranch -Branch 'release/0.24.1' -ReleaseBranch @('release/0.24.1') | Should-BeTrue
    }

    It 'is true for a release branch that no list names' {
        Test-NewestReleaseBranch -Branch 'release/0.24.1' -ReleaseBranch @() | Should-BeTrue
    }

    It 'is true for the newest of several release branches' {
        $branches = 'release/0.24.1', 'release/0.25.0', 'release/0.9.9'
        Test-NewestReleaseBranch -Branch 'release/0.25.0' -ReleaseBranch $branches | Should-BeTrue
    }

    It 'is false for a release branch with a newer one beside it' {
        $branches = 'release/0.24.1', 'release/0.25.0'
        Test-NewestReleaseBranch -Branch 'release/0.24.1' -ReleaseBranch $branches | Should-BeFalse
    }

    It 'compares the numbers as versions and not as text' {
        Test-NewestReleaseBranch -Branch 'release/0.9.0' -ReleaseBranch @('release/0.10.0') | Should-BeFalse
        Test-NewestReleaseBranch -Branch 'release/0.10.0' -ReleaseBranch @('release/0.9.0') | Should-BeTrue
    }

    It 'leaves out a name that is not release/<x.y.z>' {
        $branches = 'release/0.25.0-test', 'release/1.0', 'release/next', 'main'
        Test-NewestReleaseBranch -Branch 'release/0.24.1' -ReleaseBranch $branches | Should-BeTrue
    }

    It 'is false for a branch that is not a release branch' {
        Test-NewestReleaseBranch -Branch 'main' -ReleaseBranch @('release/0.24.1') | Should-BeFalse
        Test-NewestReleaseBranch -Branch 'release/0.24.1.1' -ReleaseBranch @() | Should-BeFalse
    }
}
