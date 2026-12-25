#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'OpenApiUpstream'
    $script:Tag = 'f8b98eb07aa218ab240b9021b7d4fd56c785deea'
    $script:Branch = '5a5c63cacb355fd41a52a9e00a0de6cc2609a363'
}

Describe 'Get-NewestStableTag' {
    It 'reads the tags of the repository and returns the newest release' {
        Mock -ModuleName OpenApiUpstream Invoke-GitHubApi {
            foreach ($name in '0.25.0-rc1', '0.24.0', '0.24.1') { [pscustomobject]@{ name = $name } }
        }
        Get-NewestStableTag -Repository 'o/r' -WorkingDirectory $TestDrive | Should-BeString '0.24.1' -CaseSensitive
        Should-Invoke -ModuleName OpenApiUpstream Invoke-GitHubApi -Times 1 -ParameterFilter {
            $Uri -eq 'repos/o/r/tags?per_page=100'
        }
    }

    It 'throws when the repository has no release tag' {
        Mock -ModuleName OpenApiUpstream Invoke-GitHubApi { @([pscustomobject]@{ name = 'latest' }) }
        { Get-NewestStableTag -Repository 'o/r' -WorkingDirectory $TestDrive } |
            Should-Throw -ExceptionMessage '*no release tag found on o/r*'
    }
}

Describe 'Get-UpstreamCommit' {
    BeforeEach {
        Mock -ModuleName OpenApiUpstream Invoke-GitHubApi {
            foreach ($ref in 'refs/tags/0.24.1', 'refs/tags/0.24.10') { [pscustomobject]@{ ref = $ref } }
        } -ParameterFilter { $Uri -like '*matching-refs*' }
        Mock -ModuleName OpenApiUpstream Invoke-GitHubApi {
            [pscustomobject]@{ sha = $script:Tag }
        } -ParameterFilter { $Uri -like 'repos/o/r/commits/*' }
        Mock -ModuleName OpenApiUpstream Invoke-GitHubApi {
            @([pscustomobject]@{ sha = $script:Branch })
        } -ParameterFilter { $Uri -like '*commits?path=*' }
    }

    It 'returns the commit of a tag' {
        Get-UpstreamCommit -Repository 'o/r' -Path 'a/b.yml' -Ref '0.24.1' -WorkingDirectory $TestDrive |
            Should-BeString $script:Tag -CaseSensitive
        Should-Invoke -ModuleName OpenApiUpstream Invoke-GitHubApi -Times 1 -ParameterFilter {
            $Uri -eq 'repos/o/r/commits/0.24.1'
        }
        Should-NotInvoke -ModuleName OpenApiUpstream Invoke-GitHubApi -ParameterFilter { $Uri -like '*commits?path=*' }
    }

    It 'returns the newest commit of a branch that changed the file' {
        Get-UpstreamCommit -Repository 'o/r' -Path 'a/b.yml' -Ref 'main' -WorkingDirectory $TestDrive |
            Should-BeString $script:Branch -CaseSensitive
        Should-Invoke -ModuleName OpenApiUpstream Invoke-GitHubApi -Times 1 -ParameterFilter {
            $Uri -eq 'repos/o/r/commits?path=a/b.yml&sha=main&per_page=1'
        }
    }

    It 'escapes the name of a branch and keeps its slashes' {
        Get-UpstreamCommit -Repository 'o/r' -Path 'a/b.yml' -Ref 'fix/a&b#1' -WorkingDirectory $TestDrive |
            Should-BeString $script:Branch -CaseSensitive
        Should-Invoke -ModuleName OpenApiUpstream Invoke-GitHubApi -Times 1 -ParameterFilter {
            $Uri -eq 'repos/o/r/git/matching-refs/tags/fix/a%26b%231'
        }
        Should-Invoke -ModuleName OpenApiUpstream Invoke-GitHubApi -Times 1 -ParameterFilter {
            $Uri -eq 'repos/o/r/commits?path=a/b.yml&sha=fix/a%26b%231&per_page=1'
        }
    }

    It 'treats a name that only starts like a tag as a branch' {
        Get-UpstreamCommit -Repository 'o/r' -Path 'a/b.yml' -Ref '0.24' -WorkingDirectory $TestDrive |
            Should-BeString $script:Branch -CaseSensitive
    }

    It 'throws when a branch has no commit for the file' {
        Mock -ModuleName OpenApiUpstream Invoke-GitHubApi { @() } -ParameterFilter { $Uri -like '*commits?path=*' }
        { Get-UpstreamCommit -Repository 'o/r' -Path 'a/b.yml' -Ref 'main' -WorkingDirectory $TestDrive } |
            Should-Throw -ExceptionMessage '*no commit found for a/b.yml at main on o/r*'
    }
}
