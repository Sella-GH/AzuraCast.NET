using System;
using System.Linq;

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
