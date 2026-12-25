# The general steps of the local check: each one takes the context of the run and the path of its log and returns a result of PASS, FAIL or SKIP.
# LocalCheckDefinition.psm1 joins them with the steps of the project, LocalCheckRun.psm1 runs them, and docs/500-operations/030-local-check.md#the-general-steps describes each one.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'GitBase.psm1')
Import-Module (Join-Path $PSScriptRoot 'GitCommand.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckCommon.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckDockerfile.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckLineEnding.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckLinux.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckPester.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckStatus.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckTools.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckWorkflowForm.psm1')
Import-Module (Join-Path $PSScriptRoot 'LocalCheckWorkflowTrigger.psm1')
Import-Module (Join-Path $PSScriptRoot 'PinnedModule.psm1')

# A step runs from the root of the repository and names the script of a check as a plain path or in Path.Combine.
# With Join-Path the test graph would run the tests of the local check for each change to one of these scripts.

function Get-WorkflowFile
{
    <#
    .SYNOPSIS
    The workflow files of a repository, none when it has no .github/workflows.
    #>
    [OutputType([System.IO.FileInfo[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Root
    )

    return [System.IO.FileInfo[]]@(
        Get-ChildItem -LiteralPath (Join-Path $Root '.github/workflows') -File -ErrorAction Ignore |
            Where-Object { $_.Extension -in '.yml', '.yaml' })
}

function Test-LongRunStep
{
    <#
    .SYNOPSIS
    Whether a workflow has a run step with a block script of at least the given number of bytes.
    #>
    [OutputType([bool])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [string]$Path,

        [Parameter(Mandatory)]
        [int]$Limit
    )

    $indent = -1
    $lines = [System.Collections.Generic.List[string]]::new()
    # The last line ends a script at the end of the file
    foreach ($line in [string[]][System.IO.File]::ReadAllLines($Path) + 'end:')
    {
        $lead = $line.Length - $line.TrimStart().Length
        if ($indent -ge 0 -and ($lead -gt $indent -or -not $line.Trim()))
        {
            $lines.Add($line)
            continue
        }
        if ($lines.Count -gt 0)
        {
            $margin = ($lines | Where-Object { $_.Trim() } | ForEach-Object { $_.Length - $_.TrimStart().Length } |
                    Measure-Object -Minimum).Minimum
            $script = @(foreach ($text in $lines) { $text.Length -gt $margin ? $text.Substring($margin) : '' }) -join "`n"
            if ([System.Text.Encoding]::UTF8.GetByteCount($script) -ge $Limit)
            {
                return $true
            }
            $lines.Clear()
        }
        $match = [regex]::Match($line, '^(?<lead>\s*(?:-\s+)?)run:\s*[|>]')
        $indent = $match.Success ? $match.Groups['lead'].Length : -1
    }

    return $false
}

function Invoke-GitleaksStep
{
    <#
    .SYNOPSIS
    gitleaks over the whole history of HEAD, with every value redacted in the log.
    .DESCRIPTION
    The rules are those of the file that the project names, else of .gitleaks.toml, else the default ones of gitleaks.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Status and Detail.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Context,

        [Parameter(Mandatory)]
        [string]$Log
    )

    $gitleaks = Install-PinnedTool -Name gitleaks
    $configuration = $Context.Definition.GitleaksConfiguration
    if (-not $configuration -and (Test-Path -LiteralPath (Join-Path $Context.Root '.gitleaks.toml') -PathType Leaf))
    {
        $configuration = '.gitleaks.toml'
    }
    $arguments = [System.Collections.Generic.List[string]]::new(
        [string[]]@('git', '.', '--log-opts=--full-history HEAD', '--redact=100', '--no-banner'))
    if ($configuration)
    {
        $arguments.Add('--config')
        $arguments.Add($configuration)
    }
    # gitleaks also reads its rules from these variables
    $code = Invoke-Logged $Log $gitleaks $arguments -Environment @{
        GITLEAKS_CONFIG = $null
        GITLEAKS_CONFIG_TOML = $null
    }
    if ($code -ne 0)
    {
        return New-StepResult -Status FAIL -Detail 'findings in the log, redacted'
    }

    return New-StepResult -Status PASS
}

function Invoke-DocsCheckStep
{
    <#
    .SYNOPSIS
    The documentation check of scripts/Test-Documentation.ps1.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Status and Detail.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Context,

        [Parameter(Mandatory)]
        [string]$Log
    )

    $code = Invoke-Logged $Log (Get-PowerShellPath) @(
        '-NoProfile', '-NonInteractive', '-File', 'scripts/Test-Documentation.ps1', '-Root', $Context.Root)
    if ($code -ne 0)
    {
        return New-StepResult -Status FAIL -Detail 'findings in the log'
    }

    return New-StepResult -Status PASS
}

function Invoke-DocsCoverageStep
{
    <#
    .SYNOPSIS
    scripts/Test-DocumentationCoverage.ps1 before the pull request has a text: the documents that the change should review.
    .DESCRIPTION
    A line of the pull request text can waive a finding, so the findings do not fail the run.
    The check of the pull request text fails for those that stay.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Status and Detail.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Context,

        [Parameter(Mandatory)]
        [string]$Log
    )

    $base = Resolve-GitBase -Path $Context.Root -Base $Context.Base
    if (-not $base.Found)
    {
        return New-StepResult -Status SKIP -Detail "$($base.Ref) not found, so the changed files are unknown"
    }
    $code = Invoke-Logged $Log (Get-PowerShellPath) @(
        '-NoProfile', '-NonInteractive', '-File', 'scripts/Test-DocumentationCoverage.ps1', '--root', $Context.Root,
        '--base', $base.Ref, '--pending')
    if ($code -ne 0)
    {
        return New-StepResult -Status FAIL -Detail "exit code $code"
    }
    # A finding is "<check>: <where>: <message>", and the last line counts them
    $findings = @(Get-Content -LiteralPath $Log | Where-Object { $_ -match '^documentation-coverage-check: \S.*: ' })
    if ($findings.Count -gt 0)
    {
        foreach ($finding in $findings)
        {
            Write-Host "    | $finding"
        }
        return New-StepResult -Status PASS -Detail "$($findings.Count) to settle before the merge: review the document or give the reason in the pull request"
    }

    return New-StepResult -Status PASS
}

