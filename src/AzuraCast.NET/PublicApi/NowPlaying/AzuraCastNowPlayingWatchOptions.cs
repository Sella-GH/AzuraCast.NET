using System;
using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api.PublicApi.NowPlaying;

/// <summary>
/// How <see cref="IAzuraCastPublicNowPlayingApi.WatchAsync(System.Collections.Generic.IReadOnlyCollection{AzuraCastStationRef}, AzuraCastNowPlayingWatchOptions, System.Threading.CancellationToken)"/> connects, waits and gives up.
/// </summary>
/// <remarks>
/// An open stream has no timeout, because the server sends a ping about every 25 seconds, and the watch treats a silence longer than three pings as a dropped connection.
/// A setter throws for a value outside its range, so a wrong value fails where it is assigned, with the name of the option.
/// </remarks>
/// <seealso href="https://azuracast-dotnet.github.sellara.dev/guides/watch-now-playing.html">Watch now playing</seealso>
public sealed class AzuraCastNowPlayingWatchOptions
{
    /// <summary>
    /// The most reconnect attempts that <see cref="MaxReconnectAttempts"/> may have.
    /// </summary>
    private const int MaxAttempts = 1000;

    /// <summary>
    /// Gets or sets the time that the headers of a connection, and then the first message of the stream, may each take to arrive, from one second to one hour.
    /// </summary>
    /// <exception cref="System.ArgumentOutOfRangeException">The value is outside its range.</exception>
    /// <remarks>Defaults to 30 seconds.</remarks>
    public TimeSpan ConnectTimeout
    {
        get;
        [SuppressMessage("Usage", "MA0015:Specify the parameter name in ArgumentException", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-18).")]
        [SuppressMessage("Major Code Smell", "S3236:Caller information arguments should not be provided explicitly", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-18).")]
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, AzuraCastClientOptions.MinTime, nameof(ConnectTimeout));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, AzuraCastClientOptions.MaxCallTime, nameof(ConnectTimeout));
            field = value;
        }
    } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Gets or sets how many times in a row the watch reconnects after a dropped connection before it throws the last failure, from zero to 1000.
    /// </summary>
    /// <exception cref="System.ArgumentOutOfRangeException">The value is outside its range.</exception>
    /// <remarks>
    /// Defaults to 10, and zero never reconnects.
    /// The wait before each attempt doubles from about one second, with a random jitter of up to half of it, and is never longer than <see cref="MaxReconnectDelay"/>.
    /// A connection that receives a ping or an update after its connect reply starts the count again, so a server that drops every connection right after the reply uses the attempts up.
    /// </remarks>
    public int MaxReconnectAttempts
    {
        get;
        [SuppressMessage("Usage", "MA0015:Specify the parameter name in ArgumentException", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-18).")]
        [SuppressMessage("Major Code Smell", "S3236:Caller information arguments should not be provided explicitly", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-18).")]
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value, nameof(MaxReconnectAttempts));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaxAttempts, nameof(MaxReconnectAttempts));
            field = value;
        }
    } = 10;

    /// <summary>
    /// Gets or sets the longest wait before a reconnect, from one second to one hour.
    /// </summary>
    /// <exception cref="System.ArgumentOutOfRangeException">The value is outside its range.</exception>
    /// <remarks>
    /// Defaults to 60 seconds.
    /// The wait starts at about one second and doubles with each attempt, and each wait is a random share between half and all of that delay, so that many watches do not reconnect at the same moment.
    /// A longer <c language="text">Retry-After</c> of the server replaces the wait, up to this delay.
    /// </remarks>
    public TimeSpan MaxReconnectDelay
    {
        get;
        [SuppressMessage("Usage", "MA0015:Specify the parameter name in ArgumentException", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-18).")]
        [SuppressMessage("Major Code Smell", "S3236:Caller information arguments should not be provided explicitly", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-18).")]
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, AzuraCastClientOptions.MinTime, nameof(MaxReconnectDelay));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, AzuraCastClientOptions.MaxCallTime, nameof(MaxReconnectDelay));
            field = value;
        }
    } = TimeSpan.FromSeconds(60);

    /// <summary>
    /// Gets or sets the seed of the jitter of the reconnect delays, which makes the delays repeatable in tests.
    /// </summary>
    /// <remarks>Defaults to <see langword="null"/>, a random seed.</remarks>
    internal int? JitterSeed { get; set; }

    /// <summary>
    /// Copies the options, so a change that the caller makes later does not reach a watch that has started.
    /// </summary>
    /// <returns>The copy.</returns>
    internal AzuraCastNowPlayingWatchOptions CreateCopy()
        => new()
        {
            ConnectTimeout = ConnectTimeout,
            MaxReconnectAttempts = MaxReconnectAttempts,
            MaxReconnectDelay = MaxReconnectDelay,
            JitterSeed = JitterSeed
        };
}
