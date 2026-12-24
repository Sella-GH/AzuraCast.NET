BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    Import-ScriptModule 'CheckConfiguration'

    function script:Read-Configuration([string]$Json)
    {
        $root = Join-Path $TestDrive ([guid]::NewGuid().ToString('N'))
        New-Item -ItemType Directory -Path (Join-Path $root 'scripts') -Force | Out-Null
        if ($Json)
        {
            [System.IO.File]::WriteAllText((Join-Path $root 'scripts/checks.json'), $Json)
        }

        return Get-CheckConfiguration -Root $root
    }
}

Describe 'Get-CheckConfiguration' {
    It 'returns the defaults without the file' {
        $configuration = Read-Configuration ''

        $configuration.Documentation.Exclude | Should-BeCollection @()
        $configuration.Documentation.Unnumbered | Should-BeCollection @()
        $configuration.Conventions.Rules | Should-BeCollection @()
        $configuration.Conventions.Exempt.Count | Should-Be 0
        $configuration.Conventions.Diagnostics | Should-BeCollection @()
        $configuration.FrameworkFirst.Code | Should-BeCollection @('src/**', 'tests/**', 'tools/**', 'samples/**', 'scripts/**', 'Directory.*.props', 'Directory.*.targets')
    }

    It 'reads every key' {
        $configuration = Read-Configuration '{
            "documentation": { "exclude": ["docs/old/**"], "unnumbered": ["docs/site/**"] },
            "conventions": { "rules": ["xml-remarks"], "exempt": { "*": ["data/**"], "dash": ["a.md", "b.md"] }, "diagnostics": ["src/Analyzers/**"] },
            "frameworkFirst": { "code": ["app/**"] }
        }'

        $configuration.Documentation.Exclude | Should-BeCollection @('docs/old/**')
        $configuration.Documentation.Unnumbered | Should-BeCollection @('docs/site/**')
        $configuration.Conventions.Rules | Should-BeCollection @('xml-remarks')
        $configuration.Conventions.Exempt['*'] | Should-BeCollection @('data/**')
        $configuration.Conventions.Exempt['dash'] | Should-BeCollection @('a.md', 'b.md')
        $configuration.Conventions.Diagnostics | Should-BeCollection @('src/Analyzers/**')
        $configuration.FrameworkFirst.Code | Should-BeCollection @('app/**')
    }

    It 'takes a key that starts with a dollar sign as a comment' {
        { Read-Configuration '{ "$comment": "text", "documentation": { "$comment": "text" } }' } | Should -Not -Throw
    }

    It 'takes such a key of the exemptions for a comment, not for a rule' {
        $exempt = (Read-Configuration '{ "conventions": { "exempt": { "$comment": "why", "dash": ["a.md"] } } }').Conventions.Exempt

        @($exempt.Keys) | Should-BeCollection @('dash')
    }

    It 'reads an empty list of exemptions as an empty list' {
        $exempt = (Read-Configuration '{ "conventions": { "exempt": { "*": [] } } }').Conventions.Exempt

        , $exempt['*'] | Should -BeOfType ([string[]])
        $exempt['*'].Count | Should-Be 0
    }

    It 'refuses <Name>' -ForEach @(
        @{ Name = 'text that is no JSON'; Json = '{'; Message = '*is not valid JSON*' }
        @{ Name = 'a list as the root'; Json = '[]'; Message = '*must hold a JSON object*' }
        @{ Name = 'an unknown section'; Json = '{ "docs": {} }'; Message = '*unknown key docs*' }
        @{ Name = 'a section in another letter case'; Json = '{ "Documentation": {} }'; Message = '*unknown key Documentation*' }
        @{ Name = 'an unknown key'; Json = '{ "documentation": { "skip": [] } }'; Message = '*unknown key documentation.skip*' }
        @{ Name = 'a section that is no object'; Json = '{ "documentation": [] }'; Message = '*an object in documentation*' }
        @{ Name = 'a string instead of a list'; Json = '{ "documentation": { "exclude": "docs/**" } }'; Message = '*documentation.exclude*' }
        @{ Name = 'an empty glob'; Json = '{ "frameworkFirst": { "code": [""] } }'; Message = '*frameworkFirst.code*' }
        @{ Name = 'exemptions that are no object'; Json = '{ "conventions": { "exempt": [] } }'; Message = '*conventions.exempt*' }
    ) {
        { Read-Configuration $Json } | Should -Throw -ExceptionType ([System.IO.InvalidDataException]) -ExpectedMessage $Message
    }
}
