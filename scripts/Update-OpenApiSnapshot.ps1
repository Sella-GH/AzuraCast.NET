#!/usr/bin/env pwsh
#Requires -Version 7.6

<#
.SYNOPSIS
Updates the OpenAPI snapshot to the newest stable AzuraCast release: downloads the document, and when it differs from openapi/openapi.yml, opens or updates the pull request of the branch `openapi/update`.

.DESCRIPTION
The commit of the newest stable release tag of AzuraCast (the highest version among the tags of three numbers, such as 0.24.1) is found, and web/static/openapi.yml at that commit is compared with the snapshot.
With -Ref the tag or branch is the one given instead: for a tag the commit of the tag, for a branch the newest commit of the branch that changed the file.
When they are equal the script reports it and changes nothing.
Otherwise it works in a separate git worktree of origin/main, so the working tree and the branch of the caller stay as they are:
it writes the new snapshot and its commit, sets VersionPrefix to info.version of the new document, which drops a fourth number, applies openapi/patches.yml to the old and the new snapshot, and compares the patched documents with oasdiff.
It then runs the model generator (tools/AzuraCast.NET.ModelGenerator) in the worktree, which reads the new snapshot and the patches of the worktree and rewrites the generated models of src/AzuraCast.NET and the type table of the library tests, so the pull request carries the models of the new version. A generator that stops (a new schema without a rule) stops the script.
It does not run while a patch has no match in the new document, because it refuses such a patch, and the pull request says so.
The pull request body lists the upstream commit, the versions, the changes, the patches that no longer match, the number of generated files that changed and the recorded fixtures that need a new recording.
The script never merges.
docs/500-operations/105-openapi-snapshot.md describes the script, its tools and the workflow that runs it.

.PARAMETER Ref
A tag or a branch of AzuraCast to take the document from, for example `0.24.0` to go back to an older release or `main` for the rolling document, which is not stable.
The default is the newest stable release tag.

.PARAMETER Source
Uses this local file instead of the download from AzuraCast, and is meant for tests of the script.

.PARAMETER SourceCommit
The commit named in the pull request and in openapi/upstream-commit.txt when -Source is used.

.PARAMETER PatchFile
The patch file, an OpenAPI Overlay document, with openapi/patches.yml as the default. The model generator always reads openapi/patches.yml of the worktree, but it does not run while a target of this file has no match in the new document.

.PARAMETER DryRun
Does everything except the commit, the push and the pull request, and writes the title and the body of the pull request to -PullRequestFile. -WhatIf does the same.

.PARAMETER PullRequestFile
Where a dry run writes the pull request title (first line) and body. The default is in the temporary folder, or in the work folder of LOCAL_CHECK_ROOT.

.EXAMPLE
pwsh scripts/Update-OpenApiSnapshot.ps1 -DryRun

.EXAMPLE
pwsh scripts/Update-OpenApiSnapshot.ps1

.EXAMPLE
pwsh scripts/Update-OpenApiSnapshot.ps1 -Ref 0.24.0 -DryRun
#>
[CmdletBinding(PositionalBinding = $false, SupportsShouldProcess)]
param(
    [string]$Ref,

    [string]$Source,

    [string]$SourceCommit = '0000000000000000000000000000000000000000 (local file)',

    [string]$PatchFile,

    [switch]$DryRun,

    [string]$PullRequestFile
)

[System.AppContext]::SetData('REGEX_DEFAULT_MATCH_TIMEOUT', [timespan]::FromSeconds(1))
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false

$Root = Split-Path -Parent $PSScriptRoot
Import-Module (Join-Path $PSScriptRoot 'GitCommand.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckStorage.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckTools.psm1')
Import-Module (Join-Path $PSScriptRoot 'OpenApiDocument.psm1')
Import-Module (Join-Path $PSScriptRoot 'OpenApiUpstream.psm1')
Import-Module (Join-Path $PSScriptRoot 'OpenApiComparison.psm1')
Import-Module (Join-Path $PSScriptRoot 'OpenApiFixture.psm1')
Import-Module (Join-Path $PSScriptRoot 'OpenApiGenerator.psm1')
Import-Module (Join-Path $PSScriptRoot 'OpenApiPullRequest.psm1')

