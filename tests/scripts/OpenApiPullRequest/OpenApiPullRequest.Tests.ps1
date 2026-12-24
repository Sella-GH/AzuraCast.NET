#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'OpenApiPullRequest'

    function script:New-UpdateContext
    {
        [pscustomobject]@{
            Root = $TestDrive
            Worktree = $TestDrive
            WorkDirectory = $TestDrive
            Branch = 'openapi/update'
            Title = 'Update the OpenAPI snapshot'
            CommitUrl = 'https://github.com/o/r/commit/abc'
            Body = 'Body'
            GeneratedLibraryDirectory = 'src/AzuraCast.NET'
            GeneratedContractFile = 'tests/AzuraCast.NET.Tests/Contract/SchemaTypes.g.cs'
        }
    }
}

Describe 'Publish-Update' {
    BeforeEach {
        Mock -ModuleName OpenApiPullRequest Invoke-Git { @() }
        Mock -ModuleName OpenApiPullRequest Write-Host { }
    }

    It 'reports the URL of a new pull request, not a hint that gh writes to the error' {
        Mock -ModuleName OpenApiPullRequest Invoke-Gh {
            [pscustomobject]@{ ExitCode = 0; Output = ''; Error = 'A hint of gh'; Lines = @('A hint of gh') }
        } -ParameterFilter { $ArgumentList[1] -eq 'list' }
        Mock -ModuleName OpenApiPullRequest Invoke-Gh {
            [pscustomobject]@{ ExitCode = 0; Output = "Creating pull request`nhttps://github.com/o/r/pull/7"; Error = 'A hint of gh'; Lines = @('Creating pull request', 'https://github.com/o/r/pull/7', 'A hint of gh') }
        } -ParameterFilter { $ArgumentList[1] -eq 'create' }

        Publish-Update -Context (New-UpdateContext)

        Should -Invoke -ModuleName OpenApiPullRequest Write-Host -Times 1 -Exactly -ParameterFilter { $Object -eq 'Opened the pull request: https://github.com/o/r/pull/7' }
        Should -Invoke -ModuleName OpenApiPullRequest Invoke-Gh -Times 1 -Exactly -ParameterFilter { $ArgumentList[1] -eq 'create' -and "$ArgumentList" -like '*--label area-models*' }
    }

    It 'reports the URL of the edited pull request when one is open' {
        Mock -ModuleName OpenApiPullRequest Invoke-Gh {
            [pscustomobject]@{ ExitCode = 0; Output = '7'; Error = ''; Lines = @('7') }
        } -ParameterFilter { $ArgumentList[1] -eq 'list' }
        Mock -ModuleName OpenApiPullRequest Invoke-Gh {
            [pscustomobject]@{ ExitCode = 0; Output = 'https://github.com/o/r/pull/7'; Error = 'A hint of gh'; Lines = @('https://github.com/o/r/pull/7', 'A hint of gh') }
        } -ParameterFilter { $ArgumentList[1] -eq 'edit' }

        Publish-Update -Context (New-UpdateContext)

        Should -Invoke -ModuleName OpenApiPullRequest Write-Host -Times 1 -Exactly -ParameterFilter { $Object -eq 'Updated the pull request: https://github.com/o/r/pull/7' }
    }

    It 'pushes no tag and leaves out the pull request of a fork' {
        Mock -ModuleName OpenApiPullRequest Invoke-Gh {
            [pscustomobject]@{ ExitCode = 0; Output = ''; Error = ''; Lines = @() }
        }

        Publish-Update -Context (New-UpdateContext)

        Should -Invoke -ModuleName OpenApiPullRequest Invoke-Git -Times 1 -Exactly -ParameterFilter { $ArgumentList[0] -eq 'push' -and $ArgumentList -contains '--no-follow-tags' }
        Should -Invoke -ModuleName OpenApiPullRequest Invoke-Gh -Times 1 -Exactly -ParameterFilter { $ArgumentList[1] -eq 'list' -and "$ArgumentList" -like '*select(.isCrossRepository | not)*' }
    }
}

Describe 'New-PullRequestBody' {
    BeforeAll {
        function script:New-BodyContext([string]$OldPrefix, [string]$NewPrefix)
        {
            [pscustomobject]@{
                RefKind = 'tag'; Ref = '1.2.4'; ShortCommit = 'abc1234'; CommitUrl = 'https://github.com/o/r/commit/abc'; UpstreamPath = 'web/static/openapi.yml'
                OldVersion = '1.2.3'; NewVersion = '1.2.3'; OldPrefix = $OldPrefix; NewPrefix = $NewPrefix
                ModelsGenerated = $true; GeneratedFiles = @(); GeneratedLibraryDirectory = 'src/AzuraCast.NET'; GeneratedContractFile = 'SchemaTypes.g.cs'; FixtureDirectory = 'Fixtures'; PatchFile = 'other/patches.yml'
                Summary = 'summary'; Changelog = 'changelog'; Unmatched = @(); OtherWarnings = @()
                Fixtures = @([pscustomobject]@{ File = 'a.json'; Request = 'GET /api/a'; Operation = 'GET /a' })
            }
        }
    }

    It 'names a fourth number that VersionPrefix loses while the version of the document stays' {
        New-PullRequestBody -Context (New-BodyContext '1.2.3.1' '1.2.3') | Should -Match ([regex]::Escape('- `VersionPrefix` in `Directory.Build.props`: `1.2.3.1` to `1.2.3`'))
    }

    It 'says that VersionPrefix stays when it does not change' {
        New-PullRequestBody -Context (New-BodyContext '1.2.3' '1.2.3') | Should -Match ([regex]::Escape('- `VersionPrefix` stays `1.2.3`'))
    }

    It 'names the generated models unless the generator did not run' {
        $context = New-BodyContext '1.2.3' '1.2.3'
        $body = New-PullRequestBody -Context $context
        $body | Should -Match ([regex]::Escape('`Directory.Build.props` and the generated models (0 file(s)'))
        $body | Should -Not -Match 'The models are not generated'

        $context.ModelsGenerated = $false
        $body = New-PullRequestBody -Context $context
        $body | Should -Match 'The models are not generated'
        $body | Should -Not -Match 'and the generated models'
    }

    It 'names the patch file of the run' {
        $body = New-PullRequestBody -Context (New-BodyContext '1.2.3' '1.2.3')
        $body | Should -Match ([regex]::Escape('after `other/patches.yml` is applied to both'))
        $body | Should -Match ([regex]::Escape('Every target of `other/patches.yml` matches'))
    }

    It 'says that the fixtures of a changed operation have to be recorded again' {
        $body = New-PullRequestBody -Context (New-BodyContext '1.2.3' '1.2.3')
        $body | Should -Match 'have to be recorded again'
        $body | Should -Match ([regex]::Escape('- `a.json`: `GET /api/a`'))
    }
}

Describe 'Limit-Text' {
    It 'keeps a text that fits, an empty one included' {
        Limit-Text -Text '' -Maximum 3 | Should -BeExactly ''
        Limit-Text -Text 'abc' -Maximum 3 | Should -BeExactly 'abc'
    }

    It 'cuts a longer text and says so' {
        Limit-Text -Text 'abcd' -Maximum 3 | Should -BeLike "abc`n`n(The changelog is cut here*"
    }
}
