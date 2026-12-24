using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Stations.RemoteRelays;
using AzuraCast.NET.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Stations.RemoteRelays;

/// <summary>
/// The remote relay area sends the requests of its operations and reads the recorded answers.
/// </summary>
public sealed class StationRemoteRelaysApiTests
{
    [Fact]
    public async Task ListReadsTheRemoteRelaysOfTheStationAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-relays-list");

        IReadOnlyList<AzuraCastStationRemote> relays = await recorded.Client.Station(1).RemoteRelays.ListAsync(cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/remotes");
        AzuraCastStationRemote relay = Assert.Single(relays);
        Assert.Equal("rw88-relay edited", relay.DisplayName);
        Assert.Equal(AzuraCastRemoteAdapter.Icecast, relay.Type);
    }

    [Fact]
    public async Task ListOfAStationWithAnAzuraRelayHoldsOneRemoteRelayPerMountAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-relays");

        IReadOnlyList<AzuraCastStationRemote> relays = await recorded.Client.Station(1).RemoteRelays.ListAsync(cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/remotes");
        Assert.Equal(2, relays.Count);
        Assert.Equal("/mobile.mp3", relays[0].Mount);
        Assert.Equal("/radio.mp3", relays[1].Mount);
        Assert.All(relays, static relay =>
        {
            Assert.Equal(AzuraCastRemoteAdapter.AzuraRelay, relay.Type);
            Assert.EndsWith("(probe-relay)", relay.DisplayName, StringComparison.Ordinal);
            Assert.False(relay.IsEditable);
        });
    }

    [Fact]
    public async Task GetReadsOneRemoteRelayAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-relays-get");

        AzuraCastStationRemote relay = await recorded.Client.Station(1).RemoteRelays.GetAsync(3, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/remote/3");
        Assert.Equal(3, relay.Id);
        Assert.Equal("/rw88", relay.Mount);
    }

    [Fact]
    public async Task CreateSendsTheRemoteRelayAndReturnsTheCreatedOneAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-relays-create");
        AzuraCastStationRemoteCreateRequest body = new() { DisplayName = "rw88-relay", Type = AzuraCastRemoteAdapter.Icecast, Url = "https://relay.example:9", Mount = "/rw88", IsPublic = false };

        AzuraCastStationRemote created = await recorded.Client.Station(1).RemoteRelays.CreateAsync(body, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/remotes");
        Assert.Equal("{\"display_name\":\"rw88-relay\",\"type\":\"icecast\",\"url\":\"https://relay.example:9\",\"mount\":\"/rw88\",\"is_public\":false}", sent.Body);
        Assert.Equal(3, created.Id);
        Assert.Equal("rw88-relay", created.DisplayName);
    }

    [Fact]
    public async Task UpdateSendsOnlyTheChangedPropertiesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-relays-update");
        AzuraCastStationRemoteUpdateRequest body = new() { DisplayName = "rw88-relay edited" };

        await recorded.Client.Station(1).RemoteRelays.UpdateAsync(3, body, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/remote/3");
        Assert.Equal("{\"display_name\":\"rw88-relay edited\"}", sent.Body);
    }

    [Fact]
    public async Task DeleteDeletesTheRemoteRelayAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-relays-delete");

        await recorded.Client.Station(1).RemoteRelays.DeleteAsync(3, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Delete, "/api/station/1/remote/3");
    }

    [Fact]
    public async Task AMissingRecordIsANotFoundExceptionAsync()
    {
        CancellationToken token = TestContext.Current.CancellationToken;

        await CallAssert.RejectsMissingAsync("station-1-remote-not-found", async client => await client.Station(1).RemoteRelays.GetAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-remote-99999-put-not-found", async client => await client.Station(1).RemoteRelays.UpdateAsync(99999, new AzuraCastStationRemoteUpdateRequest(), token));
        await CallAssert.RejectsMissingAsync("station-1-remote-99999-delete-not-found", async client => await client.Station(1).RemoteRelays.DeleteAsync(99999, token));
    }

    [Fact]
    public async Task AKeyWithoutThePermissionIsAPermissionDeniedExceptionAsync()
        => await CallAssert.RejectsDeniedAsync("station-1-remotes-denied", static async client => await client.Station(1).RemoteRelays.ListAsync(cancellationToken: TestContext.Current.CancellationToken));

    [Fact]
    public async Task ABodyThatIsNullIsRejectedWithoutSendingAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationRemoteRelaysApi area = recorded.Client.Station(1).RemoteRelays;
        CancellationToken token = TestContext.Current.CancellationToken;

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await area.CreateAsync(NullArgument.Of<AzuraCastStationRemoteCreateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await area.UpdateAsync(7, NullArgument.Of<AzuraCastStationRemoteUpdateRequest>(), token));
    }
}
