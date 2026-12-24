# The rule xml-param-restates: a param or typeparam tag that only repeats the name of its parameter is noise.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ConventionFinding.psm1')

$script:ParamFiller = @('the', 'a', 'an', 'to', 'of', 'for', 'given', 'specified', 'value', 'instance', 'object', 'which', 'that', 'is', 'be', 'this', 'used', 'use')

function Get-WordStem
{
    <#
    .SYNOPSIS
    A lower-case word without its simple plural ending, so that "tokens" and "token" compare equal.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Word
    )

    if ($Word.Length -gt 4 -and $Word.EndsWith('ies', [System.StringComparison]::Ordinal))
    {
        return $Word.Substring(0, $Word.Length - 3) + 'y'
    }
    if ($Word.Length -gt 4 -and $Word -match '(?:s|x|ch|sh)es$')
    {
        return $Word.Substring(0, $Word.Length - 2)
    }
    if ($Word.Length -gt 3 -and $Word.EndsWith('s', [System.StringComparison]::Ordinal) -and -not $Word.EndsWith('ss', [System.StringComparison]::Ordinal))
    {
        return $Word.Substring(0, $Word.Length - 1)
    }

    return $Word
}

function Test-ParamRestatesName
{
    <#
    .SYNOPSIS
    Whether the text of a param or typeparam tag only repeats the words of the parameter name.
    #>
    [OutputType([bool])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Name,

        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Text,

        [switch]$TypeParameter
    )

    $filler = $script:ParamFiller
    if ($TypeParameter)
    {
        $filler = $filler + 'type'
    }

    $nameStem = [System.Collections.Generic.HashSet[string]]::new()
    foreach ($word in [regex]::Matches($Name, '[A-Z]+(?![a-z])|[A-Z]?[a-z]+|[0-9]+'))
    {
        $null = $nameStem.Add((Get-WordStem -Word $word.Value.ToLowerInvariant()))
    }

    foreach ($word in [regex]::Matches($Text.ToLowerInvariant(), '[a-z0-9]+'))
    {
        if ($word.Value -in $filler)
        {
            continue
        }
        if (-not $nameStem.Contains((Get-WordStem -Word $word.Value)))
        {
            return $false
        }
    }

    return $true
}

function Find-XmlParamFinding
{
    <#
    .SYNOPSIS
    The single-line param and typeparam tags that restate their name, in each /// block where every tag of that kind does.
    .DESCRIPTION
    CS1573 and CS1712 warn when a member documents only some of its parameters, so the tags go together or stay together.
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
    $n = 0
    while ($n -lt $Line.Count)
    {
        if ($Line[$n] -notmatch '^\s*///')
        {
            $n++
            continue
        }

        $start = $n
        while ($n -lt $Line.Count -and $Line[$n] -match '^\s*///')
        {
            $n++
        }

        foreach ($tag in 'param', 'typeparam')
        {
            $open = [regex]::new("<$tag(?=[\s/>])")
            $single = [regex]::new("<$tag\s+name=""(?<name>[^""]+)""\s*>(?<text>[^<]*)</$tag>")
            $total = 0
            $restating = [System.Collections.Generic.List[int]]::new()
            for ($k = $start; $k -lt $n; $k++)
            {
                $total += $open.Matches($Line[$k]).Count
                $match = $single.Match($Line[$k])
                if ($match.Success -and (Test-ParamRestatesName -Name $match.Groups['name'].Value -Text $match.Groups['text'].Value -TypeParameter:($tag -eq 'typeparam')))
                {
                    $restating.Add($k)
                }
            }

            if ($total -gt 0 -and $restating.Count -eq $total)
            {
                foreach ($k in $restating)
                {
                    $found.Add((New-ConventionFinding -Line ($k + 1) -Rule 'xml-param-restates' -Message "Every <$tag> of this block only restates its name: remove them all, because a tag that adds nothing is noise (keep one only where it states what the signature cannot)."))
                }
            }
        }
    }

    return $found.ToArray()
}

Export-ModuleMember -Function Find-XmlParamFinding, Test-ParamRestatesName
