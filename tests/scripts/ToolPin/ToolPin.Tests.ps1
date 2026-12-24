#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'GitHubApi', 'LocalCheckTools', 'ToolPin'
    $script:GeneralSource = Join-Path $script:Scripts 'tool-pins.json'
    $script:PinPaths = InModuleScope LocalCheckTools { $script:GeneralPinPath, $script:ProjectPinPath }

    function script:New-Release([string]$Tag, [switch]$Draft, [switch]$Prerelease)
    {
        return [pscustomobject]@{ tag_name = $Tag; draft = [bool]$Draft; prerelease = [bool]$Prerelease }
    }

    # The content that the mocked download writes for an archive is its name, so its hash is the one of the name
    function script:Get-NameHash([string]$Name)
    {
        return [System.Convert]::ToHexString([System.Security.Cryptography.SHA256]::HashData([System.Text.Encoding]::UTF8.GetBytes($Name))).ToLowerInvariant()
    }

    function script:New-ReleaseWithAsset([string]$Tool, [string]$Version)
    {
        $assets = foreach ($name in (Get-ToolArchive -Tool $Tool -Version $Version).Name | Sort-Object -Unique)
        {
            [pscustomobject]@{ name = $name; digest = "sha256:$(Get-NameHash $name)" }
        }
        return [pscustomobject]@{ tag_name = $Version; assets = @($assets) }
    }

    # A project pin with one archive for both Mac platforms, a Docker image and no comment
    function script:Get-ProjectPinText
    {
        $hash = '0' * 64
        $pins = [ordered]@{
            codeql = [ordered]@{
                version = '1.0.0'; repository = 'github/codeql-action'; tag = 'codeql-bundle-v{0}'; note = 'kept'
                archives = [ordered]@{
                    'linux-x64' = [ordered]@{ name = 'codeql-bundle-linux64.tar.gz'; sha256 = $hash }
                    'osx-x64' = [ordered]@{ name = 'codeql-bundle-osx64.tar.gz'; sha256 = $hash }
                    'osx-arm64' = [ordered]@{ name = 'codeql-bundle-osx64.tar.gz'; sha256 = $hash }
                }
            }
            server = [ordered]@{ version = '3.0.0'; image = 'example/server' }
        }

        return ($pins | ConvertTo-Json -Depth 10).ReplaceLineEndings("`n") + "`n"
    }
}

AfterAll {
    # A later test file of the same session may reuse this module
    InModuleScope LocalCheckTools -Parameters @{ Paths = $script:PinPaths } { $script:GeneralPinPath, $script:ProjectPinPath = $Paths }
}

