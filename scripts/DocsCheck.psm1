# The logic of scripts/Test-Documentation.ps1: the run of every rule over the Markdown files of a repository, the sorted report and the two rewrites.
# docs/000-handbook/030-documentation.md owns the rules and docs/500-operations/010-text-checks.md describes them.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'CheckConfiguration.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckEntryPoint.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckFiles.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckFrontMatter.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckIndex.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckLinks.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckMarkdown.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckNumbering.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckProse.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckSentenceRule.psm1')

function Get-DocsCheckOrderedFinding
{
    <#
    .SYNOPSIS
    The findings ordered by path, line, rule and message, compared by UTF-16 code unit.
    #>
    [OutputType([pscustomobject[]])]
    [CmdletBinding()]
    param(
        [AllowEmptyCollection()]
        [pscustomobject[]]$Findings = @()
    )

    $sorted = [pscustomobject[]]$Findings.Clone()
    $compare = [System.Comparison[pscustomobject]] {
        param($first, $second)
        $result = [string]::CompareOrdinal($first.Path, $second.Path)
        if ($result -eq 0)
        {
            $result = $first.Line.CompareTo($second.Line)
        }
        if ($result -eq 0)
        {
            $result = [string]::CompareOrdinal($first.Rule, $second.Rule)
        }
        if ($result -eq 0)
        {
            $result = [string]::CompareOrdinal($first.Message, $second.Message)
        }
        $result
    }
    [array]::Sort($sorted, [System.Collections.Generic.Comparer[pscustomobject]]::Create($compare))

    return $sorted
}

function Format-DocsCheckReport
{
    <#
    .SYNOPSIS
    The lines of the report: a line path:line: [rule] message for each finding, sorted, then the total, or the OK line when there is no finding.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [AllowEmptyCollection()]
        [pscustomobject[]]$Findings = @(),

        [Parameter(Mandatory)]
        [int]$FileCount
    )

    if ($Findings.Count -eq 0)
    {
        return "docs-check: OK, $FileCount files checked"
    }

    $lines = [System.Collections.Generic.List[string]]::new()
    foreach ($item in Get-DocsCheckOrderedFinding -Findings $Findings)
    {
        $lines.Add("$($item.Path):$($item.Line): [$($item.Rule)] $($item.Message)")
    }
    $lines.Add("docs-check: $($Findings.Count) finding(s)")

    return $lines.ToArray()
}

function Get-DocsCheckDocument
{
    <#
    .SYNOPSIS
    The parsed documents that the rules check, in ordinal order of the path.
    #>
    [OutputType([pscustomobject[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root,

        [AllowEmptyCollection()]
        [string[]]$Exclude = @()
    )

    foreach ($path in Get-DocsCheckDocumentFile -Root $Root -Exclude $Exclude)
    {
        $file = Read-DocsCheckFile -Root $Root -RelativePath $path
        ConvertTo-DocsCheckDocument -Path $path -Text $file.Text -ByteCount $file.ByteCount
    }
}

function Get-DocsCheckResult
{
    <#
    .SYNOPSIS
    Runs every rule over the Markdown files of a repository.
    .DESCRIPTION
    Today is the date as yyyy-MM-dd that last_reviewed must not exceed.
    When omitted it is the date of the clock that is furthest ahead of UTC, because the check can run in UTC while the author wrote the local date.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Findings, sorted, each with Path, Line, Rule and Message, and FileCount.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root,

        [string]$Today = [System.TimeProvider]::System.GetUtcNow().UtcDateTime.AddHours(14).ToString(
            'yyyy-MM-dd', [cultureinfo]::InvariantCulture)
    )

    # The rules read files through .NET, which does not know the location of PowerShell
    $full = Resolve-DocsCheckRoot -Path $Root
    $configuration = (Get-CheckConfiguration -Root $full).Documentation
    $all = [pscustomobject[]]@(Get-DocsCheckDocument -Root $full -Exclude $configuration.Exclude)

    $findings = [System.Collections.Generic.List[object]]::new()
    $findings.AddRange([object[]]@(Get-DocsCheckLinkFinding -Documents $all -Root $full))
    $findings.AddRange([object[]]@(Get-DocsCheckFrontMatterFinding -Documents $all -Root $full -Today $Today))
    $findings.AddRange([object[]]@(Get-DocsCheckNumberingFinding -Documents $all -Unnumbered $configuration.Unnumbered))
    $findings.AddRange([object[]]@(Get-DocsCheckProseFinding -Documents $all))
    $findings.AddRange([object[]]@(Get-DocsCheckSentenceFinding -Documents $all))
    $findings.AddRange([object[]]@(Get-DocsCheckEntryPointFinding -Documents $all))
    $findings.AddRange([object[]]@(Get-DocsCheckIndexFinding -Documents $all -Root $full))

    return [pscustomobject]@{
        Findings = @(Get-DocsCheckOrderedFinding -Findings $findings.ToArray())
        FileCount = $all.Length
    }
}

function Resolve-DocsCheckRoot
{
    <#
    .SYNOPSIS
    The absolute path of a root argument, a relative one resolved against the location of PowerShell and not the directory of the process.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Path
    )

    $full = [System.IO.Path]::GetFullPath($ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Path))

    return [System.IO.Path]::TrimEndingDirectorySeparator($full)
}

function Invoke-DocsCheck
{
    <#
    .SYNOPSIS
    Runs the documentation check, or the rewrites that the switches ask for, and returns the result without printing anything.
    .DESCRIPTION
    FixSentences rewrites the sentences first and WriteIndex then writes the index, and neither runs the rules.
    The exit code is 0 for no findings or a finished rewrite, 1 for findings and 2 for a root that is no directory.
    A rewrite that cannot be done and a configuration that cannot be read throw.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with ExitCode, Output and Error, the last two as arrays of lines.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [string]$Root = '.',

        [switch]$WriteIndex,

        [switch]$FixSentences
    )

    $full = Resolve-DocsCheckRoot -Path $Root
    if (-not [System.IO.Directory]::Exists($full))
    {
        return [pscustomobject]@{ ExitCode = 2; Output = @(); Error = @("docs-check: root `"$full`" is not a directory") }
    }

    if ($WriteIndex -or $FixSentences)
    {
        $exclude = (Get-CheckConfiguration -Root $full).Documentation.Exclude
        $output = [System.Collections.Generic.List[string]]::new()
        if ($FixSentences)
        {
            $paths = [string[]]@(Get-DocsCheckDocumentFile -Root $full -Exclude $exclude)
            $done = Repair-DocsCheckSentence -Root $full -Paths $paths
            $output.Add("docs-check: $($done.Lines) line(s) rewritten in $($done.Files) file(s)")
        }
        if ($WriteIndex)
        {
            $documents = [pscustomobject[]]@(Get-DocsCheckDocument -Root $full -Exclude $exclude)
            $written = Write-DocsCheckIndex -Root $full -Documents $documents
            $output.Add("docs-check: docs/README.md $(if ($written) { 'written' } else { 'already current' })")
        }

        return [pscustomobject]@{ ExitCode = 0; Output = $output.ToArray(); Error = @() }
    }

    $result = Get-DocsCheckResult -Root $full
    $findingCount = @($result.Findings).Count

    return [pscustomobject]@{
        ExitCode = $(if ($findingCount -eq 0) { 0 } else { 1 })
        Output = @(Format-DocsCheckReport -Findings $result.Findings -FileCount $result.FileCount)
        Error = @()
    }
}

Export-ModuleMember -Function Get-DocsCheckResult, Invoke-DocsCheck
