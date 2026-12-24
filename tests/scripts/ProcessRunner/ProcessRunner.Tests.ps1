#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'ProcessRunner'
    $script:Pwsh = (Get-Process -Id $PID).Path
}

Describe 'Invoke-Process' {
    It 'returns the exit code, the output and the error' {
        $result = Invoke-Process -FilePath $script:Pwsh -ArgumentList @('-NoProfile', '-Command', '[Console]::Out.Write("out"); [Console]::Error.Write("err"); exit 3')
        $result.ExitCode | Should -Be 3
        $result.Output | Should -Be 'out'
        $result.Error | Should -Be 'err'
    }

    It 'returns the non-empty lines of the output, then of the error' {
        $result = Invoke-Process -FilePath $script:Pwsh -ArgumentList @('-NoProfile', '-Command', '[Console]::Out.Write("a`n`nb`n"); [Console]::Error.Write("c`n")')
        $result.Lines | Should -Be @('a', 'b', 'c')
    }

    It 'passes an argument with a space and a quote unchanged' {
        $script = Join-Path $TestDrive 'echo.ps1'
        Set-Content -Path $script -Value '[Console]::Out.Write($args[0])'
        $result = Invoke-Process -FilePath $script:Pwsh -ArgumentList @('-NoProfile', '-File', $script, 'a "b" c')
        $result.Output | Should -Be 'a "b" c'
    }

    It 'decodes the output as UTF-8' {
        $result = Invoke-Process -FilePath $script:Pwsh -ArgumentList @('-NoProfile', '-Command', '[Console]::OutputEncoding = [System.Text.UTF8Encoding]::new($false); [Console]::Out.Write([string][char]0xE4)')
        $result.Output | Should -Be ([string][char]0xE4)
    }

    # The child writes a file into its working directory instead of printing its path, because on macOS the temporary folder is behind a symbolic link (/var to /private/var) that the child resolves
    It 'runs in the working directory' {
        $directory = (New-Item -ItemType Directory -Path (Join-Path $TestDrive 'work')).FullName
        $null = Invoke-Process -FilePath $script:Pwsh -ArgumentList @('-NoProfile', '-Command', "Set-Content -Path 'marker.txt' -Value 'here'") -WorkingDirectory $directory
        Join-Path $directory 'marker.txt' | Should -Exist
    }

    It 'runs in the current location when no directory is given' {
        $directory = (New-Item -ItemType Directory -Path (Join-Path $TestDrive 'current')).FullName
        Push-Location $directory
        try
        {
            $null = Invoke-Process -FilePath $script:Pwsh -ArgumentList @('-NoProfile', '-Command', "Set-Content -Path 'marker.txt' -Value 'here'")
        }
        finally
        {
            Pop-Location
        }
        Join-Path $directory 'marker.txt' | Should -Exist
    }

    It 'throws for a program that does not exist' {
        { Invoke-Process -FilePath (Join-Path $TestDrive 'no-such-program') } | Should -Throw
    }
}
