using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Admin.Stations;
using AzuraCast.Api.Errors;

using Xunit;

namespace AzuraCast.NET.Tests.Admin.Stations;

/// <summary>
/// The stations area of the administration sends the right request for each operation and reads the recorded answer.
/// </summary>
public sealed class AdminStationsApiTests
{
    public static TheoryData<Func<IAzuraCastClient, Task>> NullRequestCalls
        => new()
        {
            static async client => await client.Admin.Stations.CreateAsync(NullArgument.Of<AzuraCastStationCreateRequest>(), TestContext.Current.CancellationToken),
            static async client => await client.Admin.Stations.UpdateAsync(9, NullArgument.Of<AzuraCastStationUpdateRequest>(), TestContext.Current.CancellationToken),
            static async client => await client.Admin.Stations.CloneAsync(9, NullArgument.Of<AzuraCastStationCloneRequest>(), TestContext.Current.CancellationToken)
        };

    [Fact]
    public async Task TheStationsAreListedAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-stations");

        IReadOnlyList<AzuraCastStation> stations = await recorded.Client.Admin.Stations.ListAsync(cancellationToken: TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/stations");
        Assert.Equal(7, stations.Count);
        AzuraCastStation station = Assert.Single(stations, static candidate => string.Equals(candidate.ShortName, "station_1", StringComparison.Ordinal));
        Assert.Equal(AzuraCastFrontendAdapter.Icecast, station.FrontendType);
    }

    [Fact]
    public async Task AStationIsReadByItsIdAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-station-1");

        AzuraCastStation station = await recorded.Client.Admin.Stations.GetAsync(1, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/station/1");
        Assert.Equal(1, station.Id);
        Assert.Equal("Station 1", station.Name);
        Assert.True(station.IsEnabled);
        Assert.Equal(3, station.MediaStorageLocation);
        Assert.Equal(4, station.RecordingsStorageLocation);
        Assert.Equal(5, station.PodcastsStorageLocation);
    }

    [Fact]
    public async Task AStationIsCreatedAndReturnedAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-stations-create");
        AzuraCastStationCreateRequest body = new() { Name = "rw88-doomed", ShortName = "rw88_doomed", IsEnabled = false };

        AzuraCastStation station = await recorded.Client.Admin.Stations.CreateAsync(body, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Post, "/api/admin/stations", """{"name":"rw88-doomed","short_name":"rw88_doomed","is_enabled":false}""");
        Assert.Equal(9, station.Id);
        Assert.Equal("rw88_doomed", station.ShortName);
        Assert.False(station.IsEnabled);
    }

    [Fact]
    public async Task AStationIsUpdatedWithTheIdAndTheChangedPropertiesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-stations-9-update");
        AzuraCastStationUpdateRequest body = new() { Name = "rw88-doomed-renamed", Description = "A station of the rewrite tests." };

        await recorded.Client.Admin.Stations.UpdateAsync(9, body, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Put, "/api/admin/station/9", """{"name":"rw88-doomed-renamed","description":"A station of the rewrite tests."}""");
    }

    [Fact]
    public async Task AnUpdateSendsTheStorageLocationsOfTheStationAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-stations-9-update");
        AzuraCastStationUpdateRequest body = new() { MediaStorageLocation = 3, RecordingsStorageLocation = 4, PodcastsStorageLocation = 5 };

        await recorded.Client.Admin.Stations.UpdateAsync(9, body, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Put, "/api/admin/station/9", """{"media_storage_location":3,"recordings_storage_location":4,"podcasts_storage_location":5}""");
    }

    [Fact]
    public async Task AStationIsDeletedAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-stations-9-delete");

        await recorded.Client.Admin.Stations.DeleteAsync(9, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Delete, "/api/admin/station/9");
    }

    [Fact]
    public async Task TheStorageLocationsForAStationAreListedByTheKindOfLocationAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-stations-storage-locations");

        IReadOnlyDictionary<string, IReadOnlyList<AzuraCastFormOption>> locations = await recorded.Client.Admin.Stations.ListStorageLocationsAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/stations/storage-locations");
        Assert.Equal(["media_storage_location", "recordings_storage_location", "podcasts_storage_location"], locations.Keys, StringComparer.Ordinal);
        Assert.Equal("Local: /var/azuracast/stations/station_1/media", locations["media_storage_location"][0].Text);
        Assert.Equal(3, locations["media_storage_location"][0].Value?.GetInt64());
    }

    [Fact]
    public async Task AStationIsClonedWithTheNameAndThePartsToKeepAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-stations-9-clone");
        AzuraCastStationCloneRequest body = new()
        {
            Name = "rw88-doomed-clone",
            Description = "A clone of the station of the rewrite tests.",
            Parts = [AzuraCastStationClonePart.MediaStorage, AzuraCastStationClonePart.Playlists]
        };

        await recorded.Client.Admin.Stations.CloneAsync(9, body, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Post, "/api/admin/station/9/clone", """{"name":"rw88-doomed-clone","description":"A clone of the station of the rewrite tests.","clone":["media_storage","playlists"]}""");
    }

    [Fact]
    public async Task AnEmptyStationRequestIsAValidationExceptionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-stations-validation");

        AzuraCastStationCreateRequest body = new();

        AzuraCastValidationException exception = await Assert.ThrowsAsync<AzuraCastValidationException>(async () => await recorded.Client.Admin.Stations.CreateAsync(body, TestContext.Current.CancellationToken));

        Assert.Equal("/api/admin/stations", exception.RequestPath);
    }

    [Fact]
    public async Task AMissingRecordIsANotFoundExceptionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-station-not-found");

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await recorded.Client.Admin.Stations.GetAsync(99999, TestContext.Current.CancellationToken));

        Assert.Equal("/api/admin/station/99999", exception.RequestPath);
    }

    [Fact]
    public async Task AKeyWithoutThePermissionIsAPermissionDeniedExceptionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-stations-denied");

        AzuraCastPermissionDeniedException exception = await Assert.ThrowsAsync<AzuraCastPermissionDeniedException>(async () => await recorded.Client.Admin.Stations.ListAsync(cancellationToken: TestContext.Current.CancellationToken));

        Assert.Equal("/api/admin/stations", exception.RequestPath);
    }

    [Theory]
    [MemberData(nameof(NullRequestCalls))]
    public async Task ANullRequestIsRejectedBeforeAnyRequestAsync(Func<IAzuraCastClient, Task> call)
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await call(recorded.Client));
    }
}
