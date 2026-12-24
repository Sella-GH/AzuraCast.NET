using Xunit;

namespace AzuraCast.NET.Tests.Stations.Media;

/// <summary>
/// The collection of the tests that measure the allocated bytes of the process, which no other test may run beside.
/// </summary>
#pragma warning disable CA1515 // xUnit finds a collection definition only when it is public (2026-12-13).
[CollectionDefinition(nameof(AllocationMeasurement), DisableParallelization = true)]
public sealed class AllocationMeasurement;
#pragma warning restore CA1515
