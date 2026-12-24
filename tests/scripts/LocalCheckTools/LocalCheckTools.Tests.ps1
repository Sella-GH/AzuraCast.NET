#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'LocalCheckTools'
    $script:SavedRoot = $env:LOCAL_CHECK_ROOT
    $script:GeneralFile = Join-Path $script:Scripts 'tool-pins.json'
    $script:PinPaths = InModuleScope LocalCheckTools { $script:GeneralPinPath, $script:ProjectPinPath }

    # The pin files that the module reads, $null for the general file of the repository
    function script:Set-PinFile([string]$General, [string]$Project)
    {
        if (-not $General) { $General = $script:GeneralFile }
        if (-not $Project) { $Project = Join-Path $TestDrive 'no-project-pins.json' }
        InModuleScope LocalCheckTools -Parameters @{ GeneralPath = $General; ProjectPath = $Project } {
            $script:GeneralPinPath = $GeneralPath
            $script:ProjectPinPath = $ProjectPath
        }
    }

    function script:New-PinFile([string]$Name, [hashtable]$Pins)
    {
        # test-graph: allow-data - The helper writes the file into the folder of the test.
        $path = Join-Path $TestDrive "$Name-$([guid]::NewGuid().ToString('N').Substring(0, 8)).json"
        Set-Content -Path $path -Value ($Pins | ConvertTo-Json -Depth 10)

        return $path
    }
}

AfterAll {
    $env:LOCAL_CHECK_ROOT = $script:SavedRoot
    # A later test file of the same session may reuse this module
    InModuleScope LocalCheckTools -Parameters @{ Paths = $script:PinPaths } { $script:GeneralPinPath, $script:ProjectPinPath = $Paths }
}

Describe 'Get-ToolPin' {
    BeforeAll {
        Set-PinFile
    }

    It 'pins <Tool> in the general file' -ForEach @(
        @{ Tool = 'actionlint' }
        @{ Tool = 'gitleaks' }
        @{ Tool = 'pester' }
        @{ Tool = 'psscriptanalyzer' }
        @{ Tool = 'shellcheck' }
    ) {
        (Get-ToolPin -Name $Tool).version | Should -Match '^\d+\.\d+\.\d+$'
        (Get-ToolPin -Name $Tool).repository | Should -Match '^[^/]+/[^/]+$'
    }

    It 'gives <Tool> a SHA-256 for each platform' -ForEach @(
        @{ Tool = 'actionlint' }
        @{ Tool = 'gitleaks' }
        @{ Tool = 'shellcheck' }
    ) {
        $archives = (Get-ToolPin -Name $Tool).archives.PSObject.Properties
        @($archives.Name | Sort-Object) | Should -Be @('linux-arm64', 'linux-x64', 'osx-arm64', 'osx-x64', 'win-arm64', 'win-x64')
        $archives.Value | ForEach-Object { $_.sha256 | Should -Match '^[0-9a-f]{64}$' }
    }

    It 'finds a tool whatever the case of its name' {
        (Get-ToolPin -Name 'PSScriptAnalyzer').version | Should -Be (Get-ToolPin -Name 'psscriptanalyzer').version
    }

    It 'refuses a name that is no pinned tool and lists the names' {
        { Get-ToolPin -Name 'other' } | Should -Throw -ErrorId 'ToolUnknown' -ExpectedMessage '*actionlint, gitleaks*'
    }
}

Describe 'The pins of a project' {
    It 'adds its tools to the general ones and returns their other keys as they are' {
        Set-PinFile -Project (New-PinFile 'project' @{ '$comment' = 'x'; mine = @{ version = '1.0.0'; image = 'example/mine' } })
        $names = @(Get-ToolPinName)
        $names | Should -Be @('actionlint', 'gitleaks', 'mine', 'pester', 'psscriptanalyzer', 'shellcheck')
        (Get-ToolPin -Name 'mine').image | Should -Be 'example/mine'
        (Get-ToolPinLocation -Name 'MINE').Name | Should -BeExactly 'mine'
        (Get-ToolPinLocation -Name 'mine').General | Should -BeFalse
        (Get-ToolPinLocation -Name 'gitleaks').General | Should -BeTrue
    }

    It 'refuses a tool that both files pin and names it' {
        Set-PinFile -Project (New-PinFile 'project' @{ GitLeaks = @{ version = '1.0.0' } })
        { Get-ToolPinName } | Should -Throw -ErrorId 'ToolPinDuplicate' -ExpectedMessage '*GitLeaks is pinned in both*'
        { Get-ToolPin -Name 'pester' } | Should -Throw -ErrorId 'ToolPinDuplicate'
    }
}

