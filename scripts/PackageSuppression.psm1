# Checks which breaks of the public API the suppression file of the library hides: the local check calls it, and docs/500-operations/005-ci.md describes it.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

# The one version that may rename the area Public to PublicApi (docs/000-handbook/135-library-api.md#compatibility), and the members outside the area that the rename breaks
$script:RenameVersion = '0.24.3.2'
$script:RenameMember = @(
    'M:AzuraCast.Api.Account.IAzuraCastAccountApi.ListDashboardStationsAsync(AzuraCast.Api.Account.AzuraCastAccountListDashboardStationsQuery,System.Threading.CancellationToken)'
    'M:AzuraCast.Api.Account.IAzuraCastAccountApi.ListDashboardStationsPageAsync(AzuraCast.Api.AzuraCastPageRequest,AzuraCast.Api.Account.AzuraCastAccountListDashboardStationsQuery,System.Threading.CancellationToken)'
    'M:AzuraCast.Api.Admin.AzuraCastAdminRelay.get_Mounts'
    'M:AzuraCast.Api.IAzuraCastClient.get_Public'
    'M:AzuraCast.Api.Stations.AzuraCastStationProfile.get_Station'
    'M:AzuraCast.Api.Stations.Webhooks.AzuraCastWebhookPayload.Parse(System.ReadOnlySpan{System.Byte})'
    'M:AzuraCast.Api.Stations.Webhooks.AzuraCastWebhookPayload.ParseAsync(System.IO.Stream,System.Int64,System.Threading.CancellationToken)'
)

function Get-PackageSuppressionProblem
{
    <#
    .SYNOPSIS
    The suppressed breaks that the compatibility rules forbid, one line each, and nothing when there is none.
    .DESCRIPTION
    A new AzuraCast version may break the API, so the file may hold anything while the first three numbers of the version and the baseline differ.
    Within one AzuraCast version only a new member of an interface (CP0006) may be suppressed, except on IAzuraCastConnectionResolver, which applications implement.
    The version 0.24.3.2 may also hide the breaks of the rename of the area Public.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Path,

        [Parameter(Mandatory)]
        [string]$Version,

        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Baseline
    )

    if (-not (Test-Path -LiteralPath $Path))
    {
        return
    }
    $azuraCastVersion = Get-AzuraCastVersion $Version
    if ($azuraCastVersion -ne (Get-AzuraCastVersion $Baseline))
    {
        return
    }

    $document = [xml](Get-Content -Raw -LiteralPath $Path)
    $forbidden = foreach ($suppression in $document.SelectNodes('/Suppressions/Suppression'))
    {
        $id = "$($suppression.SelectSingleNode('DiagnosticId')?.InnerText)"
        $target = "$($suppression.SelectSingleNode('Target')?.InnerText)"
        if ($Version -eq $script:RenameVersion -and (Test-RenameBreak -Id $id -Target $target))
        {
            continue
        }
        # An entry without a target silences its error everywhere
        if ($id -ne 'CP0006' -or -not $target -or $target -match '^\w:AzuraCast\.Api\.IAzuraCastConnectionResolver\.')
        {
            "$id $target".TrimEnd()
        }
    }
    # The file holds an entry for each target framework
    foreach ($entry in $forbidden | Sort-Object -Unique -CaseSensitive -Culture 'en-US')
    {
        "$(Split-Path -Leaf $Path) hides a break within $azuraCastVersion ($entry)"
    }
}

function Test-RenameBreak
{
    [OutputType([bool])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Id,

        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Target
    )

    return ($Id -eq 'CP0001' -and $Target -clike 'T:AzuraCast.Api.Public.*') -or
    ($Id -eq 'CP0002' -and $Target -cin $script:RenameMember)
}

function Get-AzuraCastVersion
{
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyString()]
        [string]$Version
    )

    return ($Version -split '\.' | Select-Object -First 3) -join '.'
}

Export-ModuleMember -Function Get-PackageSuppressionProblem
