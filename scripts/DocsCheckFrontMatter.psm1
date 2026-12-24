# The front matter rules of the documentation check: the keys, the values and the title of each document under docs/, with the DocFX keys and includes of docs/site/.
# docs/000-handbook/030-documentation.md owns the rules.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'DocsCheckFinding.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckFrontMatterParser.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckLinks.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckMarkdown.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckSentence.psm1')

$script:Required = @('title', 'type', 'summary', 'audience', 'last_reviewed', 'status')
$script:Optional = @('covers', 'superseded_by')
$script:Types = @('index', 'guide', 'runbook', 'reference', 'architecture', 'rules', 'knowledge', 'history')
$script:Statuses = @('current', 'draft', 'deprecated', 'superseded')
$script:Audiences = @('[agent]', '[human]', '[agent, human]')
$script:MaximumSummary = 200
$script:Site = 'docs/site/'
$script:Include = [regex]::new('^\[!INCLUDE\s*\[[^\]]*\]\(([^)\s]+)\)\]\s*$', 'CultureInvariant')

$script:Date = [regex]::new('^([0-9]{4})-([0-9]{2})-([0-9]{2})$', 'CultureInvariant')
$script:BlockScalar = [regex]::new('^[>|][-+]?$', 'CultureInvariant')

function Test-DocsCheckSiteKey
{
    <#
    .SYNOPSIS
    Whether a front matter key is one that DocFX reads from a page of docs/site/: uid and the keys that start with an underscore, such as _layout.
    #>
    [OutputType([bool])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Path,

        [Parameter(Mandatory)]
        [string]$Key
    )

    return $Path.StartsWith($script:Site, [System.StringComparison]::Ordinal) -and ($Key -ceq 'uid' -or $Key.StartsWith('_', [System.StringComparison]::Ordinal))
}

function Get-DocsCheckTitleHeading
{
    <#
    .SYNOPSIS
    The first # heading of a document, or for a page of docs/site/ without one the first # heading of the file that its first [!INCLUDE [..](path)] line outside a fence names, or $null.
    .DESCRIPTION
    A DocFX page that includes a file, such as the home page that shows the package readme, takes its heading from that file.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Document,

        [Parameter(Mandatory)]
        [System.Collections.Generic.Dictionary[string, object]]$ByPath
    )

    $own = $Document.Headings | Where-Object { $_.Level -eq 1 } | Select-Object -First 1
    if ($null -ne $own -or -not $Document.Path.StartsWith($script:Site, [System.StringComparison]::Ordinal))
    {
        return $own
    }

    for ($i = $Document.BodyStart; $i -lt $Document.Lines.Length; $i++)
    {
        $match = if ($Document.Kind[$i] -ceq 'fence') { $null } else { $script:Include.Match($Document.Lines[$i].Trim()) }
        if ($null -eq $match -or -not $match.Success)
        {
            continue
        }
        $file = (Resolve-DocsCheckTarget -DocumentPath $Document.Path -Target $match.Groups[1].Value).File
        $included = $null
        if ($null -eq $file -or -not $ByPath.TryGetValue($file, [ref]$included))
        {
            return $null
        }
        return $included.Headings | Where-Object { $_.Level -eq 1 } | Select-Object -First 1
    }

    return $null
}

function Test-DocsCheckRealDate
{
    <#
    .SYNOPSIS
    Whether the text is a calendar date as YYYY-MM-DD with a year from 0100.
    #>
    [OutputType([bool])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Text
    )

    $match = $script:Date.Match($Text)
    if (-not $match.Success -or [int]$match.Groups[1].Value -lt 100)
    {
        return $false
    }

    $parsed = [datetime]::MinValue
    return [datetime]::TryParseExact($Text, 'yyyy-MM-dd', [cultureinfo]::InvariantCulture, [System.Globalization.DateTimeStyles]::None, [ref]$parsed)
}

function Add-DocsCheckFrontMatterFinding
{
    <#
    .SYNOPSIS
    Adds a front-matter finding of a document to the list.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [System.Collections.Generic.List[object]]$Findings,

        [Parameter(Mandatory)]
        [pscustomobject]$Document,

        [Parameter(Mandatory)]
        [int]$Line,

        [Parameter(Mandatory)]
        [string]$Message
    )

    $Findings.Add((New-DocsCheckFinding -Path $Document.Path -Line $Line -Rule 'front-matter' -Message $Message))
}

function Get-DocsCheckEntryText
{
    <#
    .SYNOPSIS
    The text of a front matter value as a message shows it, and a list as the document writes it.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Entry
    )

    if ($Entry.IsList)
    {
        return $Entry.Raw
    }

    return $Entry.Value
}

