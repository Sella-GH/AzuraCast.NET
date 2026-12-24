using System;

using AzuraCast.Api;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The connection value: a normalised base address, an optional key, and a text that never shows the key.
/// </summary>
public sealed class HttpConnectionTests
{
    private static readonly Uri Address = new(RootTestKit.Address);

    [Theory]
    [InlineData("https://radio.example", "https://radio.example/")]
    [InlineData("https://radio.example/azuracast", "https://radio.example/azuracast/")]
    [InlineData("https://radio.example/azuracast/", "https://radio.example/azuracast/")]
    [InlineData("https://radio.example:8443/a/b", "https://radio.example:8443/a/b/")]
    public void TheBaseAddressEndsWithASlashAndKeepsItsPath(string given, string expected)
    {
        AzuraCastConnection connection = new(new Uri(given));

        Assert.Equal(expected, connection.BaseAddress.AbsoluteUri);
    }

    [Fact]
    public void AnHttpAddressNeedsTheExplicitOption()
    {
        Uri address = new("http://radio.example/");

        Assert.Throws<ArgumentException>(() => new AzuraCastConnection(address));
        Assert.Throws<ArgumentException>(() => new AzuraCastConnection(address, HttpTestHost.Key));

        AzuraCastConnection allowed = new(address, HttpTestHost.Key, allowInsecureHttp: true);
        Assert.True(allowed.AllowInsecureHttp);
    }

    [Theory]
    [InlineData("ftp://radio.example/")]
    [InlineData("https://user:secret@radio.example/")]
    [InlineData("https://radio.example/?a=1")]
    [InlineData("https://radio.example/#top")]
    public void AnAddressThatIsNotAPlainHttpAddressIsRejected(string given)
        => Assert.Throws<ArgumentException>(() => new AzuraCastConnection(new Uri(given)));

    [Theory]
    [InlineData("http://[fe80::1%25eth0]:8080/x/", "%25eth0")]
    [InlineData("http://[fe80::1%25eth0]:8080/x", "%25eth0")]
    [InlineData("http://[fe80::1%11]/", "%11")]
    public void AnAddressWithAnIPv6ZoneIdIsRejectedWithTheZone(string given, string zone)
    {
        ArgumentNullException.ThrowIfNull(zone);

        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AzuraCastConnection(new Uri(given), HttpTestHost.Key, allowInsecureHttp: true));

        Assert.Equal("baseAddress", exception.ParamName);
        Assert.Contains($"({zone})", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("http://[fe80::1]:8080/x", "http://[fe80::1]:8080/x/")]
    [InlineData("http://[2001:db8::1]/", "http://[2001:db8::1]/")]
    public void AnIPv6AddressWithoutAZoneIdIsKept(string given, string expected)
        => Assert.Equal(expected, new AzuraCastConnection(new Uri(given), HttpTestHost.Key, allowInsecureHttp: true).BaseAddress.AbsoluteUri);

    [Fact]
    public void ARelativeAddressIsRejected()
        => Assert.Throws<ArgumentException>(static () => new AzuraCastConnection(new Uri("/azuracast/", UriKind.Relative)));

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void AnEmptyKeyIsRejected(string key)
        => Assert.ThrowsAny<ArgumentException>(() => new AzuraCastConnection(Address, key));

    [Theory]
    [InlineData("SECRET a b")]
    [InlineData("SECRET\r\nX-Other: 1")]
    [InlineData("SECRETé")]
    public void AKeyThatAHeaderCannotCarryIsRejectedWithoutShowingIt(string key)
    {
        ArgumentNullException.ThrowIfNull(key);

        ArgumentException exception = Assert.ThrowsAny<ArgumentException>(() => new AzuraCastConnection(Address, key));

        Assert.DoesNotContain("SECRET", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AConnectionWithoutAKeyHasNone()
        => Assert.Null(new AzuraCastConnection(Address).ApiKey);

    [Fact]
    public void TheTextNeverShowsTheKey()
    {
        AzuraCastConnection connection = new(Address, HttpTestHost.Key);

        Assert.DoesNotContain(HttpTestHost.Key, connection.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain(HttpTestHost.Key, $"{connection}", StringComparison.Ordinal);
        Assert.Contains("ApiKey = hidden", connection.ToString(), StringComparison.Ordinal);
        Assert.Contains("ApiKey = none", new AzuraCastConnection(Address).ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void ConnectionsAreEqualWhenAddressKeyAndOptionAreEqual()
    {
        AzuraCastConnection first = new(Address, HttpTestHost.Key);

        Assert.Equal(first, new AzuraCastConnection(new Uri("https://radio.example"), HttpTestHost.Key));
        Assert.NotEqual(first, new AzuraCastConnection(Address, "FAKE-KEY-OTHER"));
        Assert.NotEqual(first, new AzuraCastConnection(Address));
    }
}
