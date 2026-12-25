# The calls that the history and the webhook capture make to a local AzuraCast: its API, its DJ account and the commands in its container.
# docs/200-development/095-seed-the-server.md and docs/200-development/085-record-webhook-payloads.md describe the runs.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$script:PasswordAlphabet = 'abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789'
$script:PasswordLength = 32

function New-AzuraCastCredential
{
    <#
    .SYNOPSIS
    A credential of the user name with a new random password of letters and digits.
    #>
    [OutputType([pscredential])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Username
    )

    $characters = [System.Security.Cryptography.RandomNumberGenerator]::GetString(
        $script:PasswordAlphabet, $script:PasswordLength)
    $password = [securestring]::new()
    foreach ($character in $characters.ToCharArray())
    {
        $password.AppendChar($character)
    }

    return [pscredential]::new($Username, $password)
}

function Invoke-AzuraCastApi
{
    <#
    .SYNOPSIS
    Calls the API of the server with its key and returns the answer.
    .DESCRIPTION
    Invoke-RestMethod returns a JSON list as one object, so the answer goes out through a variable, which sends a list item by item.
    #>
    [OutputType([object])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [uri]$BaseUrl,

        [Parameter(Mandatory)]
        [string]$ApiKey,

        [Parameter(Mandatory)]
        [string]$Method,

        [Parameter(Mandatory)]
        [string]$Path,

        [object]$Payload
    )

    $parameters = @{
        Method = $Method
        Uri = [uri]::new($BaseUrl, $Path)
        Headers = @{ 'X-API-Key' = $ApiKey }
        # PowerShell would send the key on to the target of a redirect
        MaximumRedirection = 0
        # The limits are wide, because they only have to end a call to a server that has stopped answering
        ConnectionTimeoutSeconds = 300
        OperationTimeoutSeconds = 300
    }
    if ($null -ne $Payload)
    {
        $parameters.Body = ConvertTo-Json -InputObject $Payload -Depth 5
        $parameters.ContentType = 'application/json'
    }

    $answer = Invoke-RestMethod @parameters
    return $answer
}

function Set-AzuraCastDj
{
    <#
    .SYNOPSIS
    Makes sure that the DJ account exists on the station and has the given password.
    .DESCRIPTION
    The account is created when it is missing, and its password is replaced when it exists, so a run never needs an old password.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [uri]$BaseUrl,

        [Parameter(Mandatory)]
        [string]$ApiKey,

        [Parameter(Mandatory)]
        [int]$StationId,

        [Parameter(Mandatory)]
        [pscredential]$Credential,

        [Parameter(Mandatory)]
        [string]$DisplayName
    )

    $server = @{ BaseUrl = $BaseUrl; ApiKey = $ApiKey }
    $username = $Credential.UserName
    $account = @{
        streamer_username = $username
        streamer_password = $Credential.GetNetworkCredential().Password
        display_name = $DisplayName
        is_active = $true
        enforce_schedule = $false
    }
    $streamers = @(Invoke-AzuraCastApi @server -Method Get -Path "api/station/$StationId/streamers")
    $existing = $streamers | Where-Object { $_.streamer_username -eq $username }
    if ($existing)
    {
        $path = "api/station/$StationId/streamer/$($existing.id)"
        $null = Invoke-AzuraCastApi @server -Method Put -Path $path -Payload $account
    }
    else
    {
        $null = Invoke-AzuraCastApi @server -Method Post -Path "api/station/$StationId/streamers" -Payload $account
    }
}

function Get-AzuraCastListenerCommand
{
    <#
    .SYNOPSIS
    The shell command of one listener that reads a mount for a number of seconds, for the container of the station.
    .DESCRIPTION
    Icecast-KH answers a Safari user agent with a redirect to the same mount, so the listener follows redirects, or the station never counts it.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Url,

        [Parameter(Mandatory)]
        [string]$UserAgent,

        [Parameter(Mandatory)]
        [int]$Seconds
    )

    return "curl -s -L -o /dev/null -m $Seconds -A '$UserAgent' '$Url'"
}

function Get-AzuraCastDjCommand
{
    <#
    .SYNOPSIS
    The shell command of a DJ that streams a tone for a number of seconds to the DJ port.
    .DESCRIPTION
    The encoder of the container cannot log in to the DJ port itself, so it writes MP3 at the speed of playing into a chunked PUT of curl.
    Curl ends the session after the time limit, so its time-out is the normal end.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscredential]$Credential,

        [Parameter(Mandatory)]
        [int]$Seconds,

        [int]$Port = 8005
    )

    $limit = $Seconds + 5
    $login = "$($Credential.UserName):$($Credential.GetNetworkCredential().Password)"
    return "timeout $limit sh -c `"ffmpeg -loglevel error -re -f lavfi -i sine=frequency=550:duration=$Seconds -c:a libmp3lame -b:a 128k -f mp3 - | curl -sS -m $limit -X PUT -T - -H 'Expect:' -u '$login' -H 'Content-Type: audio/mpeg' http://127.0.0.1:$Port/`""
}

function Assert-AzuraCastExitCode
{
    <#
    .SYNOPSIS
    Throws when the result of Invoke-Process has none of the allowed exit codes.
    .DESCRIPTION
    The message names the activity and not the arguments, because some of them hold the login of the DJ.
    #>
    [CmdletBinding()]
    param(
        [Parameter(Mandatory, ValueFromPipeline)]
        [pscustomobject]$Result,

        [Parameter(Mandatory)]
        [string]$Activity,

        [int[]]$AllowedExitCode = @(0)
    )

    process
    {
        if ($Result.ExitCode -notin $AllowedExitCode)
        {
            throw "Could not $Activity (exit code $($Result.ExitCode)): $($Result.Lines -join ' | ')"
        }
    }
}

Export-ModuleMember -Function New-AzuraCastCredential, Invoke-AzuraCastApi, Set-AzuraCastDj,
Get-AzuraCastListenerCommand, Get-AzuraCastDjCommand, Assert-AzuraCastExitCode
