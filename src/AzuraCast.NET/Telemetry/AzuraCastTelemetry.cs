using System;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Telemetry;

/// <summary>
/// The spans and the duration metric of the library: one of each for a call of the client and for a connection attempt of the live feed.
/// </summary>
/// <remarks>
/// A span and a measurement carry only the name, the method and the path template of the operation and the type of the exception that ended it.
/// None of them is a value of the call, so no host, key, query, path value or exception message can reach a listener.
/// A caller asks <see cref="IsEnabled"/> first and calls its operation itself when nobody listens, so a call without a listener allocates nothing for the telemetry.
/// The operation then runs without a delegate, because a task that a delegate returns is one that runtime async on net11.0 would not have made.
/// </remarks>
internal sealed class AzuraCastTelemetry
{
    /// <summary>
    /// The name of the activity source and of the meter, which a host passes to its telemetry collector.
    /// </summary>
    internal const string SourceName = "AzuraCast.Api";

    /// <summary>
    /// The name of the histogram that takes the duration of every operation in seconds.
    /// </summary>
    internal const string DurationName = "azuracast.client.operation.duration";

    /// <summary>
    /// The tag that holds the operation ID, or the fixed name of an operation that the API document does not describe.
    /// </summary>
    internal const string OperationNameTag = "azuracast.operation.name";

    /// <summary>
    /// The tag that holds the HTTP method.
    /// </summary>
    internal const string MethodTag = "http.request.method";

    /// <summary>
    /// The tag that holds the path template, whose placeholders are not filled in.
    /// </summary>
    internal const string PathTemplateTag = "url.template";

    /// <summary>
    /// The tag that holds the type of the exception, which only a failed operation has.
    /// </summary>
    internal const string ErrorTypeTag = "error.type";

    /// <summary>
    /// The one name for every cancellation, whose exception type depends on where the token was observed.
    /// </summary>
    private const string CancelledErrorType = "System.OperationCanceledException";
    private const string UnnamedErrorType = "_OTHER";
    private static readonly ActivitySource Source = new(SourceName, AzuraCastVersion.Value);
    private readonly Histogram<double> _duration;
    private readonly TimeProvider _timeProvider;

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastTelemetry"/> class.
    /// </summary>
    /// <param name="meterFactory">The factory of the meter, which the service provider of the client owns.</param>
    /// <param name="timeProvider">The clock that measures the duration.</param>
    public AzuraCastTelemetry(IMeterFactory meterFactory, TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(meterFactory);
        ArgumentNullException.ThrowIfNull(timeProvider);

        // The boundaries up to 10 are those of http.client.request.duration. The rest covers retries and transfers.
        InstrumentAdvice<double> advice = new() { HistogramBucketBoundaries = [0.005, 0.01, 0.025, 0.05, 0.075, 0.1, 0.25, 0.5, 0.75, 1, 2.5, 5, 7.5, 10, 30, 60, 120, 300] };
#pragma warning disable CA2000 // The factory owns the meter and disposes it with the service provider (2026-12-23).
        Meter meter = meterFactory.Create(SourceName, AzuraCastVersion.Value);
#pragma warning restore CA2000
        _duration = meter.CreateHistogram(DurationName, "s", "Duration of the operations of the AzuraCast client.", tags: null, advice);
        _timeProvider = timeProvider;
    }

    /// <summary>
    /// Gets a value indicating whether someone listens to the spans or to the metric.
    /// </summary>
    public bool IsEnabled
        => _duration.Enabled || Source.HasListeners();

#pragma warning disable MA0214 // The overloads only choose the names, and a state machine of their own would add nothing (2026-12-23).
    /// <summary>
    /// Runs an operation of the API document that returns a value, inside a span.
    /// </summary>
    /// <typeparam name="TState">The type of what the operation needs.</typeparam>
    /// <typeparam name="TResult">The type of the value.</typeparam>
    /// <param name="description">The description of the operation.</param>
    /// <param name="state">What the operation needs, so its delegate captures nothing.</param>
    /// <param name="operation">Runs the operation.</param>
    /// <param name="cancellationToken">The token of the caller.</param>
    /// <returns>The value of the operation.</returns>
    public Task<TResult> MeasureAsync<TState, TResult>(AzuraCastRequestDescription description, TState state, Func<TState, CancellationToken, Task<TResult>> operation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(description);

        return MeasureAsync(description.OperationId, description.Method, description.PathTemplate, state, operation, cancellationToken);
    }

