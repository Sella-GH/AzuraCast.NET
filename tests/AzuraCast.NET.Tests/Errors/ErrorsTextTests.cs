using System;
using System.Text;

using AzuraCast.Api.Errors;

using Xunit;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// The shortening of the text of a message or an excerpt.
/// </summary>
public sealed class ErrorsTextTests
{
    [Theory]
    [InlineData("It failed", "It failed.")]
    [InlineData("It failed.", "It failed.")]
    [InlineData("Why?", "Why?")]
    [InlineData("Stop!", "Stop!")]
    [InlineData("A long text...", "A long text...")]
    [InlineData("", ".")]
    public void ASentenceEndsWithAMark(string text, string expected)
        => Assert.Equal(expected, AzuraCastText.EndSentence(text));

    [Fact]
    public void ASentenceNeedsATextAndAMessageHoldsFiveHundredUnits()
    {
        Assert.Throws<ArgumentNullException>(static () => AzuraCastText.EndSentence(NullArgument.Of<string>()));
        Assert.Equal(500, AzuraCastText.MaxMessageLength);
    }

    [Theory]
    [InlineData("  a \t\r\n b  ", 10, "a b")]
    [InlineData("   ", 10, "")]
    [InlineData("abcde", 5, "abcde")]
    [InlineData("abcdef", 5, "abcde...")]
    [InlineData("abc d", 5, "abc d")]
    [InlineData("abc de", 5, "abc d...")]
    [InlineData("abcde f", 5, "abcde...")]
    [InlineData("abcd  ef", 4, "abcd...")]
    public void TheTextIsCollapsedAndCutAtTheLength(string text, int maxLength, string expected)
        => Assert.Equal(expected, AzuraCastText.CollapseWhitespace(text, maxLength));

    [Theory]
    [InlineData("aaaa\U0001F600b", 5, "aaaa...")]
    [InlineData("aaaa\U0001F600b", 6, "aaaa\U0001F600...")]
    [InlineData("aaaa\U0001F600b", 7, "aaaa\U0001F600b")]
    [InlineData("aaaa\U0001F600bc", 6, "aaaa\U0001F600...")]
    [InlineData("aaa \U0001F600", 5, "aaa...")]
    [InlineData("aaa \U0001F600", 6, "aaa \U0001F600")]
    public void ACharacterOfTwoCodeUnitsIsNeverSplit(string text, int maxLength, string expected)
    {
        string result = AzuraCastText.CollapseWhitespace(text, maxLength);

        Assert.Equal(expected, result);
        foreach (Rune rune in result.EnumerateRunes())
        {
            Assert.NotEqual(Rune.ReplacementChar, rune);
        }
    }

    [Fact]
    public void TheResultNeverExceedsTheLengthPlusTheEllipsis()
    {
        string text = string.Join(' ', new string('x', 7), new string('y', 7), new string('z', 7));

        for (int maxLength = 1; maxLength <= text.Length; maxLength++)
        {
            string result = AzuraCastText.CollapseWhitespace(text, maxLength);

            Assert.True(result.Length <= maxLength + 3, result);
            Assert.Equal(result.Trim(), result);
        }
    }
}
