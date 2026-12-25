# The link rules of the documentation check: the targets of the links of a document, their paths with the letter case and their anchors.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'DocsCheckFiles.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckFinding.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckMarkdown.psm1')
Import-Module (Join-Path $PSScriptRoot 'MarkdownProse.psm1')

$script:Inline = [regex]::new('\]\(\s*(<[^>]*>|[^)\s]*)(?:\s+(?:"[^"]*"|''[^'']*''))?\s*\)', 'CultureInvariant')
$script:Html = [regex]::new('<(?:a|img)\s[^>]*?(?<=\s)(?:href|src)\s*=\s*(?:"(?<Target>[^"]*)"|''(?<Target>[^'']*)'')', 'CultureInvariant, IgnoreCase')
$script:Definition = [regex]::new("^ {0,3}$(Get-MarkdownDefinitionPattern)", 'CultureInvariant')
$script:Placeholder = [regex]::new('^[A-Za-z][A-Za-z0-9_ -]*\z', 'CultureInvariant')
$script:Scheme = [regex]::new('^[A-Za-z][A-Za-z0-9+.-]*:', 'CultureInvariant')
$script:EntryOptions = [System.IO.EnumerationOptions]@{ AttributesToSkip = 0 }

function Get-DocsCheckLinkTarget
{
    <#
    .SYNOPSIS
    The raw link targets of a text line outside inline code: the reference definition first, then the inline links and the links and images in HTML.
    #>
    [OutputType([string[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Line
    )

    $targets = [System.Collections.Generic.List[string]]::new()
    if ($Line.IndexOfAny([char[]]']<') -ge 0)
    {
        $text = Hide-MarkdownCode -Line $Line
        $definition = $script:Definition.Match($text)
        if ($definition.Success)
        {
            $targets.Add($definition.Groups[1].Value)
        }
        foreach ($link in $script:Inline.Matches($text))
        {
            $targets.Add($link.Groups[1].Value)
        }
        foreach ($link in $script:Html.Matches($text))
        {
            $targets.Add($link.Groups['Target'].Value)
        }
    }

    return $targets.ToArray()
}

function Get-DocsCheckLink
{
    <#
    .SYNOPSIS
    The links of a parsed document outside the front matter and code blocks.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Line and Target.
    #>
    [OutputType([pscustomobject[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Document
    )

    for ($i = $Document.BodyStart; $i -lt $Document.Lines.Length; $i++)
    {
        if ($Document.Kind[$i] -ceq 'fence' -or $Document.Lines[$i].IndexOfAny([char[]]']<') -lt 0)
        {
            continue
        }
        foreach ($target in Get-DocsCheckLinkTarget -Line $Document.Lines[$i])
        {
            [pscustomobject]@{ Line = $i + 1; Target = $target }
        }
    }
}

function Join-DocsCheckPosixPath
{
    <#
    .SYNOPSIS
    Joins and normalises two relative POSIX paths: dots resolved, repeated slashes collapsed, a leading .. and a trailing slash kept.
    .DESCRIPTION
    An empty result is ., and ./ with a trailing slash.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Base,

        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Path
    )

    $joined = if ($Base -ceq '') { $Path } elseif ($Path -ceq '') { $Base } else { "$Base/$Path" }
    if ($joined -ceq '')
    {
        return '.'
    }

    $segments = [System.Collections.Generic.List[string]]::new()
    foreach ($segment in $joined.Split('/'))
    {
        if ($segment -ceq '' -or $segment -ceq '.')
        {
            continue
        }
        if ($segment -ceq '..' -and $segments.Count -gt 0 -and $segments[$segments.Count - 1] -cne '..')
        {
            $segments.RemoveAt($segments.Count - 1)
        }
        else
        {
            $segments.Add($segment)
        }
    }

    $trailing = $joined -cmatch '/\z'
    if ($segments.Count -eq 0)
    {
        return $(if ($trailing) { './' } else { '.' })
    }

    return ($segments -join '/') + $(if ($trailing) { '/' } else { '' })
}

function Resolve-DocsCheckTarget
{
    <#
    .SYNOPSIS
    Splits a raw link target of a document into its file and its anchor, or says that it is skipped.
    .DESCRIPTION
    A target with a scheme, an empty target, a placeholder such as <link> and the heading of a DocFX tab (#tab/<id>) are skipped.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Skip, File, Anchor and Raw, the target text.
    File is a root-relative path with forward slashes, or $null when the target leaves the repository.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$DocumentPath,

        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Target
    )

    $skipped = [pscustomobject]@{ Skip = $true; File = $null; Anchor = $null; Raw = $Target }
    $target = $Target.Trim()
    if ($target -cmatch '^<' -and $target -cmatch '>\z')
    {
        $target = $target.Substring(1, $target.Length - 2).Trim()
        if ($script:Placeholder.IsMatch($target))
        {
            return $skipped
        }
    }
    if ($target -ceq '' -or $script:Scheme.IsMatch($target) -or $target -cmatch '^#tab/')
    {
        return $skipped
    }

    $filePart = $target
    $anchor = $null
    $hash = $target.IndexOf('#', [System.StringComparison]::Ordinal)
    if ($hash -ge 0)
    {
        $filePart = $target.Substring(0, $hash)
        $anchor = $target.Substring($hash + 1)
        if ($anchor.Contains('%'))
        {
            $anchor = [System.Uri]::UnescapeDataString($anchor)
        }
    }
    $question = $filePart.IndexOf('?', [System.StringComparison]::Ordinal)
    if ($question -ge 0)
    {
        $filePart = $filePart.Substring(0, $question)
    }
    if ($filePart.Contains('%'))
    {
        $filePart = [System.Uri]::UnescapeDataString($filePart)
    }

    $separator = $DocumentPath.LastIndexOf('/', [System.StringComparison]::Ordinal)
    $directory = if ($separator -lt 0) { '.' } else { $DocumentPath.Substring(0, $separator) }
    $base = if ($filePart -cmatch '^/') { '' } else { $directory }
    $part = if ($filePart -ceq '') { $DocumentPath.Substring($separator + 1) } else { $filePart.TrimStart('/') }
    $joined = Join-DocsCheckPosixPath -Base $base -Path $part
    if ($joined -ceq '..' -or $joined -cmatch '^\.\./')
    {
        return [pscustomobject]@{ Skip = $false; File = $null; Anchor = $anchor; Raw = $target }
    }

    return [pscustomobject]@{
        Skip = $false
        File = $(if ($joined -ceq '.') { '' } else { $joined })
        Anchor = $anchor
        Raw = $target
    }
}

function Test-DocsCheckPathExact
{
    <#
    .SYNOPSIS
    Whether the root-relative path exists with exactly this letter case, also on a case-insensitive file system.
    .DESCRIPTION
    Cache keeps the names of the directories already listed, and the caller owns it for one run.
    #>
    [OutputType([bool])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$RelativePath,

        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [System.Collections.Generic.Dictionary[string, System.Collections.Generic.HashSet[string]]]$Cache
    )

    $full = [System.IO.Path]::Combine($Root, $RelativePath)
    if (-not ([System.IO.File]::Exists($full) -or [System.IO.Directory]::Exists($full)))
    {
        return $false
    }

    $current = $Root
    foreach ($segment in $RelativePath.Split('/'))
    {
        if ($segment -ceq '' -or $segment -ceq '.')
        {
            continue
        }
        $names = $null
        if (-not $Cache.TryGetValue($current, [ref]$names))
        {
            $names = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::Ordinal)
            foreach ($entry in [System.IO.Directory]::EnumerateFileSystemEntries($current, '*', $script:EntryOptions))
            {
                $null = $names.Add([System.IO.Path]::GetFileName($entry))
            }
            $Cache[$current] = $names
        }
        if (-not $names.Contains($segment))
        {
            return $false
        }
        $current = [System.IO.Path]::Combine($current, $segment)
    }

    return $true
}

function Get-DocsCheckLinkFinding
{
    <#
    .SYNOPSIS
    The link findings of the documents: a target that leaves the repository, a missing target, a wrong letter case and an anchor that does not exist.
    .DESCRIPTION
    An anchor is checked only in a Markdown file, which is parsed when it is not among the documents.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Path, Line, Rule and Message.
    #>
    [OutputType([pscustomobject[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [pscustomobject[]]$Documents,

        [Parameter(Mandatory)]
        [string]$Root
    )

    $findings = [System.Collections.Generic.List[object]]::new()
    $anchorCache = [System.Collections.Generic.Dictionary[string, System.Collections.Generic.HashSet[string]]]::new(
        [System.StringComparer]::Ordinal)
    foreach ($doc in $Documents)
    {
        $anchorCache[$doc.Path] = $doc.Anchors
    }
    $directoryCache = [System.Collections.Generic.Dictionary[string, System.Collections.Generic.HashSet[string]]]::new(
        [System.StringComparer]::Ordinal)

    foreach ($doc in $Documents)
    {
        foreach ($link in Get-DocsCheckLink -Document $doc)
        {
            $resolved = Resolve-DocsCheckTarget -DocumentPath $doc.Path -Target $link.Target
            if ($resolved.Skip)
            {
                continue
            }
            if ($null -eq $resolved.File)
            {
                $findings.Add((New-DocsCheckFinding -Path $doc.Path -LineNumber $link.Line -Rule 'links' -Message "link `"$($resolved.Raw)`" leaves the repository"))
                continue
            }
            if (-not (Test-DocsCheckPathExact -Root $Root -RelativePath $resolved.File -Cache $directoryCache))
            {
                $findings.Add((New-DocsCheckFinding -Path $doc.Path -LineNumber $link.Line -Rule 'links' -Message "link target `"$($resolved.Raw)`" does not exist (the letter case counts)"))
                continue
            }
            if ($resolved.Anchor -cne '' -and $null -ne $resolved.Anchor -and $resolved.File -cmatch '\.md\z' -and
                [System.IO.File]::Exists([System.IO.Path]::Combine($Root, $resolved.File)))
            {
                if (-not $anchorCache.ContainsKey($resolved.File))
                {
                    $file = Read-DocsCheckFile -Root $Root -RelativePath $resolved.File
                    $anchored = @{ Path = $resolved.File; Text = $file.Text; ByteCount = $file.ByteCount }
                    $anchorCache[$resolved.File] = (ConvertTo-DocsCheckDocument @anchored).Anchors
                }
                if (-not $anchorCache[$resolved.File].Contains($resolved.Anchor.ToLowerInvariant()))
                {
                    $findings.Add((New-DocsCheckFinding -Path $doc.Path -LineNumber $link.Line -Rule 'links' -Message "anchor `"#$($resolved.Anchor)`" not found in $($resolved.File)"))
                }
            }
        }
    }

    return $findings.ToArray()
}

Export-ModuleMember -Function Get-DocsCheckLinkTarget, Get-DocsCheckLink, Resolve-DocsCheckTarget,
Test-DocsCheckPathExact, Get-DocsCheckLinkFinding
