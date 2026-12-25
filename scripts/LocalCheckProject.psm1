# What the local check runs for this repository besides the general parts and steps.
# docs/500-operations/030-local-check.md#the-project-module describes the keys.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'LocalCheckAot.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckCodeQL.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckCommon.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckCoverage.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckDotnet.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckPackage.psm1')

# What every .NET step of the solution takes
$script:Build = @{ Project = 'AzuraCast.NET.slnx' }
# What every step that runs tests takes. The hang limit is more than four times what the slowest test needs.
$script:Test = @{ Configuration = 'Release'; HangTimeout = '2m' }
$script:LibraryProject = 'src/AzuraCast.NET/AzuraCast.NET.csproj'

function Get-LocalCheckProject
{
    <#
    .SYNOPSIS
    The parts, path rules, steps and workflow triggers of this repository.
    #>
    [Diagnostics.CodeAnalysis.SuppressMessageAttribute('PSReviewUnusedParameter', 'Context', Justification = 'Every action takes the context of the run, though some do not need it (2026-12-23).')]
    [OutputType([hashtable])]
    [CmdletBinding()]
    param()

    return @{
        Name = 'AzuraCast.NET'
        Part = @(
            @{ Name = 'restore' }
            @{ Name = 'debug'; Needs = 'restore' }
            @{ Name = 'build'; Needs = 'restore' }
            @{ Name = 'package'; Needs = 'build' }
            @{ Name = 'aot' }
            @{ Name = 'site' }
            @{ Name = 'coverage'; Needs = 'build'; OnRequest = $true }
            @{ Name = 'codeql'; OnRequest = $true }
        )
        Path = @(
            # The library is packed, published with native AOT and documented, and Shared.Build.targets runs the analysers over it
            @{
                Pattern = 'src/AzuraCast.NET/*', 'src/CodeRules.Analyzers/*'
                Part = 'debug', 'build', 'package', 'aot', 'site'
            }
            # The AOT check publishes the console sample and the consumer
            @{
                Pattern = 'samples/AzuraCast.NET.Samples.Console/*', 'tests/AzuraCast.NET.AotCheck/*'
                Part = 'debug', 'build', 'aot'
            }
            # The tests read the OpenAPI snapshot and compile the code blocks of the guides
            @{
                Pattern = 'samples/*', 'src/*', 'tests/*', 'tools/*', 'openapi/*', 'docs/300-guides/*'
                Exclude = 'tests/scripts/*', 'tests/githooks/*'
                Part = 'debug', 'build'
            }
            # A project file can make a project packable, which the step Package refuses
            @{ Pattern = '*.csproj'; Part = 'package' }
            @{
                Pattern = @(
                    'Directory.*.props', 'Directory.*.targets', '*.Build.props', '*.Build.targets', 'global.json')
                Part = 'debug', 'build', 'package', 'aot', 'site'
            }
            @{
                Pattern = '*.slnx', 'NuGet.Config', 'BannedSymbols*.txt', '*.editorconfig'
                Part = 'debug', 'build', 'package', 'aot'
            }
            # It pins CycloneDX, which writes the SBOM of the package, and DocFX
            @{ Pattern = '.config/dotnet-tools.json'; Part = 'package', 'site' }
            # The package holds it
            @{ Pattern = 'LICENSE'; Part = 'package' }
            @{ Pattern = 'docs/site/*', 'docs/300-guides/*'; Part = 'site' }
            # The steps Package and AOT check import them
            @{
                Pattern = @(
                    'scripts/PackageSbom.psm1', 'scripts/PackageSuppression.psm1', 'scripts/PackageSymbol.psm1')
                Part = 'package'
            }
            @{ Pattern = 'scripts/DotnetCommand.psm1'; Part = 'package', 'aot' }
            # A Pester test compares the parts of its jobs with those of all
            @{ Pattern = '.github/workflows/ci.yml'; Test = 'tests/scripts/LocalCheckProject' }
            # A Pester test compares what its jobs run with what the change needs
            @{ Pattern = '.github/workflows/pull-request.yml'; Test = 'tests/scripts/LocalCheckJob' }
            # Pester tests read the packs of the configuration and the lines of the filter
            @{ Pattern = '.github/codeql/*'; Test = 'tests/scripts/LocalCheckCodeQL', 'tests/scripts/SarifFilter' }
        )
        Step = @(
            @{
                Name = 'Restore'
                Part = 'restore'
                Action = { param($Context, $Log) Invoke-DotnetRestoreStep $Context $Log @script:Build }
            }
            @{
                Name = 'Build Debug'
                Part = 'debug'
                Action = {
                    param($Context, $Log)
                    Invoke-DotnetBuildStep $Context $Log @script:Build -Configuration Debug
                }
            }
            @{
                Name = 'Build Release'
                Part = 'build'
                Action = {
                    param($Context, $Log)
                    Invoke-DotnetBuildStep $Context $Log @script:Build -Configuration Release
                }
            }
            @{
                Name = 'Test Release'
                Part = 'build'
                Action = {
                    param($Context, $Log)
                    Invoke-DotnetTestStep $Context $Log @script:Build @script:Test
                }
            }
            @{
                Name = 'Coverage'
                Part = 'coverage'
                Action = {
                    param($Context, $Log)
                    # Only these tests run code of the library.
                    # The measured code allocates more than the code that ships, so the tests that measure it are left out.
                    $coverage = @{
                        Project = 'tests/AzuraCast.NET.Tests/AzuraCast.NET.Tests.csproj'
                        Arguments = '--filter-not-trait', 'Category=Allocation'
                    }
                    Invoke-CoverageStep $Context $Log @coverage @script:Test
                }
            }
            @{
                Name = 'Pack Release'
                Part = 'package'
                Action = { param($Context, $Log) Invoke-PackStep $Log $script:Build.Project }
            }
            @{
                Name = 'Package'
                Part = 'package'
                Action = { param($Context, $Log) Invoke-PackageStep $Context $Log $script:LibraryProject }
            }
            @{
                Name = 'AOT check'
                Part = 'aot'
                Action = { param($Context, $Log) Invoke-AotCheckStep $Log }
            }
            @{
                Name = 'Tool restore'
                Part = 'site'
                Action = { param($Context, $Log) Invoke-CommandStep $Log dotnet @('tool', 'restore') }
            }
            # The step API metadata loads the analyser that this build writes, and without it DocFX warns
            @{
                Name = 'Build library Release'
                Part = 'site'
                Action = {
                    param($Context, $Log)
                    Invoke-CommandStep $Log dotnet @('build', $script:LibraryProject, '-c', 'Release', '-warnaserror')
                }
            }
            @{
                Name = 'API metadata'
                Part = 'site'
                Action = { param($Context, $Log) Invoke-ApiMetadataStep $Log }
            }
            @{
                Name = 'API site'
                Part = 'site'
                Action = {
                    param($Context, $Log)
                    Invoke-CommandStep $Log dotnet @('docfx', 'build', 'docs/site/docfx.json', '--warningsAsErrors')
                }
            }
            @{
                Name = 'CodeQL'
                Part = 'codeql'
                Action = {
                    param($Context, $Log)
                    $command = "dotnet build $($script:Build.Project) -c Release --no-incremental"
                    Invoke-CodeQLStep $Context $Log -BuildCommand $command
                }
            }
        )
        Trigger = @{
            'backports.yml' = 'issue_comment'
            'ci.yml' = 'push'
            'codeql.yml' = 'schedule'
            'links.yml' = 'schedule'
            'openapi-snapshot.yml' = 'schedule'
            'pull-request.yml' = 'pull_request'
            'pull-request-text.yml' = 'pull_request'
        }
        # They may use no cache, which nobody signs or checks
        Publish = 'release.yml', 'site.yml'
    }
}

function Invoke-ApiMetadataStep
{
    <#
    .SYNOPSIS
    The API pages of DocFX, without the page of a type that no longer exists.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Log
    )

    # DocFX leaves the old pages, and the tracked index.md stays
    Remove-Item -Force -Path 'docs/site/api/*.yml', 'docs/site/api/.manifest' -ErrorAction Ignore

    return Invoke-CommandStep $Log dotnet @('docfx', 'metadata', 'docs/site/docfx.json', '--warningsAsErrors')
}

Export-ModuleMember -Function Get-LocalCheckProject
