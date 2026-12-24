# The rule xml-remarks: a one-line summary, no remarks element.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ConventionFinding.psm1')

function Find-XmlRemarkFinding
{
    <#
    .SYNOPSIS
    The /// lines of a C# file that open a remarks element.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [AllowEmptyString()]
        [string[]]$Line
    )

    $found = [System.Collections.Generic.List[object]]::new()
    for ($n = 0; $n -lt $Line.Count; $n++)
    {
        if ($Line[$n] -match '^\s*///.*<remarks[\s>/]')
        {
            $found.Add((New-ConventionFinding -Line ($n + 1) -Rule 'xml-remarks' -Message 'Write a one-line <summary> instead of <remarks>. A gotcha that the code cannot show belongs in a short inline comment or in the summary.'))
        }
    }

    return $found.ToArray()
}

Export-ModuleMember -Function Find-XmlRemarkFinding
