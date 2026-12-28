using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Logging;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

using Microsoft.Extensions.Logging;

namespace AzuraCast.Api.PublicApi.NowPlaying.Live;

/// <summary>
/// Watches the live feed of an installation for a set of stations: it opens the stream, reconnects when it drops and turns every new publication into an update.
/// </summary>
/// <param name="context">What every area of the client holds.</param>
/// <param name="nowPlaying">The now-playing area, which reads each station once before the stream opens.</param>
/// <param name="options">The checked options of this watch.</param>
/// <remarks>
/// The feed is the path that AzuraCast's web server routes to its Centrifugo server, with the channel <c language="text">station:&lt;short name&gt;</c> for each station.
/// The server sends the last publication of each channel when a connection opens, so a reconnect repeats an update that the consumer has seen, and the watcher passes on only a publication whose now-playing data or triggers differ from the last one of its station.
/// </remarks>
internal sealed class AzuraCastNowPlayingWatcher(AzuraCastClientContext context, IAzuraCastPublicNowPlayingApi nowPlaying, AzuraCastNowPlayingWatchOptions options)
{
    internal const string FeedPath = AzuraCastConnection.ApiSegment + FeedTemplate;
    internal const string ConnectOperation = "connectLiveNowPlaying";
    internal const string ConnectKey = "cf_connect";
    private const string FeedTemplate = "/live/nowplaying/sse";
    private const string ChannelPrefix = "station:";
    private const double JitterFloor = 0.5;
    private const int ServerReconnectFrom = 3000;
    private const int ServerReconnectBefore = 3500;
    private const int ApplicationReconnectFrom = 4000;
    private const int ApplicationReconnectBefore = 4500;
    private static readonly TimeSpan InitialDelay = TimeSpan.FromSeconds(1);
#pragma warning disable S2245 // The jitter spreads reconnects and is not security relevant (2026-12-13).
    private readonly Random _random = (options.JitterSeed is { } seed) ? new Random(seed) : Random.Shared;
#pragma warning restore S2245

    /// <summary>
    /// Reads each station once, then yields the updates of all of them until the caller cancels.
    /// </summary>
    /// <param name="stations">The stations to watch, without a null entry.</param>
    /// <param name="cancellationToken">The token of the caller, which ends the enumeration with an <see cref="System.OperationCanceledException"/>.</param>
    /// <returns>The updates.</returns>
    /// <exception cref="AzuraCastException">A station does not exist, the server answered with an error that a reconnect does not cure, or the connection dropped more often in a row than the options allow.</exception>
    /// <exception cref="AzuraCastLiveDisconnectedException">The server disconnected the client with a code outside 3000 to 3499 and 4000 to 4499, after which Centrifugo's rule is not to reconnect.</exception>
    /// <exception cref="System.OperationCanceledException">The caller cancelled.</exception>
    public async IAsyncEnumerable<AzuraCastNowPlayingUpdate> WatchAsync(IReadOnlyList<AzuraCastStationRef> stations, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        Dictionary<string, AzuraCastStationRef> channels = await ReadChannelsAsync(stations, cancellationToken).ConfigureAwait(false);
        AzuraCastLiveSession session = new(channels, CreateConnectRequest(channels));
        int failures = 0;
        while (true)
        {
            session.Failure = null;
            session.IsHealthy = false;
            session.Ending = AzuraCastLiveEnding.Failure;
            await foreach (AzuraCastNowPlayingUpdate update in RunConnectionAsync(session, cancellationToken).WithCancellation(cancellationToken).ConfigureAwait(false))
            {
                yield return update;
            }

            if (session.Failure is not { } failure)
                continue;

            failures = (session.IsHealthy) ? 1 : failures + 1;

            LogEnd(session, failure, failures);
            if (failure is AzuraCastLiveDisconnectedException)
                throw failure;

            if (failures > options.MaxReconnectAttempts)
                throw failure;

            TimeSpan delay = GetDelay(failures);
            if (GetRetryAfter(failure) is { } retryAfter && retryAfter > delay)
                delay = (retryAfter < options.MaxReconnectDelay) ? retryAfter : options.MaxReconnectDelay;

            context.Sender.Logger.NowPlayingStreamDropped(failure.RequestPath ?? string.Empty, DescribeFailureType(failure), delay, failures, options.MaxReconnectAttempts);
            await Task.Delay(delay, context.Sender.TimeProvider, cancellationToken).ConfigureAwait(false);
        }
    }

    private void LogEnd(AzuraCastLiveSession session, AzuraCastException failure, int failures)
    {
        ILogger logger = context.Sender.Logger;
        if (!logger.IsEnabled(LogLevel.Debug))
            return;

        string endType = session.Ending switch
        {
            AzuraCastLiveEnding.StreamEnded => "the end of the stream",
            AzuraCastLiveEnding.Disconnect => (session.DisconnectCode is { } code)
                ? string.Create(CultureInfo.InvariantCulture, $"a disconnect with the code {code}")
                : "a disconnect without a code",
            AzuraCastLiveEnding.Failure or _ => DescribeFailureType(failure)
        };

        string health = (session.IsHealthy) ? "healthy" : "unhealthy";

        logger.LiveStreamEnded(failure.RequestPath ?? string.Empty, endType, health, failures);
    }