    /// <summary>
    /// Runs an operation that returns a value, inside a span.
    /// </summary>
    /// <typeparam name="TState">The type of what the operation needs.</typeparam>
    /// <typeparam name="TResult">The type of the value.</typeparam>
    /// <param name="operationName">The fixed name of the operation, which names the span.</param>
    /// <param name="method">The HTTP method.</param>
    /// <param name="pathTemplate">The path template, relative to the base address of the API.</param>
    /// <param name="state">What the operation needs, so its delegate captures nothing.</param>
    /// <param name="operation">Runs the operation.</param>
    /// <param name="cancellationToken">The token of the caller.</param>
    /// <returns>The value of the operation.</returns>
    public Task<TResult> MeasureAsync<TState, TResult>(string operationName, HttpMethod method, string pathTemplate, TState state, Func<TState, CancellationToken, Task<TResult>> operation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(operation);

        return ObserveResultAsync(operationName, method, pathTemplate, state, operation, cancellationToken);
    }

    /// <summary>
    /// Runs an operation of the API document that returns nothing, inside a span.
    /// </summary>
    /// <typeparam name="TState">The type of what the operation needs.</typeparam>
    /// <param name="description">The description of the operation.</param>
    /// <param name="state">What the operation needs, so its delegate captures nothing.</param>
    /// <param name="operation">Runs the operation.</param>
    /// <param name="cancellationToken">The token of the caller.</param>
    /// <returns>A task that completes with the operation.</returns>
    public Task MeasureAsync<TState>(AzuraCastRequestDescription description, TState state, Func<TState, CancellationToken, Task> operation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(description);
        ArgumentNullException.ThrowIfNull(operation);

        return ObserveAsync(description.OperationId, description.Method, description.PathTemplate, state, operation, cancellationToken);
    }
#pragma warning restore MA0214

    private async Task<TResult> ObserveResultAsync<TState, TResult>(string operationName, HttpMethod method, string pathTemplate, TState state, Func<TState, CancellationToken, Task<TResult>> operation, CancellationToken cancellationToken)
    {
        Task<TResult> completed = await ObserveAsync(operationName, method, pathTemplate, state, operation, cancellationToken).ConfigureAwait(false);
        return await completed.ConfigureAwait(false);
    }

    private async Task<TTask> ObserveAsync<TState, TTask>(string operationName, HttpMethod method, string pathTemplate, TState state, Func<TState, CancellationToken, TTask> operation, CancellationToken cancellationToken)
        where TTask : Task
    {
        TagList tags = new()
        {
            { OperationNameTag, operationName },
            { MethodTag, method.Method },
            { PathTemplateTag, pathTemplate }
        };
        using Activity? activity = Source.StartActivity(operationName, ActivityKind.Internal, parentContext: default, tags);
        long started = _timeProvider.GetTimestamp();
        try
        {
            TTask task = operation(state, cancellationToken);
            await task.ConfigureAwait(false);
#pragma warning disable MA0100 // The task has completed, and only its value is read from it (2026-12-23).
            return task;
#pragma warning restore MA0100
        }
        catch (Exception exception)
        {
            string errorType = GetErrorType(exception);
            tags.Add(ErrorTypeTag, errorType);
            activity?.SetTag(ErrorTypeTag, errorType).SetStatus(ActivityStatusCode.Error);
            throw;
        }
        finally
        {
            _duration.Record(_timeProvider.GetElapsedTime(started).TotalSeconds, in tags);
        }
    }

    private static string GetErrorType(Exception exception)
        => (exception is OperationCanceledException)
            ? CancelledErrorType
            : exception.GetType().FullName ?? UnnamedErrorType;
}
