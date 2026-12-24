# The stamp of a passed local check: a file in the Git directory that names the commit and what the run passed on it.
# -Push pushes only after a run that wrote it, -PostStatus reads it, and docs/500-operations/030-local-check.md#the-stamp describes it.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'GitCommand.psm1')
Import-Module (Join-Path $PSScriptRoot 'GitStatus.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckParts.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckPester.psm1')

$script:StampsKept = 50
$script:StampKey = @('tree', 'head', 'base', 'parts', 'pester', 'skipped', 'passedAt', 'steps')

function Get-LocalCheckStampPath
{
    <#
    .SYNOPSIS
    The path of the stamp of a commit: local-check/<commit>.json in the common Git directory, which every worktree of the clone shares.
    .DESCRIPTION
    A name that is no full commit name throws, because it would name another file.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [string]$Commit
    )

    if ($Commit -cnotmatch '^[0-9a-f]{40,64}$')
    {
        throw "'$Commit' is not a full commit name."
    }
    $common = Invoke-Git -Path $Root -ArgumentList @('rev-parse', '--path-format=absolute', '--git-common-dir')

    return Join-Path @($common)[0] "local-check/$Commit.json"
}

function Get-LocalCheckState
{
    <#
    .SYNOPSIS
    HEAD, its tree and whether the working tree is clean: no changed, staged or untracked file that .gitignore does not cover.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Path
    )

    $head = Invoke-Git -Path $Path -ArgumentList @('rev-parse', '--verify', '--quiet', 'HEAD') -OnFailure Null
    $tree = Invoke-Git -Path $Path -ArgumentList @('rev-parse', '--verify', '--quiet', 'HEAD^{tree}') -OnFailure Null
    try
    {
        $clean = @(Get-GitStatusEntry -WorkingDirectory $Path).Count -eq 0
    }
    catch
    {
        $clean = $false
    }

    return [pscustomobject]@{
        Head = if ($head) { "$(@($head)[0])" } else { '' }
        Tree = if ($tree) { "$(@($tree)[0])" } else { '' }
        Clean = $clean
    }
}

function Remove-LocalCheckStamp
{
    <#
    .SYNOPSIS
    Deletes the stamp of a commit, so a run that fails leaves no stamp of an earlier run on it behind.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Commit
    )

    if ($Commit)
    {
        Remove-Item -LiteralPath (Get-LocalCheckStampPath -Root $Root -Commit $Commit) -Force -ErrorAction Ignore
    }
}

