#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '6.3.0' }

BeforeAll {
    . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
    $script:Command = Join-Path $script:Scripts 'Select-LocalCheckJobPart.ps1'

    # The exit code and the text of the script, and what it wrote to the output of the step
    function script:Invoke-Choice
    {
        [CmdletBinding()]
        [OutputType([pscustomobject])]
        param([string]$Branch, [string[]]$Argument)

        git -C $Repository checkout --quiet $Branch
        $saved = $env:GITHUB_OUTPUT
        $env:GITHUB_OUTPUT = Join-Path $TestDrive "output-$([guid]::NewGuid().ToString('N'))"
        try
        {
            $run = Invoke-ChildScript (Join-Path $Repository "scripts/$(Split-Path -Leaf $script:Command)") $Argument
            $output = Get-Content -LiteralPath $env:GITHUB_OUTPUT -ErrorAction Ignore
        }
        finally
        {
            $env:GITHUB_OUTPUT = $saved
        }

        return [pscustomobject]@{ ExitCode = $run.ExitCode; Text = $run.Line -join "`n"; Output = $output }
    }
}

Describe 'Select-LocalCheckJobPart.ps1' {
    BeforeAll {
        # A clone with the scripts of this repository on main, and a branch for each changed path
        $script:Repository = New-RepositoryWithOrigin 'job'
        $null = New-Item -ItemType Directory -Path (Join-Path $Repository 'scripts')
        Get-ChildItem -LiteralPath $script:Scripts -File | Copy-Item -Destination (Join-Path $Repository 'scripts')
        git -C $Repository add --all
        git -C $Repository commit --quiet --message scripts
        git -C $Repository push --quiet origin main 2> $null
        foreach ($path in 'LICENSE', 'docs/a.md')
        {
            git -C $Repository checkout --quiet -b (Split-Path -LeafBase $path) main
            Add-RepositoryCommit $Repository $path
        }
    }

    It 'writes the needed parts of the job to the output of the step' {
        $run = Invoke-Choice 'LICENSE' @('-Part', 'build,package,coverage')
        $run.ExitCode | Should-Be 0 -Because $run.Text
        $run.Output | Should-BeString 'part=build,package,coverage' -CaseSensitive
        $expected = 'Parts of this job: build,package,coverage (needed: restore, build, package, the change against origin/main)'
        $run.Text | Should-BeString $expected -CaseSensitive
    }

    It 'writes an empty output for a job that the change does not need' {
        $run = Invoke-Choice 'a' @('-Part', 'aot')
        $run.ExitCode | Should-Be 0 -Because $run.Text
        $run.Output | Should-BeString 'part=' -CaseSensitive
        $expected = 'Parts of this job: none (needed: none, the change against origin/main)'
        $run.Text | Should-BeString $expected -CaseSensitive
    }

    It 'chooses every part of the job when the base is missing' {
        $run = Invoke-Choice 'a' @('-Part', 'docs,pester', '-Base', 'lower')
        $run.Output | Should-BeString 'part=docs,pester' -CaseSensitive
    }

    It 'fails and writes no output for a part that does not exist' {
        $run = Invoke-Choice 'a' @('-Part', 'relase')
        $run.ExitCode | Should-Be 1
        $run.Output | Should-BeNull
    }
}