function Invoke-WorkflowTriggersStep
{
    <#
    .SYNOPSIS
    Fails when a workflow starts on an event that the project module does not give it.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Status and Detail.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Context,

        [Parameter(Mandatory)]
        [string]$Log
    )

    $files = @(Get-WorkflowFile -Root $Context.Root)
    $problems = @(Get-WorkflowTriggerProblem -WorkflowFiles $files -Allowed $Context.Definition.Trigger)
    $problems | Add-Content -LiteralPath $Log
    if ($problems.Count -gt 0)
    {
        return New-StepResult -Status FAIL -Detail ($problems -join ', ')
    }

    return New-StepResult -Status PASS -Detail "$($files.Count) workflows"
}

function Invoke-WorkflowFormStep
{
    <#
    .SYNOPSIS
    Fails when a tracked or new workflow or action of the repository has a pin, a secret or a head that is not in the required form.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Status and Detail.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Context,

        [Parameter(Mandatory)]
        [string]$Log
    )

    $listing = @('ls-files', '--cached', '--others', '--exclude-standard', '.github/workflows/*', '.github/actions/*')
    $files = @(Invoke-Git -Path $Context.Root -ArgumentList $listing -UnquotedPaths |
            Where-Object {
                $_ -cmatch '^\.github/(?:workflows/[^/]+|actions/(?:.+/)?action)\.ya?ml\z' -and
                (Test-Path -LiteralPath (Join-Path $Context.Root $_))
            } | Sort-Object -Culture 'en-US' -CaseSensitive -Unique)
    $origin = "$(@(Invoke-Git -Path $Context.Root -ArgumentList @('remote', 'get-url', 'origin') -OnFailure Null) | Select-Object -First 1)"
    $repository = ConvertFrom-GitHubRemoteUrl -Url $origin
    $problems = @(Get-WorkflowFormProblem -Root $Context.Root -Paths $files -Repository $repository)
    $problems | Add-Content -LiteralPath $Log
    if ($problems.Count -gt 0)
    {
        return New-StepResult -Status FAIL -Detail "$($problems.Count) findings in the log"
    }

    return New-StepResult -Status PASS -Detail "$($files.Count) files"
}

