# The rule sentence-case: the labels of English interface text are in sentence case.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ConventionFinding.psm1')
Import-Module (Join-Path $PSScriptRoot 'ConventionRepository.psm1')

$script:LabelNameSuffix = [regex]::new('\.(?:Content|Header|Title|Label|OnContent|OffContent)$')
$script:Message = '{0} is a label and needs sentence case: "{1}". A name keeps its capitals when conventions.names in scripts/checks.json lists it.'

function Get-KeptPosition
{
    <#
    .SYNOPSIS
    The positions of a text that belong to one of the names, which keep their capitals.
    #>
    [OutputType([int[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Text,

        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [string[]]$KeptName
    )

    $kept = [System.Collections.Generic.List[int]]::new()
    foreach ($entry in $KeptName)
    {
        foreach ($match in [regex]::Matches($Text, "(?<![\p{L}\p{N}])$([regex]::Escape($entry))(?![\p{L}\p{N}])"))
        {
            $kept.AddRange([int[]]@($match.Index..($match.Index + $match.Length - 1)))
        }
    }

    return $kept.ToArray()
}

function Get-SentenceCaseForm
{
    <#
    .SYNOPSIS
    The sentence case form of a label, or $null when the label has it already.
    .DESCRIPTION
    A word with a capital, a digit or a symbol behind its first letter is an abbreviation or an identifier and stays as it is.
    So does a word of KeptName, and the first word after a colon, an opening bracket or an opening quotation mark, where both forms are right.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Text,

        [AllowEmptyCollection()]
        [string[]]$KeptName = @()
    )

    $label = $Text.Trim()
    $kept = @(Get-KeptPosition -Text $label -KeptName $KeptName)
    $characters = $label.ToCharArray()
    $changed = $false
    # What the next word may be: the start of a sentence needs a capital, and a word that is free may have one
    $starts = $true
    $free = $false
    foreach ($token in [regex]::Matches($label, '\S+'))
    {
        $word = [regex]::Match($token.Value, '[\p{L}\p{N}{].*?(?=[^\p{L}\p{N}}]*\z)')
        if ($word.Success -and $word.Value -notmatch '[./@_\\{}\d]')
        {
            $free = $free -or $token.Value -match '^["''(\[\u201C\u2018]'
            foreach ($part in [regex]::Matches($word.Value, '[^-]+'))
            {
                $at = $token.Index + $word.Index + $part.Index
                $first = $characters[$at]
                $mixed = $part.Length -gt 1 -and $part.Value.Substring(1) -cmatch '\p{Lu}'
                # One letter is the word I or the name of a thing, such as a drive
                $single = $part.Value -match '^\p{L}(?:[''\u2019]|\z)'
                if ($mixed -or $at -in $kept)
                {
                    $starts = $false
                    $free = $false
                    continue
                }

                if ($starts -and [char]::IsLower($first))
                {
                    $characters[$at] = [char]::ToUpperInvariant($first)
                    $changed = $true
                }
                elseif (-not $starts -and -not $free -and -not $single -and [char]::IsUpper($first))
                {
                    $characters[$at] = [char]::ToLowerInvariant($first)
                    $changed = $true
                }
                $starts = $false
                $free = $false
            }
        }
        elseif ($word.Success)
        {
            $starts = $false
            $free = $false
        }

        $starts = $starts -or $token.Value -match '[.!?]["'')\]\u201D\u2019]*\z'
        $free = $free -or $token.Value -match '(?::|^\|)\z'
    }

    if ($changed)
    {
        return -join $characters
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
    [OutputType([string[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [string]$RelativePath,

        [switch]$Staged
    )

    $source = $null
    $folder = [regex]::Match($RelativePath, '^(?<prefix>(?:.*/)?)(?<locale>en(?:[-_]us)?)/(?<file>[^/]+\.resw)\z', 'IgnoreCase')
    $suffix = [regex]::Match($RelativePath, '^(?<stem>.+)\.(?<locale>en(?:[-_]us)?)\.resw\z', 'IgnoreCase')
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
        return $names.ToArray()
    }

    # The folder may be spelt en-GB on a case-sensitive file system. With -Staged the source comes from the index, like the file it serves
    $read = $null
    foreach ($candidate in @($source, ($source -creplace 'en-gb', 'en-GB')))
    {
        $read = Read-ConventionLine -Root $Root -RelativePath $candidate -Staged:$Staged
        if ($null -ne $read)
        {
            break
        }
    }
    if ($null -eq $read)
    {
        return $names.ToArray()
    }

    $name = ''
    foreach ($text in $read.Line)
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

    return $names.ToArray()
}

function Find-SentenceCaseFinding
{
    <#
    .SYNOPSIS
    The labels of an English .resw file or a .xaml file that are not in sentence case.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Path, which is empty, Line, Rule, Message and AlsoLine, the line of the <data> in a .resw file and 0 in a .xaml file.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [AllowEmptyString()]
        [string[]]$Lines,

        [Parameter(Mandatory)]
        [string]$Extension,

        [string[]]$VerbatimName = @(),

        [AllowEmptyCollection()]
        [string[]]$KeptName = @()
    )

    $found = [System.Collections.Generic.List[object]]::new()
    if ($Extension -eq '.resw')
    {
        $name = ''
        $dataLine = 0
        # A finding waits for the end of its <data>, because a <comment>no-translate</comment> after the value keeps it verbatim (a name, a unit)
        $pending = $null
        $verbatim = $false
        for ($n = 0; $n -lt $Lines.Count; $n++)
        {
            $data = [regex]::Match($Lines[$n], '<data\s+name="(?<name>[^"]+)"')
            if ($data.Success)
            {
                $name = [System.Net.WebUtility]::HtmlDecode($data.Groups['name'].Value)
                $dataLine = $n + 1
                $pending = $null
                $verbatim = $false
            }

            $value = [regex]::Match($Lines[$n], '<value>(?<value>.*)</value>')
            if ($value.Success -and $name -and $script:LabelNameSuffix.IsMatch($name))
            {
                $text = [System.Net.WebUtility]::HtmlDecode($value.Groups['value'].Value)
                $expected = Get-SentenceCaseForm -Text $text -KeptName $KeptName
                if ($expected)
                {
                    $caseFinding = @{
                        LineNumber = $n + 1
                        AlsoLine = $dataLine
                        Rule = 'sentence-case'
                        Message = $script:Message -f $name, $expected
                    }
                    $pending = New-ConventionFinding @caseFinding
                }
            }

            if ($Lines[$n] -match '<comment>\s*no-translate\s*</comment>')
            {
                $verbatim = $true
            }

            if ($Lines[$n] -match '</data>')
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

    for ($n = 0; $n -lt $Lines.Count; $n++)
    {
        if ($Lines[$n] -match '^\s*<!--')
        {
            continue
        }
        foreach ($attribute in [regex]::Matches($Lines[$n], '(?<![\w.:-])(?<name>Content|Header|Title|Label)\s*=\s*"(?<value>[^"{]*)"'))
        {
            $text = [System.Net.WebUtility]::HtmlDecode($attribute.Groups['value'].Value)
            $expected = Get-SentenceCaseForm -Text $text -KeptName $KeptName
            if ($expected)
            {
                $message = $script:Message -f $attribute.Groups['name'].Value, $expected
                $found.Add((New-ConventionFinding -LineNumber ($n + 1) -Rule 'sentence-case' -Message $message))
            }
        }
    }

    return $found.ToArray()
}

Export-ModuleMember -Function Find-SentenceCaseFinding, Get-SourceVerbatimName, Get-SentenceCaseForm