function Get-DocsCheckSupersededProblem
{
    <#
    .SYNOPSIS
    The problems of status superseded and the key superseded_by, as objects with Line and Message.
    .DESCRIPTION
    The key is required with the status superseded and forbidden with any other.
    Its value is the path of an existing file from the repository root, with exactly its letter case.
    #>
    [OutputType([pscustomobject[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [System.Collections.IDictionary]$Entry,

        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [System.Collections.Generic.Dictionary[string, System.Collections.Generic.HashSet[string]]]$Cache
    )

    $superseded = $Entry.Contains('status') -and -not $Entry['status'].IsList -and $Entry['status'].Value -ceq 'superseded'
    if (-not $Entry.Contains('superseded_by'))
    {
        if ($superseded)
        {
            [pscustomobject]@{ Line = $Entry['status'].Line; Message = 'status superseded needs the key superseded_by' }
        }
        return
    }

    $by = $Entry['superseded_by']
    if (-not $superseded)
    {
        [pscustomobject]@{ Line = $by.Line; Message = 'superseded_by is allowed only with the status superseded' }
        return
    }

    $path = "$($by.Value)"
    if ($by.IsList -or $path -ceq '' -or $path.StartsWith('/', [System.StringComparison]::Ordinal) -or
        -not (Test-DocsCheckPathExact -Root $Root -RelativePath $path -Cache $Cache) -or
        -not [System.IO.File]::Exists([System.IO.Path]::Combine($Root, $path)))
    {
        [pscustomobject]@{ Line = $by.Line; Message = "superseded_by `"$($by.Raw)`" is not the path of a file from the repository root (the letter case counts)" }
    }
}

function Get-DocsCheckFrontMatterFinding
{
    <#
    .SYNOPSIS
    The front matter findings of the documents.
    .DESCRIPTION
    A document in the root must have none.
    A document under docs/ needs the six required keys, and only the templates may hold placeholders.
    A page of docs/site/ may also carry the DocFX keys, and without a # heading of its own it takes the one of its first include.
    Root is the repository, where superseded_by is looked up.
    Today is the date as yyyy-MM-dd that last_reviewed must not exceed.
    #>
    [OutputType([pscustomobject[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [pscustomobject[]]$Document,

        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [string]$Today
    )

    $directoryCache = [System.Collections.Generic.Dictionary[string, System.Collections.Generic.HashSet[string]]]::new([System.StringComparer]::Ordinal)
    $findings = [System.Collections.Generic.List[object]]::new()
    $byPath = [System.Collections.Generic.Dictionary[string, object]]::new([System.StringComparer]::Ordinal)
    foreach ($doc in $Document)
    {
        $byPath[$doc.Path] = $doc
    }
    foreach ($doc in $Document)
    {
        if (-not $doc.Path.Contains('/'))
        {
            if ($doc.HasFrontMatter)
            {
                Add-DocsCheckFrontMatterFinding -Findings $findings -Document $doc -Line 1 -Message "$($doc.Path) must not have front matter"
            }
            continue
        }
        if (-not (Test-DocsCheckDocsFile -Path $doc.Path))
        {
            continue
        }

        if (-not $doc.HasFrontMatter)
        {
            Add-DocsCheckFrontMatterFinding -Findings $findings -Document $doc -Line 1 -Message 'missing front matter (the file must start with "---")'
            continue
        }
        if ($doc.FrontMatterEnd -lt 0)
        {
            Add-DocsCheckFrontMatterFinding -Findings $findings -Document $doc -Line 1 -Message 'front matter is not closed with "---"'
            continue
        }

        $parsed = Read-DocsCheckFrontMatter -Document $doc
        $entries = $parsed.Entries
        foreach ($problem in $parsed.Problems)
        {
            Add-DocsCheckFrontMatterFinding -Findings $findings -Document $doc -Line $problem.Line -Message $problem.Message
        }

        foreach ($key in $script:Required)
        {
            if (-not $entries.Contains($key))
            {
                Add-DocsCheckFrontMatterFinding -Findings $findings -Document $doc -Line 1 -Message "missing required key `"$key`""
            }
        }
        if ($doc.Path.StartsWith('docs/900-templates/', [System.StringComparison]::Ordinal))
        {
            continue
        }

        foreach ($key in $entries.Keys)
        {
            if ($script:Required -cnotcontains $key -and $script:Optional -cnotcontains $key -and -not (Test-DocsCheckSiteKey -Path $doc.Path -Key $key))
            {
                Add-DocsCheckFrontMatterFinding -Findings $findings -Document $doc -Line $entries[$key].Line -Message "unknown key `"$key`""
            }
        }

        if ($entries.Contains('type'))
        {
            $type = $entries['type']
            if ($type.IsList -or $script:Types -cnotcontains $type.Value)
            {
                Add-DocsCheckFrontMatterFinding -Findings $findings -Document $doc -Line $type.Line -Message "type `"$($type.Raw)`" is not one of $($script:Types -join ', ')"
            }
        }

        if ($entries.Contains('status'))
        {
            $status = $entries['status']
            if ($status.IsList -or $script:Statuses -cnotcontains $status.Value)
            {
                Add-DocsCheckFrontMatterFinding -Findings $findings -Document $doc -Line $status.Line -Message "status `"$($status.Raw)`" is not one of $($script:Statuses -join ', ')"
            }
        }

        foreach ($problem in Get-DocsCheckSupersededProblem -Entry $entries -Root $Root -Cache $directoryCache)
        {
            Add-DocsCheckFrontMatterFinding -Findings $findings -Document $doc -Line $problem.Line -Message $problem.Message
        }

        if ($entries.Contains('covers') -and -not $entries['covers'].IsList)
        {
            Add-DocsCheckFrontMatterFinding -Findings $findings -Document $doc -Line $entries['covers'].Line -Message 'covers must be a list, such as [src/**, scripts/*.ps1]'
        }

        if ($entries.Contains('audience'))
        {
            $audience = $entries['audience']
            $text = if ($audience.IsList) { "[$($audience.Items -join ', ')]" } else { '' }
            if ($script:Audiences -cnotcontains $text)
            {
                Add-DocsCheckFrontMatterFinding -Findings $findings -Document $doc -Line $audience.Line -Message "audience `"$($audience.Raw)`" must be [agent], [human] or [agent, human]"
            }
        }

        if ($entries.Contains('last_reviewed'))
        {
            $reviewed = $entries['last_reviewed']
            if ($reviewed.IsList -or -not (Test-DocsCheckRealDate -Text $reviewed.Value))
            {
                Add-DocsCheckFrontMatterFinding -Findings $findings -Document $doc -Line $reviewed.Line -Message "last_reviewed `"$($reviewed.Raw)`" is not a real date (YYYY-MM-DD)"
            }
            elseif ([string]::CompareOrdinal($reviewed.Value, $Today) -gt 0)
            {
                Add-DocsCheckFrontMatterFinding -Findings $findings -Document $doc -Line $reviewed.Line -Message "last_reviewed $($reviewed.Value) is after today ($Today)"
            }
        }

        if ($entries.Contains('summary'))
        {
            $summary = $entries['summary']
            if ($summary.IsList -or $summary.Value -ceq '' -or $script:BlockScalar.IsMatch($summary.Value))
            {
                Add-DocsCheckFrontMatterFinding -Findings $findings -Document $doc -Line $summary.Line -Message 'summary must be one non-empty line'
            }
            elseif ((Split-DocsCheckSentence -Line $summary.Value).Parts.Count -gt 1)
            {
                Add-DocsCheckFrontMatterFinding -Findings $findings -Document $doc -Line $summary.Line -Message 'summary must be one sentence'
            }
            elseif ($summary.Value.Length -gt $script:MaximumSummary)
            {
                $length = Measure-DocsCheckCharacter -Text $summary.Value
                if ($length -gt $script:MaximumSummary)
                {
                    Add-DocsCheckFrontMatterFinding -Findings $findings -Document $doc -Line $summary.Line -Message "summary has $length characters, the limit is $script:MaximumSummary"
                }
            }
        }

        if ($entries.Contains('title'))
        {
            $title = $entries['title']
            $heading = Get-DocsCheckTitleHeading -Document $doc -ByPath $byPath
            if ($null -eq $heading)
            {
                Add-DocsCheckFrontMatterFinding -Findings $findings -Document $doc -Line $title.Line -Message 'the document has no "# " heading to match the title'
            }
            elseif ($title.IsList -or $title.Value -cne $heading.Text)
            {
                Add-DocsCheckFrontMatterFinding -Findings $findings -Document $doc -Line $title.Line -Message "title `"$(Get-DocsCheckEntryText -Entry $title)`" differs from the heading `"$($heading.Text)`" (line $($heading.Line))"
            }
        }
    }

    return $findings.ToArray()
}

Export-ModuleMember -Function Get-DocsCheckFrontMatterFinding
