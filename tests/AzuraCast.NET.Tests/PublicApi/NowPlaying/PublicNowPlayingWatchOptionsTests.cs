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

    [Fact]
    public void TheEdgesOfTheRangesAreAccepted()
    {
        AzuraCastNowPlayingWatchOptions options = new()
        {
            ConnectTimeout = TimeSpan.FromSeconds(1),
            MaxReconnectDelay = TimeSpan.FromHours(1),
            MaxReconnectAttempts = 1000
        };

        options.MaxReconnectAttempts = 0;

        Assert.Equal(TimeSpan.FromSeconds(1), options.ConnectTimeout);
        Assert.Equal(TimeSpan.FromHours(1), options.MaxReconnectDelay);
        Assert.Equal(0, options.MaxReconnectAttempts);

        options.ConnectTimeout = TimeSpan.FromHours(1);
        options.MaxReconnectDelay = TimeSpan.FromSeconds(1);

        Assert.Equal(TimeSpan.FromHours(1), options.ConnectTimeout);
        Assert.Equal(TimeSpan.FromSeconds(1), options.MaxReconnectDelay);
    }

    [Fact]
    public void TheDefaultsOfTheOptionsAreThirtySecondsTenAttemptsAndOneMinute()
    {
        AzuraCastNowPlayingWatchOptions options = new();

        Assert.Equal(TimeSpan.FromSeconds(30), options.ConnectTimeout);
        Assert.Equal(10, options.MaxReconnectAttempts);
        Assert.Equal(TimeSpan.FromMinutes(1), options.MaxReconnectDelay);
    }
}
