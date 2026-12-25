# The pull request of the snapshot update: its body, and the commit, the push and the pull request itself.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'GitCommand.psm1')
Import-Module (Join-Path $PSScriptRoot 'GhCommand.psm1')
Import-Module (Join-Path $PSScriptRoot 'OpenApiDocument.psm1')

function New-PullRequestBody
{
    <#
    .SYNOPSIS
    The body of the pull request of the update: the versions, the changes of the patched documents, the patches that need a look and the fixtures to record again.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Context
    )

    $builder = [System.Text.StringBuilder]::new()
    $null = $builder.AppendLine('## What and why')
    $null = $builder.AppendLine()
    $null = $builder.AppendLine("Updates the OpenAPI snapshot from AzuraCast $($Context.OldVersion) to $($Context.NewVersion), so the library targets the AzuraCast ref named below.")
    $null = $builder.AppendLine()
    $source = switch ($Context.RefKind)
    {
        'tag' { "at the tag ``$($Context.Ref)``" }
        'branch' { "on the branch ``$($Context.Ref)``" }
        default { 'from a local file' }
    }
    $null = $builder.AppendLine("- Upstream commit: [$($Context.ShortCommit)]($($Context.CommitUrl)) of ``$($Context.UpstreamPath)`` $source")
    $null = $builder.AppendLine("- Snapshot version (``info.version``): ``$($Context.OldVersion)`` to ``$($Context.NewVersion)``")
    if ($Context.OldPrefix -ne $Context.NewPrefix)
    {
        $null = $builder.AppendLine("- ``VersionPrefix`` in ``Directory.Build.props``: ``$($Context.OldPrefix)`` to ``$($Context.NewPrefix)``")
    }
    else
    {
        $null = $builder.AppendLine("- ``VersionPrefix`` stays ``$($Context.NewPrefix)``")
    }
    $files = '- Files: `openapi/openapi.yml`, `openapi/upstream-commit.txt`'
    if ($Context.ModelsGenerated)
    {
        $places = "``$($Context.GeneratedLibraryDirectory)`` and ``$($Context.GeneratedContractFile)``"
        $changed = "$($Context.GeneratedFiles.Count) file(s) added, changed or deleted in $places"
        $null = $builder.AppendLine("$files, ``Directory.Build.props`` and the generated models ($changed)")
    }
    else
    {
        $null = $builder.AppendLine("$files and ``Directory.Build.props``")
        $null = $builder.AppendLine('- **The models are not generated,** because the generator refuses the patches below that have no match. Remove or correct them in this pull request and run the generator.')
    }
    $null = $builder.AppendLine()
    $null = $builder.AppendLine('### Changes of the patched documents')
    $null = $builder.AppendLine()
    $null = $builder.AppendLine("The summary and the changelog of ``oasdiff`` compare the old and the new snapshot after ``$($Context.PatchFile)`` is applied to both.")
    $null = $builder.AppendLine()
    $null = $builder.AppendLine('```yaml')
    $null = $builder.AppendLine($Context.Summary.TrimEnd())
    $null = $builder.AppendLine('```')
    $null = $builder.AppendLine()
    $null = $builder.AppendLine('<details>')
    $null = $builder.AppendLine('<summary>Changelog</summary>')
    $null = $builder.AppendLine()
    $null = $builder.AppendLine($Context.Changelog.TrimEnd())
    $null = $builder.AppendLine()
    $null = $builder.AppendLine('</details>')
    $null = $builder.AppendLine()
    $null = $builder.AppendLine('### Patches')
    $null = $builder.AppendLine()
    if ($Context.Unmatched.Count -eq 0 -and $Context.OtherWarnings.Count -eq 0)
    {
        $null = $builder.AppendLine("Every target of ``$($Context.PatchFile)`` matches in the old and in the new snapshot.")
    }
    else
    {
        $null = $builder.AppendLine("These targets of ``$($Context.PatchFile)`` need a look. A target that no longer matches may mean that AzuraCast fixed the defect, so the patch can go. The patched documents above were built without it.")
        $null = $builder.AppendLine()
        foreach ($entry in $Context.Unmatched) { $null = $builder.AppendLine("- No match in the $($entry.Document) snapshot: ``$($entry.Target)``") }
        foreach ($entry in $Context.OtherWarnings) { $null = $builder.AppendLine("- Warning for the $($entry.Document) snapshot: $($entry.Text)") }
    }
    $null = $builder.AppendLine()
    $null = $builder.AppendLine('### Recorded fixtures that need a new recording')
    $null = $builder.AppendLine()
    if ($Context.Fixtures.Count -eq 0)
    {
        $null = $builder.AppendLine("No recorded fixture under ``$($Context.FixtureDirectory)`` belongs to a changed operation.")
    }
    else
    {
        $null = $builder.AppendLine('These recordings belong to a changed operation and have to be recorded again against a server of the new version (docs/200-development/055-record-fixtures.md).')
        $null = $builder.AppendLine()
        foreach ($fixture in $Context.Fixtures) { $null = $builder.AppendLine("- ``$($fixture.File)``: ``$($fixture.Request)`` (operation ``$($fixture.Operation)``)") }
    }
    $null = $builder.AppendLine()
    $null = $builder.AppendLine('## Validation')
    $null = $builder.AppendLine()
    $null = $builder.AppendLine('Opened by `scripts/Update-OpenApiSnapshot.ps1`. The local check and the contract tests did not run, so the library may not build or pass its tests against the new version yet.')
    $null = $builder.AppendLine('A model that fails against the new document is fixed by a patch or a rule of the generator in this pull request before it merges, never by editing a generated file.')
    $null = $builder.AppendLine()
    $null = $builder.AppendLine('## Documentation')
    $null = $builder.AppendLine()
    $null = $builder.AppendLine('Documentation: not reviewed - step 9 of docs/500-operations/095-update-the-openapi-snapshot.md updates the mentions of the old version.')
    return $builder.ToString()
}

