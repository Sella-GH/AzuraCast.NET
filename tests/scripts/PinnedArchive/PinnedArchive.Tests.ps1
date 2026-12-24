#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'PinnedArchive'
    $script:SavedRoot = $env:LOCAL_CHECK_ROOT

    $tar = if ($IsWindows) { Join-Path $env:SystemRoot 'System32/tar.exe' } else { 'tar' }
    $source = Join-Path $TestDrive 'archive-source'
    $null = New-Item -ItemType Directory -Path (Join-Path $source 'bundle') -Force
    Set-Content -Path (Join-Path $source 'bundle/tool') -Value 'tool'
    Set-Content -Path (Join-Path $source 'bundle/library') -Value 'library'
    $null = New-Item -ItemType Directory -Path (Join-Path $TestDrive 'source-archive') -Force
    $script:TarArchive = Join-Path $TestDrive 'source-archive/bundle.tar.gz'
    & $tar -czf $script:TarArchive -C $source bundle
    $script:ZipArchive = Join-Path $TestDrive 'source-archive/bundle.zip'
    Compress-Archive -Path (Join-Path $source 'bundle') -DestinationPath $script:ZipArchive

    # The folder of the tool in the version 1 for the archive that is served
    function script:Get-CacheFolderName([string]$Path = $script:Served)
    {
        return "1-$((Get-FileHash -Algorithm SHA256 -Path $Path).Hash.Substring(0, 16).ToLowerInvariant())"
    }

    # The mocked download serves the file of $script:Served
    function script:Install-SampleTool([string]$Executable = 'bundle/tool', [string]$Archive = 'bundle.tar.gz', [string]$Sha256, [switch]$WholeArchive)
    {
        if (-not $Sha256) { $Sha256 = (Get-FileHash -Algorithm SHA256 -Path $script:Served).Hash.ToLowerInvariant() }
        Install-PinnedArchive -Tool 'x' -Version '1' -Executable $Executable -Archive $Archive -Uri 'https://example.test/a' -Sha256 $Sha256 -DownloadDirectory $script:Downloads -WholeArchive:$WholeArchive
    }

    function script:Get-CacheName
    {
        return @((Get-ChildItem -Force (Join-Path $env:LOCAL_CHECK_ROOT 'tools/x') -ErrorAction SilentlyContinue).Name)
    }
}

AfterAll {
    $env:LOCAL_CHECK_ROOT = $script:SavedRoot
}

Describe 'Save-PinnedArchive' {
    It 'reports a failed download as a WebException that names the tool' {
        Mock -ModuleName PinnedArchive Invoke-WebRequest { throw 'offline' }
        { Save-PinnedArchive -Uri 'https://example.test/a' -Path (Join-Path $TestDrive 'a') -Sha256 ('0' * 64) -DisplayName 'x 1' } |
            Should -Throw -ExceptionType ([System.Net.WebException]) -ExpectedMessage 'download of x 1 failed*'
    }

    It 'refuses a file with another SHA-256' {
        Mock -ModuleName PinnedArchive Invoke-WebRequest { Set-Content -Path $OutFile -Value 'not an archive' }
        { Save-PinnedArchive -Uri 'https://example.test/a' -Path (Join-Path $TestDrive 'b') -Sha256 ('0' * 64) -DisplayName 'x 1' } | Should -Throw -ErrorId 'ChecksumMismatch'
    }
}

