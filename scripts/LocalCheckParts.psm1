# Chooses what a run of the local check does: the parts that -Part names, and the parts and Pester folders that a change needs.
# The definition of LocalCheckDefinition.psm1 holds the parts and the path rules, LocalCheckTestGraph.psm1 finds the Pester folders, and docs/500-operations/030-local-check.md#which-parts-run describes the choice.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'GitBase.psm1')
Import-Module (Join-Path $PSScriptRoot 'GitCommand.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckPester.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckRecord.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckTestGraph.psm1')

$script:TestRoot = 'tests/scripts'

# The documents, whose test folders do not run in the Linux container too, because a text runs nothing that differs between the systems
$script:Document = @('docs/*', '*.md')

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
        [pscustomobject]$Definition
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
        [pscustomobject]$Definition,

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
        [pscustomobject]$Definition,

        [AllowEmptyCollection()]
        [string[]]$Part = @()
    )

    $found = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
    $queue = [System.Collections.Generic.Queue[string]]::new([string[]]$Part)
    $needs = @{}
    foreach ($entry in $Definition.Part)
    {
        $needs[$entry.Name] = $entry.Needs
    }
    while ($queue.Count -gt 0)
    {
        $name = $queue.Dequeue()
        if ($found.Add($name))
        {
            foreach ($need in $needs[$name])
            {
                $queue.Enqueue($need)
            }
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
    -like is case-insensitive, and its * spans a slash.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Path, Matched, which is false when no rule matches, Part, the parts of the matching rules, and Test, the choices of the Pester folders: All, Graph and folders of tests/scripts.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Definition,

        [Parameter(Mandatory)]
        [string]$Path
    )

    $hits = @($Definition.Path | Where-Object {
            @($_.Pattern | Where-Object { $Path -like $_ }).Count -gt 0 -and
            @($_.Exclude | Where-Object { $Path -like $_ }).Count -eq 0
        })

    return [pscustomobject]@{
        Path = $Path
        Matched = $hits.Count -gt 0
        Part = [string[]]@(Select-LocalCheckPart -Definition $Definition -Part @(foreach ($hit in $hits) { $hit.Part }))
        Test = [string[]]@(@(foreach ($hit in $hits) { $hit.Test }) |
                Sort-Object -Culture 'en-US' -CaseSensitive -Unique)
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
        [string]$Root
    )

    $script = foreach ($hook in Get-ChildItem -LiteralPath (Join-Path $Root '.githooks') -File -ErrorAction Ignore)
    {
        foreach ($match in [regex]::Matches([System.IO.File]::ReadAllText($hook.FullName), 'scripts/([A-Za-z0-9._-]+\.ps1)'))
        {
            "scripts/$($match.Groups[1].Value)"
        }
    }

    return [string[]]@($script | Sort-Object -Culture 'en-US' -CaseSensitive -Unique)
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
    Test folders bring the part linux, unless only documents ask for them.
    A test folder whose files, and all files that they use, were checked in this state is left out, as Select-OpenTestFolder of LocalCheckRecord.psm1 says.
    An empty change, a missing base and a git that cannot list the paths need every automatic part and every folder, and so does a path that no rule matches.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Part, in the order of a run, Pester, the folders of tests/scripts that the change needs, tests/scripts for all of them, and Source, a phrase that says why.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Definition,

        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Head,

        [Parameter(Mandatory)]
        [string]$Base
    )

    $automatic = @(Get-LocalCheckAutomaticPart -Definition $Definition)
    $every = {
        param([string]$Reason)
        [pscustomobject]@{
            Part = [string[]]@(Add-LocalCheckRequiredPart -Definition $Definition -Part $automatic)
            Pester = [string[]]@($script:TestRoot)
            Source = $Reason
        }
    }
    $ref = (Resolve-GitBase -Path $Root -Base $Base).Ref
    $mergeBase = if ($Head) { Invoke-Git -Path $Root -ArgumentList @('merge-base', $ref, $Head) -OnFailure Null }
    else { $null }
    if (-not $mergeBase)
    {
        return & $every "$ref or the merge base with it was not found"
    }
    $comparison = @('diff', '--name-only', '--no-renames', '--ignore-submodules=none', @($mergeBase)[0], $Head)
    $diff = Invoke-Git -Path $Root -ArgumentList $comparison -OnFailure Result -UnquotedPaths
    if ($diff.ExitCode -ne 0)
    {
        return & $every 'git could not list the changed paths'
    }
    $changed = @($diff.Output -split "`r?`n" | Where-Object { $_ -ne '' })
    if ($changed.Count -eq 0)
    {
        return & $every "the commit changes nothing against $ref"
    }

    $needs = @(foreach ($path in $changed) { Get-LocalCheckPathNeed -Definition $Definition -Path $path })
    $unmatched = @($needs | Where-Object { -not $_.Matched }).Count -gt 0
    $part = [System.Collections.Generic.List[string]]::new()
    $part.AddRange([string[]]@(if ($unmatched) { $automatic } else { foreach ($need in $needs) { $need.Part } }))
    $named = [string[]]@(@(foreach ($need in $needs) { $need.Test }) | Where-Object { $_ -like "$script:TestRoot/*" })
    $folder = [System.Collections.Generic.List[string]]::new($named)
    $graphed = @($needs | Where-Object { 'All' -in $_.Test -or 'Graph' -in $_.Test } | ForEach-Object { $_.Path })
    if ($graphed.Count -gt 0)
    {
        $graph = Get-LocalCheckScriptGraph -Root $Root
        $folder.AddRange([string[]]@(Get-LocalCheckTestFolder -Graph $graph -Changed $graphed))
        $hookScript = @(Get-LocalCheckHookScript -Root $Root)
        $reached = @($graphed) + @(Get-LocalCheckDependent -Graph $graph -Changed $graphed)
        if (-not $graph.Valid -or @($hookScript | Where-Object { $_ -in $reached }).Count -gt 0)
        {
            $part.Add('hooks')
        }
    }
    $forAll = @($needs | Where-Object { 'All' -in $_.Test } | ForEach-Object { $_.Path })
    $everyFolder = $unmatched -or $script:TestRoot -in $folder -or $forAll.Count -gt 0
    $pester = [string[]]@(
        if ($everyFolder) { $script:TestRoot } else { $folder | Sort-Object -Culture 'en-US' -CaseSensitive -Unique })
    $source = "the change against $ref"
    # Any test may depend on a path that the graph does not know, and the record says nothing about such a path
    $isKnown = -not $unmatched -and $graphed.Count -gt 0 -and
    @($forAll | Where-Object { -not $graph.Node.ContainsKey($_) }).Count -eq 0
    if ($isKnown)
    {
        $open = [string[]]@(Select-OpenTestFolder -Graph $graph -Folders $pester -Named $named)
        if (@(Get-LocalCheckMissingFolder -Folders $open -Needed $pester).Count -gt 0)
        {
            $source += ', without the test folders whose files were checked in this state'
        }
        $pester = $open
    }
    $beyondDocument = @($needs | Where-Object {
            $path = $_.Path
            @($_.Test -like "$script:TestRoot/*").Count -gt 0 -and
            @($script:Document | Where-Object { $path -like $_ }).Count -eq 0
        })
    $onLinux = $unmatched -or $graphed.Count -gt 0 -or $beyondDocument.Count -gt 0
    $part.AddRange([string[]]@(
            Get-LocalCheckFolderPart -Folders $pester | Where-Object { $onLinux -or $_ -ne 'linux' }))

    return [pscustomobject]@{
        Part = [string[]]@(Add-LocalCheckRequiredPart -Definition $Definition -Part $part)
        Pester = $pester
        Source = $source
    }
}

