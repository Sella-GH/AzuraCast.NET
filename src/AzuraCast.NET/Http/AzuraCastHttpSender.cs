using System;
using System.Buffers;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Mime;
using System.Runtime.ExceptionServices;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Logging;
using AzuraCast.Api.Operations;

using Microsoft.Extensions.Logging;

using Polly.Timeout;

namespace AzuraCast.Api.Http;

/// <summary>
/// Sends the request of an operation through the named clients of the library and turns the answer into a value or an <see cref="AzuraCastException"/>.
/// </summary>
/// <remarks>
/// A method of an area class builds the request with an <see cref="AzuraCastRequestBuilder{TBody, TResponse}"/> and calls the send method of the answer kind of its description.
/// The caller's cancellation passes through unwrapped, and every other failure of the network, the resilience pipeline, the body read or the JSON reader becomes an exception of the tree.
/// The pipeline's timeouts end with the headers, so the sender bounds the read of a body with its own timeout, except for a download, which the caller reads.
/// That timeout is one total budget for the whole read of a body, measured on the clock of the sender, not a limit for each chunk.
/// A send ends with the headers too, so <see cref="System.Net.Http.HttpClient"/> does not apply its <see cref="System.Net.Http.HttpClient.MaxResponseContentBufferSize"/>, and the sender applies it to the bodies that it reads. A download and an event stream go to the caller and have no limit.
/// A download has one more budget, the transfer timeout, which covers its headers together with those of every redirect it follows.
/// An upload that goes in chunks, or whose length is unknown, has one such budget too, which covers the reading of the caller's stream and every request.
/// </remarks>
internal sealed class AzuraCastHttpSender
{
    /// <summary>
    /// The time a body may take to arrive after its headers, the default of the client options and of the shared client options, and the time of an instance whose options cannot be read.
    /// </summary>
    internal static readonly TimeSpan DefaultBodyTimeout = TimeSpan.FromSeconds(30);

    /// <summary>
    /// The size of a chunk of an upload, the default of the client options and the size of an instance whose options cannot be read.
    /// </summary>
    internal const int DefaultUploadChunkSize = 10 * 1024 * 1024;

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<AzuraCastHttpSender> _logger;
    private readonly string _clientName;
    private readonly Func<TimeSpan> _bodyTimeout;
    private readonly Func<TimeSpan> _transferTimeout;
    private readonly Func<int> _uploadChunkSize;
    private readonly Func<bool> _logSensitiveData;

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastHttpSender"/> class.
    /// </summary>
    /// <param name="httpClientFactory">The factory of the named clients.</param>
    /// <param name="clientName">The name of the client for ordinary calls from <see cref="AzuraCastHttpClientNames"/>, whose transfer client serves uploads and downloads.</param>
    /// <param name="loggerFactory">The factory of the loggers of the sender and of the classes that log for one of its calls.</param>
    /// <param name="timeProvider">The clock of the timeouts and the durations, which also turns a <c language="text">Retry-After</c> date into a wait.</param>
    /// <param name="bodyTimeout">Supplies the time a body may take to arrive after its headers, asked once for each read, so a change of the time applies to the next call.</param>
    /// <param name="transferTimeout">Supplies the time an upload or a download may take until its headers arrive, the headers of the redirects of a download included, asked once for each upload or download and carried with its requests to the pipeline of the transfer client.</param>
    /// <param name="uploadChunkSize">Supplies the most bytes of one chunk of an upload, asked once for each upload of a file that may go in chunks.</param>
    /// <param name="logSensitiveData">Supplies whether the <c language="text">Trace</c> records carry the raw data, asked once for each message that goes out, so a change applies to the next call.</param>
    public AzuraCastHttpSender(IHttpClientFactory httpClientFactory, string clientName, ILoggerFactory loggerFactory, TimeProvider timeProvider, Func<TimeSpan> bodyTimeout, Func<TimeSpan> transferTimeout, Func<int> uploadChunkSize, Func<bool> logSensitiveData)
    {
        ArgumentNullException.ThrowIfNull(httpClientFactory);
        ArgumentException.ThrowIfNullOrWhiteSpace(clientName);
        ArgumentNullException.ThrowIfNull(loggerFactory);
        ArgumentNullException.ThrowIfNull(timeProvider);
        ArgumentNullException.ThrowIfNull(bodyTimeout);
        ArgumentNullException.ThrowIfNull(transferTimeout);
        ArgumentNullException.ThrowIfNull(uploadChunkSize);
        ArgumentNullException.ThrowIfNull(logSensitiveData);

        _httpClientFactory = httpClientFactory;
        _clientName = clientName;
        LoggerFactory = loggerFactory;
        _logger = loggerFactory.CreateLogger<AzuraCastHttpSender>();
        TimeProvider = timeProvider;
        _bodyTimeout = bodyTimeout;
        _transferTimeout = transferTimeout;
        _uploadChunkSize = uploadChunkSize;
        _logSensitiveData = logSensitiveData;
    }

