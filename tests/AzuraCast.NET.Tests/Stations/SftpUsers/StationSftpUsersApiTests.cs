using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Stations.SftpUsers;
using AzuraCast.NET.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Stations.SftpUsers;

/// <summary>
/// The SFTP user area sends the requests of its operations and reads the recorded answers.
/// </summary>
public sealed class StationSftpUsersApiTests
{
    [Fact]
    public async Task ListReadsTheSftpUsersOfTheStationAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-sftp-users-list");

        IReadOnlyList<AzuraCastSftpUser> users = await recorded.Client.Station(1).SftpUsers.ListAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/sftp-users");
        AzuraCastSftpUser user = Assert.Single(users, static candidate => string.Equals(candidate.Username, "rw88-sftp", StringComparison.Ordinal));
        Assert.Equal(3, user.Id);
        AzuraCastSftpUser seed = Assert.Single(users, static candidate => candidate.Id is 2 && string.Equals(candidate.Username, "seed-sftp", StringComparison.Ordinal));
        Assert.Equal("ssh-ed25519 AAAA", seed.PublicKeys);
    }

    [Fact]
    public async Task GetReadsOneSftpUserAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-sftp-users-get");

        AzuraCastSftpUser user = await recorded.Client.Station(1).SftpUsers.GetAsync(3, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/sftp-user/3");
        Assert.Equal(3, user.Id);
        Assert.Equal("rw88-sftp", user.Username);
    }

    [Fact]
    public async Task CreateSendsTheSftpUserAndReturnsTheCreatedOneAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-sftp-users-create");
        AzuraCastSftpUserCreateRequest body = new() { Username = "rw88-sftp", Password = "not-a-real-password", PublicKeys = "ssh-ed25519 AAAA" };

        AzuraCastSftpUser created = await recorded.Client.Station(1).SftpUsers.CreateAsync(body, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/sftp-users");
        Assert.Equal("{\"username\":\"rw88-sftp\",\"password\":\"not-a-real-password\",\"publicKeys\":\"ssh-ed25519 AAAA\"}", sent.Body);
        Assert.Equal(3, created.Id);
    }

    [Fact]
    public async Task UpdateSendsOnlyTheChangedPropertiesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-sftp-users-update");
        AzuraCastSftpUserUpdateRequest body = new() { Password = "not-a-real-password" };

        await recorded.Client.Station(1).SftpUsers.UpdateAsync(3, body, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/sftp-user/3");
        Assert.Equal("{\"password\":\"not-a-real-password\"}", sent.Body);
    }

    [Fact]
    public async Task DeleteDeletesTheSftpUserAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-sftp-users-delete");

        await recorded.Client.Station(1).SftpUsers.DeleteAsync(3, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Delete, "/api/station/1/sftp-user/3");
    }

    [Fact]
    public async Task AMissingRecordIsANotFoundExceptionAsync()
    {
        CancellationToken token = TestContext.Current.CancellationToken;

        await CallAssert.RejectsMissingAsync("station-1-sftp-user-not-found", async client => await client.Station(1).SftpUsers.GetAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-sftp-user-99999-put-not-found", async client => await client.Station(1).SftpUsers.UpdateAsync(99999, new AzuraCastSftpUserUpdateRequest(), token));
        await CallAssert.RejectsMissingAsync("station-1-sftp-user-99999-delete-not-found", async client => await client.Station(1).SftpUsers.DeleteAsync(99999, token));
    }

    [Fact]
    public async Task AKeyWithoutThePermissionIsAPermissionDeniedExceptionAsync()
        => await CallAssert.RejectsDeniedAsync("station-1-sftp-users-denied", static async client => await client.Station(1).SftpUsers.ListAsync(TestContext.Current.CancellationToken));

    [Fact]
    public async Task ABodyThatIsNullIsRejectedWithoutSendingAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationSftpUsersApi area = recorded.Client.Station(1).SftpUsers;
        CancellationToken token = TestContext.Current.CancellationToken;

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await area.CreateAsync(NullArgument.Of<AzuraCastSftpUserCreateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await area.UpdateAsync(7, NullArgument.Of<AzuraCastSftpUserUpdateRequest>(), token));
    }
}
