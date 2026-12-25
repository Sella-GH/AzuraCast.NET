# The set-up that the Pester tests of the AzuraCast modules share. Dot-source it in the BeforeAll of a test file:
#   . (Join-Path $PSScriptRoot '../AzuraCastTestHelpers.ps1')
# Pester runs only *.Tests.ps1, so this file is not a test.

# A credential of the DJ account probe_dj with a password that the test knows
function script:New-TestCredential
{
    [CmdletBinding()]
    [OutputType([pscredential])]
    param([string]$Secret)

    $secure = [securestring]::new()
    foreach ($character in $Secret.ToCharArray())
    {
        $secure.AppendChar($character)
    }

    return [pscredential]::new('probe_dj', $secure)
}