$UpstreamRepository = 'AzuraCast/AzuraCast'
$UpstreamPath = 'web/static/openapi.yml'
$Branch = 'openapi/update'
$FixtureDirectory = 'tests/AzuraCast.NET.Tests/Fixtures'
$GeneratorProject = 'tools/AzuraCast.NET.ModelGenerator'
$GeneratedLibraryDirectory = 'src/AzuraCast.NET'
$GeneratedContractFile = 'tests/AzuraCast.NET.Tests/Contract/SchemaTypes.g.cs'
$MaximumBodyLength = 60000
$now = [System.TimeProvider]::System.GetLocalNow()
$suffix = [guid]::NewGuid().ToString('N').Substring(0, 6)
$folderName = 'azuracast-net-openapi-{0:yyyyMMdd-HHmmss}-{1}' -f $now, $suffix
$WorkDirectory = Join-Path (Initialize-LocalCheckWorkDirectory) $folderName

if (-not $DryRun -and -not $PSCmdlet.ShouldProcess("the branch $Branch on GitHub", 'Push the update and open its pull request'))
{
    $DryRun = $true
}
# A dry run still writes its own work folder, which the commands of this script would skip under -WhatIf
$WhatIfPreference = $false

function Write-Step
{
    [CmdletBinding()]
    param([string]$Message)

    Write-Host "==> $Message"
}

