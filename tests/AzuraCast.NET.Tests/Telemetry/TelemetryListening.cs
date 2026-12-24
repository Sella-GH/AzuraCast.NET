using Xunit;

namespace AzuraCast.NET.Tests.Telemetry;

/// <summary>
/// The collection of the tests that listen to the spans and the metric of the library, which no other test may run beside, because every client of the process shares the activity source.
/// </summary>
#pragma warning disable CA1515 // xUnit finds a collection definition only when it is public (2026-12-23).
[CollectionDefinition(nameof(TelemetryListening), DisableParallelization = true)]
public sealed class TelemetryListening;
#pragma warning restore CA1515
