#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    $script:Script = Join-Path $script:Scripts 'Test-PowerShell.ps1'

    # A small repository with the settings and one script
    function script:New-AnalyzerRepository([string]$Name, [string]$Content)
    {
        $repository = New-Repository $Name @{ 'a.ps1' = @($Content) }
        Copy-Item (Join-Path $script:Root 'PSScriptAnalyzerSettings.psd1') $repository

        return $repository
    }

    # A repository whose a.ps1 needs the formatter and whose b.ps1 stops every run
    function script:New-CrashingRepository([string]$Name)
    {
        $repository = New-AnalyzerRepository $Name "function Get-A {`n    1`n}"
        # b.ps1 stays in the index as a file but is a directory on disk, so every run fails on it after a.ps1, as a run does when the analyser crashes
        Set-RepositoryFile $repository 'b.ps1' "Write-Output 'b'"
        git -C $repository add --all
        git -C $repository commit --quiet --message two
        Remove-Item (Join-Path $repository 'b.ps1')
        New-Item -ItemType Directory -Path (Join-Path $repository 'b.ps1') | Out-Null

        return $repository
    }

    function script:Invoke-Check([string]$Repository, [string[]]$Argument = @())
    {
        return Invoke-ChildScript $script:Script (@('-Path', $Repository) + $Argument)
    }
}

Describe 'Test-PowerShell.ps1' {
    It 'passes a file that is clean and formatted' {
        (Invoke-Check (New-AnalyzerRepository 'ps-clean' "Write-Output 'a'")).ExitCode | Should -Be 0
    }

    It 'fails a file with a finding and names the rule' {
        $run = Invoke-Check (New-AnalyzerRepository 'ps-finding' 'Write-Output "a";')
        $run.ExitCode | Should -Be 1
        ($run.Line -join "`n") | Should -Match 'a\.ps1:1: \[PSAvoidSemicolonsAsLineTerminators\]'
    }

    It 'fails a file that does not parse and names the line' {
        $run = Invoke-Check (New-AnalyzerRepository 'ps-parse' "function Get-A`n{`n    return 1 +`n}")
        $run.ExitCode | Should -Be 1
        @($run.Line -match 'a\.ps1:3: \[ExpectedValueExpression\] ') | Should -HaveCount 1
    }

    It 'fails a file that is not formatted, and -Fix formats it' {
        $repository = New-AnalyzerRepository 'ps-format' "function Get-A {`n    1`n}"
        (Invoke-Check $repository).ExitCode | Should -Be 1
        $null = Invoke-Check $repository @('-Fix')
        (Invoke-Check $repository).ExitCode | Should -Be 0
    }

    It 'passes a repository without a PowerShell file and says so' {
        $repository = New-Repository 'ps-none'
        $run = Invoke-Check $repository
        $run.ExitCode | Should -Be 0
        $run.Line | Should -Be @('PowerShell check passed: no PowerShell files.')
    }

    It 'fails for a path that does not exist' {
        (Invoke-Check (Join-Path $TestDrive 'missing')).ExitCode | Should -Be 2
    }

    It 'checks the repository that holds it without -Path' {
        $repository = New-AnalyzerRepository 'ps-default' 'Write-Output "a";'
        New-Item -ItemType Directory -Path (Join-Path $repository 'scripts') | Out-Null
        $needed = @(
            Join-Path $script:Scripts 'Test-PowerShell.ps1'
            Join-Path $script:Scripts 'GitCommand.psm1'
            Join-Path $script:Scripts 'ProcessRunner.psm1'
            Join-Path $script:Scripts 'PinnedModule.psm1'
            Join-Path $script:Scripts 'LocalCheckTools.psm1'
            Join-Path $script:Scripts 'LocalCheckStorage.psm1'
            Join-Path $script:Scripts 'PinnedArchive.psm1'
            Join-Path $script:Scripts 'tool-pins.json'
        )
        Copy-Item -Path $needed -Destination (Join-Path $repository 'scripts')
        $run = Invoke-ChildScript (Join-Path $repository 'scripts/Test-PowerShell.ps1')
        $run.ExitCode | Should -Be 1
        ($run.Line -join "`n") | Should -Match 'a\.ps1:1: '
    }

    It 'rewrites no file with -Fix when the run fails after it has checked the file' {
        $repository = New-CrashingRepository 'ps-crash'
        $before = Get-Content -Raw (Join-Path $repository 'a.ps1')
        $run = Invoke-Check $repository @('-Fix')
        $run.ExitCode | Should -Be 2
        ($run.Line -join "`n") | Should -Match 'PSScriptAnalyzer failed in five runs'
        Get-Content -Raw (Join-Path $repository 'a.ps1') | Should -BeExactly $before
    }

    It 'repeats a failed run also where the environment already limits .NET to one processor' {
        $before = $env:DOTNET_PROCESSOR_COUNT
        $env:DOTNET_PROCESSOR_COUNT = '1'
        try
        {
            $run = Invoke-Check (New-CrashingRepository 'ps-one-processor')
        }
        finally
        {
            $env:DOTNET_PROCESSOR_COUNT = $before
        }
        ($run.Line -join "`n") | Should -Match 'PSScriptAnalyzer failed in five runs'
    }
}
