using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Net.ServerSentEvents;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Logging;

using Microsoft.Extensions.Logging;

namespace AzuraCast.Api.PublicApi.NowPlaying.Live;

/// <summary>
/// One open connection to the live feed: the messages that the server sends, read one at a time, with a watchdog that ends a stream that has gone silent.
/// </summary>
/// <remarks>
/// The watchdog allows the connect timeout until the first message and three ping intervals of silence after that, and it counts every message, a ping included.
/// It runs only while a read waits for data, so a consumer that is slow to take the next message never makes a healthy feed look silent.
/// A failure that ends the connection is an <see cref="AzuraCastTransportException"/>, so the caller decides whether to reconnect.
/// </remarks>
internal sealed class AzuraCastLiveStream : IAsyncDisposable
{
    private const int DefaultPingSeconds = 25;
    private const int SilentPings = 3;

    /// <summary>
    /// The longest ping interval that is taken from the server, so that no message can set a silence that a timer does not accept.
    /// </summary>
    private const int MaxPingSeconds = 3600;

    private readonly AzuraCastDownload _download;
    private readonly ILoggerFactory _loggerFactory;
    private readonly ILogger<AzuraCastLiveStream> _logger;
    private readonly CancellationToken _cancellationToken;
    private readonly CancellationTokenSource _silence;
    private readonly CancellationTokenSource _linked;
    private readonly IAsyncEnumerator<SseItem<AzuraCastLiveMessage>> _items;
    private bool _hasMessage;
    private TimeSpan _silenceLimit = TimeSpan.FromSeconds(DefaultPingSeconds * SilentPings);

