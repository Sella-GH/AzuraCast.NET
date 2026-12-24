using System;

using AzuraCast.Api.Http;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The one origin rule that the key handler and the redirect following of the sender share.
/// </summary>
public sealed class HttpOriginTests
{
    private static readonly Uri Connection = new("https://azuracast.example/");

    [Theory]
    [InlineData("https://azuracast.example/api/status")]
    [InlineData("HTTPS://AzuraCast.Example:443/x")]
    [InlineData("https://azuracast.example/")]
    public void TheSameSchemeHostAndPortIsTheSameOrigin(string target)
        => Assert.True(AzuraCastOrigin.IsSame(Connection, new Uri(target)));

    [Theory]
    [InlineData("http://azuracast.example/x")]
    [InlineData("https://other.example/x")]
    [InlineData("https://azuracast.example:8443/x")]
    [InlineData("https://sub.azuracast.example/x")]
    public void AnotherSchemeHostOrPortIsAnotherOrigin(string target)
        => Assert.False(AzuraCastOrigin.IsSame(Connection, new Uri(target)));

    [Fact]
    public void ARelativeOrMissingTargetIsAnotherOrigin()
    {
        Assert.False(AzuraCastOrigin.IsSame(Connection, new Uri("/x", UriKind.Relative)));
        Assert.False(AzuraCastOrigin.IsSame(Connection, target: null));
    }

    [Theory]
    [InlineData("https://xn--bcher-kva.example/x")]
    [InlineData("https://b\u00fccher.example/x")]
    public void AUnicodeAndAPunycodeSpellingOfAHostAreOneOrigin(string target)
        => Assert.True(AzuraCastOrigin.IsSame(new Uri("https://b\u00fccher.example/"), new Uri(target)));
}
