# The rule user-text-semicolon for the messages of scripts: the text of an exception, an error, a warning, a step result, output and a console line in PowerShell and of an echo in a hook.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ConventionFinding.psm1')

# The commands whose string arguments a person reads
$script:MessageCommand = @('Write-Error', 'Write-Warning', 'Write-Host', 'Write-Output', 'New-StepResult')
$script:Console = [regex]::new('^\[(?:System\.)?Console\](?:::(?:Error|Out))?$', 'IgnoreCase')
$script:Echo = [regex]::new('(?:^|[;&|{)]|\b(?:then|else|do)\b)\s*(?:[0-9]?>&[0-9]\s+)?echo(?:\s+(?:-[neE]+|[0-9]?>&[0-9]))*\s+(?<text>"(?:[^"\\\r\n]|\\.)*"|''[^''\r\n]*'')')
$script:Message = 'A semicolon in {0}: write two sentences, or use a comma or a colon.'

function Get-StringFinding
{
    <#
    .SYNOPSIS
    A finding on the line of the first semicolon in a PowerShell string expression, or $null when it has none.
    .DESCRIPTION
    The code of an expandable string, such as $(...), does not count.
    #>
    [OutputType([pscustomobject])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [System.Management.Automation.Language.Ast]$Node,

        [Parameter(Mandatory)]
        [string]$What
    )

    $text = $Node.Extent.Text.ToCharArray()
    if ($Node -is [System.Management.Automation.Language.ExpandableStringExpressionAst])
    {
        foreach ($nested in $Node.NestedExpressions)
        {
            for ($i = $nested.Extent.StartOffset; $i -lt $nested.Extent.EndOffset; $i++)
            {
                $text[$i - $Node.Extent.StartOffset] = ' '
            }
        }
    }

    $index = [array]::IndexOf($text, [char]';')
    if ($index -lt 0)
    {
        return $null
    }

    $newlines = @($text[0..$index] | Where-Object { $_ -eq "`n" }).Count
    return New-ConventionFinding -Line ($Node.Extent.StartLineNumber + $newlines) -Rule 'user-text-semicolon' -Message ($script:Message -f $What)
}

function Test-StringNode
{
    <#
    .SYNOPSIS
    True for an expandable or a quoted string expression, and false for a bare word, a number and every other node.
    #>
    [OutputType([bool])]
    [CmdletBinding()]
    param(
        [AllowNull()]
        $Node
    )

    if ($Node -is [System.Management.Automation.Language.ExpandableStringExpressionAst])
    {
        return $true
    }

    return $Node -is [System.Management.Automation.Language.StringConstantExpressionAst] -and $Node.StringConstantType -ne [System.Management.Automation.Language.StringConstantType]::BareWord
}

function Get-MessageString
{
    <#
    .SYNOPSIS
    The strings that make up a message: the expression itself, the format of -f and both sides of +, also in parentheses.
    #>
    [OutputType([System.Management.Automation.Language.Ast])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [System.Management.Automation.Language.Ast]$Node
    )

    if ($Node -is [System.Management.Automation.Language.ParenExpressionAst])
    {
        if ($Node.Pipeline -is [System.Management.Automation.Language.PipelineAst] -and $Node.Pipeline.PipelineElements.Count -eq 1 -and $Node.Pipeline.PipelineElements[0] -is [System.Management.Automation.Language.CommandExpressionAst])
        {
            Get-MessageString -Node $Node.Pipeline.PipelineElements[0].Expression
        }
    }
    elseif ($Node -is [System.Management.Automation.Language.BinaryExpressionAst])
    {
        if ($Node.Operator -in 'Format', 'Plus')
        {
            Get-MessageString -Node $Node.Left
        }
        if ($Node.Operator -eq 'Plus')
        {
            Get-MessageString -Node $Node.Right
        }
    }
    elseif (Test-StringNode $Node)
    {
        $Node
    }
}

function Get-CallString
{
    <#
    .SYNOPSIS
    The expandable and quoted strings of the arguments of a call, without those in the code of an expandable string.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [System.Management.Automation.Language.InvokeMemberExpressionAst]$Call
    )

    foreach ($argument in $Call.Arguments)
    {
        foreach ($node in $argument.FindAll({ param($n) Test-StringNode $n }, $true))
        {
            $parent = $node.Parent
            while ($parent -ne $Call -and $parent -isnot [System.Management.Automation.Language.ExpandableStringExpressionAst])
            {
                $parent = $parent.Parent
            }
            if ($parent -eq $Call)
            {
                $node
            }
        }
    }
}

