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
