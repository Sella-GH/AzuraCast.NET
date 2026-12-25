using System;
using System.Threading.Tasks;

using AzuraCast.Api;

using Microsoft.Extensions.DependencyInjection;

using Xunit;

namespace AzuraCast.NET.Tests.Stations.Media;

/// <summary>
/// An upload of a very large file does not grow the memory of the process with the size of the file.
/// </summary>
/// <remarks>
/// The count of allocated bytes belongs to the whole process, so no other test runs while this one measures.
/// </remarks>
[Collection(nameof(AllocationMeasurement))]
public sealed class StationMediaUploadMemoryTests
{
    private const long FileSize = 100L * 1024 * 1024;
    private const long AllocationLimit = 48L * 1024 * 1024;

    [Fact]
    public async Task AHundredMegabyteUploadAllocatesMuchLessThanTheFileAsync()
    {
        using FakeStationMediaUploadSink mockServer = new();
        ServiceCollection services = [];
        services.AddAzuraCastClientFactory(RootTestKit.Server(mockServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create(new AzuraCastConnection(RecordedAzuraCastClient.BaseAddress, RecordedAzuraCastClient.Key));
        await using FakeStationMediaZeroStream stubContent = new(FileSize);

        long before = GC.GetTotalAllocatedBytes(precise: true);
        await client.Station(1).Media.UploadAsync(stubContent, "rw70-large.mp3", cancellationToken: TestContext.Current.CancellationToken);
        long allocated = GC.GetTotalAllocatedBytes(precise: true) - before;

        Assert.Equal(10, mockServer.Requests);
        Assert.InRange(mockServer.BytesRead, FileSize, FileSize + (mockServer.Requests * 4096));
        Assert.InRange(allocated, 0, AllocationLimit);
    }
}
