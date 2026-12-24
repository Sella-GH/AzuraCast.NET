# The rule title-case: the labels of English interface text are in Title Case.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ConventionFinding.psm1')
Import-Module (Join-Path $PSScriptRoot 'ConventionRepository.psm1')

$script:TitleSmallWord = @('a', 'an', 'the', 'and', 'or', 'to', 'for', 'in', 'on', 'of', 'with')
$script:TitleNameSuffix = [regex]::new('\.(?:Content|Header|Title|Label|OnContent|OffContent)$')

function Get-TitleCaseForm
{
    <#
    .SYNOPSIS
    The Title Case form of a short label, or $null when the label is a sentence or already in Title Case.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Value
    )

    $text = $Value.Trim()
    if (-not $text -or $text -match '[.!]$' -or $text -match '[.!?]\s+\S')
    {
        return $null
    }

    $token = @($text.Split(' ', [System.StringSplitOptions]::RemoveEmptyEntries))
    $changed = $false
    $parenthesis = $false
    for ($i = 0; $i -lt $token.Count; $i++)
    {
        $word = $token[$i]
        if ($word.StartsWith('(', [System.StringComparison]::Ordinal))
        {
            $parenthesis = $true
        }
        if ($parenthesis)
        {
            $parenthesis = -not $word.EndsWith(')', [System.StringComparison]::Ordinal)
            continue
        }

        $hyphen = $word.IndexOf('-')
        if ($hyphen -gt 0)
        {
            $word = $word.Substring(0, $hyphen)
        }

        $core = $word -replace '[^\p{L}\p{N}]+$', ''
        if (-not [char]::IsLetter($word[0]) -or -not [char]::IsLower($word[0]) -or $core -match '[./@_\\]' -or $core.Substring(1) -cmatch '\p{Lu}')
        {
            continue
        }

        $inside = $i -gt 0 -and $i -lt ($token.Count - 1)
        if ($inside -and $core.ToLowerInvariant() -in $script:TitleSmallWord)
        {
            continue
        }

        $token[$i] = $token[$i].Substring(0, 1).ToUpperInvariant() + $token[$i].Substring(1)
        $changed = $true
    }

    if ($changed)
    {
        return ($token -join ' ')
    }

    return $null
}

function Get-SourceVerbatimName
{
    <#
    .SYNOPSIS
    The names that the en-gb source of another English .resw file marks no-translate, and none for any other file.
    .DESCRIPTION
    Only the en-gb source carries the marker, and such a value is the same in every locale.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [string]$RelativePath,

        [switch]$Staged
    )

    $source = $null
    $folder = [regex]::Match($RelativePath, '^(?<prefix>(?:.*/)?)(?<locale>en(?:[-_]us)?)/(?<file>[^/]+\.resw)$', 'IgnoreCase')
    $suffix = [regex]::Match($RelativePath, '^(?<stem>.+)\.(?<locale>en(?:[-_]us)?)\.resw$', 'IgnoreCase')
    if ($folder.Success)
    {
        $source = "$($folder.Groups['prefix'].Value)en-gb/$($folder.Groups['file'].Value)"
    }
    elseif ($suffix.Success)
    {
        $source = "$($suffix.Groups['stem'].Value).en-gb.resw"
    }

    $names = [System.Collections.Generic.List[string]]::new()
    if (-not $source)
    {
        return , $names.ToArray()
    }

    # The folder may be spelt en-GB on a case-sensitive file system. With -Staged the source comes from the index, like the file it serves
    $lines = $null
    foreach ($candidate in @($source, ($source -creplace 'en-gb', 'en-GB')))
    {
        $lines = Read-ConventionLine -Root $Root -RelativePath $candidate -Staged:$Staged
        if ($null -ne $lines)
        {
            break
        }
    }
    if ($null -eq $lines)
    {
        return , $names.ToArray()
    }

    $name = ''
    foreach ($text in $lines)
    {
        $data = [regex]::Match($text, '<data\s+name="(?<name>[^"]+)"')
        if ($data.Success)
        {
            $name = [System.Net.WebUtility]::HtmlDecode($data.Groups['name'].Value)
        }
        if ($name -and $text -match '<comment>\s*no-translate\s*</comment>')
        {
            $names.Add($name)
        }
    }

    return , $names.ToArray()
}

function Find-TitleCaseFinding
{
    <#
    .SYNOPSIS
    The labels of an English .resw file or a .xaml file that are not in Title Case.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [AllowEmptyString()]
        [string[]]$Line,

        [Parameter(Mandatory)]
        [string]$Extension,

        [string[]]$VerbatimName = @()
    )

    $found = [System.Collections.Generic.List[object]]::new()
    if ($Extension -eq '.resw')
    {
        $name = ''
        $dataLine = 0
        # A finding waits for the end of its <data>, because a <comment>no-translate</comment> after the value keeps it verbatim (a name, a unit)
        $pending = $null
        $verbatim = $false
        for ($n = 0; $n -lt $Line.Count; $n++)
        {
            $data = [regex]::Match($Line[$n], '<data\s+name="(?<name>[^"]+)"')
            if ($data.Success)
            {
                $name = [System.Net.WebUtility]::HtmlDecode($data.Groups['name'].Value)
                $dataLine = $n + 1
                $pending = $null
                $verbatim = $false
            }

            $value = [regex]::Match($Line[$n], '<value>(?<value>.*)</value>')
            if ($value.Success -and $name -and $script:TitleNameSuffix.IsMatch($name))
            {
                $expected = Get-TitleCaseForm -Value ([System.Net.WebUtility]::HtmlDecode($value.Groups['value'].Value))
                if ($expected)
                {
                    $pending = New-ConventionFinding -Line ($n + 1) -AlsoLine $dataLine -Rule 'title-case' -Message "$name is a label and needs Title Case: ""$expected"" (a sentence ends with a full stop or an exclamation mark)."
                }
            }

            if ($Line[$n] -match '<comment>\s*no-translate\s*</comment>')
            {
                $verbatim = $true
            }

            if ($Line[$n] -match '</data>')
            {
                if ($pending -and -not $verbatim -and $VerbatimName -notcontains $name)
                {
                    $found.Add($pending)
                }
                $pending = $null
                $name = ''
            }
        }

        if ($pending -and -not $verbatim -and $VerbatimName -notcontains $name)
        {
            $found.Add($pending)
        }

        return $found.ToArray()
    }

    for ($n = 0; $n -lt $Line.Count; $n++)
    {
        if ($Line[$n] -match '^\s*<!--')
        {
            continue
        }
        foreach ($attribute in [regex]::Matches($Line[$n], '(?<![\w.:-])(?<name>Content|Header|Title|Label)\s*=\s*"(?<value>[^"{]*)"'))
        {
            $expected = Get-TitleCaseForm -Value ([System.Net.WebUtility]::HtmlDecode($attribute.Groups['value'].Value))
            if ($expected)
            {
                $found.Add((New-ConventionFinding -Line ($n + 1) -Rule 'title-case' -Message "$($attribute.Groups['name'].Value) is a label and needs Title Case: ""$expected"" (a sentence ends with a full stop or an exclamation mark)."))
            }
        }
    }

    return $found.ToArray()
}

Export-ModuleMember -Function Find-TitleCaseFinding, Get-SourceVerbatimName, Get-TitleCaseForm
