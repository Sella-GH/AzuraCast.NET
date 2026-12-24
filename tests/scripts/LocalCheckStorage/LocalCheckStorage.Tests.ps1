#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'LocalCheckStorage'
    $script:SavedRoot = $env:LOCAL_CHECK_ROOT

    function script:New-OldLog([string]$Logs, [string]$Name, [double]$AgeInDays)
    {
        $folder = New-Item -ItemType Directory -Path (Join-Path $Logs $Name) -Force
        Set-Content -Path (Join-Path $folder.FullName 'step.log') -Value 'log'
        $folder.LastWriteTimeUtc = [System.TimeProvider]::System.GetUtcNow().AddDays(-$AgeInDays).UtcDateTime
    }
}

AfterAll {
    $env:LOCAL_CHECK_ROOT = $script:SavedRoot
}

Describe 'The storage without LOCAL_CHECK_ROOT' {
    It 'keeps the folders of the system for the value <Case>' -ForEach @(
        @{ Case = 'unset'; Value = $null }
        @{ Case = 'empty'; Value = '' }
    ) {
        $env:LOCAL_CHECK_ROOT = $Value
        Get-LocalCheckStorageRoot | Should -BeNullOrEmpty
        Get-LocalCheckWorkDirectory | Should -Be ([System.IO.Path]::GetTempPath())
        $tools = if ($IsWindows) { Join-Path $env:LOCALAPPDATA 'local-check/tools' } else { Join-Path $HOME '.cache/local-check/tools' }
        Get-LocalCheckToolDirectory | Should -Be $tools
    }

    It 'makes a log folder of its own in the temporary folder for runs that start in the same second' {
        $env:LOCAL_CHECK_ROOT = $null
        $first = New-LocalCheckLogDirectory -Name 'sample'
        $second = New-LocalCheckLogDirectory -Name 'sample'
        try
        {
            $second | Should -Not -Be $first
            foreach ($log in $first, $second)
            {
                Test-Path $log | Should -BeTrue
                Split-Path -Leaf $log | Should -Match '^local-check-sample-\d{8}-\d{6}-.+$'
                (Resolve-Path (Split-Path -Parent $log)).Path | Should -Be (Resolve-Path ([System.IO.Path]::GetTempPath())).Path.TrimEnd('\', '/')
            }
        }
        finally
        {
            Remove-Item -Recurse -Force $first, $second
        }
    }
}

Describe 'The storage with LOCAL_CHECK_ROOT' {
    BeforeEach {
        $env:LOCAL_CHECK_ROOT = Join-Path $TestDrive "root-$([guid]::NewGuid().ToString('N').Substring(0, 8))"
        $script:Logs = Join-Path $env:LOCAL_CHECK_ROOT 'logs'
    }

    It 'creates the missing folder and leaves no file of the write test' {
        Get-LocalCheckStorageRoot | Should -Be $env:LOCAL_CHECK_ROOT
        Test-Path $env:LOCAL_CHECK_ROOT | Should -BeTrue
        Get-ChildItem -Force $env:LOCAL_CHECK_ROOT | Should -BeNullOrEmpty
    }

    It 'puts the tools and the work folder under the root' {
        Get-LocalCheckToolDirectory | Should -Be (Join-Path $env:LOCAL_CHECK_ROOT 'tools')
        Get-LocalCheckWorkDirectory | Should -Be (Join-Path $env:LOCAL_CHECK_ROOT 'work')
        Test-Path (Join-Path $env:LOCAL_CHECK_ROOT 'work') | Should -BeTrue
    }

    It 'makes a log folder of its own under the root for runs that start in the same second' {
        $first = New-LocalCheckLogDirectory -Name 'sample'
        $second = New-LocalCheckLogDirectory -Name 'sample'
        $second | Should -Not -Be $first
        foreach ($log in $first, $second)
        {
            Test-Path $log | Should -BeTrue
            Split-Path -Parent $log | Should -Be $script:Logs
            Split-Path -Leaf $log | Should -Match '^sample-\d{8}-\d{6}-[0-9a-f]{8}$'
        }
    }

    It 'keeps the newest 20 log folders and removes the older ones' {
        foreach ($day in 2..26) { New-OldLog $script:Logs ('sample-20260101-0000{0:00}-0123abcd' -f $day) $day }
        $new = New-LocalCheckLogDirectory -Name 'sample'
        $left = @((Get-ChildItem $script:Logs).Name)
        $left | Should -HaveCount 20
        $left | Should -Contain (Split-Path -Leaf $new)
        $left | Should -Contain 'sample-20260101-000020-0123abcd'
        $left | Should -Not -Contain 'sample-20260101-000021-0123abcd'
    }

    It 'keeps every log folder that changed within the last day' {
        foreach ($number in 1..25) { New-OldLog $script:Logs ('sample-20260101-0000{0:00}-0123abcd' -f $number) 0.9 }
        $null = New-LocalCheckLogDirectory -Name 'sample'
        Get-ChildItem $script:Logs | Should -HaveCount 26
    }

    It 'removes the logs of its own name only, also not those of a name that starts with it' {
        foreach ($day in 2..26) { New-OldLog $script:Logs ('A-20260101-0000{0:00}-0123abcd' -f $day) $day }
        New-OldLog $script:Logs 'A-B-20260101-000000-0123abcd' 100
        New-OldLog $script:Logs 'B-20260101-000000-0123abcd' 100
        $null = New-LocalCheckLogDirectory -Name 'A'
        $left = @((Get-ChildItem $script:Logs).Name)
        $left | Should -HaveCount 22
        $left | Should -Contain 'A-B-20260101-000000-0123abcd'
        $left | Should -Contain 'B-20260101-000000-0123abcd'
    }

    It 'takes a name with characters of a regular expression literally' {
        foreach ($day in 2..26) { New-OldLog $script:Logs ('a.b+-20260101-0000{0:00}-0123abcd' -f $day) $day }
        New-OldLog $script:Logs 'axbb-20260101-000000-0123abcd' 100
        $null = New-LocalCheckLogDirectory -Name 'a.b+'
        $left = @((Get-ChildItem $script:Logs).Name)
        $left | Should -HaveCount 21
        $left | Should -Contain 'axbb-20260101-000000-0123abcd'
    }

    It 'removes nothing that is not a log folder' {
        foreach ($day in 2..26) { New-OldLog $script:Logs ('sample-20260101-0000{0:00}-0123abcd' -f $day) $day }
        New-OldLog $script:Logs 'my-notes' 100
        New-OldLog $script:Logs 'sample-20260101-000000-0123abcd-copy' 100
        Set-Content -Path (Join-Path $script:Logs 'sample-20260101-000000-0123abcd') -Value 'a file'
        $null = New-LocalCheckLogDirectory -Name 'sample'
        $left = @((Get-ChildItem $script:Logs).Name)
        $left | Should -HaveCount 23
        $left | Should -Contain 'my-notes'
        $left | Should -Contain 'sample-20260101-000000-0123abcd-copy'
        $left | Should -Contain 'sample-20260101-000000-0123abcd'
    }
}

Describe 'An unusable LOCAL_CHECK_ROOT' {
    It 'stops every function with a message that names the variable for the relative path <Value>' -ForEach @(
        @{ Value = 'local-check' }
        @{ Value = './local-check' }
        @{ Value = ' ' }
    ) {
        $env:LOCAL_CHECK_ROOT = $Value
        $message = "LOCAL_CHECK_ROOT is '$Value', which is not an absolute path.*"
        { Get-LocalCheckStorageRoot } | Should -Throw $message
        { Get-LocalCheckToolDirectory } | Should -Throw $message
        { Get-LocalCheckWorkDirectory } | Should -Throw $message
        { New-LocalCheckLogDirectory -Name 'sample' } | Should -Throw $message
    }

    It 'stops with a message that names the variable for a folder with a wildcard character' {
        $env:LOCAL_CHECK_ROOT = Join-Path $TestDrive 'cache[1]'
        { Get-LocalCheckStorageRoot } | Should -Throw '*which holds a wildcard character*'
        [System.IO.Directory]::Exists($env:LOCAL_CHECK_ROOT) | Should -BeFalse
    }

    It 'stops with a message that names the variable when the folder cannot be created' {
        $file = Join-Path $TestDrive 'a-file'
        Set-Content -Path $file -Value 'x'
        $env:LOCAL_CHECK_ROOT = Join-Path $file 'local-check'
        { New-LocalCheckLogDirectory -Name 'sample' } | Should -Throw "LOCAL_CHECK_ROOT is '*', where the local check cannot write: *"
    }

    It 'stops with a message that names the variable on a drive that does not exist' -Skip:(-not $IsWindows) {
        $used = [System.IO.DriveInfo]::GetDrives().Name.Substring(0, 1)
        $free = [char[]]('A'..'Z') | Where-Object { [string]$_ -notin $used } | Select-Object -Last 1
        $env:LOCAL_CHECK_ROOT = "${free}:\local-check"
        { New-LocalCheckLogDirectory -Name 'sample' } | Should -Throw "LOCAL_CHECK_ROOT is '${free}:\local-check', where the local check cannot write: *"
    }
}
