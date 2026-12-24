using System.Collections.Generic;

namespace AzuraCast.NET.Tests.Telemetry;

/// <summary>
/// One value that a histogram of the library recorded.
/// </summary>
internal sealed record class TelemetryMeasurement
{
    public required string Instrument { get; init; }
    public required string? Unit { get; init; }
    public required double Value { get; init; }
    public required IReadOnlyDictionary<string, object?> Tags { get; init; }
}
