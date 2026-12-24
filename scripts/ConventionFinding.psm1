# The finding that every convention rule reports: the record that a rule builds and the runner of scripts/ConventionCheck.psm1 completes.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function New-ConventionFinding
{
    <#
    .SYNOPSIS
    A finding of one rule on one line. AlsoLine and the line above it may carry the waiver too.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [int]$Line,

        [Parameter(Mandatory)]
        [string]$Rule,

        [Parameter(Mandatory)]
        [string]$Message,

        [int]$AlsoLine = 0
    )

    return [pscustomobject]@{ Path = ''; Line = $Line; Rule = $Rule; Message = $Message; AlsoLine = $AlsoLine }
}

Export-ModuleMember -Function New-ConventionFinding