function Find-PowerShellMessageFinding
{
    <#
    .SYNOPSIS
    The semicolons in [XException]::new("..."), throw "...", Write-Error, Write-Warning, Write-Host, Write-Output, New-StepResult, the Write and WriteLine of [Console] and StringBuilder.AppendLine of a PowerShell file.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [AllowEmptyString()]
        [string[]]$Line
    )

    $tokens = $null
    $errors = $null
    $ast = [System.Management.Automation.Language.Parser]::ParseInput(($Line -join "`n"), [ref]$tokens, [ref]$errors)
    $found = [System.Collections.Generic.List[object]]::new()
    $candidate = [System.Collections.Generic.List[object]]::new()

    foreach ($node in $ast.FindAll({ param($n) $n -is [System.Management.Automation.Language.InvokeMemberExpressionAst] -or $n -is [System.Management.Automation.Language.ThrowStatementAst] -or $n -is [System.Management.Automation.Language.CommandAst] }, $true))
    {
        if ($node -is [System.Management.Automation.Language.InvokeMemberExpressionAst])
        {
            $member = $node.Member.Extent.Text
            $isNew = $node.Static -and $member -eq 'new' -and $node.Expression -is [System.Management.Automation.Language.TypeExpressionAst] -and $node.Expression.TypeName.Name.EndsWith('Exception', [System.StringComparison]::Ordinal)
            $isAppend = -not $node.Static -and $member -eq 'AppendLine'
            $isConsole = $member -in 'Write', 'WriteLine' -and $script:Console.IsMatch($node.Expression.Extent.Text)
            if ($isNew)
            {
                # Every string of the call is read, because the message can follow other arguments
                foreach ($text in Get-CallString -Call $node)
                {
                    $candidate.Add(@{ Node = $text; What = 'the message of an exception' })
                }
            }
            elseif (($isAppend -or $isConsole) -and $node.Arguments)
            {
                foreach ($text in Get-MessageString -Node $node.Arguments[0])
                {
                    $candidate.Add(@{ Node = $text; What = 'a message' })
                }
            }
        }
        elseif ($node -is [System.Management.Automation.Language.ThrowStatementAst])
        {
            if ($node.Pipeline -is [System.Management.Automation.Language.PipelineAst] -and $node.Pipeline.PipelineElements.Count -eq 1 -and $node.Pipeline.PipelineElements[0] -is [System.Management.Automation.Language.CommandExpressionAst])
            {
                foreach ($text in Get-MessageString -Node $node.Pipeline.PipelineElements[0].Expression)
                {
                    $candidate.Add(@{ Node = $text; What = 'the message of an exception' })
                }
            }
        }
        elseif ($node.GetCommandName() -in $script:MessageCommand)
        {
            foreach ($element in $node.CommandElements | Select-Object -Skip 1)
            {
                foreach ($text in Get-MessageString -Node $element)
                {
                    $candidate.Add(@{ Node = $text; What = 'a message' })
                }
            }
        }
    }

    # A string of two calls, as of a nested exception, counts once
    $seen = [System.Collections.Generic.HashSet[int]]::new()
    foreach ($entry in $candidate)
    {
        if (-not $seen.Add($entry.Node.Extent.StartOffset))
        {
            continue
        }
        $finding = Get-StringFinding -Node $entry.Node -What $entry.What
        if ($finding)
        {
            $found.Add($finding)
        }
    }

    return $found.ToArray()
}

function Find-PatternMessageFinding
{
    <#
    .SYNOPSIS
    The semicolons in the strings of a pattern, line by line, where a line that is a comment does not count.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [AllowEmptyString()]
        [string[]]$Line,

        [Parameter(Mandatory)]
        [regex]$Pattern,

        [Parameter(Mandatory)]
        [string]$What,

        [Parameter(Mandatory)]
        [string]$CommentStart
    )

    $found = [System.Collections.Generic.List[object]]::new()
    for ($n = 0; $n -lt $Line.Count; $n++)
    {
        if ($Line[$n].TrimStart().StartsWith($CommentStart, [System.StringComparison]::Ordinal))
        {
            continue
        }

        # The code of a shell expansion, ${...} or $(...), does not count
        $texts = @(foreach ($match in $Pattern.Matches($Line[$n])) { [regex]::Replace($match.Groups['text'].Value, '\$\{[^}]*\}|\$\([^)]*\)', '') })
        if ($texts -match ';')
        {
            $found.Add((New-ConventionFinding -Line ($n + 1) -Rule 'user-text-semicolon' -Message ($script:Message -f $What)))
        }
    }

    return $found.ToArray()
}

function Find-ScriptUserTextFinding
{
    <#
    .SYNOPSIS
    The semicolons in the messages of one script, chosen by its path: PowerShell and the hooks (an echo).
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [AllowEmptyString()]
        [string[]]$Line,

        [Parameter(Mandatory)]
        [string]$RelativePath
    )

    if ($RelativePath.EndsWith('.ps1', [System.StringComparison]::OrdinalIgnoreCase) -or $RelativePath.EndsWith('.psm1', [System.StringComparison]::OrdinalIgnoreCase))
    {
        return Find-PowerShellMessageFinding -Line $Line
    }
    if ($RelativePath.StartsWith('.githooks/', [System.StringComparison]::Ordinal))
    {
        return Find-PatternMessageFinding -Line $Line -Pattern $script:Echo -What 'the message of an echo' -CommentStart '#'
    }

    return @()
}

Export-ModuleMember -Function Find-ScriptUserTextFinding
