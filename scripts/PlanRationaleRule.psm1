# The rule plan-rationale: a comment gives its reason in the commit message, not as a step of a plan.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ConventionFinding.psm1')
Import-Module (Join-Path $PSScriptRoot 'CommentText.psm1')
Import-Module (Join-Path $PSScriptRoot 'CSharpCodeView.psm1')

$script:PlanPattern = @(
    '\b(?:per|see|as in|according to)\s+(?:the\s+)?(?:plan\s+)?step\s+#?\d+'
    '\(\s*step\s+\d+\s*\)'
    '\bstep\s+\d+\s+of\s+the\s+plan\b'
    '\b(?:per|see|as in|according to)\s+the\s+plan\b'
    '\b(?:kept|left)\s+as[ -]is\s+per\b'
) | ForEach-Object { [regex]::new($_, 'IgnoreCase') }

function Find-PlanRationaleFinding
{
    <#
    .SYNOPSIS
    The comments of a code file that give a plan step or the plan as their reason.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [AllowEmptyString()]
        [string[]]$Line,

        [Parameter(Mandatory)]
        [string]$Extension
    )

    # The text of a C# file is read by the C# lexer, which knows verbatim, raw and interpolated strings
    [string[]]$comments = if ($Extension -eq '.cs') { (Get-CodeView -Text ($Line -join "`n")).Comment -split "`n" } else { Get-CommentText -Line $Line -Extension $Extension }
    $found = [System.Collections.Generic.List[object]]::new()
    for ($n = 0; $n -lt $Line.Count; $n++)
    {
        if ([string]::IsNullOrWhiteSpace($comments[$n]))
        {
            continue
        }
        foreach ($pattern in $script:PlanPattern)
        {
            if ($pattern.IsMatch($comments[$n]))
            {
                $found.Add((New-ConventionFinding -Line ($n + 1) -Rule 'plan-rationale' -Message 'A comment records a plan step: keep the reason in the commit message or the pull request, and comment only what the code cannot say.'))
                break
            }
        }
    }

    return $found.ToArray()
}

Export-ModuleMember -Function Find-PlanRationaleFinding
