using System;

using AzuraCast.Api.Stations;
using AzuraCast.Api.Stations.HlsStreams;
using AzuraCast.Api.Stations.MountPoints;

using Xunit;

namespace AzuraCast.NET.Tests.Stations;

/// <summary>
/// The URL builders write the addresses that the server gives out, without a request.
/// </summary>
public sealed class StationUrlsTests
{
    private static readonly Uri Base = new(RootTestKit.Address);

    [Fact]
    public void ACustomListenAddressWinsOverTheMountName()
    {
        AzuraCastStationMount mount = new() { Id = 1, Name = "/radio.mp3", CustomListenUrl = "https://stream.example/live" };

        Assert.Equal(new Uri("https://stream.example/live"), AzuraCastStationUrls.GetListenUri(Base, "azuratest_radio", mount));
    }

    [Theory]
    [InlineData(RootTestKit.Address, " ", "stationShortName")]
    [InlineData(RootTestKit.Address, "..", "stationShortName")]
    [InlineData("http://[fe80::1%25eth0]/", "azuratest_radio", "baseAddress")]
    public void ACustomListenAddressDoesNotHideABadArgument(string baseAddress, string stationShortName, string parameterName)
    {
        Uri given = new(baseAddress, UriKind.RelativeOrAbsolute);
        AzuraCastStationMount mount = new() { Id = 1, Name = "/radio.mp3", CustomListenUrl = "https://stream.example/live" };

        ArgumentException exception = Assert.Throws<ArgumentException>(() => AzuraCastStationUrls.GetListenUri(given, stationShortName, mount));

        Assert.Equal(parameterName, exception.ParamName);
    }

    [Fact]
    public void ACustomListenAddressThatIsNotHttpFallsBackToTheMountName()
    {
        AzuraCastStationMount mount = new() { Id = 1, Name = "/radio.mp3", CustomListenUrl = "javascript:alert(1)" };

        Assert.Equal(new Uri("https://radio.example/listen/azuratest_radio/radio.mp3"), AzuraCastStationUrls.GetListenUri(Base, "azuratest_radio", mount));
    }

    [Fact]
    public void AMountNameWithADotSegmentIsRejected()
    {
        AzuraCastStationMount mount = new() { Id = 1, Name = "/../admin" };

        ArgumentException exception = Assert.Throws<ArgumentException>(() => AzuraCastStationUrls.GetListenUri(Base, "azuratest_radio", mount));

        Assert.Equal("mount", exception.ParamName);
    }

    [Fact]
    public void TheBaseAddressKeepsItsPathAndNeedsNoTrailingSlash()
    {
        AzuraCastStationMount mount = new() { Id = 1, Name = "/radio.mp3" };

        Assert.Equal(new Uri("https://host.example/azura/listen/s/radio.mp3"), AzuraCastStationUrls.GetListenUri(new Uri("https://host.example/azura"), "s", mount));
    }

    [Fact]
    public void TheShortNameAndEachPartOfTheMountNameAreEscaped()
    {
        AzuraCastStationMount mount = new() { Id = 1, Name = "/my?mount#1.mp3" };

        Assert.Equal("https://radio.example/listen/a%3Fb/my%3Fmount%231.mp3", AzuraCastStationUrls.GetListenUri(Base, "a?b", mount).AbsoluteUri);
    }

    [Fact]
    public void TheHlsPlaylistsAreTheMasterAndOneForEachStream()
    {
        AzuraCastStationHlsStream stream = new() { Id = 1, Name = "aac_lofi" };

        Assert.Equal(new Uri("https://radio.example/hls/azuratest_radio/live.m3u8"), AzuraCastStationUrls.GetHlsMasterPlaylistUri(Base, "azuratest_radio"));
        Assert.Equal(new Uri("https://radio.example/hls/azuratest_radio/aac_lofi.m3u8"), AzuraCastStationUrls.GetHlsStreamUri(Base, "azuratest_radio", stream));
    }

    [Fact]
    public void ThePublicPlayerIsUnderThePublicPath()
        => Assert.Equal(new Uri("https://radio.example/public/azuratest_radio"), AzuraCastStationUrls.GetPublicPlayerUri(Base, "azuratest_radio"));

    [Fact]
    public void ABuilderRejectsAMissingArgument()
    {
        Uri relative = new("/relative", UriKind.Relative);

        ArgumentNullException noBase = Assert.Throws<ArgumentNullException>(static () => AzuraCastStationUrls.GetPublicPlayerUri(NullArgument.Of<Uri>(), "azuratest_radio"));
        ArgumentException blankStation = Assert.Throws<ArgumentException>(static () => AzuraCastStationUrls.GetPublicPlayerUri(Base, " "));
        ArgumentException relativeBase = Assert.Throws<ArgumentException>(() => AzuraCastStationUrls.GetPublicPlayerUri(relative, "azuratest_radio"));

        Assert.Equal("baseAddress", noBase.ParamName);
        Assert.Equal("stationShortName", blankStation.ParamName);
        Assert.Equal("baseAddress", relativeBase.ParamName);
    }
}
