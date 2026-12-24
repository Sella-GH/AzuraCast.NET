#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    . (Join-Path $PSScriptRoot '../DocsCheckTestHelpers.ps1')
    Import-ScriptModule 'DocsCheck', 'DocsCheckFiles'
}

Describe 'Get-DocsCheckMarkdownFile without git' {
    BeforeAll {
        $script:Generated = @{}
        foreach ($path in 'node_modules/p/README.md', 'src/bin/x.md', 'src/obj/x.md', 'artifacts/x.md', '.local/x.md', 'docs/site/_site/x.md', '.git/x.md')
        {
            $script:Generated[$path] = $script:EmDash
        }
    }

    It 'checks a real file next to them' {
        $files = Get-DocsFile $script:Generated
        $files['src/real.md'] = "$($script:EmDash)`n"
        Get-DocsFindingKey $files | Should -Be 'src/real.md:1: [dash]'
    }

    It 'lists unique root-relative paths with forward slashes in ordinal order' {
        $root = New-DocsRepository @{ 'a.md' = 'x'; 'B.md' = 'x'; 'z/c.md' = 'x'; 'docs/Q.md' = 'x'; 'note.txt' = 'x'; 'docs/upper.MD' = 'x' }
        Get-DocsCheckMarkdownFile -Root $root | Should -Be @('B.md', 'a.md', 'docs/Q.md', 'z/c.md')
    }

    It 'finds hidden files and folders' {
        $root = New-DocsRepository @{ '.github/x.md' = 'x'; '.hidden.md' = 'x' }
        Get-DocsCheckMarkdownFile -Root $root | Should -Be @('.github/x.md', '.hidden.md')
    }
}

Describe 'Get-DocsCheckMarkdownFile in a git work tree' {
    It 'lists untracked files and not ignored files' {
        $files = Get-DocsFile @{ '.gitignore' = "ignored.md`n"; 'ignored.md' = "$($script:EmDash)`n"; 'untracked.md' = "$($script:EmDash)`n" }
        $root = New-DocsRepository $files
        git -C $root init --quiet
        $LASTEXITCODE | Should -Be 0
        (Get-DocsCheckResult -Root $root -Today $script:Today).Findings.Path | Should -Be 'untracked.md'
    }

    It 'leaves out a tracked file that is deleted in the work tree' {
        $root = New-Repository 'deleted' @{ 'a.md' = 'one'; 'b.md' = 'two' }
        Remove-Item -LiteralPath (Join-Path $root 'b.md')
        Get-DocsCheckMarkdownFile -Root $root | Should -Be 'a.md'
    }
}

Describe 'Get-DocsCheckDocumentFile' {
    It 'leaves out the excluded globs, also below dot segments, and no other folder' {
        $root = New-DocsRepository @{ 'a.md' = 'x'; 'skeletons/README.md' = 'x'; 'vendor/.hidden/c.md' = 'x'; 'docs/d.md' = 'x' }
        Get-DocsCheckDocumentFile -Root $root -Exclude @('vendor/**') | Should -Be @('a.md', 'docs/d.md', 'skeletons/README.md')
    }
}

Describe 'documents that are not checked' {
    BeforeAll {
        $script:Excluded = @{
            'scripts/checks.json' = '{ "documentation": { "exclude": ["docs/old/**", "skeletons/**"] } }'
            'docs/old/x.md' = "# Old $($script:EmDash)`n`n## There`n`n[gone](nope.md) One. Two.`n"
            'skeletons/README.md' = "# S`n`n[gone](nope.md) $($script:EmDash)`n"
        }
    }

    It 'are subject to no rule' {
        Get-DocsFindingKey (Get-DocsFile $script:Excluded) | Should -BeNullOrEmpty
    }

    It 'stay link targets, with their anchors' {
        $files = Get-DocsFile $script:Excluded
        $files['README.md'] = "# R`n`n[a](docs/old/x.md#there) [b](skeletons/README.md#s) [c](docs/old/x.md#gone)`n"
        Get-DocsFinding $files | ForEach-Object { $_.Message } | Should -Be 'anchor "#gone" not found in docs/old/x.md'
    }
}

Describe 'Read-DocsCheckFile' {
    It 'returns the text with its byte order mark and the size in bytes' {
        $root = Join-Path $TestDrive 'read'
        New-Item -ItemType Directory -Path $root | Out-Null
        [System.IO.File]::WriteAllBytes((Join-Path $root 'a.md'), [byte[]](0xEF, 0xBB, 0xBF, 0x61, 0xE2, 0x80, 0x94))
        $file = Read-DocsCheckFile -Root $root -RelativePath 'a.md'
        $file.ByteCount | Should -Be 7
        $file.Text | Should -Be "$([char]0xFEFF)a$($script:EmDash)"
    }
}