Describe 'Get-ToolArchive' {
    BeforeAll {
        Set-PinFile
    }

    It 'puts the version into the tag and the name of the archive' {
        $archive = Get-ToolArchive -Tool 'gitleaks' -Version '1.2.3' | Where-Object { $_.Platform -eq 'linux-x64' }
        $archive.Name | Should -Be 'gitleaks_1.2.3_linux_x64.tar.gz'
        $archive.Uri | Should -Be 'https://github.com/gitleaks/gitleaks/releases/download/v1.2.3/gitleaks_1.2.3_linux_x64.tar.gz'
    }

    It 'gives none for a PowerShell module' {
        Get-ToolArchive -Tool 'pester' -Version '1.2.3' | Should -BeNullOrEmpty
    }
}

Describe 'Get-ToolPlatform' {
    It 'names the operating system and the architecture of this machine' {
        Get-ToolPlatform | Should -Match '^(win|linux|osx)-(x64|arm64)$'
    }
}

Describe 'Get-PinnedTool with a tool on PATH' {
    BeforeAll {
        Set-PinFile
        $script:Fake = Join-Path $TestDrive 'fake-tool.ps1'
    }

    BeforeEach {
        $env:LOCAL_CHECK_ROOT = Join-Path $TestDrive "root-$([guid]::NewGuid().ToString('N').Substring(0, 8))"
        Mock -ModuleName LocalCheckTools Get-Command { [pscustomobject]@{ Source = $script:Fake } } -ParameterFilter { $Name -eq 'shellcheck' -or $Name -eq 'gitleaks' }
        Mock -ModuleName LocalCheckTools Install-PinnedArchive { 'the-download' }
    }

    It 'takes it when a line of its version output is the pinned one' {
        Set-Content $script:Fake "Write-Output 'ShellCheck - shell script analysis tool' 'version: $((Get-ToolPin -Name 'shellcheck').version)' 'license: GNU General Public License, version 3'"
        Get-PinnedTool -Name 'shellcheck' | Should -Be $script:Fake
        Set-Content $script:Fake "Write-Output 'v$((Get-ToolPin -Name 'gitleaks').version)'"
        Get-PinnedTool -Name 'gitleaks' | Should -Be $script:Fake
    }

    It 'leaves it alone when its version is <Case>' -ForEach @(
        @{ Case = 'another one'; Suffix = $null }
        @{ Case = 'the pinned one with more digits'; Suffix = '1' }
    ) {
        $version = if ($Suffix) { "$((Get-ToolPin -Name 'shellcheck').version)$Suffix" } else { '0.1.0' }
        Set-Content $script:Fake "Write-Output 'version: $version'"
        Get-PinnedTool -Name 'shellcheck' | Should -Be 'the-download'
    }
}

Describe 'Get-PinnedTool with a function of the name of the tool' {
    It 'looks past it' {
        Set-PinFile
        $env:LOCAL_CHECK_ROOT = Join-Path $TestDrive "root-$([guid]::NewGuid().ToString('N').Substring(0, 8))"
        Mock -ModuleName LocalCheckTools Install-PinnedArchive { 'the-download' }
        $savedPath = $env:PATH
        $env:PATH = $TestDrive
        ${function:global:shellcheck} = { 'a function' }
        try
        {
            Get-PinnedTool -Name 'shellcheck' | Should -Be 'the-download'
        }
        finally
        {
            Remove-Item -Path 'function:shellcheck'
            $env:PATH = $savedPath
        }
    }
}

