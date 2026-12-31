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

    [Fact]
    public void AnHttpAddressNeedsTheExplicitOption()
    {
        Uri address = new("http://radio.example/");

        Assert.Throws<ArgumentException>(() => new AzuraCastConnection(address));
        Assert.Throws<ArgumentException>(() => new AzuraCastConnection(address, HttpTestHost.Key));

        AzuraCastConnection allowed = new(address, HttpTestHost.Key, allowInsecureHttp: true);
        Assert.True(allowed.AllowInsecureHttp);
    }

    [Fact]
    public void AnAddressThatIsNotAPlainHttpAddressIsRejected()
        => Assert.Throws<ArgumentException>(static () => new AzuraCastConnection(new Uri("ftp://radio.example/")));

    [Fact]
    public void AnAddressWithAnIPv6ZoneIdIsRejectedWithTheZone()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(static () => new AzuraCastConnection(new Uri("http://[fe80::1%25eth0]:8080/x/"), HttpTestHost.Key, allowInsecureHttp: true));

        Assert.Equal("baseAddress", exception.ParamName);
        Assert.Contains("(%25eth0)", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AnIPv6AddressWithoutAZoneIdIsKept()
        => Assert.Equal("http://[fe80::1]:8080/x/", new AzuraCastConnection(new Uri("http://[fe80::1]:8080/x"), HttpTestHost.Key, allowInsecureHttp: true).BaseAddress.AbsoluteUri);

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void AnEmptyKeyIsRejected(string key)
        => Assert.ThrowsAny<ArgumentException>(() => new AzuraCastConnection(Address, key));

    [Theory]
    [InlineData("SECRET a b")]
    [InlineData("SECRETé")]
    public void AKeyThatAHeaderCannotCarryIsRejectedWithoutShowingIt(string key)
    {
        ArgumentNullException.ThrowIfNull(key);

        ArgumentException exception = Assert.ThrowsAny<ArgumentException>(() => new AzuraCastConnection(Address, key));

        Assert.DoesNotContain("SECRET", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TheTextNeverShowsTheKey()
    {
        AzuraCastConnection connection = new(Address, HttpTestHost.Key);

        Assert.DoesNotContain(HttpTestHost.Key, connection.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain(HttpTestHost.Key, $"{connection}", StringComparison.Ordinal);
        Assert.Contains("ApiKey = hidden", connection.ToString(), StringComparison.Ordinal);
        Assert.Contains("ApiKey = none", new AzuraCastConnection(Address).ToString(), StringComparison.Ordinal);
    }
}
