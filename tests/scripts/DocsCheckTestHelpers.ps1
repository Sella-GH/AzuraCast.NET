# The set-up that the documentation check tests share. Dot-source it after TestHelpers.ps1 in the BeforeAll of a test file.
# Pester runs only *.Tests.ps1, so this file is not a test.

$script:Today = '2026-12-10'
$script:DocsScript = Join-Path $script:Scripts 'Test-Documentation.ps1'
$script:Fence = '```'
$script:EmDash = [string][char]0x2014
$script:EnDash = [string][char]0x2013
$script:Emoji = [char]::ConvertFromUtf32(0x1F600)
# A folder whose pages need no number, so that a test can name its files a.md and b.md
$script:Guides = 'docs/300-guides'

function script:Get-FrontMatterText([hashtable]$Override = @{}, [string]$Body = "# Title`n`nText.`n")
{
    <#
    .SYNOPSIS
    A document with the front matter of the handbook, the keys of Override changed or added and a null value left out.
    #>
    $merged = [ordered]@{
        title = 'Title'
        type = 'guide'
        summary = 'A summary.'
        audience = '[agent, human]'
        last_reviewed = '2026-12-01'
        status = 'current'
    }
    foreach ($key in $Override.Keys)
    {
        $merged[$key] = $Override[$key]
    }
    $lines = @($merged.Keys | Where-Object { $null -ne $merged[$_] } | ForEach-Object { "${_}: $($merged[$_])" })

    return "---`n$($lines -join "`n")`n---`n`n$Body"
}

function script:Get-IndexText([string]$Block = '')
{
    <#
    .SYNOPSIS
    The index docs/README.md, with the generated part between the markers.
    #>
    $lines = if ($Block) { "$Block`n" } else { '' }

    return Get-FrontMatterText @{ title = 'Index'; type = 'index'; summary = 'Index.' } "# Index`n`n<!-- docs-index:start -->`n$lines<!-- docs-index:end -->`n"
}

function script:Set-DocsRepositoryFile([string]$Repository, [string]$Path, [string]$Text)
{
    <#
    .SYNOPSIS
    Writes the text exactly as it is: no final line break is added and no byte order mark.
    #>
    $full = Join-Path $Repository $Path
    New-Item -ItemType Directory -Path (Split-Path -Parent $full) -Force | Out-Null
    [System.IO.File]::WriteAllText($full, $Text, [System.Text.UTF8Encoding]::new($false))
}

function script:New-DocsRepository([hashtable]$File)
{
    <#
    .SYNOPSIS
    A folder with the files, each path with its text.
    #>
    $root = Join-Path $TestDrive "docs-check-$([guid]::NewGuid().ToString('N').Substring(0, 8))"
    New-Item -ItemType Directory -Path $root | Out-Null
    foreach ($path in $File.Keys)
    {
        Set-DocsRepositoryFile $root $path $File[$path]
    }

    return $root
}

function script:Get-DocsFinding([hashtable]$File, [switch]$KeepIndex)
{
    <#
    .SYNOPSIS
    The findings of a check of the files, with the index generated first unless KeepIndex is set, so that a test sees only its own rule.
    #>
    $root = New-DocsRepository $File
    if (-not $KeepIndex -and "$($File['docs/README.md'])".Contains('docs-index:start'))
    {
        $null = Invoke-DocsCheck -Root $root -WriteIndex
    }

    return @((Get-DocsCheckResult -Root $root -Today $script:Today).Findings)
}

function script:Get-DocsFindingKey([hashtable]$File, [switch]$KeepIndex)
{
    <#
    .SYNOPSIS
    The findings of a check of the files, as path:line: [rule].
    #>
    return @(Get-DocsFinding $File -KeepIndex:$KeepIndex | ForEach-Object { "$($_.Path):$($_.Line): [$($_.Rule)]" })
}

function script:Get-CleanFile
{
    <#
    .SYNOPSIS
    The files of a repository whose documents have no finding.
    #>
    return @{
        'docs/README.md' = Get-IndexText "## Guides`n`n| Document | Summary |`n|---|---|`n| [Title](300-guides/a.md) | A summary. |"
        "$script:Guides/a.md" = Get-FrontMatterText
    }
}

function script:Get-DocsFile([hashtable]$Extra = @{})
{
    <#
    .SYNOPSIS
    The files of the clean repository with the entries of Extra added or replaced.
    #>
    $files = Get-CleanFile
    foreach ($path in $Extra.Keys)
    {
        $files[$path] = $Extra[$path]
    }

    return $files
}
