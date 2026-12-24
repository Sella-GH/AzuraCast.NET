# The step Coverage of the local check (the part coverage): the library tests once more with the coverage of the library, and the one Cobertura report of the run.
# docs/200-development/025-build-and-test.md#measure-the-coverage describes it, and tests/code-coverage.xml says what counts.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'LocalCheckCommon.psm1')

$script:LibraryTestProject = 'tests/AzuraCast.NET.Tests/AzuraCast.NET.Tests.csproj'
$script:SettingsPath = 'tests/code-coverage.xml'
$script:ReportPath = 'artifacts/coverage/coverage.cobertura.xml'

function ConvertTo-RepositoryCoverageReport
{
    <#
    .SYNOPSIS
    Writes a Cobertura report with paths relative to the repository root and returns the share of the covered lines, from 0 to 1.
    .DESCRIPTION
    The coverage extension writes absolute paths, which no other machine can open.
    The report names the folder . as its source, so a tool that runs in the repository root finds the files.
    A report without a line or with a file outside the repository throws.
    #>
    [OutputType([double])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [string]$Path,

        [Parameter(Mandatory)]
        [string]$Destination
    )

    $report = [System.Xml.XmlDocument]::new()
    $report.Load($Path)
    $coverage = $report.DocumentElement
    if ([int]$coverage.GetAttribute('lines-valid') -eq 0)
    {
        throw 'the coverage report holds no line of the library'
    }

    foreach ($class in $coverage.SelectNodes('packages/package/classes/class'))
    {
        $file = $class.GetAttribute('filename')
        $relative = [System.IO.Path]::GetRelativePath($Root, $file).Replace('\', '/')
        if ([System.IO.Path]::IsPathRooted($relative) -or $relative.StartsWith('../', [System.StringComparison]::Ordinal))
        {
            throw "the coverage report names a file outside the repository: $file"
        }
        $class.SetAttribute('filename', $relative)
    }

    $source = $report.CreateElement('source')
    $source.InnerText = '.'
    $sources = $report.CreateElement('sources')
    $null = $sources.AppendChild($source)
    $null = $coverage.PrependChild($sources)

    $null = New-Item -ItemType Directory -Path (Split-Path -Parent $Destination) -Force
    $report.Save($Destination)

    return [double]::Parse($coverage.GetAttribute('line-rate'), [cultureinfo]::InvariantCulture)
}

function Invoke-CoverageStep
{
    <#
    .SYNOPSIS
    Runs the library tests of the Release build with coverage and writes the merged report to artifacts/coverage/coverage.cobertura.xml.
    .DESCRIPTION
    Only the library tests run code of the library.
    The reports of the other test projects are empty.
    The tests of the category Allocation are left out, because the instrumented code allocates more than the code that ships. The step Test Release runs them.
    dotnet test writes one report for each framework and merges them into the folder merged of the results, which go to the log folder of the run.
    An old report is removed first, so a failed run leaves none behind.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        $Context,

        [Parameter(Mandatory)]
        [string]$Log
    )

    $destination = Join-Path $Context.Root $script:ReportPath
    Remove-Item -LiteralPath $destination -Force -ErrorAction SilentlyContinue

    $results = Join-Path $Context.LogDirectory 'coverage'
    $settings = Join-Path $Context.Root $script:SettingsPath
    $code = Invoke-Logged $Log 'dotnet' @('test', '--project', $script:LibraryTestProject, '-c', 'Release', '--no-build', '--filter-not-trait', 'Category=Allocation', '--results-directory', $results, '--coverage', '--coverage-output-format', 'cobertura', '--coverage-settings', $settings)
    if ($code -ne 0)
    {
        return New-StepResult -Status FAIL -Detail "exit code $code"
    }

    $merged = @(Get-ChildItem -Path (Join-Path $results 'merged') -Filter '*.cobertura.xml' -File -ErrorAction SilentlyContinue)
    if ($merged.Count -ne 1)
    {
        return New-StepResult -Status FAIL -Detail "expected one merged coverage report in $results, found $($merged.Count)"
    }
    $rate = ConvertTo-RepositoryCoverageReport -Root $Context.Root -Path $merged[0].FullName -Destination $destination
    $percent = [math]::Round($rate * 100, 1).ToString([cultureinfo]::InvariantCulture)

    return New-StepResult -Status PASS -Detail "$percent % of the lines covered, $script:ReportPath"
}

Export-ModuleMember -Function ConvertTo-RepositoryCoverageReport, Invoke-CoverageStep
