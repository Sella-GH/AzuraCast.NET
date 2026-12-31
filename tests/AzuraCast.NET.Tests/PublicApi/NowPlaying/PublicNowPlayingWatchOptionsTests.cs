using System;

using AzuraCast.Api.PublicApi.NowPlaying;

using Xunit;

namespace AzuraCast.NET.Tests.PublicApi.NowPlaying;

/// <summary>
/// The <see cref="AzuraCastNowPlayingWatchOptions"/> of a watch: their defaults and the ranges that they refuse a value outside of.
/// </summary>
public sealed class PublicNowPlayingWatchOptionsTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(3601)]
    public void AConnectTimeoutOutsideItsRangeIsRefusedWhenItIsAssigned(int seconds)
    {
        AzuraCastNowPlayingWatchOptions options = new();

        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => options.ConnectTimeout = TimeSpan.FromSeconds(seconds));

        Assert.Equal(nameof(AzuraCastNowPlayingWatchOptions.ConnectTimeout), exception.ParamName);
        Assert.Equal(TimeSpan.FromSeconds(30), options.ConnectTimeout);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3601)]
    public void AReconnectDelayOutsideItsRangeIsRefusedWhenItIsAssigned(int seconds)
    {
        AzuraCastNowPlayingWatchOptions options = new();

        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => options.MaxReconnectDelay = TimeSpan.FromSeconds(seconds));

        Assert.Equal(nameof(AzuraCastNowPlayingWatchOptions.MaxReconnectDelay), exception.ParamName);
        Assert.Equal(TimeSpan.FromMinutes(1), options.MaxReconnectDelay);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1001)]
    public void ANumberOfAttemptsOutsideItsRangeIsRefusedWhenItIsAssigned(int attempts)
    {
        AzuraCastNowPlayingWatchOptions options = new();

        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => options.MaxReconnectAttempts = attempts);

        Assert.Equal(nameof(AzuraCastNowPlayingWatchOptions.MaxReconnectAttempts), exception.ParamName);
        Assert.Equal(10, options.MaxReconnectAttempts);
    }
}