$worktreeCreated = $null
try
{
    $null = New-Item -ItemType Directory -Force -Path $WorkDirectory

    $snapshotPath = Join-Path $Root 'openapi/openapi.yml'
    if (-not (Test-Path -LiteralPath $snapshotPath)) { throw 'openapi/openapi.yml not found' }
    if (-not $PatchFile) { $PatchFile = Join-Path $Root 'openapi/patches.yml' }
    if (-not (Test-Path -LiteralPath $PatchFile)) { throw "patch file not found: $PatchFile" }
    $PatchFile = (Resolve-Path -LiteralPath $PatchFile).ProviderPath
    # The pull request is public, so it names a file outside the repository without its folder
    $patchName = [System.IO.Path]::GetRelativePath($Root, $PatchFile).Replace('\', '/')
    if ($patchName -cmatch '^\.\.' -or [System.IO.Path]::IsPathRooted($patchName))
    {
        $patchName = Split-Path -Leaf $PatchFile
    }

    Write-Step 'Fetching the AzuraCast document'
    if ($Source)
    {
        $commit = $SourceCommit
        $refKind = 'file'
        $newText = Read-NormalisedText -Path (Resolve-Path -LiteralPath $Source).ProviderPath
        Write-Host "Using the local file $Source"
    }
    else
    {
        $from = @{ Repository = $UpstreamRepository; WorkingDirectory = $Root }
        if (-not $Ref) { $Ref = Get-NewestStableTag @from }
        $refKind = if (Test-UpstreamTag @from -Ref $Ref) { 'tag' } else { 'branch' }
        $commit = Get-UpstreamCommit @from -Path $UpstreamPath -Ref $Ref
        $document = @{ Repository = $UpstreamRepository; Path = $UpstreamPath; Commit = $commit }
        $newText = Get-UpstreamDocument @document -WorkDirectory $WorkDirectory
        Write-Host "Upstream $refKind $Ref, commit $commit"
    }
    $oldText = Read-NormalisedText -Path $snapshotPath
    if ($newText -ceq $oldText)
    {
        Write-Host "The snapshot is up to date (version $(Get-DocumentVersion -Text $oldText))."
        exit 0
    }

    $oldVersion = Get-DocumentVersion -Text $oldText
    $newVersion = Get-DocumentVersion -Text $newText
    $shortCommit = $commit.Substring(0, [Math]::Min(7, $commit.Length))
    Write-Host "The document differs: $oldVersion to $newVersion."

    Write-Step 'Preparing the worktree of origin/main'
    $null = Invoke-Git -Path $Root -ArgumentList @('fetch', '--quiet', 'origin', 'main')
    $worktree = Join-Path $WorkDirectory 'worktree'
    $null = Invoke-Git -Path $Root -ArgumentList @('worktree', 'add', '--quiet', '--detach', $worktree, 'origin/main')
    $worktreeCreated = $worktree

    $baseSnapshot = Join-Path $worktree 'openapi/openapi.yml'
    if (-not (Test-Path -LiteralPath $baseSnapshot))
    {
        $message = 'origin/main has no openapi/openapi.yml. The snapshot is not merged yet'
        if ($DryRun) { Write-Warning $message } else { throw $message }
    }
    elseif ((Read-NormalisedText -Path $baseSnapshot) -cne $oldText)
    {
        $message = 'openapi/openapi.yml of this checkout differs from the one on origin/main. Update the checkout first'
        if ($DryRun) { Write-Warning $message } else { throw $message }
    }

    Write-Step 'Writing the new snapshot'
    Write-LfFile -Path (Join-Path $worktree 'openapi/openapi.yml') -Text $newText
    Write-LfFile -Path (Join-Path $worktree 'openapi/upstream-commit.txt') -Text "$commit`n"
    $propsPath = Join-Path $worktree 'Directory.Build.props'
    $oldPrefix = Get-VersionPrefix -Path $propsPath
    Set-VersionPrefix -Path $propsPath -Version $newVersion
    $newPrefix = Get-VersionPrefix -Path $propsPath
    Write-Host "VersionPrefix: $oldPrefix to $newPrefix"

    Write-Step 'Applying the patches to both snapshots'
    Restore-DotnetTool -WorkingDirectory $Root
    $patchedOld = Join-Path $WorkDirectory 'old.patched.yml'
    $patchedNew = Join-Path $WorkDirectory 'new.patched.yml'
    $overlay = @{ OverlayPath = $PatchFile; WorkingDirectory = $Root }
    $oldResult = Invoke-Overlay @overlay -InputPath $snapshotPath -OutputPath $patchedOld
    $newSnapshot = Join-Path $worktree 'openapi/openapi.yml'
    $newResult = Invoke-Overlay @overlay -InputPath $newSnapshot -OutputPath $patchedNew
    $unmatched = @(
        foreach ($target in $oldResult.Unmatched) { [pscustomobject]@{ Document = 'old'; Target = $target } }
        foreach ($target in $newResult.Unmatched) { [pscustomobject]@{ Document = 'new'; Target = $target } }
    )
    $otherWarnings = @(
        foreach ($text in $oldResult.OtherWarnings) { [pscustomobject]@{ Document = 'old'; Text = $text } }
        foreach ($text in $newResult.OtherWarnings) { [pscustomobject]@{ Document = 'new'; Text = $text } }
    )
    foreach ($entry in $unmatched)
    {
        Write-Warning "patch target without a match in the $($entry.Document) snapshot: $($entry.Target)"
    }

    Write-Step 'Comparing the patched documents'
    $oasdiff = Install-PinnedTool -Name oasdiff
    $flags = @('--include-path-params')
    $comparison = @{ Oasdiff = $oasdiff; WorkingDirectory = $Root }
    $documents = @($patchedOld, $patchedNew)
    $summary = Invoke-Oasdiff @comparison -Arguments (@('summary') + $flags + $documents)
    $markdown = @('changelog') + $flags + @('--format', 'markdown') + $documents
    $changelog = Invoke-Oasdiff @comparison -Arguments $markdown
    $json = @('changelog') + $flags + @('--format', 'json') + $documents
    $changelogJson = Invoke-Oasdiff @comparison -Arguments $json
    # The headings move two levels down, below those of the body of the pull request
    $lines = foreach ($line in $changelog -split "`n")
    {
        if ($line -match '^#') { "##$line" } else { $line }
    }
    $changelog = $lines -join "`n"
    $operations = @(Get-ChangedOperation -ChangelogJson $changelogJson)
    $serverPrefix = Get-ServerPathPrefix -Text $newText
    $fixtureRoot = Join-Path $Root $FixtureDirectory
    $fixtures = @(Get-AffectedFixture -Operations $operations -ServerPrefix $serverPrefix -Directory $fixtureRoot)
    Write-Host "$($operations.Count) changed operation(s), $($fixtures.Count) fixture(s) to record again."

    Write-Step 'Generating the models'
    # The generator refuses a patch without a match, and only a reviewer of the pull request can say whether AzuraCast fixed the defect
    $modelsGenerated = $newResult.Unmatched.Count -eq 0
    $generated = @()
    if ($modelsGenerated)
    {
        $generator = @{
            Worktree = $worktree
            Project = $GeneratorProject
            GeneratedPath = @($GeneratedLibraryDirectory, $GeneratedContractFile)
        }
        $generated = @(Invoke-ModelGenerator @generator)
        Write-Host "$($generated.Count) generated file(s) added, changed or deleted."
    }
    else
    {
        $reason = 'The models are not generated, because the generator refuses a patch without a match.'
        Write-Warning "$reason Correct openapi/patches.yml on the branch of the update and run the generator there"
    }

    $title = "Update the OpenAPI snapshot to AzuraCast $newVersion ($shortCommit)"
    $context = [pscustomobject]@{
        Root = $Root
        Worktree = $worktree
        WorkDirectory = $WorkDirectory
        Branch = $Branch
        Title = $title
        CommitUrl = "https://github.com/$UpstreamRepository/commit/$commit"
        ShortCommit = $shortCommit
        Ref = $Ref
        RefKind = $refKind
        OldVersion = $oldVersion
        NewVersion = $newVersion
        OldPrefix = $oldPrefix
        NewPrefix = $newPrefix
        Summary = $summary
        Changelog = ''
        PatchFile = $patchName
        Unmatched = $unmatched
        OtherWarnings = $otherWarnings
        Fixtures = $fixtures
        ModelsGenerated = $modelsGenerated
        GeneratedFiles = $generated
        Body = ''
        UpstreamPath = $UpstreamPath
        FixtureDirectory = $FixtureDirectory
        GeneratedLibraryDirectory = $GeneratedLibraryDirectory
        GeneratedContractFile = $GeneratedContractFile
    }
    if ($commit -notmatch '^[0-9a-f]{40}\z')
    {
        $context.CommitUrl = "https://github.com/$UpstreamRepository/commits/main/$UpstreamPath"
    }
    # The changelog takes the room that the other parts of the body leave
    $rest = (New-PullRequestBody -Context $context).Length
    $context.Changelog = Limit-Text -Text $changelog -Maximum ([Math]::Max(1000, $MaximumBodyLength - $rest))
    $context.Body = New-PullRequestBody -Context $context

    if ($DryRun)
    {
        if (-not $PullRequestFile)
        {
            $PullRequestFile = Join-Path (Initialize-LocalCheckWorkDirectory) 'azuracast-net-openapi-pull-request.md'
        }
        # .NET resolves a relative path against the folder of the process, and a bare file name has no parent folder to create
        $PullRequestFile = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($PullRequestFile)
        Write-LfFile -Path $PullRequestFile -Text ("$title`n`n" + $context.Body)
        Write-Step 'Dry run: nothing is committed, pushed or opened'
        Write-Host "Title and body of the pull request: $PullRequestFile"
        $stat = @('diff', '--stat', '--', 'openapi', 'Directory.Build.props')
        Write-Host ((Invoke-Git -Path $worktree -ArgumentList $stat) -join "`n")
        $change = @('diff', '-U0', '--', 'Directory.Build.props')
        Write-Host ((Invoke-Git -Path $worktree -ArgumentList $change) -join "`n")
    }
    else
    {
        Write-Step 'Committing and opening the pull request'
        Publish-Update -Context $context
    }
    exit 0
}
catch
{
    Write-Host "Failed: $($_.Exception.Message)"
    exit 1
}
finally
{
    if ($worktreeCreated)
    {
        $remove = @('worktree', 'remove', '--force', $worktreeCreated)
        $null = Invoke-Git -Path $Root -ArgumentList $remove -OnFailure Result
        $null = Invoke-Git -Path $Root -ArgumentList @('worktree', 'prune') -OnFailure Result
    }
    if (Test-Path -LiteralPath $WorkDirectory)
    {
        Remove-Item -Recurse -Force -LiteralPath $WorkDirectory -ErrorAction Continue
    }
}
