using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;

using AzuraCast.Api.Logging;

using Microsoft.Extensions.Logging;

using Polly;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace AzuraCast.Api.Errors;

/// <summary>
/// Wraps what the network, the connection resolver and the JSON reader throw into the <see cref="AzuraCastException"/> tree, and leaves the caller's cancellation alone.
/// </summary>
/// <remarks>
/// A send path catches with the predicates in a <c language="text">when</c> clause, so an exception that is not wrapped keeps its stack, and throws what the factories create.
/// No message names the host, the query or the inner exception's text, which can hold a host.
/// </remarks>
internal static class AzuraCastExceptionWrapper
{
    /// <summary>
    /// Tells whether an exception means that the server gave no answer: a failed connection or a timeout that is not the caller's.
    /// </summary>
    /// <param name="exception">The exception that the send threw.</param>
    /// <param name="cancellationToken">The token of the caller.</param>
    /// <returns><see langword="true"/> for an <see cref="System.Net.Http.HttpRequestException"/> or an <see cref="System.IO.IOException"/>, which is what a failed read of the body throws, a rejection of the resilience pipeline (<see cref="Polly.ExecutionRejectedException"/>, such as <see cref="Polly.Timeout.TimeoutRejectedException"/>), or an <see cref="System.OperationCanceledException"/> while the caller's token is not cancelled.</returns>
    public static bool IsTransportFailure(Exception exception, in CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(exception);

        return exception is HttpRequestException or IOException or ExecutionRejectedException || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested);
    }

    /// <summary>
    /// Tells whether an exception means that the body of an answer arrived and cannot be read: its compression is damaged or its charset is unknown.
    /// </summary>
    /// <param name="exception">The exception that the read of the body threw.</param>
    /// <returns><see langword="true"/> for an <see cref="System.IO.InvalidDataException"/> or an <see cref="System.InvalidOperationException"/>, which Brotli and an unknown charset throw, except an <see cref="System.ObjectDisposedException"/>, which says nothing about the body.</returns>
    public static bool IsUnreadableBody(Exception exception)
        => exception is InvalidDataException or (InvalidOperationException and not ObjectDisposedException);

    /// <summary>
    /// Tells whether an exception of the connection resolver is a failure to wrap: any exception except the caller's cancellation and the library's own.
    /// </summary>
    /// <param name="exception">The exception that the resolver threw.</param>
    /// <param name="cancellationToken">The token of the caller.</param>
    /// <returns><see langword="true"/> when the exception is the resolver's failure.</returns>
    public static bool IsResolverFailure(Exception exception, in CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(exception);

        return exception is not AzuraCastException && !(exception is OperationCanceledException && cancellationToken.IsCancellationRequested);
    }

    /// <summary>
    /// Creates the exception for a request that got no answer.
    /// </summary>
    /// <param name="method">The HTTP method of the request.</param>
    /// <param name="requestUri">The URI of the request, of which only the path enters the exception.</param>
    /// <param name="inner">The exception of the network, which stays the inner exception.</param>
    /// <returns>The exception to throw.</returns>
    public static AzuraCastTransportException CreateTransport(HttpMethod method, Uri requestUri, Exception inner)
    {
        ArgumentNullException.ThrowIfNull(inner);

        string reason = inner switch
        {
            OperationCanceledException or TimeoutRejectedException => "the request timed out",
            BrokenCircuitException => "the circuit breaker of the server is open",
            ExecutionRejectedException => "the resilience pipeline rejected the request",
            _ => "the connection failed"
        };
        string requestPath = AzuraCastRequestPath.Get(requestUri);
        string message = (inner is HttpRequestException { HttpRequestError: HttpRequestError.ConfigurationLimitExceeded })
            ? $"{AzuraCastRequestPath.Describe(method, requestPath)} got an answer that passes a limit of the HTTP client, such as MaxResponseContentBufferSize."
            : $"{AzuraCastRequestPath.Describe(method, requestPath)} got no answer, because {reason}.";

        return new AzuraCastTransportException(message, inner)
        {
            Method = method,
            RequestPath = requestPath
        };
    }

    /// <summary>
    /// Creates the exception for a connection resolver that failed, which stays the inner exception.
    /// </summary>
    /// <param name="inner">The exception of the resolver.</param>
    /// <returns>The exception to throw.</returns>
    public static AzuraCastConnectionException CreateConnection(Exception inner)
    {
        ArgumentNullException.ThrowIfNull(inner);

        return new AzuraCastConnectionException("The connection resolver failed to supply a connection.", inner);
    }

    /// <summary>
    /// Creates the exception for a successful answer whose JSON does not fit the model, and logs it.
    /// </summary>
    /// <param name="loggerFactory">The factory of the logger of this class.</param>
    /// <param name="method">The HTTP method of the request.</param>
    /// <param name="requestUri">The URI of the request, of which only the path enters the exception.</param>
    /// <param name="statusCode">The HTTP status of the answer.</param>
    /// <param name="modelName">The name of the model type that was read.</param>
    /// <param name="inner">The exception of the JSON reader, which stays the inner exception.</param>
    /// <returns>The exception to throw.</returns>
    public static AzuraCastResponseFormatException CreateDeserialisation(ILoggerFactory loggerFactory, HttpMethod method, Uri requestUri, HttpStatusCode statusCode, string modelName, JsonException inner)
    {
        ArgumentNullException.ThrowIfNull(loggerFactory);
        ArgumentNullException.ThrowIfNull(method);
        ArgumentException.ThrowIfNullOrWhiteSpace(modelName);
        ArgumentNullException.ThrowIfNull(inner);

        string requestPath = AzuraCastRequestPath.Get(requestUri);
        int statusNumber = AzuraCastStatusCodes.ToNumber(statusCode);
        ILogger logger = loggerFactory.CreateLogger(typeof(AzuraCastExceptionWrapper));
        logger.DeserialisationFailed(method, requestPath, statusNumber, modelName, inner);

        string message = $"{AzuraCastRequestPath.Describe(method, requestPath)} answered {statusCode:D} with a body that does not fit {modelName}.";
        return new AzuraCastResponseFormatException(message, inner)
        {
            Method = method,
            RequestPath = requestPath,
            StatusCode = statusCode
        };
    }

    /// <summary>
    /// Creates the exception for a successful answer whose body cannot be read.
    /// </summary>
    /// <param name="method">The HTTP method of the request.</param>
    /// <param name="requestUri">The URI of the request, of which only the path enters the exception.</param>
    /// <param name="statusCode">The HTTP status of the answer.</param>
    /// <param name="contentType">The media type of the answer, or <see langword="null"/> for none.</param>
    /// <param name="inner">The exception of the read, which stays the inner exception.</param>
    /// <param name="apiKey">The key of the connection of the request, which the text of the exception never carries, or <see langword="null"/> for none.</param>
    /// <param name="cookieValue">The value of the cookie of the request, which the text of the exception never carries, or <see langword="null"/> for none.</param>
    /// <returns>The exception to throw.</returns>
    public static AzuraCastResponseFormatException CreateUnreadable(HttpMethod method, Uri requestUri, HttpStatusCode statusCode, string? contentType, Exception inner, string? apiKey = null, string? cookieValue = null)
    {
        ArgumentNullException.ThrowIfNull(inner);

        string requestPath = AzuraCastRequestPath.Get(requestUri);
        string message = $"{AzuraCastRequestPath.Describe(method, requestPath)} answered {statusCode:D} with a body that cannot be decompressed or decoded.";
        return new AzuraCastResponseFormatException(message, inner)
        {
            Method = method,
            RequestPath = requestPath,
            StatusCode = statusCode,
            ContentType = contentType,
            Shown = AzuraCastShownValues.ForContentType(contentType, requestUri, apiKey, cookieValue)
        };
    }

    /// <summary>
    /// Creates the exception for a successful answer that lacks the cookie that the call reads from it.
    /// </summary>
    /// <param name="method">The HTTP method of the request.</param>
    /// <param name="requestUri">The URI of the request, of which only the path enters the exception.</param>
    /// <param name="statusCode">The HTTP status of the answer.</param>
    /// <param name="contentType">The media type of the answer, or <see langword="null"/> for none.</param>
    /// <param name="cookieName">The name of the cookie.</param>
    /// <param name="apiKey">The key of the connection of the request, which the text of the exception never carries, or <see langword="null"/> for none.</param>
    /// <param name="cookieValue">The value of the cookie of the request, which the text of the exception never carries, or <see langword="null"/> for none.</param>
    /// <returns>The exception to throw.</returns>
    public static AzuraCastResponseFormatException CreateMissingCookie(HttpMethod method, Uri requestUri, HttpStatusCode statusCode, string? contentType, string cookieName, string? apiKey = null, string? cookieValue = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cookieName);

        string requestPath = AzuraCastRequestPath.Get(requestUri);
        string message = $"{AzuraCastRequestPath.Describe(method, requestPath)} answered {statusCode:D} without a usable cookie {cookieName}.";
        return new AzuraCastResponseFormatException(message)
        {
            Method = method,
            RequestPath = requestPath,
            StatusCode = statusCode,
            ContentType = contentType,
            Shown = AzuraCastShownValues.ForContentType(contentType, requestUri, apiKey, cookieValue)
        };
    }

    /// <summary>
    /// Creates the exception for a successful answer whose body is not JSON where JSON is expected, and logs it.
    /// </summary>
    /// <param name="loggerFactory">The factory of the logger of this class.</param>
    /// <param name="method">The HTTP method of the request.</param>
    /// <param name="requestUri">The URI of the request, of which only the path enters the exception.</param>
    /// <param name="statusCode">The HTTP status of the answer.</param>
    /// <param name="contentType">The media type of the answer, or <see langword="null"/> for none.</param>
    /// <param name="body">The start of the body.</param>
    /// <param name="apiKey">The key of the connection of the request, which the excerpt never carries, or <see langword="null"/> for none.</param>
    /// <param name="cookieValue">The value of the cookie of the request, which the excerpt never carries, or <see langword="null"/> for none.</param>
    /// <returns>The exception to throw.</returns>
    public static AzuraCastResponseFormatException CreateNotJson(ILoggerFactory loggerFactory, HttpMethod method, Uri requestUri, HttpStatusCode statusCode, string? contentType, ReadOnlySpan<byte> body, string? apiKey = null, string? cookieValue = null)
    {
        ArgumentNullException.ThrowIfNull(loggerFactory);
        ArgumentNullException.ThrowIfNull(method);

        string requestPath = AzuraCastRequestPath.Get(requestUri);
        int statusNumber = AzuraCastStatusCodes.ToNumber(statusCode);
        ILogger logger = loggerFactory.CreateLogger(typeof(AzuraCastExceptionWrapper));
        logger.ResponseNotJson(method, requestPath, statusNumber, contentType);

        string message = $"{AzuraCastRequestPath.Describe(method, requestPath)} answered {statusCode:D} with {contentType ?? AzuraCastMediaType.NoContentType} instead of JSON.";
        return new AzuraCastResponseFormatException(message)
        {
            Method = method,
            RequestPath = requestPath,
            StatusCode = statusCode,
            ContentType = contentType,
            ResponseExcerpt = AzuraCastResponseExcerpt.Create(body, requestUri, apiKey, cookieValue),
            Shown = AzuraCastShownValues.ForContentType(contentType, requestUri, apiKey, cookieValue)
        };
    }
}