function Write-LocalCheckStamp
{
    <#
    .SYNOPSIS
    Writes the stamp of a run and returns whether it did, with the lines to print: the path, or the reason why there is no stamp.
    .DESCRIPTION
    The stamp needs a run on a clean working tree that stayed as it was, in which every step of the context left a row and passed.
    A skipped step blocks it, unless the definition gives a reason why the step may be skipped. The stamp then names the step.
    When the parts and Pester folders of the run do not cover the change from the base, the line also names what is still missing.
    The clean tree is why HEAD^{tree} names exactly what the run checked.
    Written tells the push that this run wrote the stamp, because a run in another worktree can have written one for the same commit.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        $Context,

        [Parameter(Mandatory)]
        $Before,

        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [object[]]$Row
    )

    $refuse = { param([string]$Reason) [pscustomobject]@{ Written = $false; Message = "No stamp: $Reason" } }
    $ran = @($Row | ForEach-Object { $_.Step })
    $silent = @($Context.StepName | Where-Object { $_ -notin $ran })
    if ($silent.Count -gt 0)
    {
        return & $refuse "$($silent.Count) step(s) left no result: $($silent -join ', ')."
    }
    $blocking = @($Row | Where-Object { $_.Status -ne 'PASS' -and -not ($_.Status -eq 'SKIP' -and $_.MaySkip) })
    if ($blocking.Count -gt 0)
    {
        return & $refuse "$($blocking.Count) step(s) did not pass: $($blocking.Step -join ', ')."
    }
    if (-not $Before.Clean)
    {
        return & $refuse 'the working tree held uncommitted changes before the run, which the check cannot tie to a commit. Commit them and run the check again.'
    }
    $root = $Context.Root
    $after = Get-LocalCheckState -Path $root
    if (-not $after.Clean -or -not $after.Head -or $after.Head -ne $Before.Head)
    {
        return & $refuse 'the working tree or HEAD changed during the run. Run the check again on the state you want to push.'
    }

    $skipped = @($Row | Where-Object { $_.Status -eq 'SKIP' } | ForEach-Object { $_.Step })
    $stamp = [ordered]@{
        tree = $after.Tree
        head = $after.Head
        base = $Context.Base
        parts = @($Context.Part)
        pester = @($Context.Pester.Ran)
        skipped = $skipped
        passedAt = [System.TimeProvider]::System.GetUtcNow().ToString('o')
        steps = @($Row | ForEach-Object { [ordered]@{ step = $_.Step; status = $_.Status } })
    }
    $path = Get-LocalCheckStampPath -Root $root -Commit $after.Head
    $folder = Split-Path -Parent $path
    $null = New-Item -ItemType Directory -Path $folder -Force
    [System.IO.File]::WriteAllText($path, ($stamp | ConvertTo-Json -Depth 4))
    Get-ChildItem -LiteralPath $folder -Filter '*.json' -File | Sort-Object -Property LastWriteTimeUtc -Descending | Select-Object -Skip $script:StampsKept | Remove-Item -Force -ErrorAction SilentlyContinue

    $lines = @("Stamp written: $path")
    if ($skipped.Count -gt 0)
    {
        $lines += "Skipped, so name it in the pull request: $($skipped -join ', ')."
    }
    $missing = Get-LocalCheckStampGap -Definition $Context.Definition -Root $root -Stamp $stamp -Base $Context.Base
    if ($missing)
    {
        $lines += "The run does not cover the change yet. Missing: $missing."
    }

    return [pscustomobject]@{ Written = $true; Message = $lines -join "`n" }
}

function Get-LocalCheckStampGap
{
    <#
    .SYNOPSIS
    The parts and Pester folders that the change from the base to the commit of a stamp needs and the run did not have, as one phrase, or an empty text.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        $Definition,

        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        $Stamp,

        [Parameter(Mandatory)]
        [string]$Base
    )

    $needed = Get-LocalCheckNeededPart -Definition $Definition -Path $Root -Head $Stamp.head -Base $Base
    $part = @(Get-LocalCheckMissingPart -Definition $Definition -Part @($Stamp.parts) -Needed $needed.Part)
    $folder = @(Get-LocalCheckMissingFolder -Folder @($Stamp.pester) -Needed $needed.Pester)
    if ($part.Count -eq 0 -and $folder.Count -eq 0)
    {
        return ''
    }

    return "$(Format-LocalCheckScope -Part $part -Folder $folder) ($($needed.Source))"
}

function Get-LocalCheckStamp
{
    <#
    .SYNOPSIS
    The stamp of a commit as an object with passedAt as a DateTimeOffset, or $null when the local check has not passed on it or the file is no stamp.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [string]$Commit
    )

    $path = Get-LocalCheckStampPath -Root $Root -Commit $Commit
    if (-not (Test-Path -LiteralPath $path -PathType Leaf))
    {
        return $null
    }
    try
    {
        # -DateKind needs PowerShell 7.5, and without it passedAt is a DateTime of the local time
        $stamp = [System.IO.File]::ReadAllText($path) | ConvertFrom-Json
    }
    catch [System.ArgumentException]
    {
        return $null
    }
    foreach ($name in $script:StampKey)
    {
        if ($null -eq $stamp -or -not $stamp.PSObject.Properties[$name])
        {
            return $null
        }
    }
    $passedAt = $stamp.passedAt -as [System.DateTimeOffset]
    if ($stamp.head -ne $Commit -or -not $passedAt)
    {
        return $null
    }
    $stamp.passedAt = $passedAt

    return $stamp
}

Export-ModuleMember -Function Get-LocalCheckStampPath, Get-LocalCheckState, Remove-LocalCheckStamp, Write-LocalCheckStamp, Get-LocalCheckStampGap, Get-LocalCheckStamp
