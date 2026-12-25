# The prose rules of the documentation check: the size of a file, the length of a line and the dashes.
# A record (type history) stays as it was written, so none of them applies to it.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'DocsCheckFinding.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckFrontMatterParser.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckIndex.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckMarkdown.psm1')
Import-Module (Join-Path $PSScriptRoot 'DocsCheckSentenceLine.psm1')

$script:MaximumLine = 400
$script:MaximumBytes = 25600
$script:MaximumAgentsBytes = 8192
$script:Dash = [char[]]@([char]0x2013, [char]0x2014)

function Get-DocsCheckProseFinding
{
    <#
    .SYNOPSIS
    The prose findings of the documents: a file over its size limit, a line over 400 characters, and an em or en dash anywhere.
    .DESCRIPTION
    The limit is 8192 bytes for AGENTS.md and 25600 bytes for any other file, and the generated part of docs/README.md does not count, because nobody can split it.
    A character is a code point.
    The line limit leaves out fenced and indented code, tables and the covers line of the front matter, which is a list of paths and no sentence.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Path, Line, Rule and Message.
    #>
    [OutputType([pscustomobject[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [pscustomobject[]]$Documents
    )

    $findings = [System.Collections.Generic.List[object]]::new()
    foreach ($doc in $Documents)
    {
        if (Test-DocsCheckRecord -Document $doc)
        {
            continue
        }
        $limit = if ($doc.Path -ceq 'AGENTS.md') { $script:MaximumAgentsBytes } else { $script:MaximumBytes }
        $bytes = $doc.Bytes
        if ($bytes -gt $limit)
        {
            $bytes -= Measure-DocsCheckIndexBlock -Document $doc
        }
        if ($bytes -gt $limit)
        {
            $findings.Add((New-DocsCheckFinding -Path $doc.Path -LineNumber 1 -Rule 'size' -Message "$bytes bytes exceed the limit of $limit"))
        }

        $table = $null
        for ($i = 0; $i -lt $doc.Lines.Length; $i++)
        {
            $text = $doc.Lines[$i]
            $isPathList = $i -lt $doc.FrontMatterEnd -and $text -cmatch '^covers:'
            if ($text.Length -gt $script:MaximumLine -and -not $isPathList -and $doc.Kind[$i] -cne 'fence' -and
                $text.TrimStart() -cnotmatch '^\|')
            {
                $length = Measure-DocsCheckCharacter -Text $text
                # Only a long line needs the rows of the tables, and most documents have none
                if ($length -gt $script:MaximumLine -and $null -eq $table)
                {
                    $table = [System.Collections.Generic.HashSet[int]]::new(
                        [int[]]@(Get-DocsCheckTableRow -Lines $doc.Lines -Kinds $doc.Kind))
                }
                if ($length -gt $script:MaximumLine -and -not $table.Contains($i))
                {
                    $finding = @{
                        Path = $doc.Path
                        LineNumber = $i + 1
                        Rule = 'line-length'
                        Message = "line has $length characters, the limit is $script:MaximumLine"
                    }
                    $findings.Add((New-DocsCheckFinding @finding))
                }
            }
            if ($text.IndexOfAny($script:Dash) -ge 0)
            {
                $findings.Add((New-DocsCheckFinding -Path $doc.Path -LineNumber ($i + 1) -Rule 'dash' -Message 'contains an em dash or an en dash'))
            }
        }
    }

    return $findings.ToArray()
}

Export-ModuleMember -Function Get-DocsCheckProseFinding
