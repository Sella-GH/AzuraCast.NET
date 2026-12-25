# The form that every workflow has: pinned actions, no inherited secrets, and a head with permissions, a concurrency group, a time limit and a checkout without credentials.
# docs/000-handbook/010-working-rules.md#workflows owns the rules, and docs/500-operations/030-local-check.md#the-form-of-a-workflow describes the check and its waiver.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'LocalCheckWorkflowTrigger.psm1')

$script:Uses = [regex]::new(
    '^\s*(?:-\s+)?["'']?uses["'']?\s*:\s*["'']?(?<ref>[^\s"''#]+)["'']?\s*(?:#\s*(?<comment>.*?)\s*)?\z',
    'CultureInvariant')
$script:PinnedAction = [regex]::new('^[A-Za-z0-9._-]+/[A-Za-z0-9._/-]+@[0-9a-f]{40}\z', 'CultureInvariant')
$script:PinnedImage = [regex]::new('^docker://[^@]+@sha256:[0-9a-f]{64}\z', 'CultureInvariant')
# A release, such as v1.2.3 or 2026.12.24.1, or the branch and the day of a commit in a repository without releases
$script:Version = [regex]::new(
    '^(?:v[0-9]+(?:\.[0-9]+)*|[0-9]+(?:\.[0-9]+)+)(?:-[0-9A-Za-z.-]+)?\z|^\S+ on [0-9]{4}-[0-9]{2}-[0-9]{2}\z',
    'CultureInvariant')
$script:Inherit = [regex]::new('^\s*secrets\s*:\s*["'']?inherit["'']?\s*(?:#.*)?\z', 'CultureInvariant')
# What the rules cannot read: the jobs in braces, the steps in brackets, and a uses: that stands in braces or has another form than $script:Uses
$script:Unread = [regex]::new(
    '^(?!\s*#)(?:["'']?jobs["'']?\s*:\s*\{' +
    '|\s*(?:-\s+)?["'']?steps["'']?\s*:\s*\[' +
    '|(?:\s*(?:-\s+)*(?:&\S+\s+)?|(?:(?!\s#).)*?[{\[,]\s*)["'']?uses["'']?\s*:)',
    'CultureInvariant')
$script:BracedValue = [regex]::new('^\s*[^\s:]+\s*:\s*(?:&\S+\s+)?\{', 'CultureInvariant')
$script:NoCredentials = [regex]::new(
    '^\s*(?:(?:-\s+)?["'']?with["'']?\s*:\s*\{(?:[^#}]*,)?\s*)?["'']?persist-credentials["'']?\s*:\s*["'']?false\b',
    'CultureInvariant')
$script:UnreadMessage = 'the check cannot read a step or a job in braces or brackets. Write each key on a line of its own'
$script:Waiver = [regex]::new('#\s*workflow-form:\s*allow-(?<rule>[a-z]+)\s+-\s+\S', 'CultureInvariant')
$script:Key = [regex]::new('^(?<indent>\s*)["'']?(?<name>[A-Za-z0-9_-]+)["'']?\s*:', 'CultureInvariant')

function Get-WorkflowJob
{
    <#
    .SYNOPSIS
    The jobs of a workflow, each with its name, the index of its first line and the names of its keys.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string[]]$Lines
    )

    $inJobs = $false
    $jobIndent = -1
    $keyIndent = -1
    $job = $null
    for ($i = 0; $i -lt $Lines.Count; $i++)
    {
        $match = $script:Key.Match($Lines[$i])
        if (-not $match.Success)
        {
            continue
        }
        $indent = $match.Groups['indent'].Length
        $name = $match.Groups['name'].Value
        if ($indent -eq 0)
        {
            $inJobs = $name -ceq 'jobs'
            continue
        }
        if (-not $inJobs)
        {
            continue
        }
        if ($jobIndent -lt 0)
        {
            $jobIndent = $indent
        }
        if ($indent -eq $jobIndent)
        {
            $job = [pscustomobject]@{
                Name = $name
                Index = $i
                Key = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::Ordinal)
            }
            $keyIndent = -1
            $job
            continue
        }
        if ($keyIndent -lt 0)
        {
            $keyIndent = $indent
        }
        if ($indent -eq $keyIndent)
        {
            $null = $job.Key.Add($name)
        }
    }
}

