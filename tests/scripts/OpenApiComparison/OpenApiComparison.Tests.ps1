#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'OpenApiComparison'
}

Describe 'Restore-DotnetTool' {
    It 'runs dotnet tool restore in the folder and returns nothing' {
        Mock -ModuleName OpenApiComparison Invoke-Process {
            $text = 'Restore was successful.'
            [pscustomobject]@{ ExitCode = 0; Output = $text; Error = ''; Lines = @($text) }
        }

        Restore-DotnetTool -WorkingDirectory $TestDrive | Should-BeCollection @()

        Should-Invoke -ModuleName OpenApiComparison Invoke-Process -Times 1 -Exactly -ParameterFilter {
            $FilePath -eq 'dotnet' -and $WorkingDirectory -eq $TestDrive -and ($ArgumentList -join ' ') -eq 'tool restore'
        }
    }

    It 'throws with the exit code and the output when the restore fails' {
        Mock -ModuleName OpenApiComparison Invoke-Process {
            [pscustomobject]@{ ExitCode = 1; Output = 'one'; Error = 'two'; Lines = @('one', 'two') }
        }

        { Restore-DotnetTool -WorkingDirectory $TestDrive } |
            Should-Throw -ExceptionMessage 'dotnet tool restore failed (exit code 1): one | two'
    }
}

Describe 'Get-ChangedOperation' {
    It 'returns nothing for <Case>' -ForEach @(
        @{ Case = 'an empty text'; Json = '' }
        @{ Case = 'white space'; Json = " `n" }
        @{ Case = 'null'; Json = "null`n" }
        @{ Case = 'an empty list'; Json = '[]' }
    ) {
        Get-ChangedOperation -ChangelogJson $Json | Should-BeCollection @()
    }

    It 'returns each operation once with its method in capitals, sorted by method and path' {
        $json = ConvertTo-Json @(
            @{ id = 'one'; operation = 'post'; path = '/station/{station_id}' }
            @{ id = 'two'; operation = 'GET'; path = '/stations' }
            @{ id = 'three'; operation = 'GET'; path = '/station/{station_id}' }
            @{ id = 'four'; operation = 'GET'; path = '/stations' }
        ) -Depth 3

        $found = @(Get-ChangedOperation -ChangelogJson $json)

        $expected = 'GET /station/{station_id}', 'GET /stations', 'POST /station/{station_id}'
        $found | ForEach-Object { "$($_.Method) $($_.Path)" } | Should-BeCollection $expected
    }

    It 'skips a change that names no operation or no path' {
        $json = ConvertTo-Json @(
            @{ id = 'one'; path = '/stations' }
            @{ id = 'two'; operation = 'GET' }
            @{ id = 'three'; operation = 'GET'; path = '/status' }
        ) -Depth 3

        (Get-ChangedOperation -ChangelogJson $json).Path | Should-BeCollection @('/status')
    }

    It 'fails on a changelog that is not JSON' {
        { Get-ChangedOperation -ChangelogJson '[{' } | Should-Throw -FullyQualifiedErrorId '*ConvertFromJsonCommand'
    }
}
