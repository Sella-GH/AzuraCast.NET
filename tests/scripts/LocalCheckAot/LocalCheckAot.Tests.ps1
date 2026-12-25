#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    . (Join-Path $PSScriptRoot '../LocalCheckTestHelpers.ps1')
    Import-ScriptModule 'LocalCheckAot'

    # Runs the step in a repository whose publishes wrote the executables of the given frameworks
    function script:Invoke-Step
    {
        [CmdletBinding()]
        [OutputType([pscustomobject])]
        param([string[]]$Published)

        $rid = [System.Runtime.InteropServices.RuntimeInformation]::RuntimeIdentifier
        $name = $IsWindows ? 'AzuraCast.NET.AotCheck.exe' : 'AzuraCast.NET.AotCheck'
        $files = @{}
        foreach ($framework in $Published)
        {
            $files["artifacts/aot-check/$framework-$rid/$name"] = 'x'
        }
        Push-Location (New-Repository 'aot' $files)
        try
        {
            return Invoke-AotCheckStep (New-LogFile)
        }
        finally
        {
            Pop-Location
        }
    }
}

Describe 'Invoke-AotCheckStep' {
    BeforeAll {
        Mock -ModuleName LocalCheckAot Get-MSBuildProperty { 'net1.0;net2.0' }
    }

    It 'publishes and runs the consumer for each framework, and publishes the sample without running it' {
        Mock -ModuleName LocalCheckAot Invoke-Logged { 0 }
        $result = Invoke-Step 'net1.0', 'net2.0'
        $result.Status | Should-BeString 'PASS' -CaseSensitive
        $result.Detail | Should-BeLikeString 'net1.0, net2.0 and the console sample on *' -CaseSensitive
        Should-Invoke -ModuleName LocalCheckAot Invoke-Logged -Times 3 -Exactly -ParameterFilter {
            $FilePath -eq 'dotnet' -and $Arguments[0] -eq 'publish' -and $Arguments -contains '-warnaserror'
        }
        Should-Invoke -ModuleName LocalCheckAot Invoke-Logged -Times 2 -Exactly -ParameterFilter {
            $FilePath -like '*AzuraCast.NET.AotCheck*'
        }
        Should-Invoke -ModuleName LocalCheckAot Invoke-Logged -Times 5 -Exactly
    }

    It 'fails when <Case>' -ForEach @(
        @{
            Case = 'a publish fails'
            Published = @('net1.0', 'net2.0')
            Code = { $FilePath -eq 'dotnet' -and $Arguments -contains 'net1.0' ? 3 : 0 }
            Detail = 'net1.0 publish exit code 3'
        }
        @{ Case = 'a publish writes no executable'; Published = @('net2.0'); Code = { 0 }; Detail = 'net1.0 executable missing' }
        @{
            Case = 'an executable fails'
            Published = @('net1.0', 'net2.0')
            Code = { $FilePath -like '*net2.0*' ? 4 : 0 }
            Detail = 'net2.0 executable exit code 4'
        }
        @{
            Case = 'the publish of the sample fails'
            Published = @('net1.0', 'net2.0')
            Code = { $FilePath -eq 'dotnet' -and $Arguments -notcontains '-f' ? 5 : 0 }
            Detail = 'sample publish exit code 5'
        }
    ) {
        Mock -ModuleName LocalCheckAot Invoke-Logged $Code
        $result = Invoke-Step $Published
        $result.Status | Should-BeString 'FAIL' -CaseSensitive
        $result.Detail | Should-BeString $Detail -CaseSensitive
    }

    It 'fails on a trimming or AOT warning that did not fail the publish' {
        Mock -ModuleName LocalCheckAot Invoke-Logged {
            Add-Content -LiteralPath $Log -Value 'Client.cs(1,1): warning IL2057: unknown type'
            0
        }
        $result = Invoke-Step 'net1.0', 'net2.0'
        $result.Status | Should-BeString 'FAIL' -CaseSensitive
        $result.Detail | Should-BeString '1 trimming or AOT warning(s)' -CaseSensitive
    }
}
