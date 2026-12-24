#!/usr/bin/env pwsh
#Requires -Version 7.4
<#
.SYNOPSIS
Checks the commit messages, the title and the text of a pull request for AI attribution: a Co-Authored-By trailer or a "Generated with" line of an AI tool.

.DESCRIPTION
The flags, each with a value: --base <commit>, --head <commit>, --title <text>, --body <text> or --body-file <file>, --author <login>, --root <dir>.
The environment variables PR_TITLE, PR_BODY, PR_AUTHOR and PR_CHECK_ROOT (the repository, the current directory when omitted) stand in for a flag that is not given.
The commits are those reachable from the head and not from the base. The head defaults to HEAD, and the base to the merge base with origin/main, or with the local main in a repository without a remote.
A pull request of dependabot[bot] is not checked.
Exit code 0 without a finding, 1 with findings, 2 when the check itself failed.
docs/000-handbook/040-commits-and-prs.md#attribution owns the rule.
docs/500-operations/010-text-checks.md#the-checks-of-the-pull-request-text describes the check.

.EXAMPLE
pwsh scripts/Test-Attribution.ps1 --title 'Add the export of a report' --body-file body.md
#>
param()

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'PullRequestCheck.psm1') -Force
Import-Module (Join-Path $PSScriptRoot 'AttributionCheck.psm1') -Force
exit (Write-PullRequestCheckResult -Result (Invoke-AttributionCheck -ArgumentList $args))