function Get-WorkflowStepText
{
    <#
    .SYNOPSIS
    The lines of the step that holds the line at an index.
    #>
    [OutputType([string[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string[]]$Lines,

        [Parameter(Mandatory)]
        [int]$Index
    )

    $first = $Index
    while ($first -gt 0 -and $Lines[$first] -notmatch '^\s*-\s')
    {
        $first--
    }
    $dash = $Lines[$first].Length - $Lines[$first].TrimStart().Length
    $last = $Index
    while ($last + 1 -lt $Lines.Count -and
        (-not $Lines[$last + 1].Trim() -or $Lines[$last + 1].Length - $Lines[$last + 1].TrimStart().Length -gt $dash))
    {
        $last++
    }

    return [string[]]$Lines[$first..$last]
}

function Test-CalledWorkflow
{
    <#
    .SYNOPSIS
    Whether other workflows can call a workflow. One whose events cannot be read counts as no such workflow.
    #>
    [OutputType([bool])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Path
    )

    try
    {
        return 'workflow_call' -cin @(Get-WorkflowTrigger -Path $Path)
    }
    catch [System.IO.InvalidDataException]
    {
        # The step Workflow triggers reports the on key, so here the workflow only counts as one that nobody calls
        return $false
    }
}

function Get-PinProblem
{
    <#
    .SYNOPSIS
    What is wrong with a uses: line, or nothing.
    .DESCRIPTION
    A path of the own repository, which starts with ./, has no pin.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Reference,

        [AllowEmptyString()]
        [string]$Comment = '',

        [AllowEmptyString()]
        [string]$Repository = ''
    )

    if ($Reference -cmatch '^\./')
    {
        return
    }
    if ($Reference -cmatch '^docker://')
    {
        if (-not $script:PinnedImage.IsMatch($Reference))
        {
            "$Reference is not pinned to a digest"
        }
        return
    }
    if (-not $script:PinnedAction.IsMatch($Reference))
    {
        "$Reference is not pinned to a commit with 40 characters"
    }
    elseif (-not ($Repository -and $Reference -match "^$([regex]::Escape($Repository))/") -and
        -not $script:Version.IsMatch(($Comment -replace '\s*#\s*workflow-form:.*$', '')))
    {
        "$Reference needs its version in a comment, such as # v1.2.3, or # main on 2026-12-24 for an action without releases"
    }
}

function Get-WorkflowFormProblem
{
    <#
    .SYNOPSIS
    One line for each place where a workflow or an action of the repository has not the required form, as file:line: rule: message.
    .DESCRIPTION
    Every file is checked for its pins and for inherited secrets, and a workflow also for its head.
    A workflow that others can call needs no concurrency group, because the group of its caller holds and a second one could cancel it.
    Repository is the own one as owner/name. A pin on a commit of it needs no version, because its own history explains the commit.
    A comment # workflow-form: allow-<rule> - <reason> waives the rule on its line and the line below, and for concurrency in the whole file.
    #>
    [OutputType([string[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [string[]]$Paths,

        [string]$Repository = ''
    )

    # ReadAllLines does not know the current location of PowerShell
    $Root = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Root)
    $problems = foreach ($file in $Paths)
    {
        $fullPath = [System.IO.Path]::Combine($Root, $file)
        $lines = [System.IO.File]::ReadAllLines($fullPath)
        $findings = [System.Collections.Generic.List[object[]]]::new()
        for ($i = 0; $i -lt $lines.Count; $i++)
        {
            $uses = $script:Uses.Match($lines[$i])
            if ($uses.Success)
            {
                $action = @{
                    Reference = $uses.Groups['ref'].Value
                    Comment = $uses.Groups['comment'].Value
                    Repository = $Repository
                }
                Get-PinProblem @action | ForEach-Object { $findings.Add(@($i, 'pin', $_)) }
                if ($uses.Groups['ref'].Value -match '^actions/checkout@' -and
                    -not @(Get-WorkflowStepText -Lines $lines -Index $i |
                            Where-Object { $script:NoCredentials.IsMatch($_) }))
                {
                    $findings.Add(@($i, 'credentials', 'the checkout keeps the token for the steps after it. Set persist-credentials: false'))
                }
            }
            elseif ($script:Inherit.IsMatch($lines[$i]))
            {
                $findings.Add(@($i, 'secrets', 'secrets: inherit hides which secrets the called workflow gets. Pass each one by its name'))
            }
            elseif ($script:Unread.IsMatch($lines[$i]))
            {
                $findings.Add(@($i, 'form', $script:UnreadMessage))
            }
        }

        if ($file -like '.github/workflows/*')
        {
            $top = @(foreach ($line in $lines)
                {
                    $key = $script:Key.Match($line)
                    if ($key.Success -and $key.Groups['indent'].Length -eq 0) { $key.Groups['name'].Value }
                })
            $jobs = @(Get-WorkflowJob -Lines $lines)
            if ('concurrency' -cnotin $top -and -not (Test-CalledWorkflow -Path $fullPath))
            {
                $findings.Add(@(0, 'concurrency', 'the workflow has no concurrency group, so an outdated run goes on beside the new one'))
            }
            foreach ($job in $jobs)
            {
                if ($script:BracedValue.IsMatch($lines[$job.Index]))
                {
                    if (-not $script:Unread.IsMatch($lines[$job.Index]))
                    {
                        $findings.Add(@($job.Index, 'form', $script:UnreadMessage))
                    }
                    continue
                }
                if ('permissions' -cnotin $top -and -not $job.Key.Contains('permissions'))
                {
                    $findings.Add(@($job.Index, 'permissions', "neither the workflow nor the job $($job.Name) says its permissions, so the token gets those of the repository"))
                }
                # A job that calls a workflow cannot have a time limit
                if ($job.Key.Contains('runs-on') -and -not $job.Key.Contains('timeout-minutes'))
                {
                    $findings.Add(@($job.Index, 'timeout', "the job $($job.Name) has no timeout-minutes, so a stuck run goes on for six hours"))
                }
            }
        }

        foreach ($finding in $findings | Sort-Object -Stable { $_[0] })
        {
            $index, $rule, $message = $finding
            $near = $rule -ceq 'concurrency' ? $lines : $lines[[math]::Max(0, $index - 1)..$index]
            if (@(@(foreach ($line in $near) { $script:Waiver.Matches($line) }) |
                        Where-Object { $_.Groups['rule'].Value -ceq $rule }).Count -eq 0)
            {
                "${file}:$($index + 1): ${rule}: $message"
            }
        }
    }

    return [string[]]@($problems)
}

Export-ModuleMember -Function Get-WorkflowFormProblem
