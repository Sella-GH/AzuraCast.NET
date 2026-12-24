#!/usr/bin/env pwsh
#Requires -Version 7.4
<#
.SYNOPSIS
Checks that the title of a pull request fits the subject of its squash commit, which GitHub ends with " (#<number>)".

.DESCRIPTION
The flags are those of the other checks of the pull request text, and this check reads --title and --number: --title <text>, --number <number>, --author <login>.
The environment variables PR_TITLE, PR_NUMBER and PR_AUTHOR stand in for a flag that is not given.
A pull request of dependabot[bot] is not checked.
Exit code 0 when the title fits, 1 when it is too long, 2 when the check itself failed, for example without a number.
docs/500-operations/010-text-checks.md#the-checks-of-the-pull-request-text describes the checks.

.EXAMPLE
pwsh scripts/Test-TitleLength.ps1 --number 96 --title 'Add the export of a report'
#>
param()

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'PullRequestCheck.psm1') -Force
Import-Module (Join-Path $PSScriptRoot 'TitleLengthCheck.psm1') -Force
exit (Write-PullRequestCheckResult -Result (Invoke-TitleLengthCheck -ArgumentList $args))
