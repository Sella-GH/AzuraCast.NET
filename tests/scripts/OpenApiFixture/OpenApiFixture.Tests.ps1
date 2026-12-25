#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'OpenApiFixture'

    function script:Set-Fixture
    {
        [CmdletBinding()]
        param([string]$Name, [hashtable]$Fixture)

        Set-RepositoryFile $script:Directory $Name ($Fixture | ConvertTo-Json -Depth 3)
    }

    function script:Get-TestFixture
    {
        [CmdletBinding()]
        [OutputType([object[]])]
        param([object[]]$Operations)

        return @(Get-AffectedFixture -Operations $Operations -ServerPrefix '/api' -Directory $script:Directory)
    }
}

Describe 'Get-AffectedFixture' {
    BeforeEach {
        $script:Directory = Join-Path $TestDrive ([guid]::NewGuid().ToString('N'))
        $null = New-Item -ItemType Directory -Path $script:Directory
    }

    It 'returns the file, the request and the operation of a fixture whose path fills in the parameters' {
        Set-Fixture 'song.json' @{ method = 'GET'; path = '/api/station/1/file/27' }

        $found = @(Get-TestFixture @([pscustomobject]@{ Method = 'GET'; Path = '/station/{station_id}/file/{id}' }))

        $found | Should-BeCollection -Count 1
        $found[0].File | Should-BeString 'song.json' -CaseSensitive
        $found[0].Request | Should-BeString 'GET /api/station/1/file/27' -CaseSensitive
        $found[0].Operation | Should-BeString 'GET /station/{station_id}/file/{id}' -CaseSensitive
    }

    It 'leaves out a fixture with <Case>' -ForEach @(
        @{ Case = 'another method'; Method = 'PUT'; Path = '/api/station/1' }
        @{ Case = 'a longer path'; Method = 'GET'; Path = '/api/station/1/files' }
        @{ Case = 'an empty parameter'; Method = 'GET'; Path = '/api/station/' }
        @{ Case = 'text before the server prefix'; Method = 'GET'; Path = '/proxy/api/station/1' }
        @{ Case = 'no server prefix'; Method = 'GET'; Path = '/station/1' }
    ) {
        Set-Fixture 'other.json' @{ method = $Method; path = $Path }

        Get-TestFixture @([pscustomobject]@{ Method = 'GET'; Path = '/station/{station_id}' }) | Should-BeCollection @()
    }

    It 'takes a dot of the path literally' {
        Set-Fixture 'document.json' @{ method = 'GET'; path = '/api/openapi.yml' }
        Set-Fixture 'other.json' @{ method = 'GET'; path = '/api/openapi-yml' }

        $found = Get-TestFixture @([pscustomobject]@{ Method = 'GET'; Path = '/openapi.yml' })
        $found.File | Should-BeCollection @('document.json')
    }

    It 'compares the path without the query and the method without its case, and reports the request as recorded' {
        Set-Fixture 'page.json' @{ method = 'get'; path = '/api/stations?page=2&next=/api/status' }

        $found = Get-TestFixture @([pscustomobject]@{ Method = 'GET'; Path = '/stations' })
        $found.Request | Should-BeString 'get /api/stations?page=2&next=/api/status' -CaseSensitive
    }

    It 'lists the fixtures by name, each once with the first operation that matches it' {
        Set-Fixture 'b.json' @{ method = 'GET'; path = '/api/station/first' }
        Set-Fixture 'a.json' @{ method = 'DELETE'; path = '/api/station/1' }

        $found = Get-TestFixture @(
            [pscustomobject]@{ Method = 'GET'; Path = '/station/first' }
            [pscustomobject]@{ Method = 'GET'; Path = '/station/{station_id}' }
            [pscustomobject]@{ Method = 'DELETE'; Path = '/station/{station_id}' }
        )

        $found.File | Should-BeCollection @('a.json', 'b.json')
        $found.Operation | Should-BeCollection @('DELETE /station/{station_id}', 'GET /station/first')
    }

    It 'skips a JSON file without a method or a path and a file with another extension' {
        Set-Fixture 'no-method.json' @{ path = '/api/status' }
        Set-Fixture 'no-path.json' @{ method = 'GET' }
        Set-Fixture 'status.json' @{ method = 'GET'; path = '/api/status' }
        Set-RepositoryFile $script:Directory 'status.txt' 'GET /api/status'

        $found = Get-TestFixture @([pscustomobject]@{ Method = 'GET'; Path = '/status' })
        $found.File | Should-BeCollection @('status.json')
    }

    It 'returns nothing without a changed operation' {
        Set-Fixture 'status.json' @{ method = 'GET'; path = '/api/status' }

        Get-TestFixture @() | Should-BeCollection @()
    }

    It 'returns nothing when the folder does not exist' {
        $script:Directory = Join-Path $script:Directory 'missing'

        Get-TestFixture @([pscustomobject]@{ Method = 'GET'; Path = '/status' }) | Should-BeCollection @()
    }
}
