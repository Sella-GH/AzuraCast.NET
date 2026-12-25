#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'GitCommand', 'DotnetCommand', 'ReleaseBranch'
    $script:Command = Join-Path $script:Scripts 'Test-Release.ps1'

    # The output of the script, with its warnings, and its exit code
    function script:Invoke-ReleaseTest
    {
        [CmdletBinding()]
        [OutputType([pscustomobject])]
        param([hashtable]$Argument = @{})

        $warnings = @(& $script:Command @Argument 3>&1 | ForEach-Object { "$_" })
        $written = @($TestState.Written | Where-Object { $_ -like '::error::*' })
        return [pscustomobject]@{ ExitCode = $LASTEXITCODE; Warning = $warnings; Error = $written }
    }
}

Describe 'Test-Release.ps1' {
    BeforeEach {
        # A mock body runs in the script scope of the script under test, so it reads one object of the test that no variable of the script hides
        $script:TestState = @{}
        $TestState.Version = '1.2.3'
        $TestState.Current = 'release/1.2.3'
        $TestState.LocalTag = @()
        $TestState.RemoteTag = ''
        $TestState.RemoteExitCode = 0
        $TestState.Branches = @('refs/heads/release/1.2.2', 'refs/remotes/origin/release/1.2.3')
        $TestState.Status = 200
        $TestState.Published = @('1.2.2')
        $TestState.Baseline = '1.2.2'
        $TestState.Changelog = "# Changelog`n`n## [1.2.3] - 2000-01-01"
        $TestState.Written = [System.Collections.Generic.List[string]]::new()

        # A run in GitHub Actions has an output file of its own, which the script must not write to
        $script:SavedOutput = $env:GITHUB_OUTPUT
        $script:Output = Join-Path $TestDrive "output-$([guid]::NewGuid().ToString('N'))"
        $env:GITHUB_OUTPUT = $script:Output

        Mock Write-Host { $TestState.Written.Add("$Object") }
        Mock Get-MSBuildProperty {
            switch ($Name)
            {
                'Version' { $TestState.Version }
                'PackageId' { 'Own.Package' }
                'PackageValidationBaselineVersion' { $TestState.Baseline }
                default { throw "unexpected property $Name" }
            }
        }
        Mock Get-GitCurrentBranch { $TestState.Current }
        Mock Invoke-Git {
            switch ($ArgumentList[0])
            {
                'tag' { $TestState.LocalTag }
                'ls-remote' { [pscustomobject]@{ ExitCode = $TestState.RemoteExitCode; Output = $TestState.RemoteTag } }
                'for-each-ref' { $TestState.Branches }
                default { throw "unexpected git $ArgumentList" }
            }
        }
        Mock Invoke-RestMethod {
            # The script reads the variable from the scopes above its own, where the cmdlet would have set it in its own
            Set-Variable -Name $StatusCodeVariable -Value $TestState.Status -Scope Script
            [pscustomobject]@{ versions = $TestState.Published }
        }
        Mock Get-Content { $TestState.Changelog }
    }

    AfterEach {
        $env:GITHUB_OUTPUT = $script:SavedOutput
    }

    It 'passes on the release branch of the version and writes the outputs' {
        $result = Invoke-ReleaseTest

        $result.ExitCode | Should-Be 0
        $result.Error | Should-BeCollection @()
        [System.IO.File]::ReadAllLines($script:Output) | Should-BeCollection @('version=1.2.3', 'site=true')
        Should-Invoke Get-Content -Times 1 -Exactly -ParameterFilter { $Path -eq 'CHANGELOG.md' }
        Should-Invoke Invoke-RestMethod -Times 1 -Exactly -ParameterFilter {
            $Uri -eq 'https://api.nuget.org/v3-flatcontainer/own.package/index.json'
        }
    }

    It 'takes the given branch instead of the current one' {
        $TestState.Current = 'main'
        (Invoke-ReleaseTest @{ Branch = 'release/1.2.3' }).ExitCode | Should-Be 0
        Should-NotInvoke Get-GitCurrentBranch
    }

    It 'refuses another branch' {
        $TestState.Current = 'main'
        $result = Invoke-ReleaseTest

        $result.ExitCode | Should-Be 1
        $expected = "::error::The branch is 'main', but version 1.2.3 is released from 'release/1.2.3'."
        $result.Error | Should-BeCollection @($expected)
    }

    It 'calls a detached HEAD by that name' {
        $TestState.Current = ''
        (Invoke-ReleaseTest).Error | Should-BeLikeString "*The branch is 'HEAD'*" -CaseSensitive
    }

    It 'only warns with -DryRun' {
        $TestState.Current = 'main'
        $result = Invoke-ReleaseTest @{ DryRun = $true }

        $result.ExitCode | Should-Be 0
        $result.Warning | Should-BeLikeString "The branch is 'main'*" -CaseSensitive
        $result.Error | Should-BeCollection @()
    }

    It 'throws for a version of another form: <Version>' -ForEach @(@{ Version = '1.2' }, @{ Version = '1.2.3-preview.1' }) {
        $TestState.Version = $Version
        { Invoke-ReleaseTest } | Should-Throw -ExceptionMessage "*'$Version' is not <x.y.z>*"
    }

    It 'releases a version with a fourth number from the branch of the first three' {
        $TestState.Version = '1.2.3.4'
        $TestState.Changelog = '## [1.2.3.4]'
        (Invoke-ReleaseTest).ExitCode | Should-Be 0
    }

    It 'refuses a tag that exists <Where>' -ForEach @(
        @{ Where = 'in the clone'; Local = @('v1.2.3'); Remote = '' }
        @{ Where = 'on origin'; Local = @(); Remote = 'abc refs/tags/v1.2.3' }
    ) {
        $TestState.LocalTag = $Local
        $TestState.RemoteTag = $Remote
        $result = Invoke-ReleaseTest

        $result.ExitCode | Should-Be 1
        $result.Error | Should-BeLikeString '*The tag v1.2.3 exists already*' -CaseSensitive
    }

    It 'refuses when origin does not say whether the tag exists' {
        $TestState.RemoteExitCode = 128
        $result = Invoke-ReleaseTest

        $result.ExitCode | Should-Be 1
        $result.Error | Should-BeLikeString '*origin did not answer*tag v1.2.3*' -CaseSensitive
    }

    It 'refuses a version that nuget.org lists: <Version> as <Listed>' -ForEach @(
        @{ Version = '1.2.3'; Listed = '1.2.3' }
        @{ Version = '1.2.3.0'; Listed = '1.2.3' }
        @{ Version = '1.2.3.1'; Listed = '1.2.3.1' }
    ) {
        $TestState.Version = $Version
        $TestState.Changelog = "## [$Version]"
        $TestState.Published = @($Listed)
        $result = Invoke-ReleaseTest

        $result.ExitCode | Should-Be 1
        $result.Error | Should-BeLikeString "*Version $Version is on nuget.org already*" -CaseSensitive
    }

    It 'takes a package that nuget.org does not know' {
        $TestState.Status = 404
        $TestState.Published = @('1.2.3')
        (Invoke-ReleaseTest).ExitCode | Should-Be 0
    }

    It 'refuses any other answer of nuget.org' {
        $TestState.Status = 503
        $result = Invoke-ReleaseTest

        $result.ExitCode | Should-Be 1
        $result.Error | Should-BeLikeString '*nuget.org answered 503*' -CaseSensitive
    }

    It 'takes the newest release below the version as the baseline: <Baseline> for <Version>' -ForEach @(
        @{ Version = '1.2.3'; Published = @('1.2.2', '1.2.2.1'); Baseline = '1.2.2.1' }
        @{ Version = '1.2.3.2'; Published = @('1.2.3', '1.2.3.1', '1.2.4'); Baseline = '1.2.3.1' }
        @{ Version = '1.2.3.10'; Published = @('1.2.3.9', '1.2.3.2', '1.2.3'); Baseline = '1.2.3.9' }
        @{ Version = '1.2.3'; Published = @('1.2.2', '1.2.3-preview.1'); Baseline = '1.2.2' }
    ) {
        $TestState.Version = $Version
        $TestState.Changelog = "## [$Version]"
        $TestState.Published = $Published
        $TestState.Baseline = $Baseline
        (Invoke-ReleaseTest).ExitCode | Should-Be 0
    }

    It 'refuses the baseline <Baseline> when 1.2.2.1 is the newest release below' -ForEach @(
        @{ Baseline = '1.2.2' }
        @{ Baseline = '' }
    ) {
        $TestState.Published = @('1.2.2', '1.2.2.1', '1.3.0')
        $TestState.Baseline = $Baseline
        $result = Invoke-ReleaseTest

        $result.ExitCode | Should-Be 1
        $found = "::error::The API baseline is '$Baseline', but the newest release below 1.2.3 is 1.2.2.1."
        $advice = 'Raise PackageValidationBaselineVersion in src/AzuraCast.NET/AzuraCast.NET.csproj.'
        $result.Error | Should-BeCollection @("$found $advice")
    }

    It 'asks for no baseline when nothing older is released' {
        $TestState.Published = @('1.3.0')
        $TestState.Baseline = ''
        (Invoke-ReleaseTest).ExitCode | Should-Be 0
    }

    It 'refuses a changelog without a section for the version' {
        $TestState.Changelog = '## [Unreleased]'
        $result = Invoke-ReleaseTest

        $result.ExitCode | Should-Be 1
        $result.Error | Should-BeLikeString "*no section '## ``[1.2.3``]'*" -CaseSensitive
    }

    It 'leaves the site to a newer release branch' {
        $TestState.Branches = @('refs/heads/release/1.2.3', 'refs/remotes/origin/release/1.3.0')
        (Invoke-ReleaseTest).ExitCode | Should-Be 0
        [System.IO.File]::ReadAllLines($script:Output) | Should-ContainCollection 'site=false'
    }
}
