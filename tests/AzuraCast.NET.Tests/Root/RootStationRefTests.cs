using System;

using AzuraCast.Api;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// The station reference: the two conversions, their checks, and the value that a path takes.
/// </summary>
public sealed class RootStationRefTests
{
    [Fact]
    public void AnIdOfZeroOrLessIsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(static () => AzuraCastStationRef.FromInt64(0L));
        Assert.Throws<ArgumentOutOfRangeException>(static () => (AzuraCastStationRef)0L);
    }

    [Theory]
    [InlineData("  ")]
    [InlineData(".")]
    public void AShortNameThatIsNoPathSegmentIsRejected(string shortName)
    {
        Assert.Throws<ArgumentException>(() => AzuraCastStationRef.FromString(shortName));
        Assert.Throws<ArgumentException>(() => (AzuraCastStationRef)shortName);
    }
}
