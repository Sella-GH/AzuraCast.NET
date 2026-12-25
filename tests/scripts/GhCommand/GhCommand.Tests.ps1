#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'GhCommand'
}

Describe 'Invoke-Gh' {
    It 'runs gh in the folder with the arguments and trims the output and the error' {
        Mock -ModuleName GhCommand Invoke-Process {
            [pscustomobject]@{ ExitCode = 0; Output = " out`n"; Error = " err`n"; Lines = @('out', 'err') }
        }

        $result = Invoke-Gh -Path $TestDrive -ArgumentList @('pr', 'list')

        $result.ExitCode | Should-Be 0
        $result.Output | Should-BeString 'out'
        $result.Error | Should-BeString 'err'
        $result.Lines | Should-BeCollection @('out', 'err')
        Should-Invoke Invoke-Process -ModuleName GhCommand -Times 1 -Exactly -ParameterFilter {
            $FilePath -eq 'gh' -and $WorkingDirectory -eq $TestDrive -and ($ArgumentList -join ' ') -eq 'pr list'
        }
    }

    It 'returns a nonzero exit code to the caller instead of throwing' {
        Mock -ModuleName GhCommand Invoke-Process {
            [pscustomobject]@{ ExitCode = 4; Output = ''; Error = 'not logged in'; Lines = @('not logged in') }
        }

        (Invoke-Gh -Path $TestDrive -ArgumentList @('api', 'user')).ExitCode | Should-Be 4
    }
}

Describe 'Find-Gh' {
    It 'returns the path of gh when it is on PATH, and nothing otherwise' {
        Mock -ModuleName GhCommand Get-Command { [pscustomobject]@{ Source = 'C:/tools/gh' } }
        Find-Gh | Should-BeString 'C:/tools/gh'

        Mock -ModuleName GhCommand Get-Command { $null }
        Find-Gh | Should-BeNull
    }
}
