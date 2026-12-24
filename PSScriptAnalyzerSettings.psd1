# The one PSScriptAnalyzer configuration of this repository: scripts/Test-PowerShell.ps1 with its formatter and the editor read it.
# A rule that is switched off has its reason above it.
@{
    # Every finding fails, whatever its severity, and ParseError is the severity of a script that does not parse
    Severity = @('ParseError', 'Error', 'Warning', 'Information')

    # No IncludeRules: that would switch the default rules off. The rules below the Rules key that are off by default are switched on there.

    # Default rules that do not fit these scripts
    ExcludeRules = @(
        # The scripts report to the person who runs them in the console
        'PSAvoidUsingWriteHost'
        # A function is named for what it returns, even when that is a collection
        'PSUseSingularNouns'
        # The scripts are non-interactive checks that run unattended, so -WhatIf and -Confirm serve nobody
        'PSUseShouldProcessForStateChangingFunctions'
        # The files are UTF-8 without a byte order mark, which PowerShell 7 reads
        'PSUseBOMForUnicodeEncodedFile'
    )

    Rules = @{
        PSPlaceOpenBrace = @{
            Enable = $true
            OnSameLine = $false
            NewLineAfter = $true
            IgnoreOneLineBlock = $true
        }

        PSPlaceCloseBrace = @{
            Enable = $true
            NewLineAfter = $true
            IgnoreOneLineBlock = $true
            NoEmptyLineBefore = $false
        }

        PSUseConsistentIndentation = @{
            Enable = $true
            Kind = 'space'
            IndentationSize = 4
            PipelineIndentation = 'IncreaseIndentationForFirstPipeline'
        }

        PSUseConsistentWhitespace = @{
            Enable = $true
            CheckInnerBrace = $true
            CheckOpenBrace = $true
            CheckOpenParen = $true
            CheckOperator = $true
            CheckPipe = $true
            CheckPipeForRedundantWhitespace = $false
            CheckSeparator = $true
            CheckParameter = $false
            IgnoreAssignmentOperatorInsideHashTable = $true
        }

        PSAvoidSemicolonsAsLineTerminators = @{
            Enable = $true
        }

        PSUseCorrectCasing = @{
            Enable = $true
            CheckCommands = $true
            CheckKeyword = $true
            CheckOperator = $true
        }

        PSUseCompatibleSyntax = @{
            Enable = $true
            TargetVersions = @('7.4')
        }
    }
}
