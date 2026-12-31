using System;

using AzuraCast.Api;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

public sealed class AzuraCastPageRequestTests
{
    [Fact]
    public void ASizeBelowOneIsRefused()
    {
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(static () => new AzuraCastPageRequest() { Size = 0L });

        Assert.Equal(nameof(AzuraCastPageRequest.Size), exception.ParamName);
    }

    [Fact]
    public void ANumberBelowOneIsRefused()
    {
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(static () => new AzuraCastPageRequest() { Number = 0L, Size = 10 });

        Assert.Equal(nameof(AzuraCastPageRequest.Number), exception.ParamName);
    }
}
