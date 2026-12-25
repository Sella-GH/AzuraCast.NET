#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'OpenApiGenerator'

    $script:Generator = @{ Worktree = $TestDrive; Project = 'tools/Generator'; GeneratedPath = @('src/Library', 'tests/SchemaTypes.g.cs') }
}

Describe 'Invoke-ModelGenerator' {
    BeforeEach {
        Mock -ModuleName OpenApiGenerator Invoke-Git { ' M src/Library/Station.g.cs', '?? src/Library/Podcast.g.cs' }
    }

    It 'runs the generator for the worktree and returns the git status lines of the generated paths' {
        Mock -ModuleName OpenApiGenerator Invoke-Process {
            [pscustomobject]@{ ExitCode = 0; Output = 'done'; Error = ''; Lines = @('done') }
        }

        $expected = ' M src/Library/Station.g.cs', '?? src/Library/Podcast.g.cs'
        Invoke-ModelGenerator @script:Generator | Should-BeCollection $expected

        Should-Invoke -ModuleName OpenApiGenerator Invoke-Process -Times 1 -Exactly -ParameterFilter {
            $FilePath -eq 'dotnet' -and $WorkingDirectory -eq $TestDrive -and
            ($ArgumentList -join ' ') -eq "run --project tools/Generator -c Release -- --root $TestDrive"
        }
        Should-Invoke -ModuleName OpenApiGenerator Invoke-Git -Times 1 -Exactly -ParameterFilter {
            $Path -eq $TestDrive -and
            ($ArgumentList -join ' ') -eq 'status --porcelain --untracked-files=all -- src/Library tests/SchemaTypes.g.cs'
        }
    }

    It 'throws with the exit code and the output when the generator fails, and reads no status' {
        Mock -ModuleName OpenApiGenerator Invoke-Process {
            [pscustomobject]@{ ExitCode = 7; Output = 'one'; Error = 'two'; Lines = @('one', 'two') }
        }

        # The error ID of a thrown text is the text
        { Invoke-ModelGenerator @script:Generator } | Should-Throw -FullyQualifiedErrorId '*7*one | two'

        Should-NotInvoke -ModuleName OpenApiGenerator Invoke-Git
    }
}