    private AzuraCastLiveStream(AzuraCastDownload download, Uri address, in TimeSpan connectTimeout, ILoggerFactory loggerFactory, TimeProvider timeProvider, in CancellationToken cancellationToken)
    {
        _download = download;
        Address = address;
        _loggerFactory = loggerFactory;
        _logger = loggerFactory.CreateLogger<AzuraCastLiveStream>();
        _cancellationToken = cancellationToken;
        _silence = new CancellationTokenSource(connectTimeout, timeProvider);
        _linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _silence.Token);
        SseParser<AzuraCastLiveMessage> parser = SseParser.Create(download.Stream, ParseMessage);
        _items = parser.EnumerateAsync(_linked.Token).GetAsyncEnumerator(_linked.Token);
    }

    /// <summary>
    /// Gets the address of the stream.
    /// </summary>
    public Uri Address { get; }

    /// <summary>
    /// Gets the API key of the connection of the stream, which no exception of the library repeats, or <see langword="null"/> for none.
    /// </summary>
    public string? ApiKey
        => _download.ApiKey;

    /// <summary>
    /// Opens the stream.
    /// </summary>
    /// <param name="sender">The sender whose transfer client opens the stream.</param>
    /// <param name="connection">The connection to call.</param>
    /// <param name="address">The absolute address of the event stream with the connect request.</param>
    /// <param name="connectTimeout">The time the headers and then the first message may take to arrive.</param>
    /// <param name="cancellationToken">The token of the caller, which ends the stream.</param>
    /// <returns>The open stream, which the caller disposes.</returns>
    /// <exception cref="AzuraCastException">The server answered with an error or with something that is no event stream, or gave no answer.</exception>
    /// <exception cref="System.OperationCanceledException">The caller cancelled.</exception>
    public static async Task<AzuraCastLiveStream> OpenAsync(AzuraCastHttpSender sender, AzuraCastConnection connection, Uri address, TimeSpan connectTimeout, CancellationToken cancellationToken)
    {
        AzuraCastDownload download = await sender.SendEventStreamAsync(connection, address, connectTimeout, cancellationToken).ConfigureAwait(false);
        return new AzuraCastLiveStream(download, address, in connectTimeout, sender.LoggerFactory, sender.TimeProvider, in cancellationToken);
    }

    /// <summary>
    /// Reads the next message.
    /// </summary>
    /// <returns>The message, or <see langword="null"/> when the server ended the stream.</returns>
    /// <exception cref="AzuraCastTransportException">The connection failed, the first message took longer than the connect timeout or the stream went silent for longer than three ping intervals.</exception>
    /// <exception cref="AzuraCastResponseFormatException">A message is not JSON of the expected shape, or the stream cannot be decompressed.</exception>
    /// <exception cref="System.OperationCanceledException">The caller cancelled.</exception>
    public async Task<AzuraCastLiveMessage?> ReadAsync()
    {
        if (_hasMessage)
            _silence.CancelAfter(_silenceLimit);

        try
        {
            if (!await _items.MoveNextAsync().ConfigureAwait(false))
                return null;
        }
        catch (JsonException exception)
        {
            throw AzuraCastExceptionWrapper.CreateDeserialisation(_loggerFactory, HttpMethod.Get, Address, HttpStatusCode.OK, nameof(AzuraCastLiveMessage), exception);
        }
        catch (Exception exception) when (AzuraCastExceptionWrapper.IsTransportFailure(exception, in _cancellationToken))
        {
            throw AzuraCastExceptionWrapper.CreateTransport(HttpMethod.Get, Address, exception);
        }
        catch (Exception exception) when (AzuraCastExceptionWrapper.IsUnreadableBody(exception))
        {
            throw AzuraCastExceptionWrapper.CreateUnreadable(HttpMethod.Get, Address, HttpStatusCode.OK, MediaTypeNames.Text.EventStream, exception);
        }

        AzuraCastLiveMessage message = _items.Current.Data;
        if (message.Connect is { Ping: > 0 } connect)
            _silenceLimit = TimeSpan.FromSeconds(int.Min(connect.Ping.Value, MaxPingSeconds) * SilentPings);

        _hasMessage = true;
        _silence.CancelAfter(Timeout.InfiniteTimeSpan);
        return message;
    }

    /// <summary>
    /// Creates the exception for a stream that the server ended or that broke off.
    /// </summary>
    /// <param name="reason">What happened, as the end of a sentence that starts with "the stream".</param>
    /// <returns>The exception to throw or to hand on.</returns>
    public AzuraCastTransportException CreateDropped(string reason)
    {
        string requestPath = AzuraCastRequestPath.Get(Address);
        return new($"{AzuraCastRequestPath.Describe(HttpMethod.Get, requestPath)} got no answer, because the stream {reason}.")
        {
            Method = HttpMethod.Get,
            RequestPath = requestPath
        };
    }

    /// <summary>
    /// Creates the exception for a stream that the server ended with a disconnect after which a client must not reconnect.
    /// </summary>
    /// <param name="code">The code of the disconnect.</param>
    /// <param name="reason">The reason of the disconnect, or <see langword="null"/> when the server sent none.</param>
    /// <param name="description">What happened, as the end of a sentence that starts with "the stream".</param>
    /// <returns>The exception to throw.</returns>
    public AzuraCastLiveDisconnectedException CreateDisconnected(int code, string? reason, string description)
    {
        string requestPath = AzuraCastRequestPath.Get(Address);
        string? shownReason = (reason is null) ? null : AzuraCastRequestRedaction.Redact(reason, Address, ApiKey);

        return new($"{AzuraCastRequestPath.Describe(HttpMethod.Get, requestPath)} ended, because the stream {description}, which tells a client not to reconnect.")
        {
            Method = HttpMethod.Get,
            RequestPath = requestPath,
            DisconnectCode = code,
            DisconnectReason = reason,
            Shown = new() { DisconnectReason = shownReason }
        };
    }

    /// <inheritdoc/>
    public async ValueTask DisposeAsync()
    {
        await _items.DisposeAsync().ConfigureAwait(false);
        _linked.Dispose();
        _silence.Dispose();
        await _download.DisposeAsync().ConfigureAwait(false);
    }

    private AzuraCastLiveMessage ParseMessage(string eventType, ReadOnlySpan<byte> data)
    {
        TraceFrame(eventType, data);
        return JsonSerializer.Deserialize(data, AzuraCastLiveJsonContext.Default.AzuraCastLiveMessage) ?? new AzuraCastLiveMessage();
    }

    private void TraceFrame(string eventType, ReadOnlySpan<byte> data)
    {
        if (!_logger.IsEnabled(LogLevel.Trace))
            return;

        bool logSensitiveData = _download.IsSensitiveDataLogged;
        string frame = (logSensitiveData)
            ? DescribeFrame(eventType, Encoding.UTF8.GetString(data))
            : string.Create(CultureInfo.InvariantCulture, $"{data.Length} bytes");

        _logger.LiveFrameReceived(AzuraCastTraceFormat.Url(Address, logSensitiveData, _download.HiddenApiKey), frame);
    }

    private static string DescribeFrame(string eventType, string text)
        => (string.Equals(eventType, SseParser.EventTypeDefault, StringComparison.Ordinal))
            ? text
            : $"{text} with the event type {eventType}";
}
