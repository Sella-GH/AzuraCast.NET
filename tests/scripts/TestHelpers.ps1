# The set-up that the Pester tests of the scripts share. Dot-source it in the BeforeAll of a test file:
#   . (Join-Path $PSScriptRoot '../TestHelpers.ps1')
# $script:Root is the root of this repository, and the files of a test go to $TestDrive.
# Pester runs only *.Tests.ps1, so this file is not a test.

$script:Root = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$script:Scripts = Join-Path $script:Root 'scripts'

function script:Import-ScriptModule([string[]]$Name)
{
    <#
    .SYNOPSIS
    Imports modules of scripts/ by name, again when they are loaded.
    #>
    foreach ($module in $Name)
    {
        # test-graph: allow-data - The graph reads the names of the modules at each call.
        Import-Module (Join-Path $script:Scripts "$module.psm1") -Force
    }
}

function script:Set-RepositoryFile([string]$Repository, [string]$Path, [string[]]$Line)
{
    <#
    .SYNOPSIS
    Writes the lines as a file of a repository, with the folders that it needs.
    #>
    $full = Join-Path $Repository $Path
    New-Item -ItemType Directory -Path (Split-Path -Parent $full) -Force | Out-Null
    [System.IO.File]::WriteAllText($full, (($Line -join "`n") + "`n"), [System.Text.UTF8Encoding]::new($false))
}

function script:New-Repository([string]$Name, [hashtable]$File = @{})
{
    <#
    .SYNOPSIS
    A repository whose first commit holds the files, on the branch main.
    #>
    $ErrorActionPreference = 'Stop'
    $PSNativeCommandUseErrorActionPreference = $true
    $path = Join-Path $TestDrive "$Name-$([guid]::NewGuid().ToString('N').Substring(0, 8))"
    New-Item -ItemType Directory -Path $path | Out-Null
    git -C $path init --quiet --initial-branch=main
    git -C $path config user.name test
    git -C $path config user.email test@example.test
    git -C $path config commit.gpgsign false
    git -C $path config core.autocrlf false
    git -C $path config core.quotepath true
    git -C $path config status.renames true
    Set-RepositoryFile $path 'keep.txt' 'one'
    foreach ($key in $File.Keys)
    {
        Set-RepositoryFile $path $key $File[$key]
    }
    git -C $path add --all
    git -C $path commit --quiet --message one

    return $path
}

function script:New-RepositoryWithOrigin([string]$Name, [hashtable]$File = @{})
{
    <#
    .SYNOPSIS
    A repository like New-Repository with a bare origin that already holds main.
    #>
    $ErrorActionPreference = 'Stop'
    $PSNativeCommandUseErrorActionPreference = $true
    $repository = New-Repository $Name $File
    $origin = Join-Path $TestDrive "origin-$([guid]::NewGuid().ToString('N').Substring(0, 8)).git"
    git init --quiet --bare $origin
    git -C $repository remote add origin $origin
    git -C $repository push --quiet origin main 2> $null

    return $repository
}

function script:Add-RepositoryCommit([string]$Repository, [string[]]$ChangedPath, [string]$Message = 'change')
{
    <#
    .SYNOPSIS
    Commits the files, each with its text changed.
    #>
    $ErrorActionPreference = 'Stop'
    $PSNativeCommandUseErrorActionPreference = $true
    foreach ($path in $ChangedPath)
    {
        Set-RepositoryFile $Repository $path 'changed'
    }
    git -C $Repository add --all
    git -C $Repository commit --quiet --allow-empty --message $Message
}

function script:Add-IgnoredSubmodule([string]$Repository)
{
    <#
    .SYNOPSIS
    Adds a committed submodule in sub whose changes .gitmodules tells git to ignore.
    #>
    $ErrorActionPreference = 'Stop'
    $PSNativeCommandUseErrorActionPreference = $true
    $inner = New-Repository 'inner' @{ 'inner.txt' = 'one' }
    git -C $Repository -c protocol.file.allow=always submodule --quiet add $inner sub 2> $null
    git -C $Repository config --file .gitmodules submodule.sub.ignore all
    git -C $Repository add --all
    git -C $Repository commit --quiet --message submodule
}

function script:Invoke-ChildScript([string]$Script, [string[]]$Argument = @(), [string]$WorkingDirectory = $TestDrive)
{
    <#
    .SYNOPSIS
    Runs a script in a child process and returns its exit code and its output lines.
    #>
    Push-Location $WorkingDirectory
    try
    {
        $output = & ([System.Environment]::ProcessPath) -NoProfile -File $Script @Argument 2>&1
        return [pscustomobject]@{ ExitCode = $LASTEXITCODE; Line = @($output | ForEach-Object { "$_" }) }
    }
    finally
    {
        Pop-Location
    }
}