    /// <summary>
    /// Gets the factory of the loggers, from which each class that takes part in a call creates the logger of its own category.
    /// </summary>
    public ILoggerFactory LoggerFactory { get; }

    /// <summary>
    /// Gets the clock of the sender, which a long-lived stream uses for its delays and its watchdog.
    /// </summary>
    public TimeProvider TimeProvider { get; }

    /// <summary>
    /// Sends a request whose answer is JSON data and reads it from the stream with the type information of the description.
    /// </summary>
    /// <typeparam name="TBody">The body type of the description.</typeparam>
    /// <typeparam name="TResponse">The type of the answer.</typeparam>
    /// <param name="connection">The connection to call.</param>
    /// <param name="request">The request to send, built from a description whose answer is JSON.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The answer.</returns>
    /// <exception cref="System.ArgumentException">The description of the request does not answer with JSON.</exception>
    /// <exception cref="AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="AzuraCastResponseFormatException">The answer lacks the cookie that the request reads from it.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    public Task<TResponse> SendAsync<TBody, TResponse>(AzuraCastConnection connection, AzuraCastRequestBuilder<TBody, TResponse> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(request);
        ExpectAnswer(request.Description, AzuraCastResponseKind.Json, nameof(request));

        JsonTypeInfo<TResponse> typeInfo = request.Description.ResponseTypeInfo ?? throw new ArgumentException("The description has no type information for its answer.", nameof(request));

