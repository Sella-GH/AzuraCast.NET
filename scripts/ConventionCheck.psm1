# The logic of scripts/Test-Conventions.ps1: the configuration of the rules, the waivers, the rules per file and the run over the files that ConventionTarget.psm1 selects.
# The rules are those of the handbook that the compiler and the other checks cannot see.
# docs/500-operations/010-text-checks.md#the-conventions-check describes the rules, the waiver and the parameters.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ConventionFinding.psm1')
Import-Module (Join-Path $PSScriptRoot 'ConventionRepository.psm1')
Import-Module (Join-Path $PSScriptRoot 'ConventionTarget.psm1')
Import-Module (Join-Path $PSScriptRoot 'CommentText.psm1')
Import-Module (Join-Path $PSScriptRoot 'GitBase.psm1')
Import-Module (Join-Path $PSScriptRoot 'PlanRationaleRule.psm1')
Import-Module (Join-Path $PSScriptRoot 'UserTextSemicolonRule.psm1')
Import-Module (Join-Path $PSScriptRoot 'CommentSemicolonRule.psm1')
Import-Module (Join-Path $PSScriptRoot 'EditorconfigReasonRule.psm1')
Import-Module (Join-Path $PSScriptRoot 'DashRule.psm1')
Import-Module (Join-Path $PSScriptRoot 'XmlRemarksRule.psm1')
Import-Module (Join-Path $PSScriptRoot 'XmlParamRestatesRule.psm1')
Import-Module (Join-Path $PSScriptRoot 'TitleCaseRule.psm1')
Import-Module (Join-Path $PSScriptRoot 'LinkFirstMentionRule.psm1')
Import-Module (Join-Path $PSScriptRoot 'CheckConfiguration.psm1')
Import-Module (Join-Path $PSScriptRoot 'PathGlob.psm1')

$script:DefaultRule = @('plan-rationale', 'user-text-semicolon', 'comment-semicolon', 'editorconfig-reason', 'dash')
$script:OptionalRule = @('xml-remarks', 'xml-param-restates', 'title-case', 'link-first-mention')
$script:RuleId = $script:DefaultRule + $script:OptionalRule
$script:EnglishResw = [regex]::new('(?:(?:^|/)en(?:[-_](?:gb|us))?/[^/]+|\.en(?:[-_](?:gb|us))?)\.resw$', 'IgnoreCase')

function Read-ConventionSetting
{
    <#
    .SYNOPSIS
    The settings of the conventions check from scripts/checks.json of the checkout: the optional rules that are on, the exempt paths of each rule and of * and the analyser sources.
    .DESCRIPTION
    Rules holds the names, Exempt the matchers by rule and Diagnostics one matcher.
    An unknown rule in conventions.rules or conventions.exempt ends the run as a usage error.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root
    )

    $conventions = (Get-CheckConfiguration -Root $Root).Conventions
    foreach ($rule in $conventions.Rules)
    {
        if ($rule -cnotin $script:OptionalRule)
        {
            Stop-ConventionRun -Message "scripts/checks.json names the unknown optional rule $rule in conventions.rules: the optional rules are $($script:OptionalRule -join ', ')."
        }
    }

    $exempt = [System.Collections.Generic.Dictionary[string, regex[]]]::new([System.StringComparer]::Ordinal)
    foreach ($rule in $conventions.Exempt.Keys)
    {
        if ($rule -cne '*' -and $rule -cne 'waiver-reason' -and $rule -cnotin $script:RuleId)
        {
            Stop-ConventionRun -Message "scripts/checks.json names the unknown rule $rule in conventions.exempt: the rules are $($script:RuleId -join ', '), waiver-reason, or * for every rule."
        }
        $exempt[$rule] = New-PathGlobMatcher -Glob $conventions.Exempt[$rule] -DotSegment
    }

    return [pscustomobject]@{
        Rules = $conventions.Rules
        Exempt = $exempt
        Diagnostics = New-PathGlobMatcher -Glob $conventions.Diagnostics -DotSegment
    }
}

