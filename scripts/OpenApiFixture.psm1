# The recorded fixtures that a changed operation affects.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Get-AffectedFixture
{
    <#
    .SYNOPSIS
    The recorded fixtures whose method and path (without the query) belong to a changed operation.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [AllowEmptyCollection()]
        [object[]]$Operations,

        [Parameter(Mandatory)]
        [string]$ServerPrefix,

        [Parameter(Mandatory)]
        [string]$Directory
    )

    if (-not $Operations -or -not (Test-Path $Directory))
    {
        return @()
    }
    $patterns = foreach ($operation in $Operations)
    {
        $segments = [regex]::Split($ServerPrefix + $operation.Path, '(\{[^}]+\})') | ForEach-Object { if ($_ -match '^\{[^}]+\}$') { '[^/]+' } else { [regex]::Escape($_) } }
        [pscustomobject]@{ Method = $operation.Method; Regex = [regex]::new('^' + ($segments -join '') + '$'); Operation = "$($operation.Method) $($operation.Path)" }
    }
    $found = foreach ($file in Get-ChildItem -Path $Directory -Filter '*.json' | Sort-Object Name)
    {
        $fixture = Get-Content -Raw -Path $file.FullName | ConvertFrom-Json
        if (-not $fixture.PSObject.Properties['method'] -or -not $fixture.PSObject.Properties['path'])
        {
            continue
        }
        $path = ([string]$fixture.path).Split('?')[0]
        $hit = $patterns | Where-Object { $_.Method -eq ([string]$fixture.method).ToUpperInvariant() -and $_.Regex.IsMatch($path) } | Select-Object -First 1
        if ($hit)
        {
            [pscustomobject]@{ File = $file.Name; Request = "$($fixture.method) $($fixture.path)"; Operation = $hit.Operation }
        }
    }

    return @($found)
}

Export-ModuleMember -Function Get-AffectedFixture
