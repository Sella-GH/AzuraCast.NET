# The AzuraCast side of the snapshot update: the newest release tag, the commit of a tag or a branch, and the OpenAPI document at that commit.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'GitHubApi.psm1')
Import-Module (Join-Path $PSScriptRoot 'OpenApiDocument.psm1')

function Get-NewestStableTag
{
    <#
    .SYNOPSIS
    The name of the newest release tag of a repository, from the 100 newest tags.
    .DESCRIPTION
    AzuraCast publishes no GitHub releases, so its tags are the releases.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Repository,

        [Parameter(Mandatory)]
        [string]$WorkingDirectory
    )

    $tags = @(Invoke-GitHubApi -Uri "repos/$Repository/tags?per_page=100" -WorkingDirectory $WorkingDirectory)
    $tag = Select-NewestStableTag -Names @($tags | ForEach-Object { $_.name })
    if (-not $tag)
    {
        throw "no release tag found on $Repository"
    }

    return $tag
}

function ConvertTo-EscapedRef
{
    <#
    .SYNOPSIS
    The name of a tag or branch as a part of an address, in which its slashes stay.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Ref
    )

    return [uri]::EscapeDataString($Ref).Replace('%2F', '/')
}

function Test-UpstreamTag
{
    <#
    .SYNOPSIS
    Whether a name is a tag of a repository.
    #>
    [OutputType([bool])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Repository,

        [Parameter(Mandatory)]
        [string]$Ref,

        [Parameter(Mandatory)]
        [string]$WorkingDirectory
    )

    $refs = @(Invoke-GitHubApi -Uri "repos/$Repository/git/matching-refs/tags/$(ConvertTo-EscapedRef $Ref)" -WorkingDirectory $WorkingDirectory)

    return @($refs | Where-Object { $_.ref -ceq "refs/tags/$Ref" }).Count -gt 0
}

function Get-UpstreamCommit
{
    <#
    .SYNOPSIS
    The SHA of the commit that a tag or a branch of a repository stands for.
    .DESCRIPTION
    For a tag it is the commit of the tag.
    For a branch it is the newest commit of the branch that changed the file.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Repository,

        [Parameter(Mandatory)]
        [string]$Path,

        [Parameter(Mandatory)]
        [string]$Ref,

        [Parameter(Mandatory)]
        [string]$WorkingDirectory
    )

    if (Test-UpstreamTag -Repository $Repository -Ref $Ref -WorkingDirectory $WorkingDirectory)
    {
        $found = Invoke-GitHubApi -Uri "repos/$Repository/commits/$(ConvertTo-EscapedRef $Ref)" -WorkingDirectory $WorkingDirectory
        $sha = $found.sha
    }
    else
    {
        $commits = @(Invoke-GitHubApi -Uri "repos/$Repository/commits?path=$Path&sha=$(ConvertTo-EscapedRef $Ref)&per_page=1" -WorkingDirectory $WorkingDirectory)
        $sha = if ($commits.Count -gt 0) { $commits[0].sha } else { $null }
    }
    if ($sha -notmatch '^[0-9a-f]{40}$')
    {
        throw "no commit found for $Path at $Ref on $Repository"
    }

    return $sha
}

function Get-UpstreamDocument
{
    <#
    .SYNOPSIS
    The text of a file of a repository at a commit, downloaded into the work directory.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Repository,

        [Parameter(Mandatory)]
        [string]$Path,

        [Parameter(Mandatory)]
        [string]$Commit,

        [Parameter(Mandatory)]
        [string]$WorkDirectory
    )

    $file = Join-Path $WorkDirectory 'upstream-openapi.yml'
    Invoke-WebRequest -Uri "https://raw.githubusercontent.com/$Repository/$Commit/$Path" -OutFile $file

    return Read-NormalisedText -Path $file
}

Export-ModuleMember -Function Get-NewestStableTag, Test-UpstreamTag, Get-UpstreamCommit, Get-UpstreamDocument