function Limit-Text
{
    <#
    .SYNOPSIS
    The text cut to a maximum length, with a note about the cut at its end.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Text,

        [Parameter(Mandatory)]
        [int]$Maximum
    )

    if ($Text.Length -le $Maximum)
    {
        return $Text
    }

    return $Text.Substring(0, $Maximum) + "`n`n(The changelog is cut here because it is too long for a pull request. Run oasdiff for the rest.)"
}

function Publish-Update
{
    <#
    .SYNOPSIS
    Commits the worktree, pushes the branch of the update and opens the pull request, or edits the open one.
    .DESCRIPTION
    The context holds the paths and names of the update besides what New-PullRequestBody reads: Root, Worktree, WorkDirectory, Branch, Title, CommitUrl, Body, GeneratedLibraryDirectory and GeneratedContractFile.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Context
    )

    $worktree = $Context.Worktree
    $title = $Context.Title
    $branch = $Context.Branch
    $generated = @($Context.GeneratedLibraryDirectory, $Context.GeneratedContractFile)
    $added = @('add', 'openapi', 'Directory.Build.props') + $generated
    $null = Invoke-Git -Path $worktree -ArgumentList $added
    $null = Invoke-Git -Path $worktree -ArgumentList @('commit', '--quiet', '-m', $title, '-m', "Upstream commit: $($Context.CommitUrl)")

    $remote = @(Invoke-Git -Path $Context.Root -ArgumentList @('ls-remote', 'origin', "refs/heads/$branch"))
    $expected = if ($remote.Count -gt 0) { ($remote[0] -split '\s+')[0] } else { '' }
    $lease = "--force-with-lease=refs/heads/${branch}:$expected"
    $push = @('push', '--quiet', '--no-follow-tags', 'origin', "HEAD:refs/heads/$branch", $lease)
    $null = Invoke-Git -Path $worktree -ArgumentList $push
    Write-Host "Pushed $branch."

    $bodyFile = Join-Path $Context.WorkDirectory 'pull-request-body.md'
    Write-LfFile -Path $bodyFile -Text $Context.Body
    # The filter of gh takes only the name of the branch, which a fork can use too
    $query = @(
        'pr', 'list', '--head', $branch, '--state', 'open', '--json', 'number,isCrossRepository'
        '--jq', '[.[] | select(.isCrossRepository | not)][0].number // empty'
    )
    $existing = Invoke-Gh -Path $Context.Root -ArgumentList $query
    if ($existing.ExitCode -ne 0)
    {
        throw "gh pr list failed: $($existing.Lines -join ' | ')"
    }
    # Lines ends with the error text, where gh writes hints of its own, so the number and the URL come from the output
    $number = $existing.Output
    if ($number)
    {
        $edit = @('pr', 'edit', $number, '--title', $title, '--body-file', $bodyFile)
        $result = Invoke-Gh -Path $Context.Root -ArgumentList $edit
        $verb = 'Updated'
    }
    else
    {
        $create = @(
            'pr', 'create', '--base', 'main', '--head', $branch, '--title', $title
            '--body-file', $bodyFile, '--label', 'area-models'
        )
        $result = Invoke-Gh -Path $Context.Root -ArgumentList $create
        $verb = 'Opened'
    }
    if ($result.ExitCode -ne 0)
    {
        throw "gh pr failed (exit code $($result.ExitCode)): $($result.Lines -join ' | ')"
    }
    $url = @($result.Output -split '\r?\n')[-1]
    Write-Host "$verb the pull request: $url"
}

Export-ModuleMember -Function New-PullRequestBody, Limit-Text, Publish-Update
