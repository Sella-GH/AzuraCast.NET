# The files that the conventions check reads: the checkout, and the files with the lines that the branch, the index or -All selects.
# scripts/ConventionCheck.psm1 runs the rules over them.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ConventionRepository.psm1')

function Resolve-ConventionRoot
{
    <#
    .SYNOPSIS
    The top-level directory of the git checkout that contains the path.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Path
    )

    if (-not (Test-Path -LiteralPath $Path -PathType Container))
    {
        Stop-ConventionRun -Message "The path $Path is not a directory."
    }

    $full = (Resolve-Path -LiteralPath $Path).Path
    $top = Invoke-ConventionGit -Root $full -ArgumentList @('rev-parse', '--show-toplevel')
    if ($top.ExitCode -ne 0)
    {
        Stop-ConventionRun -Message "The path $Path is not inside a git repository."
    }

    return [System.IO.Path]::GetFullPath($top.Output.Trim())
}

function ConvertTo-RepositoryPath
{
    <#
    .SYNOPSIS
    A repository-relative or absolute path as a repository-relative path with forward slashes.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [string]$Entry
    )

    if ([System.IO.Path]::IsPathRooted($Entry))
    {
        $full = [System.IO.Path]::GetFullPath($Entry)
        $prefix = $Root.TrimEnd('\', '/') + [System.IO.Path]::DirectorySeparatorChar
        if (-not $full.StartsWith($prefix, [System.StringComparison]::OrdinalIgnoreCase))
        {
            Stop-ConventionRun -Message "The file $Entry is outside the repository $Root."
        }

        return $full.Substring($prefix.Length).Replace('\', '/')
    }

    $relative = $Entry.Replace('\', '/')
    while ($relative.StartsWith('./', [System.StringComparison]::Ordinal))
    {
        $relative = $relative.Substring(2)
    }

    return $relative
}

function ConvertFrom-ConventionDiff
{
    <#
    .SYNOPSIS
    The added or modified line numbers of every file in the output of git diff -U0, as a hashtable of path to a set of line numbers.
    #>
    [OutputType([hashtable])]
    [CmdletBinding()]
    param(
        [AllowEmptyString()]
        [string]$Diff
    )

    $map = @{}
    $current = $null
    $inHunk = $false
    foreach ($line in ($Diff -split "`n"))
    {
        if ($line.StartsWith('diff --git ', [System.StringComparison]::Ordinal))
        {
            $inHunk = $false
            $current = $null
        }
        elseif (-not $inHunk -and $line.StartsWith('+++ ', [System.StringComparison]::Ordinal))
        {
            $name = $line.Substring(4).TrimEnd("`r", "`t")
            if ($name -eq '/dev/null')
            {
                $current = $null
            }
            else
            {
                $current = $name.Substring(2)
                if (-not $map.ContainsKey($current))
                {
                    $map[$current] = [System.Collections.Generic.HashSet[int]]::new()
                }
            }
        }
        elseif ($line -match '^@@ -\d+(?:,\d+)? \+(?<start>\d+)(?:,\d+)? @@')
        {
            $inHunk = $true
            $number = [int]$Matches['start']
        }
        elseif ($inHunk -and $current)
        {
            # Only added lines count: diff.interHunkContext can put unchanged lines into a hunk despite -U0
            if ($line.StartsWith('+', [System.StringComparison]::Ordinal))
            {
                $null = $map[$current].Add($number)
                $number++
            }
            elseif ($line.StartsWith(' ', [System.StringComparison]::Ordinal))
            {
                $number++
            }
        }
    }

    return $map
}

function Get-ConventionTarget
{
    <#
    .SYNOPSIS
    The files to check, each with the set of its changed lines, or $null when every line counts.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [string]$Base,

        [switch]$Staged,

        [switch]$All,

        [string[]]$File = @()
    )

    if ($Staged -and $All)
    {
        Stop-ConventionRun -Message '-Staged and -All cannot be combined.'
    }

    $filter = $null
    if ($File.Count -gt 0)
    {
        $filter = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::Ordinal)
        foreach ($entry in $File)
        {
            # pwsh -File passes -File a,b as one string, so a name that is no file is read as a list
            $names = @($entry)
            if ($entry.Contains(',') -and -not [System.IO.File]::Exists([System.IO.Path]::GetFullPath($entry, $Root)))
            {
                $names = @($entry -split ',' | Where-Object { $_.Trim() } | ForEach-Object { $_.Trim() })
            }
            foreach ($name in $names)
            {
                $null = $filter.Add((ConvertTo-RepositoryPath -Root $Root -Entry $name))
            }
        }
    }

    $targets = [System.Collections.Generic.List[object]]::new()

    if ($All)
    {
        $paths = [System.Collections.Generic.SortedSet[string]]::new([System.StringComparer]::Ordinal)
        if ($filter)
        {
            foreach ($path in $filter)
            {
                if ([System.IO.File]::Exists((Join-Path $Root $path)))
                {
                    $null = $paths.Add($path)
                }
            }
        }
        else
        {
            foreach ($path in Get-ConventionFile -Root $Root)
            {
                if ([System.IO.File]::Exists((Join-Path $Root $path)))
                {
                    $null = $paths.Add($path)
                }
            }
        }

        foreach ($path in $paths)
        {
            $targets.Add([pscustomobject]@{ Path = $path; Changed = $null })
        }

        return $targets.ToArray()
    }

    $diffArguments = @('diff', '-U0', '--inter-hunk-context=0', '--no-color', '--no-ext-diff', '-M', '--diff-filter=ACMR', '--src-prefix=a/', '--dst-prefix=b/')
    $untracked = @()
    if ($Staged)
    {
        $diffArguments += '--cached'
    }
    else
    {
        $mergeBase = Invoke-ConventionGit -Root $Root -ArgumentList @('merge-base', $Base, 'HEAD')
        if ($mergeBase.ExitCode -ne 0 -or $mergeBase.Output.Trim() -notmatch '^[0-9a-f]{40}$')
        {
            Stop-ConventionRun -Message "The base $Base was not found, so the changed lines are unknown."
        }
        $diffArguments += $mergeBase.Output.Trim()

        $untracked = @(Get-ConventionFile -Root $Root -Untracked)
    }

    $diff = Invoke-ConventionGit -Root $Root -ArgumentList ($diffArguments + '--')
    if ($diff.ExitCode -ne 0)
    {
        Stop-ConventionRun -Message "git diff failed: $($diff.Error.Trim())"
    }

    $map = ConvertFrom-ConventionDiff -Diff $diff.Output
    foreach ($path in ($map.Keys | Sort-Object { $_ }))
    {
        if (-not $filter -or $filter.Contains($path))
        {
            $targets.Add([pscustomobject]@{ Path = $path; Changed = $map[$path] })
        }
    }
    foreach ($path in ($untracked | Sort-Object { $_ }))
    {
        if (-not $map.ContainsKey($path) -and (-not $filter -or $filter.Contains($path)))
        {
            $targets.Add([pscustomobject]@{ Path = $path; Changed = $null })
        }
    }

    return $targets.ToArray()
}

Export-ModuleMember -Function Resolve-ConventionRoot, ConvertFrom-ConventionDiff, Get-ConventionTarget
