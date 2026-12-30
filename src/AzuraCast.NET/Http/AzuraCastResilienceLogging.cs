using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Logging;

using Microsoft.Extensions.Logging;

using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using Polly.Timeout;

namespace AzuraCast.Api.Http;

/// <summary>
/// Adds the <c language="text">Debug</c> events of the resilience pipelines to the callbacks of their strategies, and keeps the callback that a consumer set.
/// </summary>
/// <remarks>
/// A callback writes the method and the path of the request from the resilience context, and the status number or the type name of the exception as the cause, never the message of an exception, which may hold the host.
/// The callback of a consumer runs after the library's.
/// </remarks>
internal static class AzuraCastResilienceLogging
{
    private const string NoCause = "none";

    /// <summary>
    /// Logs each retry of a strategy.
    /// </summary>
    /// <param name="retry">The options of the retry strategy.</param>
    /// <param name="loggerFactory">The factory of the logger of this class.</param>
    public static void LogRetries(RetryStrategyOptions<HttpResponseMessage> retry, ILoggerFactory loggerFactory)
    {
        ArgumentNullException.ThrowIfNull(retry);
        ArgumentNullException.ThrowIfNull(loggerFactory);

        ILogger logger = loggerFactory.CreateLogger(typeof(AzuraCastResilienceLogging));
        Func<OnRetryArguments<HttpResponseMessage>, ValueTask>? previous = retry.OnRetry;
        retry.OnRetry = async arguments =>
        {
            if (logger.IsEnabled(LogLevel.Debug) && TryDescribe(arguments.Context, out HttpMethod? method, out string? requestPath))
            {
                // The number counts from zero for the attempt that failed, so the attempt that follows is two further.
                logger.RetryScheduled(method, requestPath, arguments.RetryDelay, arguments.AttemptNumber + 2, DescribeCause(arguments.Outcome));
            }

            if (previous is not null)
                await previous(arguments).ConfigureAwait(false);
        };
    }

    /// <summary>
    /// Logs the opening, the half opening and the closing of a circuit breaker.
    /// </summary>
    /// <param name="circuitBreaker">The options of the circuit breaker strategy.</param>
    /// <param name="loggerFactory">The factory of the logger of this class.</param>
    public static void LogCircuit(CircuitBreakerStrategyOptions<HttpResponseMessage> circuitBreaker, ILoggerFactory loggerFactory)
    {
        ArgumentNullException.ThrowIfNull(circuitBreaker);
        ArgumentNullException.ThrowIfNull(loggerFactory);

        ILogger logger = loggerFactory.CreateLogger(typeof(AzuraCastResilienceLogging));
        Func<OnCircuitOpenedArguments<HttpResponseMessage>, ValueTask>? previousOpened = circuitBreaker.OnOpened;
        circuitBreaker.OnOpened = async arguments =>
        {
            if (logger.IsEnabled(LogLevel.Debug) && TryDescribe(arguments.Context, out HttpMethod? method, out string? requestPath))
                logger.CircuitOpened(arguments.BreakDuration, method, requestPath, DescribeCause(arguments.Outcome));

            if (previousOpened is not null)
                await previousOpened(arguments).ConfigureAwait(false);
        };

        Func<OnCircuitHalfOpenedArguments, ValueTask>? previousHalfOpened = circuitBreaker.OnHalfOpened;
        circuitBreaker.OnHalfOpened = async arguments =>
        {
            if (logger.IsEnabled(LogLevel.Debug) && TryDescribe(arguments.Context, out HttpMethod? method, out string? requestPath))
                logger.CircuitHalfOpened(method, requestPath);

            if (previousHalfOpened is not null)
                await previousHalfOpened(arguments).ConfigureAwait(false);
        };

        Func<OnCircuitClosedArguments<HttpResponseMessage>, ValueTask>? previousClosed = circuitBreaker.OnClosed;
        circuitBreaker.OnClosed = async arguments =>
        {
            if (logger.IsEnabled(LogLevel.Debug) && TryDescribe(arguments.Context, out HttpMethod? method, out string? requestPath))
                logger.CircuitClosed(method, requestPath);

            if (previousClosed is not null)
                await previousClosed(arguments).ConfigureAwait(false);
        };
    }

    /// <summary>
    /// Logs each time a timeout strategy gives up.
    /// </summary>
    /// <param name="timeout">The options of the timeout strategy.</param>
    /// <param name="timeoutName">The name from <see cref="AzuraCastTimeoutNames"/>.</param>
    /// <param name="loggerFactory">The factory of the logger of this class.</param>
    public static void LogTimeouts(TimeoutStrategyOptions timeout, string timeoutName, ILoggerFactory loggerFactory)
    {
        ArgumentNullException.ThrowIfNull(timeout);
        ArgumentException.ThrowIfNullOrWhiteSpace(timeoutName);
        ArgumentNullException.ThrowIfNull(loggerFactory);

        ILogger logger = loggerFactory.CreateLogger(typeof(AzuraCastResilienceLogging));
        Func<OnTimeoutArguments, ValueTask>? previous = timeout.OnTimeout;
        timeout.OnTimeout = async arguments =>
        {
            if (logger.IsEnabled(LogLevel.Debug) && TryDescribe(arguments.Context, out HttpMethod? method, out string? requestPath))
                logger.TimeoutElapsed(method, requestPath, timeoutName, arguments.Timeout);

            if (previous is not null)
                await previous(arguments).ConfigureAwait(false);
        };
    }

    private static bool TryDescribe(ResilienceContext context, [NotNullWhen(true)] out HttpMethod? method, [NotNullWhen(true)] out string? requestPath)
    {
        HttpRequestMessage? message = context.GetRequestMessage();
        method = message?.Method;
        requestPath = GetRequestPath(message?.RequestUri);
        return method is not null && requestPath is not null;
    }

    private static string? GetRequestPath(Uri? requestUri)
        => (requestUri is null) ? null : AzuraCastRequestPath.Get(requestUri);

    private static string DescribeCause(in Outcome<HttpResponseMessage> outcome)
        => outcome.Exception switch
        {
            null => DescribeStatus(outcome.Result),
            HttpRequestException => nameof(HttpRequestException),
            TimeoutRejectedException => nameof(TimeoutRejectedException),
            BrokenCircuitException => nameof(BrokenCircuitException),
            OperationCanceledException => nameof(OperationCanceledException),
            _ => nameof(Exception)
        };

    private static string DescribeStatus(HttpResponseMessage? response)
        => (response is null)
            ? NoCause
            : AzuraCastStatusCodes.ToNumber(response.StatusCode).ToString(CultureInfo.InvariantCulture);
}