Describe 'Install-PinnedArchive' {
    BeforeEach {
        $env:LOCAL_CHECK_ROOT = Join-Path $TestDrive "root-$([guid]::NewGuid().ToString('N').Substring(0, 8))"
        $script:Downloads = Join-Path $TestDrive "downloads-$([guid]::NewGuid().ToString('N').Substring(0, 8))"
        $null = New-Item -ItemType Directory -Path $script:Downloads
        $script:Served = $script:TarArchive
        $script:Cache = Join-Path $env:LOCAL_CHECK_ROOT "tools/x/$(Get-CacheFolderName)"
        Mock -ModuleName PinnedArchive Invoke-WebRequest { Copy-Item -Path $script:Served -Destination $OutFile }
    }

    It 'takes only the member of a tar.gz into the cache and reuses it' {
        $path = Install-SampleTool
        $path | Should -Be (Join-Path $script:Cache 'bundle/tool')
        Test-Path (Join-Path $script:Cache 'bundle/library') | Should -BeFalse
        Install-SampleTool | Should -Be $path
        Should -Invoke -ModuleName PinnedArchive Invoke-WebRequest -Times 1 -Exactly
        Get-CacheName | Should -Be @(Get-CacheFolderName)
    }

    It 'downloads the version again when its SHA-256 was corrected' {
        $first = Install-SampleTool
        $corrected = Join-Path $TestDrive 'source-archive/corrected.tar.gz'
        Copy-Item -LiteralPath $script:TarArchive -Destination $corrected
        # Bytes after the end of the archive change its checksum and not its content
        [System.IO.File]::AppendAllText($corrected, 'x')
        $script:Served = $corrected
        Mock -ModuleName PinnedArchive Expand-PinnedArchive { $null = New-Item -ItemType Directory -Path (Join-Path $Destination 'bundle'); Set-Content -Path (Join-Path $Destination 'bundle/tool') -Value 'corrected' }
        $second = Install-SampleTool
        $second | Should -Not -Be $first
        Get-Content $second | Should -Be 'corrected'
        Should -Invoke -ModuleName PinnedArchive Invoke-WebRequest -Times 2 -Exactly
    }

    It 'unpacks the whole tar.gz with -WholeArchive' {
        $null = Install-SampleTool -WholeArchive
        Test-Path (Join-Path $script:Cache 'bundle/library') | Should -BeTrue
    }

    It 'unpacks the whole of a zip' {
        $script:Served = $script:ZipArchive
        $script:Cache = Join-Path $env:LOCAL_CHECK_ROOT "tools/x/$(Get-CacheFolderName)"
        Install-SampleTool -Archive 'bundle.zip' | Should -Be (Join-Path $script:Cache 'bundle/tool')
        Test-Path (Join-Path $script:Cache 'bundle/library') | Should -BeTrue
    }

    It 'replaces a cache folder that has no executable' {
        $null = New-Item -ItemType Directory -Path $script:Cache -Force
        Set-Content -Path (Join-Path $script:Cache 'stale') -Value 'stale'
        Install-SampleTool | Should -Be (Join-Path $script:Cache 'bundle/tool')
        Test-Path (Join-Path $script:Cache 'stale') | Should -BeFalse
        Get-CacheName | Should -Be @(Get-CacheFolderName)
    }

    It 'uses the copy of another run that fills the cache in the meantime' {
        Mock -ModuleName PinnedArchive Invoke-WebRequest {
            Copy-Item -Path $script:Served -Destination $OutFile
            $null = New-Item -ItemType Directory -Path (Join-Path $script:Cache 'bundle') -Force
            Set-Content -Path (Join-Path $script:Cache 'bundle/tool') -Value 'of the other run'
        }
        $path = Install-SampleTool
        $path | Should -Be (Join-Path $script:Cache 'bundle/tool')
        Get-Content $path | Should -Be 'of the other run'
        Get-CacheName | Should -Be @(Get-CacheFolderName)
    }

    It 'leaves no cache after <Case>' -ForEach @(
        @{ Case = 'another checksum'; Executable = 'bundle/tool'; Sha256 = '0' * 64; Message = 'checksum mismatch*' }
        @{ Case = 'an archive without the executable'; Executable = 'bundle/other'; Sha256 = $null; Message = '*' }
    ) {
        { Install-SampleTool -Executable $Executable -Sha256 $Sha256 } | Should -Throw -ExpectedMessage $Message
        Get-CacheName | Should -BeNullOrEmpty
    }

    It 'leaves no cache after a file that cannot be unpacked' {
        $script:Served = Join-Path $TestDrive 'broken.tar.gz'
        Set-Content -Path $script:Served -Value 'not an archive'
        { Install-SampleTool } | Should -Throw
        Get-CacheName | Should -BeNullOrEmpty
    }
}
