# The finding that every rule of the documentation check reports: a path, a line, a rule and a message.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function New-DocsCheckFinding
{
    <#
    .SYNOPSIS
    A finding of one rule on one line of a document.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Path,

        [Parameter(Mandatory)]
        [int]$Line,

        [Parameter(Mandatory)]
        [string]$Rule,

        [Parameter(Mandatory)]
        [string]$Message
    )

    return [pscustomobject]@{ Path = $Path; Line = $Line; Rule = $Rule; Message = $Message }
}

Export-ModuleMember -Function New-DocsCheckFinding