Describe 'The tool pins' {
    BeforeEach {
        $script:General = Join-Path $TestDrive 'tool-pins.json'
        Copy-Item -Path $script:GeneralSource -Destination $script:General
        $script:Project = Join-Path $TestDrive 'tool-pins-project.json'
        [System.IO.File]::WriteAllText($script:Project, (Get-ProjectPinText))
        InModuleScope LocalCheckTools -Parameters @{ GeneralPath = $script:General; ProjectPath = $script:Project } {
            $script:GeneralPinPath = $GeneralPath
            $script:ProjectPinPath = $ProjectPath
        }
        $script:Before = [System.IO.File]::ReadAllText($script:General)
        $script:ProjectBefore = [System.IO.File]::ReadAllText($script:Project)
        $script:Downloads = Join-Path $TestDrive "downloads-$([guid]::NewGuid().ToString('N'))"
        $null = New-Item -ItemType Directory -Path $script:Downloads
        Mock -ModuleName ToolPin Write-Host {}
        Mock -ModuleName PinnedArchive Invoke-WebRequest { [System.IO.File]::WriteAllText($OutFile, (Split-Path -Leaf $OutFile)) }
    }

    Context 'Get-ToolPinTarget' {
        It 'takes the highest stable release and not the one published last' {
            Mock -ModuleName ToolPin Invoke-GitHubApi { New-Release '5.9.2'; New-Release '6.10.0'; New-Release '6.9.0'; New-Release '7.0.0' -Prerelease; New-Release '8.0.0' -Draft; New-Release '9.0.0-rc1' }
            Get-ToolPinTarget -Tool 'pester' | Should -Be '6.10.0'
            Should -Invoke -ModuleName ToolPin Invoke-GitHubApi -Times 1 -Exactly -ParameterFilter { $Uri -eq 'repos/pester/Pester/releases?per_page=100' }
        }

        It 'takes the prefix off the tag and skips a tag without it' {
            Mock -ModuleName ToolPin Invoke-GitHubApi { New-Release 'v1.2.3'; New-Release '9.9.9' }
            Get-ToolPinTarget -Tool 'gitleaks' | Should -Be '1.2.3'
        }

        It 'throws when the repository has no stable release' {
            Mock -ModuleName ToolPin Invoke-GitHubApi { New-Release 'v1.2.3' -Prerelease }
            { Get-ToolPinTarget -Tool 'gitleaks' } | Should -Throw -ErrorId 'ToolReleaseNotFound'
        }

        It 'takes the version of the pinned action for CodeQL and not the newest bundle' {
            Mock -ModuleName ToolPin Invoke-GitHubApi { New-Release 'codeql-bundle-v9.9.9' }
            Mock -ModuleName ToolPin Get-CodeQLActionVersion { '2.1.0' }
            Get-ToolPinTarget -Tool 'CodeQL' | Should -Be '2.1.0'
        }

        It 'refuses a pin without repository and names its file' {
            { Get-ToolPinTarget -Tool 'server' } | Should -Throw -ErrorId 'ToolRepositoryMissing' -ExpectedMessage '*scripts/tool-pins-project.json*'
        }
    }

    Context 'Get-CodeQLActionVersion' {
        BeforeEach {
            $script:Workflow = Join-Path $TestDrive 'codeql.yml'
            $script:Content = [System.Convert]::ToBase64String([System.Text.Encoding]::UTF8.GetBytes('{ "bundleVersion": "codeql-bundle-v2.1.0", "cliVersion": "2.1.0" }'), 'InsertLineBreaks')
            Mock -ModuleName ToolPin Invoke-GitHubApi { [pscustomobject]@{ content = $script:Content } }
        }

        It 'reads the default version at the commit that the workflow pins' {
            $script:Commit = 'a1' * 20
            Set-Content -Path $script:Workflow -Value "uses: github/codeql-action/init@$script:Commit # v4.0.0"
            InModuleScope ToolPin -Parameters @{ Workflow = $script:Workflow } { Get-CodeQLActionVersion -WorkflowPath $Workflow } | Should -Be '2.1.0'
            Should -Invoke -ModuleName ToolPin Invoke-GitHubApi -Times 1 -Exactly -ParameterFilter { $Uri -eq "repos/github/codeql-action/contents/src/defaults.json?ref=$script:Commit" }
        }

        It 'throws when the workflow pins the action to no commit' {
            Set-Content -Path $script:Workflow -Value 'uses: github/codeql-action/init@v4'
            { InModuleScope ToolPin -Parameters @{ Workflow = $script:Workflow } { Get-CodeQLActionVersion -WorkflowPath $Workflow } } | Should -Throw -ErrorId 'CodeQLActionNotFound'
            Should -Not -Invoke -ModuleName ToolPin Invoke-GitHubApi
        }
    }

    Context 'Get-OutdatedToolPin' {
        It 'lists the pins of both files with another version than the target, and no pin without repository' {
            Mock -ModuleName ToolPin Get-ToolPinTarget { if ($Tool -in 'gitleaks', 'codeql') { '99.0.0' } else { (Get-ToolPin -Name $Tool).version } }
            $outdated = @(Get-OutdatedToolPin)
            $outdated.Tool | Should -Be @('codeql', 'gitleaks')
            $outdated.General | Should -Be @($false, $true)
            $outdated[1].Pinned | Should -Be (Get-ToolPin -Name 'gitleaks').version
            $outdated[1].Target | Should -Be '99.0.0'
            $outdated[1].Uri | Should -Be 'https://github.com/gitleaks/gitleaks/releases/tag/v99.0.0'
            Should -Not -Invoke -ModuleName ToolPin Get-ToolPinTarget -ParameterFilter { $Tool -eq 'server' }
        }

        It 'lists nothing when every pin has the target version' {
            Mock -ModuleName ToolPin Get-ToolPinTarget { (Get-ToolPin -Name $Tool).version }
            Get-OutdatedToolPin | Should -BeNullOrEmpty
        }
    }

    Context 'Set-ToolPin' {
        It 'writes the version and the hash of every platform of a general pin and leaves the other lines as they are' {
            $script:Release = New-ReleaseWithAsset 'gitleaks' '9.8.7'
            Mock -ModuleName ToolPin Invoke-GitHubApi { $script:Release }
            $old = Get-ToolPin -Name 'gitleaks'

            Set-ToolPin -Tool 'gitleaks' -Version '9.8.7' -DownloadDirectory $script:Downloads

            $expected = $script:Before.Replace("`"$($old.version)`"", '"9.8.7"')
            foreach ($archive in Get-ToolArchive -Tool 'gitleaks' -Version '9.8.7')
            {
                $expected = $expected.Replace($old.archives.($archive.Platform).sha256, (Get-NameHash $archive.Name))
            }
            [System.IO.File]::ReadAllText($script:General) | Should -BeExactly $expected
            [System.IO.File]::ReadAllText($script:Project) | Should -BeExactly $script:ProjectBefore
            Should -Invoke -ModuleName ToolPin Invoke-GitHubApi -Times 1 -Exactly -ParameterFilter { $Uri -eq 'repos/gitleaks/gitleaks/releases/tags/v9.8.7' }
            Should -Invoke -ModuleName PinnedArchive Invoke-WebRequest -Times 6 -Exactly
            Get-ChildItem -Path $script:Downloads | Should -BeNullOrEmpty
        }

        It 'writes a project pin in its file and downloads an archive of two platforms once' {
            $script:Release = New-ReleaseWithAsset 'codeql' '9.8.7'
            Mock -ModuleName ToolPin Invoke-GitHubApi { $script:Release }

            Set-ToolPin -Tool 'CodeQL' -Version '9.8.7' -DownloadDirectory $script:Downloads

            $expected = $script:ProjectBefore.Replace('"1.0.0"', '"9.8.7"')
            $expected = [regex]::Replace($expected, '("name": "([^"]+)",\s+"sha256": )"0{64}"', { param($match) "$($match.Groups[1].Value)`"$(Get-NameHash $match.Groups[2].Value)`"" })
            [System.IO.File]::ReadAllText($script:Project) | Should -BeExactly $expected
            [System.IO.File]::ReadAllText($script:General) | Should -BeExactly $script:Before
            Should -Invoke -ModuleName PinnedArchive Invoke-WebRequest -Times 2 -Exactly
        }

        It 'keeps the <Case> line endings of the file' -ForEach @(
            @{ Case = 'LF'; NewLine = "`n" }
            @{ Case = 'CRLF'; NewLine = "`r`n" }
        ) {
            [System.IO.File]::WriteAllText($script:General, $script:Before.ReplaceLineEndings($NewLine))
            Mock -ModuleName ToolPin Invoke-GitHubApi { [pscustomobject]@{ tag_name = '9.8.7'; assets = @() } }
            $old = (Get-ToolPin -Name 'pester').version
            Set-ToolPin -Tool 'pester' -Version '9.8.7' -DownloadDirectory $script:Downloads
            [System.IO.File]::ReadAllText($script:General) | Should -BeExactly $script:Before.ReplaceLineEndings($NewLine).Replace("`"$old`"", '"9.8.7"')
            Should -Not -Invoke -ModuleName PinnedArchive Invoke-WebRequest
        }

        It 'writes nothing when the last archive does not match the published hash' {
            $script:Release = New-ReleaseWithAsset 'gitleaks' '9.8.7'
            $script:Release.assets[-1].digest = "sha256:$('0' * 64)"
            Mock -ModuleName ToolPin Invoke-GitHubApi { $script:Release }
            { Set-ToolPin -Tool 'gitleaks' -Version '9.8.7' -DownloadDirectory $script:Downloads } | Should -Throw -ErrorId 'ChecksumMismatch'
            [System.IO.File]::ReadAllText($script:General) | Should -BeExactly $script:Before
        }

        It 'downloads and writes nothing for a release with <Case>' -ForEach @(
            @{ Case = 'an archive without a digest'; Digest = $null; ErrorId = 'ToolDigestNotFound' }
            @{ Case = 'an archive with another kind of digest'; Digest = "sha512:$('0' * 128)"; ErrorId = 'ToolDigestNotFound' }
            @{ Case = 'a missing archive'; Missing = $true; ErrorId = 'ToolArchiveNotFound' }
        ) {
            $script:Release = New-ReleaseWithAsset 'gitleaks' '9.8.7'
            if ($_.ContainsKey('Missing')) { $script:Release.assets = @($script:Release.assets | Select-Object -SkipLast 1) }
            else { $script:Release.assets[-1].digest = $Digest }
            Mock -ModuleName ToolPin Invoke-GitHubApi { $script:Release }
            { Set-ToolPin -Tool 'gitleaks' -Version '9.8.7' -DownloadDirectory $script:Downloads } | Should -Throw -ErrorId $ErrorId
            Should -Not -Invoke -ModuleName PinnedArchive Invoke-WebRequest
            [System.IO.File]::ReadAllText($script:General) | Should -BeExactly $script:Before
        }

        It 'writes nothing for a version that has no release' {
            Mock -ModuleName ToolPin Invoke-GitHubApi { throw 'offline' }
            { Set-ToolPin -Tool 'pester' -Version '9.8.7' -DownloadDirectory $script:Downloads } | Should -Throw -ErrorId 'ToolReleaseNotFound'
            [System.IO.File]::ReadAllText($script:General) | Should -BeExactly $script:Before
        }

        It 'refuses a pin without repository' {
            { Set-ToolPin -Tool 'server' -Version '9.8.7' -DownloadDirectory $script:Downloads } | Should -Throw -ErrorId 'ToolRepositoryMissing'
            [System.IO.File]::ReadAllText($script:Project) | Should -BeExactly $script:ProjectBefore
        }
    }
}
