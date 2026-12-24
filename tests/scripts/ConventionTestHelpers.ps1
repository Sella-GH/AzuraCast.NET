# The set-up that the conventions tests share. Dot-source it after TestHelpers.ps1 in the BeforeAll of a test file.
# Pester runs only *.Tests.ps1, so this file is not a test.

$script:ConventionScript = Join-Path $script:Scripts 'Test-Conventions.ps1'

function script:Get-Rule([string]$Repository, [hashtable]$Option = @{ All = $true })
{
    <#
    .SYNOPSIS
    The findings of a whole check of a repository, as path:line:rule.
    #>
    return @(Get-Finding $Repository $Option | ForEach-Object { "$($_.Path):$($_.Line):$($_.Rule)" })
}

# The characters that the rules look for and the waiver are built here, so that this file holds none of them
$script:Dash = [string][char]0x2014
$script:Allow = 'conventions-check:' + ' allow'

function script:Set-CheckConfigurationFile([string]$Repository, [hashtable]$Configuration)
{
    <#
    .SYNOPSIS
    Writes scripts/checks.json of a repository.
    #>
    Set-RepositoryFile $Repository 'scripts/checks.json' (ConvertTo-Json -InputObject $Configuration -Depth 5 -Compress)
}

function script:New-RuleRepository([string]$Rule, [string]$Name, [hashtable]$File = @{})
{
    <#
    .SYNOPSIS
    A repository like New-Repository with one of the optional rules switched on.
    #>
    $repository = New-Repository $Name $File
    Set-CheckConfigurationFile $repository @{ conventions = @{ rules = @($Rule) } }

    return $repository
}

function script:Get-Finding([string]$Repository, [hashtable]$Option = @{ All = $true })
{
    <#
    .SYNOPSIS
    The findings of a whole check of a repository.
    #>
    return @((Invoke-ConventionCheck -Path $Repository -Base main @Option).Findings)
}