        return SendCoreAsync(connection, request, typeInfo, cancellationToken);
    }

    private async Task<TResponse> SendCoreAsync<TBody, TResponse>(AzuraCastConnection connection, AzuraCastRequestBuilder<TBody, TResponse> request, JsonTypeInfo<TResponse> typeInfo, CancellationToken cancellationToken)
    {
        using AzuraCastSentRequest sent = await SendWithFileAsync(connection, request, cancellationToken).ConfigureAwait(false);
        HttpRequestMessage message = sent.Message;
        HttpResponseMessage response = sent.Response;
        await ThrowIfFailedAsync(message, response, cancellationToken).ConfigureAwait(false);
        TResponse answer = await ReadBodyAsync(message, response, async token => await ReadJsonAsync(message, response, typeInfo, request.Description.OperationId, token).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        if (request.AnswerCookie is { } cookie && !cookie.TryRead(response.Headers))
            throw AzuraCastExceptionWrapper.CreateMissingCookie(message.Method, GetUri(message), response.StatusCode, response.Content.Headers.ContentType?.MediaType, cookie.Name, AzuraCastRequestOptions.GetApiKey(message), AzuraCastRequestOptions.GetCookieValue(message));

        request.UploadProgress?.ReportSucceeded(LoggerFactory, message);
        return answer;
    }

    /// <summary>
    /// Sends a request whose answer is the status object of the API.
    /// </summary>
    /// <typeparam name="TBody">The body type of the description.</typeparam>
    /// <param name="connection">The connection to call.</param>
    /// <param name="request">The request to send, built from a description whose answer is a status.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The status.</returns>
    /// <exception cref="System.ArgumentException">The description of the request does not answer with a status.</exception>
    /// <exception cref="AzuraCastException">The server answered with an error or with <c language="text">success</c> set to <see langword="false"/>, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// A status with <c language="text">success</c> set to <see langword="false"/> is an error.
    /// </remarks>
    public Task<AzuraCastStatus> SendStatusAsync<TBody>(AzuraCastConnection connection, AzuraCastRequestBuilder<TBody, AzuraCastStatus> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(request);
        ExpectAnswer(request.Description, AzuraCastResponseKind.Status, nameof(request));

        JsonTypeInfo<AzuraCastStatus> typeInfo = request.Description.ResponseTypeInfo ?? throw new ArgumentException("The description has no type information for its answer.", nameof(request));

        return SendStatusCoreAsync(connection, request, typeInfo, cancellationToken);
    }

    private async Task<AzuraCastStatus> SendStatusCoreAsync<TBody>(AzuraCastConnection connection, AzuraCastRequestBuilder<TBody, AzuraCastStatus> request, JsonTypeInfo<AzuraCastStatus> typeInfo, CancellationToken cancellationToken)
    {
        using AzuraCastSentRequest sent = await SendWithFileAsync(connection, request, cancellationToken).ConfigureAwait(false);
        HttpRequestMessage message = sent.Message;
        HttpResponseMessage response = sent.Response;
        await ThrowIfFailedAsync(message, response, cancellationToken).ConfigureAwait(false);
        AzuraCastStatus status = await ReadBodyAsync(message, response, async token => await ReadStatusAsync(message, response, typeInfo, token).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        request.UploadProgress?.ReportSucceeded(LoggerFactory, message);
        return status;
    }

    /// <summary>
    /// Sends a request whose answer is text.
    /// </summary>
    /// <typeparam name="TBody">The body type of the description.</typeparam>
    /// <param name="connection">The connection to call.</param>
    /// <param name="request">The request to send, built from a description whose answer is text.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The text.</returns>
    /// <exception cref="System.ArgumentException">The description of the request does not answer with text.</exception>
    /// <exception cref="AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    public Task<string> SendTextAsync<TBody>(AzuraCastConnection connection, AzuraCastRequestBuilder<TBody, string> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(request);
        ExpectAnswer(request.Description, AzuraCastResponseKind.Text, nameof(request));

        return SendTextCoreAsync(connection, request, cancellationToken);
    }

    private async Task<string> SendTextCoreAsync<TBody>(AzuraCastConnection connection, AzuraCastRequestBuilder<TBody, string> request, CancellationToken cancellationToken)
    {
        using HttpRequestMessage message = BuildMessage(connection, request);
        using HttpResponseMessage response = await SendHeadersAsync(message, request.Description, cancellationToken).ConfigureAwait(false);
        await ThrowIfFailedAsync(message, response, cancellationToken).ConfigureAwait(false);
        return await ReadBodyAsync(message, response, response.Content.ReadAsStringAsync, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Sends a request whose answer carries nothing the library reads, so a 200 or 204 with or without a body is a success.
    /// </summary>
    /// <typeparam name="TBody">The body type of the description.</typeparam>
    /// <param name="connection">The connection to call.</param>
    /// <param name="request">The request to send, built from a description without an answer.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has answered.</returns>
    /// <exception cref="System.ArgumentException">The description of the request does not answer with nothing.</exception>
    /// <exception cref="AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    public Task SendNoContentAsync<TBody>(AzuraCastConnection connection, AzuraCastRequestBuilder<TBody, AzuraCastNoContent> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(request);
        ExpectAnswer(request.Description, AzuraCastResponseKind.None, nameof(request));

        return SendNoContentCoreAsync(connection, request, cancellationToken);
    }

    private async Task SendNoContentCoreAsync<TBody>(AzuraCastConnection connection, AzuraCastRequestBuilder<TBody, AzuraCastNoContent> request, CancellationToken cancellationToken)
    {
        using HttpRequestMessage message = BuildMessage(connection, request);
        using HttpResponseMessage response = await SendHeadersAsync(message, request.Description, cancellationToken).ConfigureAwait(false);
        await ThrowIfFailedAsync(message, response, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Sends a request whose answer is a download or an image, and returns it as soon as the headers arrive.
    /// </summary>
    /// <typeparam name="TBody">The body type of the description.</typeparam>
    /// <param name="connection">The connection to call.</param>
    /// <param name="request">The request to send, built from a description whose answer is binary.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The download, which the caller disposes.</returns>
    /// <exception cref="System.ArgumentException">The description of the request does not answer with a download.</exception>
    /// <exception cref="AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// A GET or HEAD request follows a redirect to an address on the origin of the connection, up to <see cref="AzuraCastRedirectFollower.MaxRedirects"/> times, with a request that carries no key, because AzuraCast answers the art of a song, a station or a podcast with a redirect to the file.
    /// A redirect to another origin, a redirect of another method, a redirect without a location and a sixth redirect are not followed and end as an error of the tree.
    /// Every error and every failure to get an answer names the request that the caller made, not a redirect of it.
    /// The time of the whole chain until the last headers arrive is one budget, the transfer timeout of the client's options. Its expiry ends as a transport error like the timeout of the transfer pipeline.
    /// </remarks>
    public Task<AzuraCastDownload> SendDownloadAsync<TBody>(AzuraCastConnection connection, AzuraCastRequestBuilder<TBody, AzuraCastBinaryContent> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(request);
        ExpectAnswer(request.Description, AzuraCastResponseKind.Binary, nameof(request));

        return SendDownloadCoreAsync(connection, request, cancellationToken);
    }

    private async Task<AzuraCastDownload> SendDownloadCoreAsync<TBody>(AzuraCastConnection connection, AzuraCastRequestBuilder<TBody, AzuraCastBinaryContent> request, CancellationToken cancellationToken)
    {
        using HttpRequestMessage message = BuildMessage(connection, request);
        TimeSpan transferTimeout = _transferTimeout();
        message.Options.Set(AzuraCastRequestOptions.TransferTimeout, transferTimeout);
        using CancellationTokenSource timer = new(transferTimeout, TimeProvider);
        using CancellationTokenSource chain = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timer.Token);
        string clientName = GetClientName(request.Description);
        AzuraCastSendTimer sendTimer = new() { Name = AzuraCastTimeoutNames.Transfer, Limit = transferTimeout, Token = timer.Token };
        HttpResponseMessage response = await SendHeadersAsync(message, message, clientName, sendTimer, chain.Token, cancellationToken).ConfigureAwait(false);
        bool handedOver = false;
        try
        {
            if (message.Method == HttpMethod.Get || message.Method == HttpMethod.Head)
                response = await AzuraCastRedirectFollower.FollowAsync(response, message, GetUri(message), connection, LoggerFactory, async next => await SendHeadersAsync(next, message, clientName, sendTimer, chain.Token, cancellationToken).ConfigureAwait(false)).ConfigureAwait(false);

            await ThrowIfFailedAsync(message, response, cancellationToken).ConfigureAwait(false);
            Stream stream = await OpenStreamAsync(message, response, cancellationToken).ConfigureAwait(false);
            AzuraCastDownload download = CreateDownload(message, response, stream);
            handedOver = true;
            return download;
        }
        finally
        {
            if (!handedOver)
                response.Dispose();
        }
    }

    /// <summary>
    /// Opens the event stream of the server, a GET request that carries no key, and returns it as soon as the headers arrive.
    /// </summary>
    /// <param name="connection">The connection to call.</param>
    /// <param name="address">The absolute address of the event stream on the origin of the connection.</param>
    /// <param name="connectTimeout">The time the headers may take to arrive.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The stream, which the caller disposes.</returns>
    /// <exception cref="AzuraCastException">The server answered with an error, or gave no answer.</exception>
    /// <exception cref="AzuraCastResponseFormatException">The server answered with something that is no event stream.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// The request asks for HTTP/2 and accepts HTTP/1.1, because a reverse proxy may hold an HTTP/1.1 stream back.
    /// It goes through the transfer client, whose pipeline has no short timeouts, and its time until the headers arrive is bounded by <paramref name="connectTimeout"/>, not by the transfer timeout.
    /// An open stream has no timeout of its own.
    /// </remarks>
#pragma warning disable RCS1231 // The asynchronous method behind this one takes the time by value, so a reference here saves no copy (2026-12-25).
    public Task<AzuraCastDownload> SendEventStreamAsync(AzuraCastConnection connection, Uri address, TimeSpan connectTimeout, CancellationToken cancellationToken)
#pragma warning restore RCS1231
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(address);

        return SendEventStreamCoreAsync(connection, address, connectTimeout, cancellationToken);
    }

    private async Task<AzuraCastDownload> SendEventStreamCoreAsync(AzuraCastConnection connection, Uri address, TimeSpan connectTimeout, CancellationToken cancellationToken)
    {
        using HttpRequestMessage message = new(HttpMethod.Get, address) { Version = HttpVersion.Version20, VersionPolicy = HttpVersionPolicy.RequestVersionOrLower };
        message.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypeNames.Text.EventStream));
        message.Options.Set(AzuraCastRequestOptions.Connection, connection);
        message.Options.Set(AzuraCastRequestOptions.SendsApiKey, value: false);
        message.Options.Set(AzuraCastRequestOptions.IsEventStream, value: true);
        using CancellationTokenSource timer = new(connectTimeout, TimeProvider);
        using CancellationTokenSource chain = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timer.Token);
        AzuraCastSendTimer sendTimer = new() { Name = AzuraCastTimeoutNames.Connect, Limit = connectTimeout, Token = timer.Token };
        HttpResponseMessage response = await SendHeadersAsync(message, message, AzuraCastHttpClientNames.ForTransfer(_clientName), sendTimer, chain.Token, cancellationToken).ConfigureAwait(false);
        bool handedOver = false;
        try
        {
            await ThrowIfFailedAsync(message, response, cancellationToken).ConfigureAwait(false);
            string? contentType = response.Content.Headers.ContentType?.MediaType;
            if (!string.Equals(contentType, MediaTypeNames.Text.EventStream, StringComparison.OrdinalIgnoreCase))
            {
                string requestPath = AzuraCastRequestPath.Get(address);
                throw new AzuraCastResponseFormatException($"{AzuraCastRequestPath.Describe(message.Method, requestPath)} answered {response.StatusCode:D} with {contentType ?? AzuraCastMediaType.NoContentType} instead of an event stream.")
                {
                    Method = message.Method,
                    RequestPath = requestPath,
                    StatusCode = response.StatusCode,
                    ContentType = contentType,
                    Shown = AzuraCastShownValues.ForContentType(contentType, address, connection.ApiKey)
                };
            }

            Stream stream = await OpenStreamAsync(message, response, cancellationToken).ConfigureAwait(false);
            AzuraCastDownload download = new(response, stream);
            handedOver = true;
            return download;
        }
        finally
        {
            if (!handedOver)
                response.Dispose();
        }
    }

    private AzuraCastDownload CreateDownload(HttpRequestMessage message, HttpResponseMessage response, Stream stream)
    {
        if (!_logger.IsEnabled(LogLevel.Debug))
            return new AzuraCastDownload(response, stream);

        HttpMethod method = message.Method;
        string requestPath = AzuraCastRequestPath.Get(GetUri(message));
        long started = TimeProvider.GetTimestamp();
        _logger.DownloadOpened(method, requestPath, response.Content.Headers.ContentType?.MediaType, response.Content.Headers.ContentLength);
        return new AzuraCastDownload(response, stream, bytes => _logger.DownloadClosed(method, requestPath, bytes, TimeProvider.GetElapsedTime(started)));
    }

    private static void ExpectAnswer(AzuraCastRequestDescription description, AzuraCastResponseKind expected, string requestParameterName)
    {
        if (description.ResponseKind == expected)
            return;

        throw new ArgumentException($"{description.OperationId} answers {description.ResponseKind}, not {expected}.", requestParameterName);
    }

    private static Uri GetUri(HttpRequestMessage message)
        => message.RequestUri ?? throw new InvalidOperationException("The request has no URI.");

    private static bool UsesTransferClient(AzuraCastRequestDescription description)
        => description.BodyKind is AzuraCastBodyKind.Multipart || description.ResponseKind is AzuraCastResponseKind.Binary;

    private string GetClientName(AzuraCastRequestDescription description)
        => (UsesTransferClient(description)) ? AzuraCastHttpClientNames.ForTransfer(_clientName) : _clientName;

    private async Task<AzuraCastSentRequest> SendWithFileAsync<TBody, TResponse>(AzuraCastConnection connection, AzuraCastRequestBuilder<TBody, TResponse> request, CancellationToken cancellationToken)
    {
        if (request.ChunkedStream is { } stream)
        {
            int chunkSize = _uploadChunkSize();
            if (!stream.CanSeek || stream.Length - stream.Position > chunkSize)
                return await SendChunksAsync(connection, request, new AzuraCastUploadChunkReader(stream, chunkSize), cancellationToken).ConfigureAwait(false);

            // The send moves the position, so the size is taken before it.
            request.UploadProgress?.ExpectSize(long.Max(0, stream.Length - stream.Position));
        }

        HttpRequestMessage message = BuildMessage(connection, request);
        try
        {
            HttpResponseMessage response = await SendHeadersAsync(message, request.Description, cancellationToken).ConfigureAwait(false);
            return new AzuraCastSentRequest() { Message = message, Response = response };
        }
        catch
        {
            message.Dispose();
            throw;
        }
    }

    private async Task<AzuraCastSentRequest> SendChunksAsync<TBody, TResponse>(AzuraCastConnection connection, AzuraCastRequestBuilder<TBody, TResponse> request, AzuraCastUploadChunkReader reader, CancellationToken cancellationToken)
    {
        TimeSpan transferTimeout = _transferTimeout();
        using CancellationTokenSource timer = new(transferTimeout, TimeProvider);
        using CancellationTokenSource upload = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timer.Token);
        AzuraCastSendTimer sendTimer = new() { Name = AzuraCastTimeoutNames.Transfer, Limit = transferTimeout, Token = timer.Token };
        while (true)
        {
            AzuraCastUploadChunk chunk = await ReadChunkAsync(connection, request, reader, sendTimer, upload.Token, cancellationToken).ConfigureAwait(false);
            AzuraCastSentRequest sent = await SendChunkAsync(connection, request, chunk, sendTimer, upload.Token, cancellationToken).ConfigureAwait(false);
            if (chunk.IsLast)
            {
                request.UploadProgress?.ExpectSize(chunk.TotalSize);
                return sent;
            }

            using (sent)
            {
                await ThrowIfFailedAsync(sent.Message, sent.Response, cancellationToken).ConfigureAwait(false);
                request.UploadProgress?.ReportConfirmed(chunk.TotalSize, LoggerFactory, sent.Message);
            }
        }
    }

    private async Task<AzuraCastUploadChunk> ReadChunkAsync<TBody, TResponse>(AzuraCastConnection connection, AzuraCastRequestBuilder<TBody, TResponse> request, AzuraCastUploadChunkReader reader, AzuraCastSendTimer sendTimer, CancellationToken uploadToken, CancellationToken cancellationToken)
    {
        try
        {
            return await reader.ReadAsync(uploadToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            HttpMethod method = request.Description.Method;
            Uri requestUri = request.BuildUri(connection);
            Exception cause = exception;
            if (sendTimer.Token.IsCancellationRequested)
            {
                LogTimeout(method, requestUri, sendTimer.Name, sendTimer.Limit);
                cause = CreateTimeout(sendTimer);
            }
            else if (exception is not OperationCanceledException)
            {
                // HttpClient reports a stream that fails while it is sent in this form.
                cause = new HttpRequestException("Error while copying content to a stream.", exception);
            }

            throw AzuraCastExceptionWrapper.CreateTransport(method, requestUri, cause);
        }
    }

    private async Task<AzuraCastSentRequest> SendChunkAsync<TBody, TResponse>(AzuraCastConnection connection, AzuraCastRequestBuilder<TBody, TResponse> request, AzuraCastUploadChunk chunk, AzuraCastSendTimer sendTimer, CancellationToken uploadToken, CancellationToken cancellationToken)
    {
        HttpRequestMessage message = BuildMessage(connection, request, chunk);
        try
        {
            message.Options.Set(AzuraCastRequestOptions.TransferTimeout, sendTimer.Limit);
            if (!chunk.IsLast)
                message.Options.Set(AzuraCastRequestOptions.IsRepeatable, value: true);

            HttpResponseMessage response = await SendHeadersAsync(message, message, GetClientName(request.Description), sendTimer, uploadToken, cancellationToken).ConfigureAwait(false);
            return new AzuraCastSentRequest() { Message = message, Response = response };
        }
        catch
        {
            message.Dispose();
            throw;
        }
    }

    private async Task<HttpResponseMessage> SendHeadersAsync(HttpRequestMessage message, AzuraCastRequestDescription description, CancellationToken cancellationToken)
    {
        if (UsesTransferClient(description))
            message.Options.Set(AzuraCastRequestOptions.TransferTimeout, _transferTimeout());

        return await SendHeadersAsync(message, message, GetClientName(description), sendTimer: null, cancellationToken, cancellationToken).ConfigureAwait(false);
    }

    private async Task<HttpResponseMessage> SendHeadersAsync(HttpRequestMessage message, HttpRequestMessage reported, string clientName, AzuraCastSendTimer? sendTimer, CancellationToken sendToken, CancellationToken cancellationToken)
    {
        HttpClient client = _httpClientFactory.CreateClient(clientName);
        message.Options.Set(AzuraCastRequestOptions.LogSensitiveData, _logSensitiveData());
        message.Options.Set(AzuraCastRequestOptions.MaxResponseContentBufferSize, client.MaxResponseContentBufferSize);
        long started = (_logger.IsEnabled(LogLevel.Debug)) ? TimeProvider.GetTimestamp() : 0;

        try
        {
            HttpResponseMessage response = await client.SendAsync(message, HttpCompletionOption.ResponseHeadersRead, sendToken).ConfigureAwait(false);
            // A handler of the consumer that answers by itself can leave the request out, which the errors and a download read from the answer.
            response.RequestMessage ??= message;
            if (_logger.IsEnabled(LogLevel.Debug))
                _logger.ResponseReceived(message.Method, AzuraCastRequestPath.Get(GetUri(message)), AzuraCastStatusCodes.ToNumber(response.StatusCode), TimeProvider.GetElapsedTime(started));

            return response;
        }
        catch (Exception exception) when (AzuraCastExceptionWrapper.IsTransportFailure(exception, in cancellationToken))
        {
            Exception cause = exception;
            if (exception is OperationCanceledException && sendTimer is { Token.IsCancellationRequested: true } fired)
            {
                LogTimeout(reported.Method, GetUri(reported), fired.Name, fired.Limit);
                cause = CreateTimeout(fired);
            }

            throw AzuraCastExceptionWrapper.CreateTransport(reported.Method, GetUri(reported), cause);
        }
    }

    private async Task ThrowIfFailedAsync(HttpRequestMessage message, HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
            return;

        TimeSpan bodyTimeout = _bodyTimeout();
        using CancellationTokenSource timer = new(bodyTimeout, TimeProvider);
        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timer.Token);
        AzuraCastApiException exception;
        try
        {
            await BufferAndTraceBodyAsync(message, response, timeout.Token).ConfigureAwait(false);
            exception = await AzuraCastErrorMapper.CreateAsync(response, LoggerFactory, TimeProvider, timeout.Token).ConfigureAwait(false);
        }
        catch (Exception readFailure) when (AzuraCastExceptionWrapper.IsTransportFailure(readFailure, in cancellationToken) || AzuraCastExceptionWrapper.IsUnreadableBody(readFailure))
        {
            if (readFailure is OperationCanceledException && timer.IsCancellationRequested)
                LogTimeout(message.Method, GetUri(message), AzuraCastTimeoutNames.Body, in bodyTimeout);

            exception = AzuraCastErrorMapper.Create(LoggerFactory, message.Method, GetUri(message), response.StatusCode, response.Content.Headers.ContentType?.MediaType, [], AzuraCastRetryAfter.Read(response.Headers.RetryAfter, TimeProvider), AzuraCastRequestOptions.GetApiKey(message), AzuraCastRequestOptions.GetCookieValue(message));
        }

        throw exception;
    }

    private async Task<TResult> ReadBodyAsync<TResult>(HttpRequestMessage message, HttpResponseMessage response, Func<CancellationToken, Task<TResult>> read, CancellationToken cancellationToken)
    {
        TimeSpan bodyTimeout = _bodyTimeout();
        using CancellationTokenSource timer = new(bodyTimeout, TimeProvider);
        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timer.Token);
        try
        {
            await BufferAndTraceBodyAsync(message, response, timeout.Token).ConfigureAwait(false);
            return await read(timeout.Token).ConfigureAwait(false);
        }
        catch (Exception exception) when (AzuraCastExceptionWrapper.IsTransportFailure(exception, in cancellationToken))
        {
            if (exception is OperationCanceledException && timer.IsCancellationRequested)
                LogTimeout(message.Method, GetUri(message), AzuraCastTimeoutNames.Body, in bodyTimeout);

            throw AzuraCastExceptionWrapper.CreateTransport(message.Method, GetUri(message), exception);
        }
        catch (Exception exception) when (AzuraCastExceptionWrapper.IsUnreadableBody(exception))
        {
            throw AzuraCastExceptionWrapper.CreateUnreadable(message.Method, GetUri(message), response.StatusCode, response.Content.Headers.ContentType?.MediaType, exception, AzuraCastRequestOptions.GetApiKey(message), AzuraCastRequestOptions.GetCookieValue(message));
        }
    }

    private static TimeoutRejectedException CreateTimeout(AzuraCastSendTimer timer)
        => new($"The {timer.Name} elapsed.");

    private void LogTimeout(HttpMethod method, Uri requestUri, string timeoutName, in TimeSpan limit)
    {
        if (_logger.IsEnabled(LogLevel.Debug))
            _logger.TimeoutElapsed(method, AzuraCastRequestPath.Get(requestUri), timeoutName, limit);
    }

    /// <summary>
    /// Buffers an answer body where the limit of the client or the <c language="text">Trace</c> record needs it, and writes that record, before anything reads the body.
    /// </summary>
    /// <param name="message">The request that the answer belongs to.</param>
    /// <param name="response">The answer.</param>
    /// <param name="cancellationToken">The token that stops the read, which carries the body timeout.</param>
    /// <exception cref="System.Net.Http.HttpRequestException">The body is longer than the limit of the client, with <see cref="System.Net.Http.HttpRequestError.ConfigurationLimitExceeded"/>.</exception>
    /// <remarks>
    /// The body is buffered when the client has a limit below the default, and while <c language="text">Trace</c> is on with the switch for the raw data, so the record and the reads that follow (the JSON reader, the excerpt of a failure, the error mapper) use the same bytes.
    /// Otherwise nothing is buffered, so the JSON reader takes the answer from the stream.
    /// The limit does not depend on the level of the log, so a call ends the same way at every level.
    /// The caller passes the token of its body timeout, so the read is part of that one budget.
    /// A failed read throws the failure of the connection itself, not the <see cref="System.Net.Http.HttpRequestException"/> that the buffering wraps it in, so the exception that the caller sees does not depend on the buffering.
    /// </remarks>
    private async Task BufferAndTraceBodyAsync(HttpRequestMessage message, HttpResponseMessage response, CancellationToken cancellationToken)
    {
        bool logSensitiveData = AzuraCastRequestOptions.IsSensitiveDataLogged(message);
        long limit = AzuraCastRequestOptions.GetMaxResponseContentBufferSize(message);
        if (limit is < int.MaxValue || (logSensitiveData && _logger.IsEnabled(LogLevel.Trace)))
        {
            try
            {
                await response.Content.LoadIntoBufferAsync(limit, cancellationToken).ConfigureAwait(false);
            }
            catch (HttpRequestException exception) when (exception.InnerException is IOException or ObjectDisposedException)
            {
                ExceptionDispatchInfo.Throw(exception.InnerException);
            }
        }

        if (!_logger.IsEnabled(LogLevel.Trace))
            return;

        string body = await AzuraCastTraceFormat.ResponseBodyAsync(response.Content, logSensitiveData, cancellationToken).ConfigureAwait(false);
        _logger.ResponseBodyReceived(AzuraCastStatusCodes.ToNumber(response.StatusCode), message.Method, AzuraCastTraceFormat.Url(GetUri(message), logSensitiveData, AzuraCastRequestOptions.GetHiddenApiKey(message), AzuraCastRequestOptions.GetHiddenCookieValue(message)), body);
    }

    private HttpRequestMessage BuildMessage<TBody, TResponse>(AzuraCastConnection connection, AzuraCastRequestBuilder<TBody, TResponse> request, AzuraCastUploadChunk? chunk = null)
    {
        HttpRequestMessage message = request.Build(connection, chunk);
        if (_logger.IsEnabled(LogLevel.Debug))
        {
            string requestPath = AzuraCastRequestPath.Get(GetUri(message));
            _logger.RequestStarting(request.Description.OperationId, message.Method, requestPath, GetClientName(request.Description));
            if (message.Content is MultipartContent upload)
                LogUpload(message.Method, requestPath, upload);
        }

        return message;
    }

    private void LogUpload(HttpMethod method, string requestPath, MultipartContent upload)
    {
        _logger.UploadStarted(method, requestPath, upload.Headers.ContentType?.MediaType, upload.Headers.ContentLength);
        foreach (HttpContent part in upload)
        {
            if (part is AzuraCastFileContent file)
                file.ReportSent(TimeProvider, (bytes, duration) => _logger.UploadSent(method, requestPath, bytes, duration));
        }
    }

    private static async Task<Stream> OpenStreamAsync(HttpRequestMessage message, HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            return await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (AzuraCastExceptionWrapper.IsTransportFailure(exception, in cancellationToken))
        {
            throw AzuraCastExceptionWrapper.CreateTransport(message.Method, GetUri(message), exception);
        }
    }

    private async Task<TResponse> ReadJsonAsync<TResponse>(HttpRequestMessage message, HttpResponseMessage response, JsonTypeInfo<TResponse> typeInfo, string modelName, CancellationToken cancellationToken)
    {
        if (!AzuraCastMediaType.IsJson(response.Content.Headers.ContentType?.MediaType))
            throw await CreateNotJsonAsync(message, response, cancellationToken).ConfigureAwait(false);

        try
        {
            TResponse? value = await response.Content.ReadFromJsonAsync(typeInfo, cancellationToken).ConfigureAwait(false);
            return value ?? throw new JsonException("The answer is JSON null.");
        }
        catch (JsonException exception)
        {
            throw AzuraCastExceptionWrapper.CreateDeserialisation(LoggerFactory, message.Method, GetUri(message), response.StatusCode, modelName, exception);
        }
    }

    private async Task<AzuraCastStatus> ReadStatusAsync(HttpRequestMessage message, HttpResponseMessage response, JsonTypeInfo<AzuraCastStatus> typeInfo, CancellationToken cancellationToken)
    {
        string? contentType = response.Content.Headers.ContentType?.MediaType;
        if (!AzuraCastMediaType.IsJson(contentType))
            throw await CreateNotJsonAsync(message, response, cancellationToken).ConfigureAwait(false);

        byte[] buffer = ArrayPool<byte>.Shared.Rent(AzuraCastBodyReader.MaxBytes);
        try
        {
            int length = await AzuraCastBodyReader.ReadStartAsync(response.Content, buffer, cancellationToken).ConfigureAwait(false);
            try
            {
                ReadOnlySpan<byte> body = buffer.AsSpan(0, length);
                AzuraCastStatus status = JsonSerializer.Deserialize(body, typeInfo) ?? throw new JsonException("The answer is JSON null.");
                return (status.Success)
                    ? status
                    : throw AzuraCastErrorMapper.Create(LoggerFactory, message.Method, GetUri(message), response.StatusCode, contentType, body, retryAfter: null, AzuraCastRequestOptions.GetApiKey(message), AzuraCastRequestOptions.GetCookieValue(message));
            }
            catch (JsonException exception)
            {
                throw AzuraCastExceptionWrapper.CreateDeserialisation(LoggerFactory, message.Method, GetUri(message), response.StatusCode, nameof(AzuraCastStatus), exception);
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    private async Task<AzuraCastResponseFormatException> CreateNotJsonAsync(HttpRequestMessage message, HttpResponseMessage response, CancellationToken cancellationToken)
    {
        byte[] buffer = ArrayPool<byte>.Shared.Rent(AzuraCastBodyReader.MaxBytes);
        try
        {
            int length = await AzuraCastBodyReader.ReadStartAsync(response.Content, buffer, cancellationToken).ConfigureAwait(false);
            return AzuraCastExceptionWrapper.CreateNotJson(LoggerFactory, message.Method, GetUri(message), response.StatusCode, response.Content.Headers.ContentType?.MediaType, buffer.AsSpan(0, length), AzuraCastRequestOptions.GetApiKey(message), AzuraCastRequestOptions.GetCookieValue(message));
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }
}