function Invoke-ActionlintStep
{
    <#
    .SYNOPSIS
    actionlint over the workflows, with the pinned ShellCheck over their run steps.
    .DESCRIPTION
    actionlint 1.7.12 writes a script into the pipe before it starts ShellCheck, so it waits for ever when the script does not fit (https://github.com/rhysd/actionlint/issues/763).
    A workflow with such a script goes through actionlint without ShellCheck, and the detail names it.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Status and Detail.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Context,

        [Parameter(Mandatory)]
        [string]$Log
    )

    # actionlint fails in a repository without a workflow
    $workflows = @(Get-WorkflowFile -Root $Context.Root)
    if ($workflows.Count -eq 0)
    {
        return New-StepResult -Status PASS -Detail 'no workflow'
    }
    $actionlint = Install-PinnedTool -Name actionlint
    $shellcheck = Install-PinnedTool -Name shellcheck
    # ShellCheck is the pinned one and pyflakes is turned off, so the result does not depend on what else is installed.
    # The options of SHELLCHECK_OPTS could hide findings.
    $environment = @{ SHELLCHECK_OPTS = $null }
    # The pipe holds 4 KiB on Windows, up to 64 KiB on Linux and less on a busy Mac. actionlint puts a line of its own before the script.
    $limit = ($IsLinux ? 65536 : 4096) - 64
    $long = @($workflows | Where-Object { Test-LongRunStep -Path $_.FullName -Limit $limit })
    $codes = [System.Collections.Generic.List[int]]::new()
    if ($long.Count -eq 0)
    {
        $codes.Add((Invoke-Logged $Log $actionlint @("-shellcheck=$shellcheck", '-pyflakes=') -Environment $environment))
        $detail = ''
    }
    else
    {
        $unchecked = @('-shellcheck=', '-pyflakes=') + $long.FullName
        $codes.Add((Invoke-Logged $Log $actionlint $unchecked -Environment $environment))
        $short = @($workflows | Where-Object { $_.FullName -cnotin $long.FullName })
        if ($short.Count -gt 0)
        {
            $checked = @("-shellcheck=$shellcheck", '-pyflakes=') + $short.FullName
            $codes.Add((Invoke-Logged $Log $actionlint $checked -Environment $environment))
        }
        $detail = "without ShellCheck, because a script is too long for actionlint here: $($long.Name -join ', ')"
    }
    if (@($codes | Where-Object { $_ -ne 0 }).Count -gt 0)
    {
        return New-StepResult -Status FAIL -Detail (@('findings in the log', $detail) | Where-Object { $_ } |
                Join-String -Separator ', ')
    }

    return New-StepResult -Status PASS -Detail $detail
}

function Invoke-LineEndingStep
{
    <#
    .SYNOPSIS
    Fails when a tracked file has other line endings than .gitattributes gives it.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Status and Detail.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Context,

        [Parameter(Mandatory)]
        [string]$Log
    )

    $problems = @(Get-LineEndingProblem -Root $Context.Root)
    $problems | Add-Content -LiteralPath $Log
    if ($problems.Count -gt 0)
    {
        return New-StepResult -Status FAIL -Detail "$($problems.Count) files in the log"
    }

    return New-StepResult -Status PASS
}

function Invoke-ConventionsStep
{
    <#
    .SYNOPSIS
    scripts/Test-Conventions.ps1 over the lines that the branch changed against the base.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Status and Detail.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Context,

        [Parameter(Mandatory)]
        [string]$Log
    )

    $base = Resolve-GitBase -Path $Context.Root -Base $Context.Base
    if (-not $base.Found)
    {
        return New-StepResult -Status SKIP -Detail "$($base.Ref) not found, so the changed lines are unknown"
    }
    $code = Invoke-Logged $Log (Get-PowerShellPath) @(
        '-NoProfile', '-NonInteractive', '-File', 'scripts/Test-Conventions.ps1', '-Path', $Context.Root,
        '-Base', $base.Ref)
    if ($code -ne 0)
    {
        return New-StepResult -Status FAIL -Detail 'findings in the log'
    }

    return New-StepResult -Status PASS
}

function Invoke-BritishSpellingStep
{
    <#
    .SYNOPSIS
    scripts/Test-BritishSpelling.ps1 over the files that the branch changed against the base.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Status and Detail.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Context,

        [Parameter(Mandatory)]
        [string]$Log
    )

    $base = Resolve-GitBase -Path $Context.Root -Base $Context.Base
    if (-not $base.Found)
    {
        return New-StepResult -Status SKIP -Detail "$($base.Ref) not found, so the changed files are unknown"
    }
    $code = Invoke-Logged $Log (Get-PowerShellPath) @(
        '-NoProfile', '-NonInteractive', '-File', 'scripts/Test-BritishSpelling.ps1', '-Path', $Context.Root,
        '-Base', $base.Ref)
    if ($code -ne 0)
    {
        return New-StepResult -Status FAIL -Detail 'findings in the log'
    }

    return New-StepResult -Status PASS
}

