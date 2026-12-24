# The Pester tests of the local check: which folders of tests/scripts belong to the part docs, how a run splits the folders between its two steps, and the run of a set of folders.
# docs/500-operations/030-local-check.md describes the parts docs and pester.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'LocalCheckCommon.psm1')
Import-Module (Join-Path $PSScriptRoot 'PinnedModule.psm1')

$script:TestRoot = 'tests/scripts'

# The folders of the tests of the documentation check and of the checks of the pull request text, as names with wildcards.
# The part docs runs them, and the part pester runs every other folder.
$script:DocsFolderPattern = @(
    'AttributionCheck', 'CheckConfiguration', 'DocsCheck*', 'DocsCoverageCheck', 'FrameworkFirstCheck', 'MarkdownProse', 'PathGlob', 'PullRequestCheck', 'Test-Documentation', 'TitleLengthCheck'
)

function Test-LocalCheckDocsFolder
{
    <#
    .SYNOPSIS
    Whether a folder of tests/scripts belongs to the part docs.
    #>
    [OutputType([bool])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Folder
    )

    return @($script:DocsFolderPattern | Where-Object { $Folder -like "$script:TestRoot/$_" }).Count -gt 0
}

function Get-LocalCheckDocsTestPath
{
    <#
    .SYNOPSIS
    The folders of tests/scripts in a repository that the part docs runs.
    #>
    [OutputType([string[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root
    )

    $folders = @(Get-ChildItem -LiteralPath (Join-Path $Root $script:TestRoot) -Directory -ErrorAction Ignore | ForEach-Object { "$script:TestRoot/$($_.Name)" } | Sort-Object)

    return [string[]]@($folders | Where-Object { Test-LocalCheckDocsFolder -Folder $_ })
}

function Get-LocalCheckFolderPart
{
    <#
    .SYNOPSIS
    The parts that run a set of Pester folders: docs for a folder of the documentation check, pester for every other folder, and both for tests/scripts.
    #>
    [OutputType([string[]])]
    [CmdletBinding()]
    param(
        [AllowEmptyCollection()]
        [string[]]$Folder = @()
    )

    $all = $script:TestRoot -in $Folder
    $part = @()
    if ($all -or @($Folder | Where-Object { Test-LocalCheckDocsFolder -Folder $_ }).Count -gt 0)
    {
        $part += 'docs'
    }
    if ($all -or @($Folder | Where-Object { -not (Test-LocalCheckDocsFolder -Folder $_) }).Count -gt 0)
    {
        $part += 'pester'
    }

    return [string[]]$part
}

function Get-LocalCheckPesterPlan
{
    <#
    .SYNOPSIS
    The Pester folders that the steps of a run take, and the folders that the run covers.
    .DESCRIPTION
    Folder is the list of folders that the change needs, tests/scripts for all of them.
    The result has the properties Docs, the folders of the step Documentation check tests, Pester and Exclude, the folders and the left-out folders of the step Pester, and Ran, the folders that both steps cover together for the stamp.
    The step Pester leaves the folders of the documentation check out when the part docs runs them.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [string[]]$Part,

        [AllowEmptyCollection()]
        [string[]]$Folder = @($script:TestRoot)
    )

    $all = $script:TestRoot -in $Folder
    $docsRun = @()
    $pesterRun = @()
    $exclude = @()
    if ('docs' -in $Part)
    {
        $docsRun = if ($all) { @(Get-LocalCheckDocsTestPath -Root $Root) } else { @($Folder | Where-Object { Test-LocalCheckDocsFolder -Folder $_ }) }
    }
    if ('pester' -in $Part)
    {
        if ($all)
        {
            $pesterRun = @($script:TestRoot)
            $exclude = @($docsRun)
        }
        else
        {
            $pesterRun = @($Folder | Where-Object { $_ -notin $docsRun })
        }
    }
    $ran = if ($script:TestRoot -in $pesterRun) { @($script:TestRoot) } else { @(@($docsRun) + @($pesterRun) | Sort-Object -Unique) }

    return [pscustomobject]@{ Docs = [string[]]@($docsRun); Pester = [string[]]@($pesterRun); Exclude = [string[]]@($exclude); Ran = [string[]]@($ran) }
}

function Get-LocalCheckMissingFolder
{
    <#
    .SYNOPSIS
    The needed Pester folders that a set of folders lacks.
    .DESCRIPTION
    A folder covers itself and the folders under it, so tests/scripts covers every folder, but only tests/scripts covers tests/scripts.
    #>
    [OutputType([string[]])]
    [CmdletBinding()]
    param(
        [AllowEmptyCollection()]
        [string[]]$Folder = @(),

        [AllowEmptyCollection()]
        [string[]]$Needed = @()
    )

    $missing = foreach ($need in $Needed)
    {
        if (@($Folder | Where-Object { $need -eq $_ -or $need.StartsWith("$_/", [System.StringComparison]::OrdinalIgnoreCase) }).Count -eq 0)
        {
            $need
        }
    }

    return [string[]]@($missing)
}

function Invoke-LocalCheckPester
{
    <#
    .SYNOPSIS
    Runs the Pester tests under folders in a child pwsh with the pinned Pester, and returns the result of the step.
    .DESCRIPTION
    Path and ExcludePath are relative to the root of the repository, and the tests under a folder of ExcludePath do not run.
    Without a folder there is nothing to test, and the step passes.
    The names of the failed tests, ten at most and each with the first line of its error, are its last lines, because a failed step shows only the end of its log.
    The child ends with 0 or 1, because the number of failed tests, which Pester gives itself, is 0 for 256 of them on Linux and macOS.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        $Context,

        [Parameter(Mandatory)]
        [string]$Log,

        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [string[]]$Path,

        [AllowEmptyCollection()]
        [string[]]$ExcludePath = @()
    )

    if ($Path.Count -eq 0)
    {
        return New-StepResult -Status PASS -Detail 'no test'
    }

    Install-PinnedModule -Name Pester
    $version = Get-PinnedModuleVersion -Name Pester
    # Pester matches ExcludePath against full paths
    $root = $Context.Root
    $list = { param([string[]]$Folder) "@($(@($Folder | Where-Object { $_ } | ForEach-Object { "'$((Join-Path $root $_).Replace("'", "''"))'" }) -join ', '))" }
    $command = "Import-Module Pester -RequiredVersion $version; `$c = New-PesterConfiguration; `$c.Run.Path = $(& $list $Path); `$c.Run.ExcludePath = $(& $list $ExcludePath); `$c.Run.PassThru = `$true; `$c.Output.Verbosity = 'Normal'; `$r = Invoke-Pester -Configuration `$c; if (`$r.Result -ne 'Passed') { `$r.Failed | Select-Object -First 10 | ForEach-Object { 'Failed: ' + `$_.ExpandedPath + ' - ' + ([string](`$_.ErrorRecord | Select-Object -First 1) -split '\r?\n')[0] }; exit 1 }"
    $code = Invoke-Logged $Log (Get-PowerShellPath) @('-NoProfile', '-Command', $command)
    if ($code -ne 0)
    {
        return New-StepResult -Status FAIL -Detail 'a test failed'
    }

    return New-StepResult -Status PASS -Detail "Pester $version"
}

Export-ModuleMember -Function Get-LocalCheckDocsTestPath, Get-LocalCheckFolderPart, Get-LocalCheckPesterPlan, Get-LocalCheckMissingFolder, Invoke-LocalCheckPester
