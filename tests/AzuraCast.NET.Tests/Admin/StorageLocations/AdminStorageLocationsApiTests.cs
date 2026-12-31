using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Admin.StorageLocations;

using Xunit;

namespace AzuraCast.NET.Tests.Admin.StorageLocations;

/// <summary>
/// The storage locations area of the administration sends the right request for each operation and reads the recorded answer.
/// </summary>
public sealed class AdminStorageLocationsApiTests
{
    public static TheoryData<Func<IAzuraCastClient, Task>> NullRequestCalls
        => new()
        {
            static async client => await client.Admin.StorageLocations.CreateAsync(NullArgument.Of<AzuraCastStorageLocationCreateRequest>(), TestContext.Current.CancellationToken),
            static async client => await client.Admin.StorageLocations.UpdateAsync(17, NullArgument.Of<AzuraCastStorageLocationUpdateRequest>(), TestContext.Current.CancellationToken)
        };

    [Fact]
    public async Task AStorageLocationIsReadByItsIdAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-storage-locations-17");

        AzuraCastStorageLocation location = await recorded.Client.Admin.StorageLocations.GetAsync(17, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/storage_location/17");
        Assert.Equal(17, location.Id);
        Assert.Equal(AzuraCastStorageLocationAdapter.Local, location.Adapter);
        Assert.Equal("1.0 GB", location.StorageQuota);
    }

    [Fact]
    public async Task AStorageLocationIsCreatedAndReturnedAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-storage-locations-create");
        AzuraCastStorageLocationCreateRequest body = new() { Type = AzuraCastStorageLocationType.StationMedia, Adapter = AzuraCastStorageLocationAdapter.Local, Path = "/var/azuracast/stations/rw88-storage/media" };

        AzuraCastStorageLocation location = await recorded.Client.Admin.StorageLocations.CreateAsync(body, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Post, "/api/admin/storage_locations", """{"type":"station_media","adapter":"local","path":"/var/azuracast/stations/rw88-storage/media"}""");
        Assert.Equal(17, location.Id);
        Assert.Equal("/var/azuracast/stations/rw88-storage/media", location.Path);
    }

    [Fact]
    public async Task AStorageLocationIsUpdatedWithTheIdAndTheChangedPropertiesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-storage-locations-17-update");
        AzuraCastStorageLocationUpdateRequest body = new()
        {
            Type = AzuraCastStorageLocationType.StationMedia,
            Adapter = AzuraCastStorageLocationAdapter.Local,
            Path = "/var/azuracast/stations/rw88-storage/media",
            StorageQuotaBytes = JsonElement.Parse("\"1073741824\"")
        };

        await recorded.Client.Admin.StorageLocations.UpdateAsync(17, body, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Put, "/api/admin/storage_location/17", """{"type":"station_media","adapter":"local","path":"/var/azuracast/stations/rw88-storage/media","storageQuotaBytes":"1073741824"}""");
    }

    [Fact]
    public async Task AStorageLocationIsDeletedAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-storage-locations-17-delete");

        await recorded.Client.Admin.StorageLocations.DeleteAsync(17, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Delete, "/api/admin/storage_location/17");
    }

    [Theory]
    [MemberData(nameof(NullRequestCalls))]
    public async Task ANullRequestIsRejectedBeforeAnyRequestAsync(Func<IAzuraCastClient, Task> call)
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await call(recorded.Client));
    }
}
