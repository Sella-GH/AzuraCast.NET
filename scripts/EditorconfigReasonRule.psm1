# The rule editorconfig-reason: a rule that .editorconfig turns off has a reason in the comment above it, beyond the title of the rule.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ConventionFinding.psm1')

$script:TurnedOff = [regex]::new('^\s*dotnet_(?:diagnostic\.[\w.-]+|analyzer_diagnostic(?:\.[\w.-]+)?)\.severity\s*=\s*none\s*(?:[#;].*)?$', 'IgnoreCase')
# A reason that says the rule is doubled without naming the rule that stays on, such as "This one is doubled"
$script:DoubledWithoutName = [regex]::new('\bdoubled\b(?!\s*\()', 'IgnoreCase')
$script:RuleId = [regex]::new('\b(?:[A-Za-z]*[A-Z]|xUnit)[0-9]{3,}\b')

function Find-EditorconfigReasonFinding
{
    <#
    .SYNOPSIS
    The rules turned off with severity = none that have no reason above them, or a doubled rule that does not name the one that stays on.
    .DESCRIPTION
    The comment block above a rule is its lines that start with ##.
    The first line is the title of the rule, and the lines after it are the reason.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [AllowEmptyString()]
        [string[]]$Line,

        [Parameter(Mandatory)]
        [string]$RelativePath
    )

    $found = [System.Collections.Generic.List[object]]::new()
    if ([System.IO.Path]::GetFileName($RelativePath) -ne '.editorconfig')
    {
        return $found.ToArray()
    }

    for ($n = 0; $n -lt $Line.Count; $n++)
    {
        if (-not $script:TurnedOff.IsMatch($Line[$n]))
        {
            continue
        }

        $reason = [System.Collections.Generic.List[string]]::new()
        for ($i = $n - 1; $i -ge 0 -and $Line[$i].StartsWith('##', [System.StringComparison]::Ordinal); $i--)
        {
            $reason.Insert(0, $Line[$i])
        }

        # The first line of the block is the title, so a block of one line has no reason
        $text = if ($reason.Count -gt 1) { ($reason | Select-Object -Skip 1) -join ' ' } else { '' }
        if ($reason.Count -lt 2)
        {
            $found.Add((New-ConventionFinding -Line ($n + 1) -Rule 'editorconfig-reason' -Message 'A rule that is turned off needs a reason: write a comment line that starts with ## above the setting, below the title of the rule.'))
        }
        elseif ($script:DoubledWithoutName.IsMatch($text) -and -not $script:RuleId.IsMatch($text))
        {
            $found.Add((New-ConventionFinding -Line ($n + 1) -Rule 'editorconfig-reason' -Message 'A doubled rule needs the rule that stays on: write it in brackets, for example (IDE0022).'))
        }
    }

    return $found.ToArray()
}

Export-ModuleMember -Function Find-EditorconfigReasonFinding
