using System;
using System.Text.Json;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

public sealed class UnixSecondsConverterTests
{
    private static UnixHolder? Read(string value)
        => JsonSerializer.Deserialize($$"""{"at":{{value}}}""", ConverterSampleContext.Default.UnixHolder);

    [Fact]
    public void ReadsAStringOfDigitsAsUnixSeconds()
        => Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1_700_000_000), Read("\"1700000000\"")?.At);

    [Fact]
    public void ReadsAFractionOfASecondAsWholeSeconds()
        => Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1_700_000_000), Read("1700000000.75")?.At);

    [Fact]
    public void ReadsZeroAsTheEpoch()
        => Assert.Equal(DateTimeOffset.UnixEpoch, Read("0")?.At);

    [Theory]
    [InlineData("true")]
    [InlineData("[]")]
    [InlineData("\"yesterday\"")]
    [InlineData("1e300")]
    public void RejectsAValueThatIsNotUnixSeconds(string value)
        => Assert.ThrowsAny<JsonException>(() => Read(value));

    [Fact]
    public void AFailureNamesTheProblemWithoutQuotingTheValue()
    {
        JsonException exception = Assert.ThrowsAny<JsonException>(static () => Read("99999999999999999"));

        Assert.Contains("outside the range of Unix seconds", exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("99999999999999999", exception.ToString(), StringComparison.Ordinal);
    }
}
