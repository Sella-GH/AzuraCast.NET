# Chooses the parts of one of the parallel jobs in .github/workflows/pull-request.yml, which together do what one run with -Part auto,coverage does.
# docs/500-operations/005-ci.md#the-jobs-of-a-pull-request describes the jobs.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Select-LocalCheckJobPart
{
    <#
    .SYNOPSIS
    The parts of a job that its run has to name, in the order of the job.
    .DESCRIPTION
    Part is what the job may run, and Needed is what the change needs.
    A part that waits for its name always stays, because no change ever chooses it.
    A name that is not a part throws, because the job would otherwise leave the part out without a word.
    #>
    [OutputType([string[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [pscustomobject]$Definition,

        [Parameter(Mandatory)]
        [string[]]$Part,

        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [string[]]$Needed
    )

    $unknown = @($Part | Where-Object { $_ -notin $Definition.Part.Name })
    if ($unknown.Count -gt 0)
    {
        throw "The job names parts that do not exist: $($unknown -join ', ')."
    }
    $waiting = @($Definition.Part | Where-Object { $_.OnRequest } | ForEach-Object { $_.Name })

    return [string[]]@($Part | Where-Object { $_ -in $Needed -or $_ -in $waiting })
}

Export-ModuleMember -Function Select-LocalCheckJobPart