function Invoke-ScriptAnalyzerStep
{
    <#
    .SYNOPSIS
    scripts/Test-PowerShell.ps1 with the pinned PSScriptAnalyzer, over the files that differ from the base.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Status and Detail.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Context,

        [Parameter(Mandatory)]
        [string]$Log
    )

    # The script installs the module as well, but only here a failed install becomes a skip
    Install-PinnedModule -Name PSScriptAnalyzer
    # With a base that is not found the script analyses every file, so this step never skips for it
    $base = Resolve-GitBase -Path $Context.Root -Base $Context.Base
    $code = Invoke-Logged $Log (Get-PowerShellPath) @(
        '-NoProfile', '-NonInteractive', '-File', 'scripts/Test-PowerShell.ps1', '-Path', $Context.Root,
        '-Base', $base.Ref)
    if ($code -ne 0)
    {
        return New-StepResult -Status FAIL -Detail 'findings in the log'
    }

    return New-StepResult -Status PASS -Detail "PSScriptAnalyzer $(Get-PinnedModuleVersion -Name PSScriptAnalyzer)"
}

function Invoke-ShellCheckStep
{
    <#
    .SYNOPSIS
    ShellCheck with all its optional checks over the shell scripts: every tracked or untracked, not ignored *.sh file and every file of .githooks/.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Status and Detail.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Context,

        [Parameter(Mandatory)]
        [string]$Log
    )

    $listing = @('ls-files', '--cached', '--others', '--exclude-standard', '*.sh', '.githooks/*')
    $files = @(Invoke-Git -Path $Context.Root -ArgumentList $listing -UnquotedPaths |
            Where-Object { Test-Path -LiteralPath (Join-Path $Context.Root $_) } |
            Sort-Object -Culture 'en-US' -CaseSensitive -Unique)
    if ($files.Count -eq 0)
    {
        return New-StepResult -Status PASS -Detail 'no script'
    }
    $shellcheck = Install-PinnedTool -Name shellcheck
    # Without --norc a .shellcheckrc in the home folder would change the result, and the options of SHELLCHECK_OPTS could hide findings
    $arguments = @('--norc', '--enable=all', '--external-sources', '--source-path=SCRIPTDIR', '--format=gcc') + $files
    $code = Invoke-Logged $Log $shellcheck $arguments -Environment @{ SHELLCHECK_OPTS = $null }
    if ($code -ne 0)
    {
        return New-StepResult -Status FAIL -Detail 'findings in the log'
    }

    return New-StepResult -Status PASS -Detail "$($files.Count) scripts"
}

function Invoke-ExecutableBitStep
{
    <#
    .SYNOPSIS
    Fails when a tracked shell script or Git hook has not the mode 100755 in the index.
    .DESCRIPTION
    The index gives the same answer on Windows, where a file has no executable bit.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Status and Detail.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Context,

        [Parameter(Mandatory)]
        [string]$Log
    )

    $listing = @('ls-files', '--stage', '--', '*.sh', '.githooks/*')
    $entries = @(Invoke-Git -Path $Context.Root -ArgumentList $listing -UnquotedPaths)
    $wrong = @($entries | Where-Object { $_ -cnotmatch '^100755 ' } | ForEach-Object { ($_ -split "`t", 2)[1] })
    @(foreach ($path in $wrong) { "$path is not executable. Run: git update-index --chmod=+x $path" }) |
        Add-Content -LiteralPath $Log
    if ($wrong.Count -gt 0)
    {
        return New-StepResult -Status FAIL -Detail "not executable in the index: $($wrong -join ', ')"
    }

    return New-StepResult -Status PASS -Detail "$($entries.Count) scripts"
}

function Find-Bash
{
    <#
    .SYNOPSIS
    The path of a bash that runs the shell tests: the bash of Git for Windows on Windows (not the one of WSL), bash on PATH elsewhere, else $null.
    #>
    [OutputType([string])]
    [CmdletBinding()]
    param()

    if ($IsWindows)
    {
        $git = Get-Command git -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1
        if ($git)
        {
            # git.exe lives in <Git>\cmd or <Git>\mingw64\bin, and the bash is <Git>\bin\bash.exe.
            $directory = Split-Path -Parent $git.Source
            foreach ($candidate in @((Join-Path $directory '../bin/bash.exe'), (Join-Path $directory '../../bin/bash.exe')))
            {
                if (Test-Path -LiteralPath $candidate)
                {
                    return (Resolve-Path -LiteralPath $candidate).Path
                }
            }
        }
        return $null
    }
    $bash = Get-Command bash -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($bash)
    {
        return $bash.Source
    }
    return $null
}