Describe 'Get-PinnedTool without the tool on PATH' {
    BeforeAll {
        Set-PinFile
    }

    BeforeEach {
        $env:LOCAL_CHECK_ROOT = Join-Path $TestDrive "root-$([guid]::NewGuid().ToString('N').Substring(0, 8))"
        Mock -ModuleName LocalCheckTools Get-Command { $null } -ParameterFilter { $Name -eq 'gitleaks' -or $Name -eq 'shellcheck' }
    }

    It 'takes <Executable> of <Tool> on <Platform>' -ForEach @(
        @{ Tool = 'gitleaks'; Platform = 'win-x64'; Executable = 'gitleaks.exe' }
        @{ Tool = 'gitleaks'; Platform = 'linux-x64'; Executable = 'gitleaks' }
        @{ Tool = 'shellcheck'; Platform = 'win-arm64'; Executable = 'shellcheck.exe' }
        @{ Tool = 'shellcheck'; Platform = 'osx-arm64'; Executable = 'shellcheck-v{0}/shellcheck' }
    ) {
        $target = $Platform
        Mock -ModuleName LocalCheckTools Get-ToolPlatform { $target }
        Mock -ModuleName LocalCheckTools Install-PinnedArchive { 'the-download' }
        Get-PinnedTool -Name $Tool | Should -Be 'the-download'
        $expected = $Executable -f (Get-ToolPin -Name $Tool).version
        Should -Invoke -ModuleName LocalCheckTools Install-PinnedArchive -Times 1 -Exactly -ParameterFilter { $Executable -eq $expected -and -not $WholeArchive }
    }

    It 'fails with a NotSupportedException on the platform <Case>' -ForEach @(
        @{ Case = 'that no pin covers'; Platform = $null }
        @{ Case = 'without an archive'; Platform = 'linux-riscv64' }
    ) {
        $target = $Platform
        Mock -ModuleName LocalCheckTools Get-ToolPlatform { $target }
        { Get-PinnedTool -Name 'gitleaks' } | Should -Throw -ExceptionType ([System.NotSupportedException])
    }

    It 'reports a failed download as a WebException' {
        Mock -ModuleName PinnedArchive Invoke-WebRequest { throw 'offline' }
        { Get-PinnedTool -Name 'gitleaks' } | Should -Throw -ExceptionType ([System.Net.WebException])
        Get-ChildItem (Join-Path $env:LOCAL_CHECK_ROOT 'work') | Should -BeNullOrEmpty
    }

    It 'refuses an archive whose checksum differs from the pin, and leaves no cache and no download' {
        Mock -ModuleName PinnedArchive Invoke-WebRequest { Set-Content -Path $OutFile -Value 'not an archive' }
        { Get-PinnedTool -Name 'gitleaks' } | Should -Throw -ErrorId 'ChecksumMismatch'
        Test-Path (Join-Path $env:LOCAL_CHECK_ROOT 'tools') | Should -BeFalse
        Get-ChildItem (Join-Path $env:LOCAL_CHECK_ROOT 'work') | Should -BeNullOrEmpty
    }

    It 'refuses a tool that names no program to run' {
        { Get-PinnedTool -Name 'pester' } | Should -Throw '*names no program to run'
    }
}

Describe 'Get-PinnedTool with a pin of a project' {
    BeforeAll {
        $tar = if ($IsWindows) { Join-Path $env:SystemRoot 'System32/tar.exe' } else { 'tar' }
        $source = Join-Path $TestDrive 'archive-source'
        $null = New-Item -ItemType Directory -Path (Join-Path $source 'bundle') -Force
        Set-Content -Path (Join-Path $source 'bundle/mine') -Value 'tool'
        Set-Content -Path (Join-Path $source 'bundle/library') -Value 'library'
        $script:Archive = Join-Path $TestDrive 'mine.tar.gz'
        & $tar -czf $script:Archive -C $source bundle
        $hash = (Get-FileHash -Algorithm SHA256 -Path $script:Archive).Hash.ToLowerInvariant()
        Set-PinFile -Project (New-PinFile 'project' @{
                mine = @{
                    version          = '2.0.0'
                    repository       = 'example/mine'
                    tag              = 'v{0}'
                    versionArguments = @('--version')
                    versionPattern   = '^{0}$'
                    wholeArchive     = $true
                    archives         = @{ 'linux-x64' = @{ name = 'mine-{0}.tar.gz'; member = 'bundle/mine'; sha256 = $hash } }
                }
            })
    }

    It 'downloads the archive of the release and unpacks everything into the cache' {
        $env:LOCAL_CHECK_ROOT = Join-Path $TestDrive 'root-mine'
        Mock -ModuleName LocalCheckTools Get-Command { $null } -ParameterFilter { $Name -eq 'mine' }
        Mock -ModuleName LocalCheckTools Get-ToolPlatform { 'linux-x64' }
        Mock -ModuleName PinnedArchive Invoke-WebRequest { Copy-Item -Path $script:Archive -Destination $OutFile }

        $folder = Join-Path $env:LOCAL_CHECK_ROOT "tools/mine/2.0.0-$((Get-FileHash -Algorithm SHA256 -Path $script:Archive).Hash.Substring(0, 16).ToLowerInvariant())"
        Get-PinnedTool -Name 'MINE' | Should -Be (Join-Path $folder 'bundle/mine')

        Test-Path (Join-Path $folder 'bundle/library') | Should -BeTrue
        Should -Invoke -ModuleName PinnedArchive Invoke-WebRequest -Times 1 -Exactly -ParameterFilter { $Uri -eq 'https://github.com/example/mine/releases/download/v2.0.0/mine-2.0.0.tar.gz' }
    }
}
