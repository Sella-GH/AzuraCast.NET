# The events that start a workflow, and the check that each automatic one is allowed.
# docs/000-handbook/010-working-rules.md#workflows owns the rule, and the project module of the local check lists the allowed events.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

# Every workflow may start by hand or from another workflow
$script:AlwaysAllowed = @('workflow_dispatch', 'workflow_call')

function Get-WorkflowTrigger
{
    <#
    .SYNOPSIS
    The names of the events in the on: key of a workflow file.
    .DESCRIPTION
    An on: key throws when it has no event or a form that this function does not read, such as a list in brackets that goes on in the next line, because an event could hide in it.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Path
    )

    $lines = @(Get-Content -LiteralPath $Path)
    for ($i = 0; $i -lt $lines.Count; $i++)
    {
        if ($lines[$i] -notmatch '^["'']?on["'']?\s*:\s*(.*)$')
        {
            continue
        }
        $inline = ($Matches[1] -replace '(^|\s)#.*$', '').Trim()
        if ($inline)
        {
            $names = @(($inline -replace '^\[(.*)\]$', '$1') -split ',' | ForEach-Object { $_.Trim().Trim('"', "'") } | Where-Object { $_ })
            if ($names.Count -eq 0 -or @($names | Where-Object { $_ -notmatch '^[A-Za-z_]+$' }).Count -gt 0)
            {
                throw "The events of the on key of $Path could not be read: $inline"
            }
            return $names
        }
        $triggers = @()
        $indent = -1
        for ($j = $i + 1; $j -lt $lines.Count; $j++)
        {
            $line = $lines[$j]
            if ($line -match '^\s*(#.*)?$')
            {
                continue
            }
            if ($line -match '^\S')
            {
                break
            }
            $depth = $line.Length - $line.TrimStart().Length
            if ($indent -lt 0)
            {
                $indent = $depth
            }
            if ($depth -gt $indent)
            {
                continue
            }
            if ($line -notmatch '^\s*(?:-\s*)?["'']?([A-Za-z_]+)["'']?\s*(?::|(?:#.*)?$)')
            {
                throw "The events of the on key of $Path could not be read: $($line.Trim())"
            }
            $triggers += $Matches[1]
        }
        if (-not $triggers)
        {
            throw "No event could be read from the on key of $Path."
        }
        return $triggers
    }
    return @()
}

function Get-WorkflowTriggerProblem
{
    <#
    .SYNOPSIS
    One line for each event that starts a workflow without being allowed, and for each workflow whose events cannot be read.
    .DESCRIPTION
    Allowed is a hashtable from the file name of a workflow to the events that may start it, next to workflow_dispatch and workflow_call.
    #>
    [OutputType([string[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [System.IO.FileInfo[]]$File,

        [Parameter(Mandatory)]
        [System.Collections.IDictionary]$Allowed
    )

    $problems = foreach ($workflow in $File)
    {
        $events = $script:AlwaysAllowed + @($Allowed[$workflow.Name] | Where-Object { $_ })
        try
        {
            $triggers = Get-WorkflowTrigger -Path $workflow.FullName
        }
        catch
        {
            "$($workflow.Name): no event could be read from on:"
            continue
        }
        $triggers | Where-Object { $_ -notin $events } | ForEach-Object { "$($workflow.Name): $_ is not allowed" }
    }

    return [string[]]@($problems)
}

Export-ModuleMember -Function Get-WorkflowTrigger, Get-WorkflowTriggerProblem
