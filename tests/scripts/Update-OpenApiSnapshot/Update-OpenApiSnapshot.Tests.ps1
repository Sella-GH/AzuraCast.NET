#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'GitCommand', 'LocalCheckStorage', 'LocalCheckTools', 'OpenApiDocument', 'OpenApiUpstream', 'OpenApiComparison', 'OpenApiGenerator', 'OpenApiPullRequest'
    $script:Command = Join-Path $script:Scripts 'Update-OpenApiSnapshot.ps1'
    function script:New-Document([string]$Version)
    {
        return "openapi: 3.0.0`ninfo:`n  version: '$Version'`n"
    }
}

Describe 'Update-OpenApiSnapshot.ps1' {
    BeforeEach {
        # A mock body runs in the script scope of the script under test, so it reads one object of the test that no variable of the script hides
        $script:TestState = @{ Commit = 'a' * 40 }
        $TestState.Case = Join-Path $TestDrive ([guid]::NewGuid().ToString('N'))
        $TestState.Work = Join-Path $TestState.Case 'work'
        $null = New-Item -ItemType Directory -Path $TestState.Work
        $TestState.PatchFile = Join-Path $TestState.Case 'patches.yml'
        $TestState.Source = Join-Path $TestState.Case 'source.yml'
        Set-Content -Path $TestState.PatchFile -Value 'actions: []'
        Set-Content -Path $TestState.Source -Value 'a stand-in, which the mock of Read-NormalisedText reads as the new document'

        # The snapshot of the checkout, the one of origin/main and the document of AzuraCast
        $TestState.Checkout = New-Document '1.0.0'
        $TestState.Main = $TestState.Checkout
        $TestState.New = New-Document '1.1.0'
        $TestState.GitCalls = [System.Collections.Generic.List[string]]::new()
        $TestState.Written = [System.Collections.Generic.List[string]]::new()
        $TestState.Published = $null

        Mock Write-Host { $TestState.Written.Add("$Object") }
        Mock Write-Warning { $TestState.Written.Add("WARNING: $Message") }
        Mock Initialize-LocalCheckWorkDirectory { $TestState.Work }
        # The worktree of origin/main holds what the script reads of it
        Mock Invoke-Git {
            $TestState.GitCalls.Add($ArgumentList -join ' ')
            if ($ArgumentList[0] -eq 'worktree' -and $ArgumentList[1] -eq 'add')
            {
                $worktree = $ArgumentList[-2]
                $null = New-Item -ItemType Directory -Path (Join-Path $worktree 'openapi')
                Set-Content -Path (Join-Path $worktree 'Directory.Build.props') -Value '<Project><PropertyGroup><VersionPrefix>1.0.0.1</VersionPrefix></PropertyGroup></Project>'
                if ($null -ne $TestState.Main)
                {
                    Set-Content -Path (Join-Path $worktree 'openapi/openapi.yml') -Value 'main'
                }
            }
        }
        Mock Read-NormalisedText {
            if ($Path -like '*source.yml') { return $TestState.New }
            if ($Path -like "$($TestState.Work)*") { return $TestState.Main }
            return $TestState.Checkout
        }
        Mock Restore-DotnetTool { }
        Mock Invoke-Overlay { [pscustomobject]@{ Unmatched = @(); OtherWarnings = @() } }
        Mock Install-PinnedTool { 'oasdiff' }
        Mock Invoke-Oasdiff { $Arguments -contains 'json' ? '[]' : 'text' }
        Mock Invoke-ModelGenerator { @(' M src/AzuraCast.NET/A.g.cs') }
        Mock Publish-Update { $TestState.Published = $Context }
        Mock Get-NewestStableTag { '1.1.0' }
        Mock Test-UpstreamTag { $Ref -ne 'main' }
        Mock Get-UpstreamCommit { $TestState.Commit }
        Mock Get-UpstreamDocument { $TestState.New }
    }

    It 'changes nothing when the snapshot is up to date' {
        $TestState.New = $TestState.Checkout

        & $script:Command -Source $TestState.Source -PatchFile $TestState.PatchFile

        $LASTEXITCODE | Should -Be 0
        $TestState.Written | Should -Contain 'The snapshot is up to date (version 1.0.0).'
        $TestState.GitCalls | Should -BeNullOrEmpty
        Should -Not -Invoke Publish-Update
    }

    It 'publishes the update from a worktree of origin/main and removes the worktree and the work folder' {
        & $script:Command -Source $TestState.Source -PatchFile $TestState.PatchFile

        $LASTEXITCODE | Should -Be 0
        Should -Invoke Invoke-ModelGenerator -Times 1 -Exactly
        $TestState.Published.ModelsGenerated | Should -BeTrue
        Should -Invoke Publish-Update -Times 1 -Exactly
        $TestState.Published.Branch | Should -Be 'openapi/update'
        $TestState.Published.RefKind | Should -Be 'file'
        $TestState.Published.NewVersion | Should -Be '1.1.0'
        $TestState.Published.OldPrefix | Should -Be '1.0.0.1'
        $TestState.Published.NewPrefix | Should -Be '1.1.0'
        $TestState.Published.CommitUrl | Should -Be 'https://github.com/AzuraCast/AzuraCast/commits/main/web/static/openapi.yml'
        $TestState.GitCalls | Should -Contain 'fetch --quiet origin main'
        @($TestState.GitCalls -like 'worktree remove --force *') | Should -HaveCount 1
        Get-ChildItem -Path $TestState.Work | Should -BeNullOrEmpty
    }

    It 'cuts a long changelog so the whole body fits, and names the patch file without its folder' {
        Mock Invoke-Oasdiff { "a line of the changelog`n" * 5000 } -ParameterFilter { $Arguments -contains 'markdown' }

        & $script:Command -Source $TestState.Source -PatchFile $TestState.PatchFile

        $LASTEXITCODE | Should -Be 0
        $TestState.Published.PatchFile | Should -Be 'patches.yml'
        $TestState.Published.Changelog.Length | Should -BeGreaterThan 1000
        $TestState.Published.Body.Length | Should -BeLessOrEqual 65536
    }

    It 'writes the pull request to the file instead of publishing it with -DryRun' {
        $file = Join-Path $TestState.Case 'pull-request.md'

        & $script:Command -Source $TestState.Source -PatchFile $TestState.PatchFile -DryRun -PullRequestFile $file

        $LASTEXITCODE | Should -Be 0
        Should -Not -Invoke Publish-Update
        @(Get-Content -Path $file)[0] | Should -Be 'Update the OpenAPI snapshot to AzuraCast 1.1.0 (0000000)'
    }

    It 'takes a bare file name as a file of the current folder with -DryRun' {
        Push-Location -Path $TestState.Case
        try
        {
            & $script:Command -Source $TestState.Source -PatchFile $TestState.PatchFile -DryRun -PullRequestFile 'pull-request.md'
        }
        finally
        {
            Pop-Location
        }

        $LASTEXITCODE | Should -Be 0
        Join-Path $TestState.Case 'pull-request.md' | Should -Exist
    }

    It 'fails when <Case>, and only warns with -DryRun' -ForEach @(
        @{ Case = 'origin/main has another snapshot'; Main = 'other'; Message = '*differs from the one on origin/main*' }
        @{ Case = 'origin/main has no snapshot'; Main = $null; Message = '*origin/main has no openapi/openapi.yml*' }
    ) {
        $TestState.Main = $Main

        & $script:Command -Source $TestState.Source -PatchFile $TestState.PatchFile

        $LASTEXITCODE | Should -Be 1
        @($TestState.Written -like "Failed: $Message") | Should -HaveCount 1
        Should -Not -Invoke Publish-Update
        @($TestState.GitCalls -like 'worktree remove --force *') | Should -HaveCount 1

        & $script:Command -Source $TestState.Source -PatchFile $TestState.PatchFile -DryRun -PullRequestFile (Join-Path $TestState.Case 'pull-request.md')

        $LASTEXITCODE | Should -Be 0
        @($TestState.Written -like "WARNING: $Message") | Should -HaveCount 1
    }

    It 'publishes the update without the models when a patch has no match in the new document' {
        # Only the patched copy of the new document reports the target
        Mock Invoke-Overlay { [pscustomobject]@{ Unmatched = @('$.paths.gone'); OtherWarnings = @() } } -ParameterFilter { $OutputPath -like '*new.patched.yml' }

        & $script:Command -Source $TestState.Source -PatchFile $TestState.PatchFile

        $LASTEXITCODE | Should -Be 0
        Should -Not -Invoke Invoke-ModelGenerator
        $TestState.Published.ModelsGenerated | Should -BeFalse
        $TestState.Published.Body | Should -BeLike '*The models are not generated*'
        $TestState.Published.Body | Should -Match ([regex]::Escape('No match in the new snapshot: `$.paths.gone`'))
    }

    It 'takes the newest stable release tag without -Ref' {
        & $script:Command -PatchFile $TestState.PatchFile

        $LASTEXITCODE | Should -Be 0
        Should -Invoke Get-UpstreamCommit -Times 1 -Exactly -ParameterFilter { $Ref -eq '1.1.0' }
        $TestState.Published.RefKind | Should -Be 'tag'
        $TestState.Published.CommitUrl | Should -Be "https://github.com/AzuraCast/AzuraCast/commit/$($TestState.Commit)"
    }

    It 'takes the given branch with -Ref' {
        & $script:Command -Ref main -PatchFile $TestState.PatchFile

        $LASTEXITCODE | Should -Be 0
        Should -Not -Invoke Get-NewestStableTag
        $TestState.Published.RefKind | Should -Be 'branch'
    }

    It 'names the commit of -SourceCommit in the pull request' {
        & $script:Command -Source $TestState.Source -SourceCommit $TestState.Commit -PatchFile $TestState.PatchFile

        $LASTEXITCODE | Should -Be 0
        $TestState.Published.ShortCommit | Should -Be 'aaaaaaa'
        $TestState.Published.CommitUrl | Should -Be "https://github.com/AzuraCast/AzuraCast/commit/$($TestState.Commit)"
    }

    It 'fails and still removes the worktree and the work folder when the publish fails' {
        Mock Publish-Update { throw 'push refused' }

        & $script:Command -Source $TestState.Source -PatchFile $TestState.PatchFile

        $LASTEXITCODE | Should -Be 1
        $TestState.Written | Should -Contain 'Failed: push refused'
        @($TestState.GitCalls -like 'worktree remove --force *') | Should -HaveCount 1
        Get-ChildItem -Path $TestState.Work | Should -BeNullOrEmpty
    }

    It 'fails without the patch file' {
        & $script:Command -Source $TestState.Source -PatchFile (Join-Path $TestState.Case 'missing.yml')

        $LASTEXITCODE | Should -Be 1
        @($TestState.Written -like 'Failed: patch file not found*') | Should -HaveCount 1
        $TestState.GitCalls | Should -BeNullOrEmpty
    }
}
