# Chooses what a run of the local check does: the parts that -Part names, and the parts and Pester folders that a change needs.
# The definition of LocalCheckDefinition.psm1 holds the parts and the path rules, LocalCheckTestGraph.psm1 finds the Pester folders, and docs/500-operations/030-local-check.md#which-parts-run describes the choice.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'GitBase.psm1')
Import-Module (Join-Path $PSScriptRoot 'GitCommand.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckPester.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckTestGraph.psm1')

$script:TestRoot = 'tests/scripts'

function Get-LocalCheckAutomaticPart
{
    <#
    .SYNOPSIS
    The parts that a run chooses for itself, which are those that do not wait for their name.
    #>
    [OutputType([string[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        $Definition
    )

    return [string[]]@($Definition.Part | Where-Object { -not $_.OnRequest } | ForEach-Object { $_.Name })
}

function Select-LocalCheckPart
{
    <#
    .SYNOPSIS
    The parts without a repeat, in the order of a run.
    #>
    [OutputType([string[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        $Definition,

        [AllowEmptyCollection()]
        [string[]]$Part = @()
    )

    return [string[]]@($Definition.Part.Name | Where-Object { $_ -in $Part })
}

function Add-LocalCheckRequiredPart
{
    <#
    .SYNOPSIS
    The parts without a repeat, in the order of a run, with the parts that they need, directly or through another part.
    #>
    [OutputType([string[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        $Definition,

        [AllowEmptyCollection()]
        [string[]]$Part = @()
    )

    $found = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
    $queue = [System.Collections.Generic.Queue[string]]::new([string[]]$Part)
    while ($queue.Count -gt 0)
    {
        $name = $queue.Dequeue()
        if ($found.Add($name))
        {
            $Definition.Part | Where-Object { $_.Name -eq $name } | ForEach-Object { $_.Needs } | ForEach-Object { $queue.Enqueue($_) }
        }
    }

    return [string[]]@(Select-LocalCheckPart -Definition $Definition -Part @($found))
}

function Get-LocalCheckPathNeed
{
    <#
    .SYNOPSIS
    What a changed path needs, from every rule that matches it.
    .DESCRIPTION
    The result has the properties Path, Matched, which is false when no rule matches, Part, the parts of the matching rules, and Test, the choices of the Pester folders: All, Graph and folders of tests/scripts.
    -like is case-insensitive, and its * spans a slash.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        $Definition,

        [Parameter(Mandatory)]
        [string]$Path
    )

    $hits = @($Definition.Path | Where-Object {
            @($_.Pattern | Where-Object { $Path -like $_ }).Count -gt 0 -and @($_.Exclude | Where-Object { $Path -like $_ }).Count -eq 0
        })

    return [pscustomobject]@{
        Path = $Path
        Matched = $hits.Count -gt 0
        Part = [string[]]@(Select-LocalCheckPart -Definition $Definition -Part @($hits | ForEach-Object { $_.Part }))
        Test = [string[]]@($hits | ForEach-Object { $_.Test } | Sort-Object -Unique)
    }
}

function Get-LocalCheckHookScript
{
    <#
    .SYNOPSIS
    The scripts of scripts/ that the files of .githooks/ name, as paths from the root.
    #>
    [OutputType([string[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Path
    )

    $script = foreach ($hook in Get-ChildItem -LiteralPath (Join-Path $Path '.githooks') -File -ErrorAction Ignore)
    {
        foreach ($match in [regex]::Matches([System.IO.File]::ReadAllText($hook.FullName), 'scripts/([A-Za-z0-9._-]+\.ps1)'))
        {
            "scripts/$($match.Groups[1].Value)"
        }
    }

    return [string[]]@($script | Sort-Object -Unique)
}

function Get-LocalCheckNeededPart
{
    <#
    .SYNOPSIS
    The parts and Pester folders that the change up to a commit needs, with where they came from.
    .DESCRIPTION
    The change is the diff from the merge base of the base and the commit to the commit, with a rename counted as its two paths.
    Resolve-GitBase of GitBase.psm1 gives the ref of the base: origin/<Base>, or the local branch <Base> in a repository without a remote.
    The base is the branch that the pull request of a layer targets, main for an ordinary one.
    A path takes what every rule that matches it needs, and the part hooks also when the import graph shows that a script of the hooks depends on it.
    An empty change, a missing base and a git that cannot list the paths need every automatic part and every folder, and so does a path that no rule matches.
    The result has the properties Part, in the order of a run, Pester, the folders of tests/scripts that the change needs, tests/scripts for all of them, and Source, a phrase that says why.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        $Definition,

        [Parameter(Mandatory)]
        [string]$Path,

        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Head,

        [Parameter(Mandatory)]
        [string]$Base
    )

    $automatic = @(Get-LocalCheckAutomaticPart -Definition $Definition)
    $every = { param([string]$Reason) [pscustomobject]@{ Part = [string[]]@(Add-LocalCheckRequiredPart -Definition $Definition -Part $automatic); Pester = [string[]]@($script:TestRoot); Source = $Reason } }
    $ref = (Resolve-GitBase -Path $Path -Base $Base).Ref
    $mergeBase = if ($Head) { Invoke-Git -Path $Path -ArgumentList @('merge-base', $ref, $Head) -OnFailure Null } else { $null }
    if (-not $mergeBase)
    {
        return & $every "$ref or the merge base with it was not found"
    }
    $diff = Invoke-Git -Path $Path -ArgumentList @('diff', '--name-only', '--no-renames', '--ignore-submodules=none', @($mergeBase)[0], $Head) -OnFailure Result -UnquotedPaths
    if ($diff.ExitCode -ne 0)
    {
        return & $every 'git could not list the changed paths'
    }
    $changed = @($diff.Output -split "`r?`n" | Where-Object { $_ -ne '' })
    if ($changed.Count -eq 0)
    {
        return & $every "the commit changes nothing against $ref"
    }

    $needs = @($changed | ForEach-Object { Get-LocalCheckPathNeed -Definition $Definition -Path $_ })
    $unmatched = @($needs | Where-Object { -not $_.Matched }).Count -gt 0
    $part = @(if ($unmatched) { $automatic } else { $needs | ForEach-Object { $_.Part } })
    $folder = @($needs | ForEach-Object { $_.Test } | Where-Object { $_ -like "$script:TestRoot/*" })
    $graphed = @($needs | Where-Object { 'All' -in $_.Test -or 'Graph' -in $_.Test } | ForEach-Object { $_.Path })
    if ($graphed.Count -gt 0)
    {
        $graph = Get-LocalCheckScriptGraph -Path $Path
        $folder += @(Get-LocalCheckTestFolder -Graph $graph -Changed $graphed)
        $hookScript = @(Get-LocalCheckHookScript -Path $Path)
        $reached = @($graphed) + @(Get-LocalCheckDependent -Graph $graph -Changed $graphed)
        if (-not $graph.Valid -or @($hookScript | Where-Object { $_ -in $reached }).Count -gt 0)
        {
            $part += 'hooks'
        }
    }
    if ($unmatched -or $script:TestRoot -in $folder -or @($needs | Where-Object { 'All' -in $_.Test }).Count -gt 0)
    {
        $folder = @($script:TestRoot)
    }
    $folder = [string[]]@($folder | Sort-Object -Unique)
    $part += @(Get-LocalCheckFolderPart -Folder $folder)

    return [pscustomobject]@{ Part = [string[]]@(Add-LocalCheckRequiredPart -Definition $Definition -Part $part); Pester = $folder; Source = "the change against $ref" }
}

function Resolve-LocalCheckRequest
{
    <#
    .SYNOPSIS
    What a run does for the names that -Part gives: the parts in the order of a run, the Pester folders, and where they came from.
    .DESCRIPTION
    pwsh -File passes -Part docs,build as one string, so each value is split at its commas.
    The name auto stands for the parts and folders that the change needs, and all for every part that does not wait for its name.
    A part brings the parts that it needs.
    A named pester runs every Pester folder, and a named docs every folder of the part docs.
    A name that is not a part, or no name at all, throws.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        $Definition,

        [Parameter(Mandatory)]
        [string]$Path,

        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Head,

        [Parameter(Mandatory)]
        [string]$Base,

        [AllowEmptyCollection()]
        [string[]]$Name = @()
    )

    $known = @($Definition.Part.Name)
    $names = @($Name | ForEach-Object { $_ -split ',' } | ForEach-Object { $_.Trim() } | Where-Object { $_ } | Select-Object -Unique)
    $unknown = @($names | Where-Object { $_ -notin @('all', 'auto') -and $_ -notin $known })
    if ($unknown.Count -gt 0 -or $names.Count -eq 0)
    {
        $waiting = @($Definition.Part | Where-Object { $_.OnRequest } | ForEach-Object { $_.Name })
        $except = if ($waiting.Count -gt 0) { " but $($waiting -join ' and ')" } else { '' }
        throw "-Part takes the parts $($known -join ', '), auto for what the change needs, or all for every part$except, as a list without spaces such as -Part docs,shell, but it got '$($Name -join ' ')'."
    }

    $part = @()
    $folder = @()
    $source = @()
    if ('auto' -in $names)
    {
        $needed = Get-LocalCheckNeededPart -Definition $Definition -Path $Path -Head $Head -Base $Base
        $part += $needed.Part
        $folder += $needed.Pester
        $source += $needed.Source
    }
    $explicit = @($names | Where-Object { $_ -ne 'auto' })
    if ($explicit.Count -gt 0)
    {
        $source += "$($explicit -join ', ') named with -Part"
        $asked = if ('all' -in $explicit) { $explicit + @(Get-LocalCheckAutomaticPart -Definition $Definition) } else { $explicit }
        $named = @(Add-LocalCheckRequiredPart -Definition $Definition -Part $asked)
        $part += $named
        if ('docs' -in $named -or 'pester' -in $named)
        {
            $folder = @($script:TestRoot)
        }
    }

    return [pscustomobject]@{ Part = [string[]]@(Select-LocalCheckPart -Definition $Definition -Part $part); Pester = [string[]]@($folder); Source = $source -join ', and ' }
}

function Get-LocalCheckMissingPart
{
    <#
    .SYNOPSIS
    The needed parts that a set of parts lacks, in the order of a run.
    #>
    [OutputType([string[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        $Definition,

        [AllowEmptyCollection()]
        [string[]]$Part = @(),

        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [string[]]$Needed
    )

    return [string[]]@(Select-LocalCheckPart -Definition $Definition -Part $Needed | Where-Object { $_ -notin $Part })
}

function Format-LocalCheckScope
{
    <#
    .SYNOPSIS
    The parts and Pester folders as one phrase for a message, such as: parts docs, build and Pester folders tests/scripts/GitCommand.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [AllowEmptyCollection()]
        [string[]]$Part = @(),

        [AllowEmptyCollection()]
        [string[]]$Folder = @()
    )

    $phrase = @()
    if (@($Part).Count -gt 0)
    {
        $phrase += "parts $(@($Part) -join ', ')"
    }
    if (@($Folder).Count -gt 0)
    {
        $phrase += "Pester folders $(@($Folder) -join ', ')"
    }

    return $phrase.Count -eq 0 ? 'nothing' : $phrase -join ' and '
}

Export-ModuleMember -Function Get-LocalCheckAutomaticPart, Select-LocalCheckPart, Add-LocalCheckRequiredPart, Get-LocalCheckPathNeed, Get-LocalCheckHookScript, Get-LocalCheckNeededPart, Resolve-LocalCheckRequest, Get-LocalCheckMissingPart, Format-LocalCheckScope
