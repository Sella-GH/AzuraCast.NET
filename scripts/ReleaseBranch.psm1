# The newest release branch, which Test-Release.ps1 reads so that only a release from it publishes the site.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Test-NewestReleaseBranch
{
    <#
    .SYNOPSIS
    Whether a branch is release/<x.y.z> and no other release branch names a higher version.
    .DESCRIPTION
    The site shows one version, so a release of an older AzuraCast version leaves it to the newest release branch.
    A name in ReleaseBranch that is not release/<x.y.z> is left out, and Branch counts whether ReleaseBranch lists it or not.
    #>
    [OutputType([bool])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Branch,

        [AllowEmptyCollection()]
        [string[]]$ReleaseBranch = @()
    )

    $own = ConvertTo-ReleaseVersion $Branch
    if ($null -eq $own) { return $false }
    foreach ($name in $ReleaseBranch)
    {
        $other = ConvertTo-ReleaseVersion $name
        if ($null -ne $other -and $other -gt $own) { return $false }
    }
    return $true
}

function ConvertTo-ReleaseVersion
{
    [OutputType([version])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Name
    )

    if ($Name -match '^release/(\d+\.\d+\.\d+)$') { return [version]$Matches[1] }
    return $null
}

Export-ModuleMember -Function Test-NewestReleaseBranch
