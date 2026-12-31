using System;

using AzuraCast.Api;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// The station reference: the two conversions, their checks, and the value that a path takes.
/// </summary>
public sealed class RootStationRefTests
{
    [Theory]
    [InlineData(0L)]
    [InlineData(-1L)]
    public void AnIdOfZeroOrLessIsRejected(long id)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => AzuraCastStationRef.FromInt64(id));
        Assert.Throws<ArgumentOutOfRangeException>(() => (AzuraCastStationRef)id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(".")]
    public void AShortNameThatIsNoPathSegmentIsRejected(string shortName)
    {
        Assert.Throws<ArgumentException>(() => AzuraCastStationRef.FromString(shortName));
        Assert.Throws<ArgumentException>(() => (AzuraCastStationRef)shortName);
    }

    [Fact]
    public void ANullShortNameIsRejected()
        => Assert.Throws<ArgumentNullException>(static () => AzuraCastStationRef.FromString(NullArgument.Of<string>()));
}
