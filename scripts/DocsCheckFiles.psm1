# The files of the documentation check: the Markdown files of a repository, those of them that are checked, and their bytes.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'GitCommand.psm1')
Import-Module (Join-Path $PSScriptRoot 'PathGlob.psm1')

$script:SkippedDirectory = [System.Collections.Generic.HashSet[string]]::new([string[]]@('.git', 'node_modules', 'artifacts', 'bin', 'obj', '.local'), [System.StringComparer]::Ordinal)
$script:SkippedPath = [System.Collections.Generic.HashSet[string]]::new([string[]]@('docs/site/_site'), [System.StringComparer]::Ordinal)
$script:EntryOptions = [System.IO.EnumerationOptions]@{ AttributesToSkip = 0 }

function Test-DocsCheckGitWorkTree
{
    <#
    .SYNOPSIS
    Whether a directory is inside a git work tree, and false when git cannot be started.
    #>
    [OutputType([bool])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root
    )

    try
    {
        $result = Invoke-Git -Path $Root -ArgumentList @('rev-parse', '--is-inside-work-tree') -OnFailure Result
    }
    catch
    {
        return $false
    }

    return $result.ExitCode -eq 0 -and $result.Output.Trim() -ceq 'true'
}

function Add-DocsCheckWalkedFile
{
    <#
    .SYNOPSIS
    Adds the Markdown files below a directory to the set, without the generated directories and without links.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Relative,

        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [System.Collections.Generic.SortedSet[string]]$Found
    )

    $directory = [System.IO.DirectoryInfo]::new([System.IO.Path]::Combine($Root, $Relative))
    foreach ($entry in $directory.EnumerateFileSystemInfos('*', $script:EntryOptions))
    {
        if ($null -ne $entry.LinkTarget)
        {
            continue
        }
        $path = if ($Relative -ceq '') { $entry.Name } else { "$Relative/$($entry.Name)" }
        if ($entry -is [System.IO.DirectoryInfo])
        {
            if (-not $script:SkippedDirectory.Contains($entry.Name) -and -not $script:SkippedPath.Contains($path))
            {
                Add-DocsCheckWalkedFile -Root $Root -Relative $path -Found $Found
            }
        }
        elseif ($entry.Name.EndsWith('.md', [System.StringComparison]::Ordinal))
        {
            $null = $Found.Add($path)
        }
    }
}

function Get-DocsCheckMarkdownFile
{
    <#
    .SYNOPSIS
    The Markdown files of a repository as unique root-relative paths with forward slashes, in ordinal order.
    .DESCRIPTION
    Inside a git work tree the tracked and the untracked, not ignored files count, and a tracked file that is deleted in the work tree does not.
    Elsewhere the directories .git, node_modules, artifacts, bin, obj and .local and docs/site/_site are skipped.
    #>
    [OutputType([string[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root
    )

    $found = [System.Collections.Generic.SortedSet[string]]::new([System.StringComparer]::Ordinal)
    if (Test-DocsCheckGitWorkTree -Root $Root)
    {
        $listed = Invoke-Git -Path $Root -ArgumentList @('ls-files', '-z', '--cached', '--others', '--exclude-standard', '--', '*.md') -OnFailure Result
        if ($listed.ExitCode -ne 0)
        {
            throw "git ls-files failed (exit code $($listed.ExitCode)): $($listed.Error.Trim())"
        }
        foreach ($path in $listed.Output.Split([char]0))
        {
            $full = [System.IO.Path]::Combine($Root, $path)
            if ($path.Length -gt 0 -and ([System.IO.File]::Exists($full) -or [System.IO.Directory]::Exists($full)))
            {
                $null = $found.Add($path)
            }
        }
    }
    else
    {
        Add-DocsCheckWalkedFile -Root $Root -Relative '' -Found $found
    }

    $files = [string[]]::new($found.Count)
    $found.CopyTo($files)

    return $files
}

function Get-DocsCheckDocumentFile
{
    <#
    .SYNOPSIS
    The Markdown files that the rules check and the index lists: those of Get-DocsCheckMarkdownFile without the globs of Exclude.
    #>
    [OutputType([string[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root,

        [AllowEmptyCollection()]
        [string[]]$Exclude = @()
    )

    $matcher = New-PathGlobMatcher -Glob $Exclude -DotSegment
    foreach ($path in Get-DocsCheckMarkdownFile -Root $Root)
    {
        if (-not (Test-PathGlob -Matcher $matcher -Path $path))
        {
            $path
        }
    }
}

function Read-DocsCheckFile
{
    <#
    .SYNOPSIS
    The UTF-8 text of a file of the repository and its size in bytes, a byte order mark included.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [string]$RelativePath
    )

    $bytes = [System.IO.File]::ReadAllBytes([System.IO.Path]::Combine($Root, $RelativePath))

    return [pscustomobject]@{ Text = [System.Text.Encoding]::UTF8.GetString($bytes); ByteCount = $bytes.Length }
}

Export-ModuleMember -Function Get-DocsCheckMarkdownFile, Get-DocsCheckDocumentFile, Read-DocsCheckFile
