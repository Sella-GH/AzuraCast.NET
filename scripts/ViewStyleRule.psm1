# The rule view-style: what a view of a WinUI application writes that the compiler accepts and the rules for its look refuse.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Import-Module (Join-Path $PSScriptRoot 'ConventionFinding.psm1')
Import-Module (Join-Path $PSScriptRoot 'ConventionMarkup.psm1')

# An element without a default style, so a style of it has nothing to build on
$script:PlainElement = @(
    'Border', 'Canvas', 'ContentPresenter', 'Ellipse', 'FontIcon', 'Grid', 'Image', 'ItemsRepeater', 'Line', 'Path',
    'Rectangle', 'RelativePanel', 'RichTextBlock', 'StackPanel', 'SymbolIcon', 'TextBlock', 'Viewbox')

function Find-ViewStyleFinding
{
    <#
    .SYNOPSIS
    The places of a XAML file with a Binding, a theme dictionary without HighContrast, a style without BasedOn, bold, italic or small text, or a corner radius as a number.
    .OUTPUTS
    System.Management.Automation.PSCustomObject with Path, which is empty, Line, Rule, Message and AlsoLine, which is 0.
    #>
    [OutputType([object[]])]
    [CmdletBinding()]
    param(
        [Parameter(Mandatory)]
        [AllowEmptyCollection()]
        [AllowEmptyString()]
        [string[]]$Lines
    )

    $text = Get-MarkupText -Lines $Lines
    $places = [System.Collections.Generic.List[object]]::new()
    $simple = @(
        @{
            Pattern = '\{Binding[\s}]'
            Message = 'A Binding finds its path only at run time. Use x:Bind, or say in a waiver why it cannot express this.'
        }
        @{
            Pattern = '<(?:Bold|Italic)[\s>]|\bFontStyle="(?:Italic|Oblique)"|\bFontWeight="(?:Bold|ExtraBold|Black|ExtraBlack)"'
            Message = 'Bold and italic text is hard to read in some languages. Emphasis has the FontWeight SemiBold.'
        }
        @{
            Pattern = '\bCornerRadius="\s*(?!0(?:[,\s]+0)*\s*")[\d.][^"]*"'
            Message = 'A corner takes the resource ControlCornerRadius or OverlayCornerRadius and no number.'
        }
    )
    foreach ($entry in $simple)
    {
        foreach ($match in [regex]::Matches($text, $entry.Pattern))
        {
            $places.Add(@{ Position = $match.Index; Message = $entry.Message })
        }
    }

    # The FontSize of an icon is the size of a picture and not of a text
    foreach ($match in [regex]::Matches($text, '<(?!(?:\w+:)?\w*Icon(?:Source)?\s)[\w.:]+\s(?:[^>"]|"[^"]*")*>'))
    {
        $size = [regex]::Match($match.Value, '\bFontSize="(?<value>\d+(?:\.\d+)?)"')
        $least = $match.Value -match '\bFontWeight="SemiBold"' ? 14 : 12
        $culture = [cultureinfo]::InvariantCulture
        if ($size.Success -and [double]::Parse($size.Groups['value'].Value, $culture) -lt $least)
        {
            $message = "A text is at least 12 pixels high, or 14 in semibold, and this one has $($size.Groups['value'].Value)."
            $places.Add(@{ Position = $match.Index + $size.Index; Message = $message })
        }
    }

    foreach ($match in [regex]::Matches($text, '<Style\s(?:[^>"]|"[^"]*")*>'))
    {
        $target = [regex]::Match($match.Value, '\bTargetType="(?<name>\w+)"')
        if ($target.Success -and $target.Groups['name'].Value -notin $script:PlainElement -and
            $match.Value -notmatch '\bBasedOn=')
        {
            $message = "The style of $($target.Groups['name'].Value) has no BasedOn, so the control loses its default look."
            $places.Add(@{ Position = $match.Index; Message = $message })
        }
    }

    foreach ($match in [regex]::Matches($text, '(?s)<ResourceDictionary\.ThemeDictionaries>.*?</ResourceDictionary\.ThemeDictionaries>'))
    {
        if ($match.Value -notmatch 'x:Key="HighContrast"')
        {
            $message = 'The theme dictionaries have none for HighContrast, so a contrast theme gets the colours of another one.'
            $places.Add(@{ Position = $match.Index; Message = $message })
        }
    }

    $found = foreach ($place in $places)
    {
        $line = Get-MarkupLine -Text $text -Position $place.Position
        New-ConventionFinding -LineNumber $line -Rule 'view-style' -Message $place.Message
    }

    return [object[]]@($found)
}

Export-ModuleMember -Function Find-ViewStyleFinding
