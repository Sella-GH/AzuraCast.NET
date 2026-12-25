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

    if (-not $Operations -or -not (Test-Path -LiteralPath $Directory))
    {
        return @()
    }
    $patterns = foreach ($operation in $Operations)
    {
        $segments = foreach ($segment in [regex]::Split($ServerPrefix + $operation.Path, '(\{[^}]+\})'))
        {
            if ($segment -match '^\{[^}]+\}\z') { '[^/]+' } else { [regex]::Escape($segment) }
        }
        [pscustomobject]@{
            Method = $operation.Method
            Regex = [regex]::new('^' + ($segments -join '') + '\z')
            Operation = "$($operation.Method) $($operation.Path)"
        }
    }
    $files = Get-ChildItem -LiteralPath $Directory -Filter '*.json' | Sort-Object -Property Name -Culture 'en-US'
    $found = foreach ($file in $files)
    {
        $fixture = Get-Content -Raw -LiteralPath $file.FullName | ConvertFrom-Json
        if (-not $fixture.PSObject.Properties['method'] -or -not $fixture.PSObject.Properties['path'])
        {
            continue
        }
        $path = ([string]$fixture.path).Split('?')[0]
        $method = ([string]$fixture.method).ToUpperInvariant()
        $hit = $patterns |
            Where-Object { $_.Method -eq $method -and $_.Regex.IsMatch($path) } |
            Select-Object -First 1
        if ($hit)
        {
            $request = "$($fixture.method) $($fixture.path)"
            [pscustomobject]@{ File = $file.Name; Request = $request; Operation = $hit.Operation }
        }
    }

    return @($found)
}

Export-ModuleMember -Function Get-AffectedFixture
