#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'OpenApiUpstream'
    $script:Tag = 'f8b98eb07aa218ab240b9021b7d4fd56c785deea'
    $script:Branch = '5a5c63cacb355fd41a52a9e00a0de6cc2609a363'
}

Describe 'Get-NewestStableTag' {
    It 'reads the tags of the repository and returns the newest release' {
        Mock -ModuleName OpenApiUpstream Invoke-GitHubApi { @([pscustomobject]@{ name = '0.25.0-rc1' }, [pscustomobject]@{ name = '0.24.0' }, [pscustomobject]@{ name = '0.24.1' }) }
        Get-NewestStableTag -Repository 'o/r' -WorkingDirectory $TestDrive | Should -Be '0.24.1'
        Should -Invoke -ModuleName OpenApiUpstream Invoke-GitHubApi -Times 1 -ParameterFilter { $Uri -eq 'repos/o/r/tags?per_page=100' }
    }

    It 'throws when the repository has no release tag' {
        Mock -ModuleName OpenApiUpstream Invoke-GitHubApi { @([pscustomobject]@{ name = 'latest' }) }
        { Get-NewestStableTag -Repository 'o/r' -WorkingDirectory $TestDrive } | Should -Throw '*no release tag found on o/r*'
    }
}

Describe 'Get-UpstreamCommit' {
    BeforeEach {
        Mock -ModuleName OpenApiUpstream Invoke-GitHubApi { @([pscustomobject]@{ ref = 'refs/tags/0.24.1' }, [pscustomobject]@{ ref = 'refs/tags/0.24.10' }) } -ParameterFilter { $Uri -like '*matching-refs*' }
        Mock -ModuleName OpenApiUpstream Invoke-GitHubApi { [pscustomobject]@{ sha = $script:Tag } } -ParameterFilter { $Uri -like 'repos/o/r/commits/*' }
        Mock -ModuleName OpenApiUpstream Invoke-GitHubApi { @([pscustomobject]@{ sha = $script:Branch }) } -ParameterFilter { $Uri -like '*commits?path=*' }
    }

    It 'returns the commit of a tag' {
        Get-UpstreamCommit -Repository 'o/r' -Path 'a/b.yml' -Ref '0.24.1' -WorkingDirectory $TestDrive | Should -Be $script:Tag
        Should -Invoke -ModuleName OpenApiUpstream Invoke-GitHubApi -Times 1 -ParameterFilter { $Uri -eq 'repos/o/r/commits/0.24.1' }
        Should -Invoke -ModuleName OpenApiUpstream Invoke-GitHubApi -Times 0 -ParameterFilter { $Uri -like '*commits?path=*' }
    }

    It 'returns the newest commit of a branch that changed the file' {
        Get-UpstreamCommit -Repository 'o/r' -Path 'a/b.yml' -Ref 'main' -WorkingDirectory $TestDrive | Should -Be $script:Branch
        Should -Invoke -ModuleName OpenApiUpstream Invoke-GitHubApi -Times 1 -ParameterFilter { $Uri -eq 'repos/o/r/commits?path=a/b.yml&sha=main&per_page=1' }
    }

    It 'escapes the name of a branch and keeps its slashes' {
        Get-UpstreamCommit -Repository 'o/r' -Path 'a/b.yml' -Ref 'fix/a&b#1' -WorkingDirectory $TestDrive | Should -Be $script:Branch
        Should -Invoke -ModuleName OpenApiUpstream Invoke-GitHubApi -Times 1 -ParameterFilter { $Uri -eq 'repos/o/r/git/matching-refs/tags/fix/a%26b%231' }
        Should -Invoke -ModuleName OpenApiUpstream Invoke-GitHubApi -Times 1 -ParameterFilter { $Uri -eq 'repos/o/r/commits?path=a/b.yml&sha=fix/a%26b%231&per_page=1' }
    }

    It 'treats a name that only starts like a tag as a branch' {
        Get-UpstreamCommit -Repository 'o/r' -Path 'a/b.yml' -Ref '0.24' -WorkingDirectory $TestDrive | Should -Be $script:Branch
    }

    It 'throws when a branch has no commit for the file' {
        Mock -ModuleName OpenApiUpstream Invoke-GitHubApi { @() } -ParameterFilter { $Uri -like '*commits?path=*' }
        { Get-UpstreamCommit -Repository 'o/r' -Path 'a/b.yml' -Ref 'main' -WorkingDirectory $TestDrive } | Should -Throw '*no commit found for a/b.yml at main on o/r*'
    }
}
