using System;
using System.Linq;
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
    [InlineData("Why?", "Why?")]
    [InlineData("Stop!", "Stop!")]
    [InlineData("It failed.", "It failed.")]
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
    [InlineData("abcdef", 5, "abcde...")]
    [InlineData("abc d", 5, "abc d")]
    public void TheTextIsCollapsedAndCutAtTheLength(string text, int maxLength, string expected)
        => Assert.Equal(expected, AzuraCastText.CollapseWhitespace(text, maxLength));

    [Theory]
    [InlineData("aaaa\U0001F600b", 5, "aaaa...")]
    [InlineData("aaaa\U0001F600b", 7, "aaaa\U0001F600b")]
    [InlineData("aaa \U0001F600", 5, "aaa...")]
    public void ACharacterOfTwoCodeUnitsIsNeverSplit(string text, int maxLength, string expected)
    {
        string result = AzuraCastText.CollapseWhitespace(text, maxLength);

        Assert.Equal(expected, result);
        Assert.All(result.EnumerateRunes(), static rune => Assert.NotEqual(Rune.ReplacementChar, rune));
    }

    [Fact]
    public void TheResultNeverExceedsTheLengthPlusTheEllipsis()
    {
        string text = string.Join(' ', new string('x', 7), new string('y', 7), new string('z', 7));

        Assert.All(Enumerable.Range(1, text.Length), maxLength =>
        {
            string result = AzuraCastText.CollapseWhitespace(text, maxLength);

            Assert.True(result.Length <= maxLength + 3, result);
            Assert.Equal(result.Trim(), result);
        });
    }
}