function Resolve-LocalCheckRequest
{
    <#
    .SYNOPSIS
    What a run does for the names that -Part gives.
    .DESCRIPTION
    pwsh -File passes -Part docs,build as one string, so each value is split at its commas.
    The name auto stands for the parts and folders that the change needs, and all for every part that does not wait for its name.
    A part brings the parts that it needs.
    A named pester runs every Pester folder, and a named docs every folder of the part docs.
    A named linux takes the folders of the other parts, and without one it throws, because the run would pass without a test.
    A name that is not a part, or no name at all, throws too.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Part, in the order of a run, Pester, the folders of tests/scripts to run, and Source, a phrase that says where they came from.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Definition,

        [Parameter(Mandatory)]
        [string]$Root,

        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Head,

        [Parameter(Mandatory)]
        [string]$Base,

        [AllowEmptyCollection()]
        [string[]]$Part = @()
    )

    $known = @($Definition.Part.Name)
    $names = @(@(foreach ($value in $Part) { foreach ($name in $value -split ',') { $name.Trim() } }) |
            Where-Object { $_ } | Select-Object -Unique)
    $unknown = @($names | Where-Object { $_ -notin @('all', 'auto') -and $_ -notin $known })
    if ($unknown.Count -gt 0 -or $names.Count -eq 0)
    {
        $waiting = @($Definition.Part | Where-Object { $_.OnRequest } | ForEach-Object { $_.Name })
        $except = if ($waiting.Count -gt 0) { " but $($waiting -join ' and ')" } else { '' }
        throw "-Part takes the parts $($known -join ', '), auto for what the change needs, or all for every part$except, as a list without spaces such as -Part docs,shell, but it got '$($Part -join ' ')'."
    }

    $chosen = [System.Collections.Generic.List[string]]::new()
    $folder = [System.Collections.Generic.List[string]]::new()
    $source = [System.Collections.Generic.List[string]]::new()
    if ('auto' -in $names)
    {
        $needed = Get-LocalCheckNeededPart -Definition $Definition -Root $Root -Head $Head -Base $Base
        $chosen.AddRange([string[]]@($needed.Part))
        $folder.AddRange([string[]]@($needed.Pester))
        $source.Add($needed.Source)
    }
    $explicit = @($names | Where-Object { $_ -ne 'auto' })
    if ($explicit.Count -gt 0)
    {
        $source.Add("$($explicit -join ', ') named with -Part")
        $asked = if ('all' -in $explicit) { $explicit + @(Get-LocalCheckAutomaticPart -Definition $Definition) }
        else { $explicit }
        $named = @(Add-LocalCheckRequiredPart -Definition $Definition -Part $asked)
        $chosen.AddRange([string[]]$named)
        if ('docs' -in $named -or 'pester' -in $named)
        {
            $folder.Clear()
            $folder.Add($script:TestRoot)
        }
        if ('linux' -in $named -and $folder.Count -eq 0)
        {
            throw "The part linux runs the test folders of the parts docs and pester, and '-Part $($names -join ',')' brings none. Name one of them too, as in -Part pester,linux."
        }
    }

    return [pscustomobject]@{
        Part = [string[]]@(Select-LocalCheckPart -Definition $Definition -Part $chosen)
        Pester = [string[]]@($folder)
        Source = $source -join ', and '
    }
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
        [pscustomobject]$Definition,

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
        [string[]]$Folders = @()
    )

    $phrase = [System.Collections.Generic.List[string]]::new()
    if (@($Part).Count -gt 0)
    {
        $phrase.Add("parts $(@($Part) -join ', ')")
    }
    if (@($Folders).Count -gt 0)
    {
        $phrase.Add("Pester folders $(@($Folders) -join ', ')")
    }

    return $phrase.Count -eq 0 ? 'nothing' : $phrase -join ' and '
}

Export-ModuleMember -Function Get-LocalCheckAutomaticPart, Select-LocalCheckPart, Add-LocalCheckRequiredPart,
Get-LocalCheckPathNeed, Get-LocalCheckHookScript, Get-LocalCheckNeededPart, Resolve-LocalCheckRequest,
Get-LocalCheckMissingPart, Format-LocalCheckScope
