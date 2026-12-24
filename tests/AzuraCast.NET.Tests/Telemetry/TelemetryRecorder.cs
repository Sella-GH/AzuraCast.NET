using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Threading;

using Xunit;

namespace AzuraCast.NET.Tests.Telemetry;

/// <summary>
/// Listens like a host that names the activity source and the meter of the library, and optionally the source of the HTTP client below it.
/// </summary>
internal sealed class TelemetryRecorder : IDisposable
{
    private const string LibrarySource = "AzuraCast.Api";
    private const string HttpSource = "System.Net.Http";
    private const string Duration = "azuracast.client.operation.duration";

    private readonly ActivityListener _spans;
    private readonly MeterListener _meter;
    private readonly List<Activity> _stopped = [];
    private readonly List<TelemetryMeasurement> _measured = [];
    private readonly Lock _gate = new();

    public TelemetryRecorder(bool withHttp = false)
    {
        _spans = new ActivityListener()
        {
            ShouldListenTo = source => IsNamed(source.Name, LibrarySource) || (withHttp && IsNamed(source.Name, HttpSource)),
            Sample = static (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = Add
        };
        ActivitySource.AddActivityListener(_spans);

        _meter = new MeterListener()
        {
            InstrumentPublished = static (instrument, listener) =>
            {
                if (IsNamed(instrument.Meter.Name, LibrarySource))
                    listener.EnableMeasurementEvents(instrument);
            }
        };
        _meter.SetMeasurementEventCallback<double>(Add);
        _meter.Start();
    }

    /// <summary>
    /// Gets the finished spans of the library in the order of their end.
    /// </summary>
    public IReadOnlyList<Activity> Spans
        => Stopped(LibrarySource);

    /// <summary>
    /// Gets the finished spans of the HTTP client in the order of their end.
    /// </summary>
    public IReadOnlyList<Activity> HttpSpans
        => Stopped(HttpSource);

    /// <summary>
    /// Gets the values that the histogram of the library recorded.
    /// </summary>
    public IReadOnlyList<TelemetryMeasurement> Measurements
    {
        get
        {
            lock (_gate)
            {
                return [.. _measured];
            }
        }
    }

    /// <summary>
    /// Checks that one operation was recorded, as one span and one measurement that hold the expected tags and nothing else.
    /// </summary>
    /// <returns>The span.</returns>
    public Activity AssertSingle(string operationName, string method, string pathTemplate, string? errorType = null)
    {
        Activity span = Assert.Single(Spans);
        TelemetryMeasurement measurement = Assert.Single(Measurements);
        AssertTagsAndStatus(span, measurement, operationName, method, pathTemplate, errorType);
        Assert.Equal(operationName, span.OperationName);
        Assert.Equal(operationName, span.DisplayName);
        Assert.Equal(ActivityKind.Internal, span.Kind);
        Assert.Null(span.StatusDescription);
        Assert.Empty(span.Events);
        Assert.Empty(span.Links);
        Assert.Empty(span.Baggage);
        Assert.Equal(Duration, measurement.Instrument);
        Assert.Equal("s", measurement.Unit);
        return span;
    }

    /// <summary>
    /// Checks that the span and the measurement of one operation hold the expected tags and nothing else, and that the status of the span says whether the operation failed.
    /// </summary>
    public static void AssertTagsAndStatus(Activity span, TelemetryMeasurement measurement, string operationName, string method, string pathTemplate, string? errorType)
    {
        ArgumentNullException.ThrowIfNull(span);
        ArgumentNullException.ThrowIfNull(measurement);

        Dictionary<string, object?> expected = new(StringComparer.Ordinal)
        {
            ["azuracast.operation.name"] = operationName,
            ["http.request.method"] = method,
            ["url.template"] = pathTemplate
        };
        if (errorType is not null)
            expected["error.type"] = errorType;

        ActivityStatusCode status = (errorType is null) ? ActivityStatusCode.Unset : ActivityStatusCode.Error;

        Assert.Equal(expected, new Dictionary<string, object?>(span.TagObjects, StringComparer.Ordinal));
        Assert.Equal(status, span.Status);
        Assert.Equal(expected, measurement.Tags);
    }

    public void Dispose()
    {
        _spans.Dispose();
        _meter.Dispose();
    }

    private static bool IsNamed(string name, string expected)
        => string.Equals(name, expected, StringComparison.Ordinal);

    private Activity[] Stopped(string source)
    {
        lock (_gate)
        {
            return [.. _stopped.Where(span => IsNamed(span.Source.Name, source))];
        }
    }

    private void Add(Activity span)
    {
        lock (_gate)
        {
            _stopped.Add(span);
        }
    }

    private void Add(Instrument instrument, double value, ReadOnlySpan<KeyValuePair<string, object?>> tags, object? state)
    {
        TelemetryMeasurement measurement = new()
        {
            Instrument = instrument.Name,
            Unit = instrument.Unit,
            Value = value,
            Tags = new Dictionary<string, object?>(tags.ToArray(), StringComparer.Ordinal)
        };
        lock (_gate)
        {
            _measured.Add(measurement);
        }
    }
}
