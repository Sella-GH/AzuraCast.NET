# The rule link-first-mention: the first mention of a file or folder of the repository in Markdown is a link.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ConventionFinding.psm1')
Import-Module (Join-Path $PSScriptRoot 'MarkdownProse.psm1')

function Resolve-MentionPath
{
    <#
    .SYNOPSIS
    The full path of the file or folder that an inline code span names, or $null when the span is no path of this repository (a path that git ignores is none).
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Code,

        [Parameter(Mandatory)]
        [string]$DocumentDirectory,

        [Parameter(Mandatory)]
        [string]$Root,

        [AllowNull()]
        $RepositoryPath = $null
    )

    $span = $Code.Trim()
    if (-not $span -or $span -match '[\s*<>{}$|"''`\\#?():,;]' -or $span.StartsWith('..', [System.StringComparison]::Ordinal) -or $span[0] -in '/', '~')
    {
        return $null
    }

    while ($span.StartsWith('./', [System.StringComparison]::Ordinal))
    {
        $span = $span.Substring(2)
    }
    $folder = $span.EndsWith('/', [System.StringComparison]::Ordinal)
    $span = $span.TrimEnd('/')
    if (-not $span -or (-not $folder -and $span -notmatch '/' -and $span -notmatch '\.[A-Za-z][A-Za-z0-9]*$'))
    {
        return $null
    }

    foreach ($base in $DocumentDirectory, $Root)
    {
        $candidate = [System.IO.Path]::GetFullPath((Join-Path $base $span))
        if (-not ([System.IO.File]::Exists($candidate) -or [System.IO.Directory]::Exists($candidate)))
        {
            continue
        }

        # A file that git ignores (a build output) is no file of the repository
        $relative = [System.IO.Path]::GetRelativePath($Root, $candidate).Replace('\', '/')
        if ($null -eq $RepositoryPath -or $RepositoryPath.Contains($relative))
        {
            return $candidate
        }
    }

    return $null
}

function Find-LinkFirstMentionFinding
{
    <#
    .SYNOPSIS
    The inline code spans of a Markdown file that name an existing file or folder at its first mention in the document without linking it.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [AllowEmptyString()]
        [string[]]$Line,

        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [string]$RelativePath,

        [AllowNull()]
        $RepositoryPath = $null
    )

    $full = [System.IO.Path]::GetFullPath((Join-Path $Root $RelativePath))
    $directory = [System.IO.Path]::GetDirectoryName($full)
    $seen = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
    $null = $seen.Add($full)
    $found = [System.Collections.Generic.List[object]]::new()
    $linkPattern = [regex]::new('!?\[(?<text>(?:[^\[\]]|\[[^\]]*\])*)\](?:\((?<target>[^)\s]*)(?:\s+"[^"]*")?\)|\[[^\]]*\])')
    $spanPattern = [regex]::new('(?<!`)`(?<code>[^`]+)`(?!`)')

    $start = 0
    if ($Line.Count -gt 0 -and $Line[0].TrimEnd() -eq '---')
    {
        $start = 1
        while ($start -lt $Line.Count -and $Line[$start].TrimEnd() -ne '---')
        {
            $start++
        }
        $start++
    }

    $fence = New-MarkdownFence
    $comment = $false
    for ($n = $start; $n -lt $Line.Count; $n++)
    {
        $text = $Line[$n]
        if (Step-MarkdownFence -Fence $fence -Line $text)
        {
            continue
        }
        if ($comment)
        {
            $comment = -not $text.Contains('-->')
            continue
        }
        if ($text -match '^\s*<!--')
        {
            $comment = -not $text.Contains('-->')
            continue
        }
        if ($text -match '^\s{0,3}#{1,6}(?:\s|$)' -or $text -match '^\s{0,3}\[[^\]]+\]:\s')
        {
            continue
        }

        $mention = [System.Collections.Generic.List[object]]::new()
        $ranges = [System.Collections.Generic.List[object]]::new()
        foreach ($link in $linkPattern.Matches($text))
        {
            $ranges.Add(@($link.Index, ($link.Index + $link.Length)))
            $mention.Add([pscustomobject]@{ Index = $link.Index; Kind = 'link'; Value = $link.Groups['target'].Value })
        }
        foreach ($span in $spanPattern.Matches($text))
        {
            $inside = $false
            foreach ($range in $ranges)
            {
                if ($span.Index -ge $range[0] -and $span.Index -lt $range[1])
                {
                    $inside = $true
                }
            }
            $mention.Add([pscustomobject]@{ Index = $span.Index; Kind = $(if ($inside) { 'linked' } else { 'span' }); Value = $span.Groups['code'].Value })
        }

        foreach ($item in ($mention | Sort-Object { $_.Index }))
        {
            if ($item.Kind -eq 'link')
            {
                $target = $item.Value
                if ($target -and -not $target.StartsWith('#', [System.StringComparison]::Ordinal) -and $target -notmatch '^[A-Za-z][A-Za-z0-9+.-]*:')
                {
                    $path = [System.Uri]::UnescapeDataString(($target -split '[#?]')[0]).TrimEnd('/')
                    if ($path -and -not $path.StartsWith('/', [System.StringComparison]::Ordinal))
                    {
                        $null = $seen.Add([System.IO.Path]::GetFullPath((Join-Path $directory $path)))
                    }
                }
                continue
            }

            $resolved = Resolve-MentionPath -Code $item.Value -DocumentDirectory $directory -Root $Root -RepositoryPath $RepositoryPath
            if (-not $resolved)
            {
                continue
            }
            if ($seen.Add($resolved) -and $item.Kind -eq 'span')
            {
                $relative = [System.IO.Path]::GetRelativePath($directory, $resolved).Replace('\', '/')
                $found.Add((New-ConventionFinding -Line ($n + 1) -Rule 'link-first-mention' -Message "The first mention of ``$($item.Value.Trim())`` is not a link: write [``$($item.Value.Trim())``]($relative)."))
            }
        }
    }

    return $found.ToArray()
}

Export-ModuleMember -Function Find-LinkFirstMentionFinding
