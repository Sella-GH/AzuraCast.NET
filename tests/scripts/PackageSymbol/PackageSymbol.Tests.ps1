#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'PackageSymbol'

    function script:Set-ToolResult
    {
        [CmdletBinding()]
        param([int]$ExitCode, [string]$Output)

        $result = [pscustomobject]@{ ExitCode = $ExitCode; Output = $Output; Error = ''; Lines = @($Output -split "`n") }
        Mock -ModuleName PackageSymbol Invoke-Process { $result }.GetNewClosure()
    }
}

Describe 'Get-PackageSymbolProblem' {
    It 'finds nothing when the tool accepts the package' {
        Set-ToolResult 0 '{ "IsValid": true, "Packages": { "a.nupkg": { "Errors": [], "IsValid": true } } }'
        Get-PackageSymbolProblem -Path 'a.nupkg' | Should-BeCollection @()
    }

    It 'runs the rules of the symbols without the one that downloads every source file' {
        Set-ToolResult 0 '{}'
        Get-PackageSymbolProblem -Path 'a.nupkg'
        Should-Invoke -ModuleName PackageSymbol Invoke-Process -Times 1 -Exactly -ParameterFilter {
            $expected = 'tool run meziantou.validate-nuget-package a.nupkg --rules Symbols --excluded-rule-ids 119'
            $FilePath -eq 'dotnet' -and ($ArgumentList -join ' ') -eq $expected
        }
    }

    It 'gives one line for each assembly, with the count and the first finding' {
        Set-ToolResult 1 (@{
                IsValid = $false
                Packages = @{ 'a.nupkg' = @{ Errors = @(
                            @{ ErrorCode = 113; Message = 'one'; FileName = 'lib/net10.0/a.dll' }
                            @{ ErrorCode = 113; Message = 'two'; FileName = 'lib/net10.0/a.dll' }
                            @{ ErrorCode = 111; Message = 'three'; FileName = 'lib/net11.0/a.dll' }
                        )
                    }
                }
            } | ConvertTo-Json -Depth 5)
        Get-PackageSymbolProblem -Path 'a.nupkg' | Should-BeCollection @(
            '2 problems with the symbols of lib/net10.0/a.dll, such as 113 one'
            '1 problems with the symbols of lib/net11.0/a.dll, such as 111 three'
        )
    }

    It 'throws when the tool fails <Case>' -ForEach @(
        @{ Case = 'without a report'; Output = 'Cannot find a tool' }
        @{ Case = 'without a finding in the report'; Output = '{ "IsValid": false, "Packages": { } }' }
    ) {
        Set-ToolResult 1 $Output
        { Get-PackageSymbolProblem -Path 'a.nupkg' } |
            Should-Throw -ExceptionMessage '*failed without a finding (exit code 1)*'
    }
}
