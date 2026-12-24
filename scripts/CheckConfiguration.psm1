# The configuration of the checks in one repository: scripts/checks.json, which belongs to the project, with the defaults of the keys that it leaves out.
# docs/500-operations/010-text-checks.md#the-configuration describes every key.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$script:ConfigurationPath = 'scripts/checks.json'
$script:Keys = @{
    documentation = @('exclude', 'unnumbered')
    conventions = @('rules', 'exempt', 'diagnostics')
    frameworkFirst = @('code')
}

function Stop-CheckConfiguration
{
    <#
    .SYNOPSIS
    Throws the error of a configuration that cannot be used.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Message
    )

    throw [System.IO.InvalidDataException]::new("$script:ConfigurationPath $Message")
}

function Get-CheckConfigurationList
{
    <#
    .SYNOPSIS
    The list of non-empty strings under a key of a section, or the default when the section or the key is missing.
    #>
    [OutputType([string[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [System.Collections.IDictionary]$Section,

        [Parameter(Mandatory)]
        [string]$Name,

        [Parameter(Mandatory)]
        [string]$Key,

        [AllowEmptyCollection()]
        [string[]]$Default = @()
    )

    if (-not $Section.Contains($Key))
    {
        return $Default
    }

    $value = $Section[$Key]
    if ($value -isnot [System.Collections.IList] -or @($value | Where-Object { $_ -isnot [string] -or $_ -eq '' }).Count -gt 0)
    {
        Stop-CheckConfiguration -Message "needs a list of non-empty strings in $Name.$Key."
    }

    return [string[]]@($value)
}

function Get-CheckConfiguration
{
    <#
    .SYNOPSIS
    The configuration of the checks for a repository, with the default of every key that scripts/checks.json leaves out, or of all of them without the file.
    .DESCRIPTION
    Documentation has Exclude, the globs of the documents that the documentation check skips, and Unnumbered, the globs of the documents that need no number.
    Conventions has Rules, the optional rules that are switched on, Exempt, an ordinal dictionary from a rule or * to its globs, and Diagnostics, the globs of the analyser sources.
    FrameworkFirst has Code, the globs of the paths that count as code.
    A key that starts with $ is a comment, and any other unknown key and a value of the wrong kind throw an InvalidDataException.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root
    )

    $data = [ordered]@{}
    $file = Join-Path $Root $script:ConfigurationPath
    if (Test-Path -LiteralPath $file -PathType Leaf)
    {
        try
        {
            $data = [System.IO.File]::ReadAllText($file) | ConvertFrom-Json -AsHashtable -NoEnumerate
        }
        catch
        {
            Stop-CheckConfiguration -Message "is not valid JSON: $($_.Exception.Message)"
        }
        if ($data -isnot [System.Collections.IDictionary])
        {
            Stop-CheckConfiguration -Message 'must hold a JSON object.'
        }
    }

    $sections = @{}
    foreach ($name in $script:Keys.Keys)
    {
        $sections[$name] = if ($data.Contains($name)) { $data[$name] } else { @{} }
        if ($sections[$name] -isnot [System.Collections.IDictionary])
        {
            Stop-CheckConfiguration -Message "needs an object in $name."
        }
        foreach ($key in $sections[$name].Keys)
        {
            if ($script:Keys[$name] -cnotcontains $key -and -not $key.StartsWith('$'))
            {
                Stop-CheckConfiguration -Message "has the unknown key $name.$key. The keys are $($script:Keys[$name] -join ', ')."
            }
        }
    }
    foreach ($name in $data.Keys)
    {
        if ($script:Keys.Keys -cnotcontains $name -and -not $name.StartsWith('$'))
        {
            Stop-CheckConfiguration -Message "has the unknown key $name. The keys are $(@($script:Keys.Keys | Sort-Object) -join ', ')."
        }
    }

    $exempt = [System.Collections.Generic.Dictionary[string, string[]]]::new([System.StringComparer]::Ordinal)
    if ($sections.conventions.Contains('exempt'))
    {
        $entries = $sections.conventions['exempt']
        if ($entries -isnot [System.Collections.IDictionary])
        {
            Stop-CheckConfiguration -Message 'needs an object from a rule to its globs in conventions.exempt.'
        }
        foreach ($rule in @($entries.Keys | Where-Object { -not $_.StartsWith('$') }))
        {
            $exempt[$rule] = [string[]]@(Get-CheckConfigurationList -Section $entries -Name 'conventions.exempt' -Key $rule)
        }
    }

    return [pscustomobject]@{
        Documentation = [pscustomobject]@{
            Exclude = [string[]]@(Get-CheckConfigurationList -Section $sections.documentation -Name 'documentation' -Key 'exclude')
            Unnumbered = [string[]]@(Get-CheckConfigurationList -Section $sections.documentation -Name 'documentation' -Key 'unnumbered')
        }
        Conventions = [pscustomobject]@{
            Rules = [string[]]@(Get-CheckConfigurationList -Section $sections.conventions -Name 'conventions' -Key 'rules')
            Exempt = $exempt
            Diagnostics = [string[]]@(Get-CheckConfigurationList -Section $sections.conventions -Name 'conventions' -Key 'diagnostics')
        }
        FrameworkFirst = [pscustomobject]@{
            Code = [string[]]@(Get-CheckConfigurationList -Section $sections.frameworkFirst -Name 'frameworkFirst' -Key 'code' -Default @('src/**', 'tests/**', 'tools/**', 'samples/**', 'scripts/**', 'Directory.*.props', 'Directory.*.targets'))
        }
    }
}

Export-ModuleMember -Function Get-CheckConfiguration
