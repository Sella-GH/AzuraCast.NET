using System;

using AzuraCast.Api;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

public sealed class AzuraCastPageRequestTests
{
    [Fact]
    public void ARequestWithoutANumberAsksForTheFirstPage()
    {
        AzuraCastPageRequest request = new() { Size = 1 };

        Assert.Equal(1, request.Number);
        Assert.Equal(1, request.Size);
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(-1L)]
    public void ASizeBelowOneIsRefused(long size)
    {
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => new AzuraCastPageRequest() { Size = size });

        Assert.Equal(nameof(AzuraCastPageRequest.Size), exception.ParamName);
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(-1L)]
    public void ANumberBelowOneIsRefused(long number)
    {
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => new AzuraCastPageRequest() { Number = number, Size = 10 });

        Assert.Equal(nameof(AzuraCastPageRequest.Number), exception.ParamName);
    }
}