function Invoke-GitHookTestsStep
{
    <#
    .SYNOPSIS
    tests/githooks/test.sh, which runs the hooks of .githooks/ in temporary repositories.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Status and Detail.
    #>
    [Diagnostics.CodeAnalysis.SuppressMessageAttribute('PSReviewUnusedParameter', 'Context', Justification = 'Every step takes the context of the run, though this one does not need it (2026-12-23).')]
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Context,

        [Parameter(Mandatory)]
        [string]$Log
    )

    $bash = Find-Bash
    if (-not $bash)
    {
        return New-StepResult -Status SKIP -Detail 'bash not found'
    }
    $code = Invoke-Logged $Log $bash @('tests/githooks/test.sh')
    if ($code -ne 0)
    {
        return New-StepResult -Status FAIL -Detail 'a test failed'
    }

    return New-StepResult -Status PASS
}

function Get-LocalCheckGeneralStep
{
    <#
    .SYNOPSIS
    The general steps in the order of a run, in the form in which a project module gives its own.
    .DESCRIPTION
    A step without a part always runs.
    #>
    [OutputType([hashtable])]
    [CmdletBinding()]
    param()

    @{ Name = 'gitleaks'; Action = { param($Context, $Log) Invoke-GitleaksStep $Context $Log } }
    @{ Name = 'Documentation check'; Action = { param($Context, $Log) Invoke-DocsCheckStep $Context $Log } }
    @{ Name = 'Documentation coverage'; Action = { param($Context, $Log) Invoke-DocsCoverageStep $Context $Log } }
    @{
        Name = 'Documentation check tests'
        Part = 'docs'
        Action = { param($Context, $Log) Invoke-LocalCheckPester $Context $Log $Context.Pester.Docs }
    }
    @{
        Name = 'Workflow triggers'
        Part = 'workflows'
        Action = { param($Context, $Log) Invoke-WorkflowTriggersStep $Context $Log }
    }
    @{
        Name = 'Workflow form'
        Part = 'workflows'
        Action = { param($Context, $Log) Invoke-WorkflowFormStep $Context $Log }
    }
    @{ Name = 'actionlint'; Part = 'workflows'; Action = { param($Context, $Log) Invoke-ActionlintStep $Context $Log } }
    @{ Name = 'Line endings'; Action = { param($Context, $Log) Invoke-LineEndingStep $Context $Log } }
    @{ Name = 'Conventions check'; Action = { param($Context, $Log) Invoke-ConventionsStep $Context $Log } }
    @{ Name = 'British spelling'; Action = { param($Context, $Log) Invoke-BritishSpellingStep $Context $Log } }
    @{
        Name = 'PSScriptAnalyzer'
        Part = 'powershell'
        Action = { param($Context, $Log) Invoke-ScriptAnalyzerStep $Context $Log }
    }
    @{ Name = 'ShellCheck'; Part = 'shell'; Action = { param($Context, $Log) Invoke-ShellCheckStep $Context $Log } }
    @{ Name = 'Executable bits'; Part = 'shell'; Action = { param($Context, $Log) Invoke-ExecutableBitStep $Context $Log } }
    @{
        Name = 'Dockerfile check'
        Part = 'dockerfiles'
        Action = { param($Context, $Log) Invoke-DockerfileStep $Context $Log }
    }
    @{
        Name = 'Pester'
        Part = 'pester'
        Action = {
            param($Context, $Log)
            Invoke-LocalCheckPester $Context $Log $Context.Pester.Pester $Context.Pester.Exclude
        }
    }
    @{ Name = 'Git hook tests'; Part = 'hooks'; Action = { param($Context, $Log) Invoke-GitHookTestsStep $Context $Log } }
    @{
        Name = 'Script tests on Linux'
        Part = 'linux'
        Action = { param($Context, $Log) Invoke-LocalCheckLinuxStep $Context $Log }
    }
}

Export-ModuleMember -Function Find-Bash, Get-LocalCheckGeneralStep, Invoke-GitleaksStep, Invoke-DocsCheckStep,
Invoke-DocsCoverageStep, Invoke-WorkflowTriggersStep, Invoke-WorkflowFormStep, Invoke-ActionlintStep,
Invoke-LineEndingStep, Invoke-ConventionsStep, Invoke-BritishSpellingStep, Invoke-ScriptAnalyzerStep,
Invoke-ShellCheckStep, Invoke-ExecutableBitStep, Invoke-GitHookTestsStep