function Test-ConventionExempt
{
    <#
    .SYNOPSIS
    True for a path that is exempt from the rule, or from every rule.
    #>
    [OutputType([bool])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Setting,

        [Parameter(Mandatory)]
        [string]$RelativePath,

        [string]$Rule = '*'
    )

    foreach ($key in @('*', $Rule))
    {
        if ($Setting.Exempt.ContainsKey($key) -and (Test-PathGlob -Matcher $Setting.Exempt[$key] -Path $RelativePath))
        {
            return $true
        }
    }

    return $false
}

function Get-ConventionWaiver
{
    <#
    .SYNOPSIS
    The waiver comments of a file: line number, rule id and whether a reason follows.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [AllowEmptyString()]
        [string[]]$Line
    )

    $waiver = [System.Collections.Generic.List[object]]::new()
    for ($n = 0; $n -lt $Line.Count; $n++)
    {
        $match = [regex]::Match($Line[$n], 'conventions-check:\s*allow\s+(?<rule>[a-z][a-z-]*)(?<rest>.*)$', 'IgnoreCase')
        if (-not $match.Success)
        {
            continue
        }

        $rest = ($match.Groups['rest'].Value -replace '(?:-->|\*/|#>)\s*$', '').Trim()
        $waiver.Add([pscustomobject]@{ Line = $n + 1; Rule = $match.Groups['rule'].Value.ToLowerInvariant(); HasReason = $rest -match '^-\s+\S' })
    }

    return $waiver.ToArray()
}

function Find-ConventionFinding
{
    <#
    .SYNOPSIS
    The findings of one file on its changed lines, after the waivers.
    .DESCRIPTION
    Changed is the set of changed line numbers, or $null when every line counts.
    Setting is the result of Read-ConventionSetting, and RepositoryPath the set of Get-RepositoryPathSet for the rule link-first-mention.
    The rules read the whole file for their context and the result is cut to the changed lines.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [string]$RelativePath,

        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [AllowEmptyString()]
        [string[]]$Line,

        [Parameter(Mandatory)]
        [pscustomobject]$Setting,

        [AllowNull()]
        $Changed = $null,

        [AllowNull()]
        $RepositoryPath = $null,

        [switch]$Staged
    )

    $extension = [System.IO.Path]::GetExtension($RelativePath).ToLowerInvariant()
    $raw = [System.Collections.Generic.List[object]]::new()
    $commentExtension = Get-CommentExtension -RelativePath $RelativePath
    if ($commentExtension)
    {
        $raw.AddRange(@(Find-PlanRationaleFinding -Line $Line -Extension $commentExtension))
    }
    $raw.AddRange(@(Find-UserTextSemicolonFinding -Line $Line -RelativePath $RelativePath -Diagnostics $Setting.Diagnostics))
    $raw.AddRange(@(Find-CommentSemicolonFinding -Line $Line -RelativePath $RelativePath))
    $raw.AddRange(@(Find-EditorconfigReasonFinding -Line $Line -RelativePath $RelativePath))
    # The documentation check covers the dashes of Markdown
    if ($extension -ne '.md' -and -not (Test-DashExempt -RelativePath $RelativePath))
    {
        $raw.AddRange(@(Find-DashFinding -Line $Line))
    }
    if ($extension -eq '.cs' -and 'xml-remarks' -cin $Setting.Rules)
    {
        $raw.AddRange(@(Find-XmlRemarkFinding -Line $Line))
    }
    if ($extension -eq '.cs' -and 'xml-param-restates' -cin $Setting.Rules)
    {
        $raw.AddRange(@(Find-XmlParamFinding -Line $Line))
    }
    if ('title-case' -cin $Setting.Rules -and (($extension -eq '.resw' -and $script:EnglishResw.IsMatch($RelativePath)) -or $extension -eq '.xaml'))
    {
        $raw.AddRange(@(Find-TitleCaseFinding -Line $Line -Extension $extension -VerbatimName (Get-SourceVerbatimName -Root $Root -RelativePath $RelativePath -Staged:$Staged)))
    }
    if ('link-first-mention' -cin $Setting.Rules -and $extension -eq '.md' -and [System.IO.Path]::GetFileName($RelativePath) -ne 'CHANGELOG.md')
    {
        $raw.AddRange(@(Find-LinkFirstMentionFinding -Line $Line -Root $Root -RelativePath $RelativePath -RepositoryPath $RepositoryPath))
    }

    $waiver = @(Get-ConventionWaiver -Line $Line)
    $result = [System.Collections.Generic.List[object]]::new()
    foreach ($finding in $raw)
    {
        if (($null -ne $Changed -and -not $Changed.Contains($finding.Line)) -or (Test-ConventionExempt -Setting $Setting -RelativePath $RelativePath -Rule $finding.Rule))
        {
            continue
        }

        $waived = $false
        foreach ($entry in $waiver)
        {
            $near = $entry.Line -in $finding.Line, ($finding.Line - 1)
            if (-not $near -and $finding.AlsoLine -gt 0)
            {
                $near = $entry.Line -in $finding.AlsoLine, ($finding.AlsoLine - 1)
            }
            if ($entry.Rule -eq $finding.Rule -and $entry.HasReason -and $near)
            {
                $waived = $true
            }
        }

        if (-not $waived)
        {
            $finding.Path = $RelativePath
            $result.Add($finding)
        }
    }

    foreach ($entry in $waiver)
    {
        if (($null -ne $Changed -and -not $Changed.Contains($entry.Line)) -or (Test-ConventionExempt -Setting $Setting -RelativePath $RelativePath -Rule 'waiver-reason'))
        {
            continue
        }

        $known = $entry.Rule -in $script:RuleId
        if (-not $known -or -not $entry.HasReason)
        {
            $message = if ($known) { "The waiver of $($entry.Rule) needs a reason: write 'conventions-check: allow $($entry.Rule) - <reason>'." } else { "The waiver names the unknown rule $($entry.Rule): the rules are $($script:RuleId -join ', ')." }
            $finding = New-ConventionFinding -Line $entry.Line -Rule 'waiver-reason' -Message $message
            $finding.Path = $RelativePath
            $result.Add($finding)
        }
    }

    return @($result | Sort-Object { $_.Line }, { $_.Rule })
}