    private static string DescribeFailureType(AzuraCastException failure)
        => failure switch
        {
            AzuraCastTransportException => nameof(AzuraCastTransportException),
            AzuraCastServerException => nameof(AzuraCastServerException),
            AzuraCastRateLimitException => nameof(AzuraCastRateLimitException),
            _ => nameof(AzuraCastException)
        };

    private static TimeSpan? GetRetryAfter(AzuraCastException failure)
        => (failure as AzuraCastApiException)?.RetryAfter;

    private static bool IsReconnectable(AzuraCastException exception)
        => exception is AzuraCastTransportException or AzuraCastServerException or AzuraCastRateLimitException;

    private static string CreateConnectRequest(Dictionary<string, AzuraCastStationRef> channels)
    {
        AzuraCastLiveSubscribe subscribe = new() { Recover = true };
        Dictionary<string, AzuraCastLiveSubscribe> subscriptions = [with(channels.Count, StringComparer.Ordinal)];
        foreach (string channel in channels.Keys)
        {
            subscriptions.Add(channel, subscribe);
        }

        AzuraCastLiveConnectRequest request = new() { Subs = subscriptions };
        return JsonSerializer.Serialize(request, AzuraCastLiveJsonContext.Default.AzuraCastLiveConnectRequest);
    }

    private static string DescribeDisconnect(AzuraCastLiveDisconnect disconnect, AzuraCastLiveStream stream)
    {
        string code = (disconnect.Code is { } number)
            ? string.Create(CultureInfo.InvariantCulture, $" with the code {number}")
            : string.Empty;

        string shown = (disconnect.Reason is null)
            ? string.Empty
            : AzuraCastText.CollapseWhitespace(AzuraCastRequestRedaction.Redact(disconnect.Reason, stream.Address, stream.ApiKey), AzuraCastText.MaxMessageLength);

        string reason = (shown.Length is 0) ? string.Empty : $" ({shown})";

        return $"was disconnected by the server{code}{reason}";
    }

    private TimeSpan GetDelay(int attempt)
    {
        TimeSpan longest = options.MaxReconnectDelay;
        TimeSpan delay = InitialDelay;
        for (int step = 1; step < attempt && delay < longest; step++)
        {
            delay += delay;
        }

        if (delay > longest)
            delay = longest;

#pragma warning disable S2245, CA5394 // The jitter spreads reconnects and is not security relevant (2026-12-13).
        double share = JitterFloor + ((1 - JitterFloor) * _random.NextDouble());
#pragma warning restore S2245, CA5394
        return delay * share;
    }

    private async Task<Dictionary<string, AzuraCastStationRef>> ReadChannelsAsync(IReadOnlyList<AzuraCastStationRef> stations, CancellationToken cancellationToken)
    {
        Dictionary<string, AzuraCastStationRef> channels = [with(stations.Count, StringComparer.Ordinal)];
        foreach (AzuraCastStationRef station in stations)
        {
            AzuraCastNowPlaying current = await nowPlaying.GetAsync(station, cancellationToken).ConfigureAwait(false);
            channels.TryAdd(ChannelPrefix + current.Station.Shortcode, station);
        }

        return channels;
    }

#pragma warning disable CA2000, RUL0012 // The caller disposes the stream, and the task is passed on, so an attempt without a listener allocates nothing for the telemetry (2026-12-25).
    private Task<AzuraCastLiveStream> OpenAsync(AzuraCastLiveSession session, CancellationToken cancellationToken)
        => (context.Telemetry.IsEnabled)
            ? context.Telemetry.MeasureAsync(ConnectOperation, HttpMethod.Get, FeedTemplate, (Watcher: this, Session: session), static (state, token) => state.Watcher.OpenCoreAsync(state.Session, token), cancellationToken)
            : OpenCoreAsync(session, cancellationToken);
#pragma warning restore CA2000, RUL0012

    private async Task<AzuraCastLiveStream> OpenCoreAsync(AzuraCastLiveSession session, CancellationToken cancellationToken)
    {
        AzuraCastConnection connection = await context.ResolveAsync(AzuraCastOperationScope.Public, station: null, cancellationToken).ConfigureAwait(false);
        Uri address = new(connection.BaseAddress, $"{FeedPath}?{ConnectKey}={Uri.EscapeDataString(session.ConnectRequest)}");
        if (context.Sender.Logger.IsEnabled(LogLevel.Debug))
            context.Sender.Logger.LiveConnecting(AzuraCastRequestPath.Get(address), string.Join(", ", session.Channels.Keys));

        return await AzuraCastLiveStream.OpenAsync(context.Sender, connection, address, options.ConnectTimeout, cancellationToken).ConfigureAwait(false);
    }

