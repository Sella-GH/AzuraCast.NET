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
    public void AnIdConvertsAndIsWrittenAsDigits()
    {
        AzuraCastStationRef station = 1234567L;

        Assert.Equal(1234567L, station.Id);
        Assert.Null(station.ShortName);
        Assert.Equal("1234567", station.PathValue);
    }

    [Fact]
    public void AShortNameConvertsAndIsTheValueOfThePath()
    {
        AzuraCastStationRef station = "my_radio";

        Assert.Equal("my_radio", station.ShortName);
        Assert.Null(station.Id);
        Assert.Equal("my_radio", station.PathValue);
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(-1L)]
    [InlineData(long.MinValue)]
    public void AnIdOfZeroOrLessIsRejected(long id)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => AzuraCastStationRef.FromInt64(id));
        Assert.Throws<ArgumentOutOfRangeException>(() => (AzuraCastStationRef)id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(".")]
    [InlineData("..")]
    public void AShortNameThatIsNoPathSegmentIsRejected(string shortName)
    {
        Assert.Throws<ArgumentException>(() => AzuraCastStationRef.FromString(shortName));
        Assert.Throws<ArgumentException>(() => (AzuraCastStationRef)shortName);
    }

    [Fact]
    public void ANullShortNameIsRejected()
        => Assert.Throws<ArgumentNullException>(static () => AzuraCastStationRef.FromString(NullArgument.Of<string>()));

    [Fact]
    public void ReferencesOfTheSameStationAreEqual()
    {
        Assert.Equal(AzuraCastStationRef.FromInt64(7), (AzuraCastStationRef)7L);
        Assert.Equal(AzuraCastStationRef.FromString("a"), (AzuraCastStationRef)"a");
        Assert.NotEqual(AzuraCastStationRef.FromInt64(7), AzuraCastStationRef.FromString("7"));
    }
}
