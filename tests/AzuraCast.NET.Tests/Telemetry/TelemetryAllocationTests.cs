using System;
using System.Diagnostics;
using System.Net;
using System.Net.Mime;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.PublicApi;

using Xunit;

namespace AzuraCast.NET.Tests.Telemetry;

/// <summary>
/// Without a listener a call allocates exactly what the same steps without the telemetry allocate.
/// </summary>
[Collection(nameof(TelemetryListening))]
public sealed class TelemetryAllocationTests : IDisposable
{
    private readonly FakeHttpHandler _stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Application.Json, """{"online":true,"timestamp":1}""");
    private readonly TelemetryHost _host;
    private readonly AzuraCastClientContext _context;

    public TelemetryAllocationTests()
    {
        _host = new TelemetryHost(_stubServer);
        _context = Assert.IsType<AzuraCastApiClient>(_host.Client).Context;
    }

    public void Dispose()
    {
        _host.Dispose();
        _stubServer.Dispose();
    }

    [Fact]
    [Trait("Category", "Allocation")]
    public void WithoutAListenerACallAllocatesNothingForTheTelemetry()
    {
        Assert.SkipWhen(IsUnoptimised(typeof(AzuraCastClientContext).Assembly) || IsUnoptimised(typeof(TelemetryAllocationTests).Assembly), "Only optimised code runs both ways with the same allocations.");
        Assert.False(_context.Telemetry.IsEnabled);

        // The first round fills the caches of both ways.
        _ = MeasureSmallestAllocation(SendDirectlyAsync);
        _ = MeasureSmallestAllocation(SendThroughTheContextAsync);

        long expected = MeasureSmallestAllocation(SendDirectlyAsync);
        long actual = MeasureSmallestAllocation(SendThroughTheContextAsync);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public async Task WithAListenerTheSameCallIsMeasuredAsync()
    {
        using TelemetryRecorder recorder = new();

        Assert.True(_context.Telemetry.IsEnabled);
        AzuraCastSystemStatus status = await SendThroughTheContextAsync();

        Assert.True(status.Online);
        recorder.AssertSingle("getStatus", "GET", "/status");
    }

    private static bool IsUnoptimised(Assembly assembly)
        => assembly.GetCustomAttribute<DebuggableAttribute>()?.IsJITOptimizerDisabled is true;

    /// <summary>
    /// Takes the smallest of many calls, because a pool or a cache that grows adds bytes to some of them.
    /// </summary>
    private static long MeasureSmallestAllocation(Func<Task<AzuraCastSystemStatus>> send)
    {
        long smallest = long.MaxValue;
        for (int run = 0; run is < 100; run++)
        {
            long before = GC.GetAllocatedBytesForCurrentThread();
            Task<AzuraCastSystemStatus> call = send();
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

            Assert.True(call.IsCompletedSuccessfully, "The call has to end on this thread, or its bytes are not all counted.");
            smallest = long.Min(smallest, allocated);
        }

        return smallest;
    }

    /// <summary>
    /// Awaits the context like an area method does, because only an awaiting caller shows a task that runtime async would not have made.
    /// </summary>
    private async Task<AzuraCastSystemStatus> SendThroughTheContextAsync()
        => await _context.SendAsync(station: null, new AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSystemStatus>(PublicApiOperations.GetStatus), CancellationToken.None).ConfigureAwait(false);

    private async Task<AzuraCastSystemStatus> SendDirectlyAsync()
        => await SendStepsAsync(station: null, new AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSystemStatus>(PublicApiOperations.GetStatus), CancellationToken.None).ConfigureAwait(false);

    private async Task<AzuraCastSystemStatus> SendStepsAsync(AzuraCastStationRef? station, AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSystemStatus> request, CancellationToken cancellationToken)
    {
        AzuraCastConnection connection = await _context.ResolveAsync(request.Description.Scope, station, cancellationToken).ConfigureAwait(false);
        return await _context.Sender.SendAsync(connection, request, cancellationToken).ConfigureAwait(false);
    }
}
