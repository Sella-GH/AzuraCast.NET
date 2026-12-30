using System;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Logging;

using Microsoft.Extensions.Logging;

namespace AzuraCast.Api.Http;

/// <summary>
/// Writes the <c language="text">Trace</c> records of each attempt: the request as it goes out and the headers of the answer as they arrive.
/// </summary>
/// <remarks>
/// The handler stands behind the key handler, so it sees the key header, and the resilience pipeline runs it again for each attempt.
/// While <c language="text">Trace</c> is off for the category it passes the request on and builds nothing.
/// With the switch off the records also lack the API key of the connection, wherever a header value or the URL repeats it.
/// The request option <see cref="AzuraCastRequestOptions.LogSensitiveData"/> decides whether the records carry the raw data or the masked form of <see cref="AzuraCastTraceFormat"/>.
/// </remarks>
internal sealed class AzuraCastTraceHandler : DelegatingHandler
{
    private readonly ILogger<AzuraCastTraceHandler> _logger;
    private readonly TimeProvider _timeProvider;

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastTraceHandler"/> class.
    /// </summary>
    /// <param name="loggerFactory">The factory of the logger of this class.</param>
    /// <param name="timeProvider">The clock that measures the time until the headers arrive.</param>
    public AzuraCastTraceHandler(ILoggerFactory loggerFactory, TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(loggerFactory);
        ArgumentNullException.ThrowIfNull(timeProvider);

        _logger = loggerFactory.CreateLogger<AzuraCastTraceHandler>();
        _timeProvider = timeProvider;
    }

    /// <inheritdoc/>
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

#pragma warning disable MA0214 // Below Trace the request passes on without a state machine, and the logging path is the async method (2026-12-16).
        return (_logger.IsEnabled(LogLevel.Trace) && request.RequestUri is { } requestUri)
            ? SendAndTraceAsync(request, requestUri, cancellationToken)
            : base.SendAsync(request, cancellationToken);
#pragma warning restore MA0214
    }

    [SuppressMessage("Performance", "CA1873:Avoid potentially expensive logging", Justification = "SendAsync calls this method only while Trace is enabled (2026-12-16).")]
    private async Task<HttpResponseMessage> SendAndTraceAsync(HttpRequestMessage request, Uri requestUri, CancellationToken cancellationToken)
    {
        bool logSensitiveData = AzuraCastRequestOptions.IsSensitiveDataLogged(request);
        string? apiKey = AzuraCastRequestOptions.GetHiddenApiKey(request);
        string? cookieValue = AzuraCastRequestOptions.GetHiddenCookieValue(request);
        string url = AzuraCastTraceFormat.Url(requestUri, logSensitiveData, apiKey, cookieValue);
        string body = await AzuraCastTraceFormat.RequestBodyAsync(request.Content, logSensitiveData, cancellationToken).ConfigureAwait(false);
        _logger.RequestSending(request.Method, url, AzuraCastTraceFormat.Headers(request.Headers, request.Content?.Headers, requestUri, logSensitiveData, apiKey, cookieValue), body);

        long started = _timeProvider.GetTimestamp();
        HttpResponseMessage response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        _logger.ResponseHeadersReceived(request.Method, url, AzuraCastStatusCodes.ToNumber(response.StatusCode), response.Version, _timeProvider.GetElapsedTime(started), AzuraCastTraceFormat.Headers(response.Headers, response.Content.Headers, requestUri, logSensitiveData, apiKey, cookieValue));
        return response;
    }
}