    private async IAsyncEnumerable<AzuraCastNowPlayingUpdate> RunConnectionAsync(AzuraCastLiveSession session, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        AzuraCastLiveStream? stream = null;
        try
        {
#pragma warning disable CA2000 // The await using below disposes the stream (2026-12-13).
            stream = await OpenAsync(session, cancellationToken).ConfigureAwait(false);
#pragma warning restore CA2000
        }
        catch (AzuraCastException exception) when (IsReconnectable(exception))
        {
            session.Failure = exception;
        }

        if (stream is null)
            yield break;

        await using (stream.ConfigureAwait(false))
        {
            while (session.Failure is null)
            {
                AzuraCastLiveMessage? message;
                try
                {
                    message = await stream.ReadAsync().ConfigureAwait(false);
                }
                catch (AzuraCastException exception) when (IsReconnectable(exception))
                {
                    session.Failure = exception;
                    yield break;
                }

                session.Failure = GetEnd(message, stream);
                session.Ending = GetEnding(message);
                session.DisconnectCode = message?.Disconnect?.Code;
                session.IsHealthy |= message is { Connect: null, Disconnect: null };
                LogMessage(message, stream.Address);
                foreach (AzuraCastNowPlayingUpdate update in ReadUpdates(message, session, stream.Address))
                {
                    yield return update;
                }
            }
        }
    }

    private void LogMessage(AzuraCastLiveMessage? message, Uri address)
    {
        ILogger logger = context.Sender.Logger;
        if (message is null || !logger.IsEnabled(LogLevel.Debug))
            return;

        if (message.Connect is { } connect)
        {
            int recovered = 0;
            foreach (AzuraCastLiveSubscription subscription in connect.Subs?.Values ?? [])
            {
                recovered += subscription.Publications?.Count ?? 0;
            }

            logger.LiveConnected(AzuraCastRequestPath.Get(address), connect.Ping, recovered);
        }
        else if (message is { Pub: null, Disconnect: null })
        {
            logger.LivePingReceived(AzuraCastRequestPath.Get(address));
        }
    }

    private static AzuraCastLiveEnding GetEnding(AzuraCastLiveMessage? message)
        => message switch
        {
            null => AzuraCastLiveEnding.StreamEnded,
            { Disconnect: null } => AzuraCastLiveEnding.Failure,
            _ => AzuraCastLiveEnding.Disconnect
        };

    private static AzuraCastException? GetEnd(AzuraCastLiveMessage? message, AzuraCastLiveStream stream)
        => message switch
        {
            null => stream.CreateDropped("ended"),
            { Disconnect: { Code: { } code } disconnect } when !IsReconnectCode(code) => stream.CreateDisconnected(code, disconnect.Reason, DescribeDisconnect(disconnect, stream)),
            { Disconnect: { } disconnect } => stream.CreateDropped(DescribeDisconnect(disconnect, stream)),
            _ => null
        };

    private static bool IsReconnectCode(int code)
        => code is (>= ServerReconnectFrom and < ServerReconnectBefore) or (>= ApplicationReconnectFrom and < ApplicationReconnectBefore);

    private List<AzuraCastNowPlayingUpdate> ReadUpdates(AzuraCastLiveMessage? message, AzuraCastLiveSession session, Uri address)
    {
        List<AzuraCastNowPlayingUpdate> updates = [];
        if (message?.Pub is { } publication && message.Channel is { } channel)
            AddUpdate(updates, channel, publication, session, address);

        if (message?.Connect?.Subs is { } subscriptions)
        {
            foreach (KeyValuePair<string, AzuraCastLiveSubscription> subscription in subscriptions)
            {
                foreach (AzuraCastLivePublication recovered in subscription.Value.Publications ?? [])
                {
                    AddUpdate(updates, subscription.Key, recovered, session, address);
                }
            }
        }

        return updates;
    }

    private void AddUpdate(List<AzuraCastNowPlayingUpdate> updates, string channel, AzuraCastLivePublication publication, AzuraCastLiveSession session, Uri address)
    {
        if (!session.Channels.TryGetValue(channel, out AzuraCastStationRef? station))
            return;

        context.Sender.Logger.LivePublicationReceived(channel, publication.Offset);
        if (publication.Data is not { Np.ValueKind: JsonValueKind.Object } data)
            return;

        string text = data.Np.GetRawText();
        IReadOnlyList<string> triggers = data.Triggers ?? [];
        if (session.IsRepeated(channel, text, triggers))
        {
            context.Sender.Logger.LiveDuplicateDropped(channel, publication.Offset);
            return;
        }

        AzuraCastNowPlaying nowPlayingData;
        try
        {
            nowPlayingData = data.Np.Deserialize(AzuraCastJsonContext.Default.AzuraCastNowPlaying) ?? throw new JsonException("The now-playing data is JSON null.");
        }
        catch (JsonException exception)
        {
            throw AzuraCastExceptionWrapper.CreateDeserialisation(context.Sender.Logger, HttpMethod.Get, address, HttpStatusCode.OK, nameof(AzuraCastNowPlaying), exception);
        }

        session.Remember(channel, text, triggers);
        AzuraCastNowPlayingUpdate update = new()
        {
            Station = station,
            NowPlaying = nowPlayingData,
            Triggers = triggers,
            ServerTime = data.CurrentTime ?? context.Sender.TimeProvider.GetUtcNow()
        };
        updates.Add(update);
    }
}
