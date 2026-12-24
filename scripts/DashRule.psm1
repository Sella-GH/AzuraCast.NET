# The rule dash: no em dash and no en dash, except in the message files of the locales that need them.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ConventionFinding.psm1')

$script:EmDash = [string][char]0x2014
$script:EnDash = [string][char]0x2013
# A language with its region or script, so that a folder such as uk-holidays is no locale
$script:Locale = '(?:ru|uk|zh)(?:[-_](?:[a-z]{2}|[0-9]{3}|Cyrl|Latn|Hans|Hant))*'
$script:MessageExtension = @('.resw', '.resx', '.json', '.po', '.xlf', '.xliff', '.yml', '.yaml', '.properties', '.strings', '.ftl', '.arb')

function Test-DashExempt
{
    <#
    .SYNOPSIS
    True for a message file of a locale that needs the dashes (Russian, Ukrainian, Chinese).
    #>
    [OutputType([bool])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$RelativePath
    )

    if ([System.IO.Path]::GetExtension($RelativePath) -notin $script:MessageExtension)
    {
        return $false
    }

    $segment = $RelativePath.Split('/')
    for ($i = 0; $i -lt ($segment.Count - 1); $i++)
    {
        if ($segment[$i] -match "^$script:Locale$")
        {
            return $true
        }
    }

    return $segment[-1] -match "(?:^|[._])$script:Locale\.[^.]+$"
}

function Find-DashFinding
{
    <#
    .SYNOPSIS
    The lines that hold an em dash (U+2014) or an en dash (U+2013), one finding per line.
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
        $message = if ($Line[$n].Contains($script:EmDash))
        {
            'An em dash (U+2014): use a full stop, a colon, a comma or parentheses instead (a hyphen with a space on each side in a page title).'
        }
        elseif ($Line[$n].Contains($script:EnDash))
        {
            'An en dash (U+2013): write a range with "to", and join parts of a sentence with a full stop, a colon, a comma or parentheses.'
        }
        if ($message)
        {
            $found.Add((New-ConventionFinding -Line ($n + 1) -Rule 'dash' -Message $message))
        }
    }

    return $found.ToArray()
}

Export-ModuleMember -Function Find-DashFinding, Test-DashExempt
