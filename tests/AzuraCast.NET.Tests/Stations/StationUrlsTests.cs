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

    [Theory]
    [InlineData("/radio.mp3", "https://radio.example/listen/azuratest_radio/radio.mp3")]
    [InlineData("/dir/my radio.mp3", "https://radio.example/listen/azuratest_radio/dir/my%20radio.mp3")]
    public void TheListenAddressIsTheMountNameUnderTheStation(string mountName, string expected)
    {
        AzuraCastStationMount mount = new() { Id = 1, Name = mountName };

        Assert.Equal(new Uri(expected), AzuraCastStationUrls.GetListenUri(Base, "azuratest_radio", mount));
    }

    [Fact]
    public void ACustomListenAddressWinsOverTheMountName()
    {
        AzuraCastStationMount mount = new() { Id = 1, Name = "/radio.mp3", CustomListenUrl = "https://stream.example/live" };

        Assert.Equal(new Uri("https://stream.example/live"), AzuraCastStationUrls.GetListenUri(Base, "azuratest_radio", mount));
    }

    [Theory]
    [InlineData(RootTestKit.Address, " ", "stationShortName")]
    [InlineData(RootTestKit.Address, "..", "stationShortName")]
    [InlineData("/relative", "azuratest_radio", "baseAddress")]
    [InlineData("http://[fe80::1%25eth0]/", "azuratest_radio", "baseAddress")]
    public void ACustomListenAddressDoesNotHideABadArgument(string baseAddress, string stationShortName, string parameterName)
    {
        Uri given = new(baseAddress, UriKind.RelativeOrAbsolute);
        AzuraCastStationMount mount = new() { Id = 1, Name = "/radio.mp3", CustomListenUrl = "https://stream.example/live" };

        ArgumentException exception = Assert.Throws<ArgumentException>(() => AzuraCastStationUrls.GetListenUri(given, stationShortName, mount));

        Assert.Equal(parameterName, exception.ParamName);
    }

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("file:///etc/passwd")]
    [InlineData("ftp://stream.example/live")]
    public void ACustomListenAddressThatIsNotHttpFallsBackToTheMountName(string customAddress)
    {
        AzuraCastStationMount mount = new() { Id = 1, Name = "/radio.mp3", CustomListenUrl = customAddress };

        Assert.Equal(new Uri("https://radio.example/listen/azuratest_radio/radio.mp3"), AzuraCastStationUrls.GetListenUri(Base, "azuratest_radio", mount));
    }

    [Theory]
    [InlineData("/../admin")]
    [InlineData("/a/./b.mp3")]
    [InlineData("..")]
    public void AMountNameWithADotSegmentIsRejected(string mountName)
    {
        AzuraCastStationMount mount = new() { Id = 1, Name = mountName };

        ArgumentException exception = Assert.Throws<ArgumentException>(() => AzuraCastStationUrls.GetListenUri(Base, "azuratest_radio", mount));

        Assert.Equal("mount", exception.ParamName);
    }

    [Fact]
    public void AStreamNameWithADotSegmentIsRejected()
    {
        AzuraCastStationHlsStream stream = new() { Id = 1, Name = "../admin" };

        ArgumentException exception = Assert.Throws<ArgumentException>(() => AzuraCastStationUrls.GetHlsStreamUri(Base, "azuratest_radio", stream));

        Assert.Equal("stream", exception.ParamName);
    }

    [Fact]
    public void TheBaseAddressKeepsItsPathAndNeedsNoTrailingSlash()
    {
        AzuraCastStationMount mount = new() { Id = 1, Name = "/radio.mp3" };

        Assert.Equal(new Uri("https://host.example/azura/listen/s/radio.mp3"), AzuraCastStationUrls.GetListenUri(new Uri("https://host.example/azura"), "s", mount));
    }

    [Fact]
    public void TheHlsPlaylistsAreTheMasterAndOneForEachStream()
    {
        AzuraCastStationHlsStream stream = new() { Id = 1, Name = "aac_lofi" };

        Assert.Equal(new Uri("https://radio.example/hls/azuratest_radio/live.m3u8"), AzuraCastStationUrls.GetHlsMasterPlaylistUri(Base, "azuratest_radio"));
        Assert.Equal(new Uri("https://radio.example/hls/azuratest_radio/aac_lofi.m3u8"), AzuraCastStationUrls.GetHlsStreamUri(Base, "azuratest_radio", stream));
    }

    [Theory]
    [InlineData(".")]
    [InlineData("..")]
    public void AShortNameThatIsADotSegmentIsRejected(string shortName)
    {
        AzuraCastStationHlsStream stream = new() { Id = 1, Name = "aac_lofi" };

        ArgumentException master = Assert.Throws<ArgumentException>(() => AzuraCastStationUrls.GetHlsMasterPlaylistUri(Base, shortName));
        ArgumentException playlist = Assert.Throws<ArgumentException>(() => AzuraCastStationUrls.GetHlsStreamUri(Base, shortName, stream));
        ArgumentException player = Assert.Throws<ArgumentException>(() => AzuraCastStationUrls.GetPublicPlayerUri(Base, shortName));

        Assert.All([master, playlist, player], static exception => Assert.Equal("stationShortName", exception.ParamName));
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

    [Theory]
    [InlineData("http://[fe80::1%25eth0]:8080/x/")]
    [InlineData("http://[fe80::1%25eth0]:8080/x")]
    public void ABuilderRejectsABaseAddressWithAnIPv6ZoneId(string given)
    {
        Uri zoned = new(given);

        ArgumentException exception = Assert.Throws<ArgumentException>(() => AzuraCastStationUrls.GetHlsMasterPlaylistUri(zoned, "azuratest_radio"));

        Assert.Equal("baseAddress", exception.ParamName);
        Assert.Contains("(%25eth0)", exception.Message, StringComparison.Ordinal);
    }
}
