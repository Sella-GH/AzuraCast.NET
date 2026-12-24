# The pinned PowerShell modules of the checks: the tool pins name the version of each, and a missing one is installed from the PowerShell Gallery.
# docs/500-operations/020-powershell-check.md describes it.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'LocalCheckTools.psm1')

function Get-PinnedModuleVersion
{
    <#
    .SYNOPSIS
    The pinned version of a module, from the tool pins.
    .DESCRIPTION
    A module without a pin throws the error ID ToolUnknown.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Name
    )

    return [string](Get-ToolPin -Name $Name).version
}

function Install-PinnedModule
{
    <#
    .SYNOPSIS
    Makes sure that the pinned version of a module is installed, from the PowerShell Gallery for the current user when it is not.
    .DESCRIPTION
    A failed install throws a WebException, which a step reports as a skip like a failed download.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Name
    )

    $version = Get-PinnedModuleVersion -Name $Name
    if (Get-Module -ListAvailable -FullyQualifiedName @{ ModuleName = $Name; RequiredVersion = $version })
    {
        return
    }
    try
    {
        Install-PSResource -Name $Name -Version $version -Repository PSGallery -Scope CurrentUser -TrustRepository -Quiet
    }
    catch
    {
        throw [System.Net.WebException]::new("The install of $Name $version failed: $($_.Exception.Message)")
    }
}

Export-ModuleMember -Function Get-PinnedModuleVersion, Install-PinnedModule