function Invoke-ConventionCheck
{
    <#
    .SYNOPSIS
    Checks the changed lines (or every line with -All) of a checkout and returns the findings and the number of files read.
    .DESCRIPTION
    Without Base the lines count that differ from origin/main, or from the local main in a repository without a remote.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [string]$Path = (Get-Location).Path,

        [string]$Base = '',

        [switch]$Staged,

        [string[]]$File = @(),

        [switch]$All
    )

    $root = Resolve-ConventionRoot -Path $Path
    if (-not $Base)
    {
        $Base = (Resolve-GitBase -Path $root -Base 'main').Ref
    }
    $setting = Read-ConventionSetting -Root $root
    $repositoryPath = if ('link-first-mention' -cin $setting.Rules) { Get-RepositoryPathSet -Root $root } else { $null }
    $targets = Get-ConventionTarget -Root $root -Base $Base -Staged:$Staged -All:$All -File $File
    $findings = [System.Collections.Generic.List[object]]::new()
    $checked = 0
    foreach ($target in $targets)
    {
        if (Test-ConventionExempt -Setting $setting -RelativePath $target.Path)
        {
            continue
        }

        $line = Read-ConventionLine -Root $root -RelativePath $target.Path -Staged:$Staged
        if ($null -eq $line)
        {
            continue
        }

        $checked++
        $findings.AddRange(@(Find-ConventionFinding -Root $root -RelativePath $target.Path -Line $line -Setting $setting -Changed $target.Changed -RepositoryPath $repositoryPath -Staged:$Staged))
    }

    $compare = {
        param($first, $second)
        $order = [string]::CompareOrdinal($first.Path, $second.Path)
        if ($order -eq 0)
        {
            $order = $first.Line.CompareTo($second.Line)
        }
        if ($order -eq 0)
        {
            $order = [string]::CompareOrdinal($first.Rule, $second.Rule)
        }

        return $order
    }
    $findings.Sort([System.Comparison[object]]$compare)

    return [pscustomobject]@{ Findings = $findings.ToArray(); FileCount = $checked }
}

function Format-ConventionFinding
{
    <#
    .SYNOPSIS
    A finding as "path:line: rule: message".
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        $Finding
    )

    return "$($Finding.Path):$($Finding.Line): $($Finding.Rule): $($Finding.Message)"
}

Export-ModuleMember -Function Invoke-ConventionCheck, Format-ConventionFinding
