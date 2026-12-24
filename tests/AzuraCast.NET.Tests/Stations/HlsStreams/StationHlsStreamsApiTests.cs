using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Stations.HlsStreams;
using AzuraCast.NET.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Stations.HlsStreams;

/// <summary>
/// The HLS stream area sends the requests of its operations and reads the recorded answers.
/// </summary>
public sealed class StationHlsStreamsApiTests
{
    [Fact]
    public async Task ListReadsTheHlsStreamsOfTheStationAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-hls-streams");

        IReadOnlyList<AzuraCastStationHlsStream> streams = await recorded.Client.Station(1).HlsStreams.ListAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/hls_streams");
        Assert.Equal(3, streams.Count);
        Assert.Equal("aac_lofi", streams[0].Name);
        Assert.Equal(AzuraCastHlsStreamProfile.AacLowComplexity, streams[0].Format);
        Assert.Equal(64, streams[0].Bitrate);
    }

    [Fact]
    public async Task GetReadsOneHlsStreamAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-hls-stream-1");

        AzuraCastStationHlsStream stream = await recorded.Client.Station(1).HlsStreams.GetAsync(1, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/hls_stream/1");
        Assert.Equal(1, stream.Id);
        Assert.Equal("aac_lofi", stream.Name);
    }

    [Fact]
    public async Task CreateSendsTheHlsStreamAndReturnsTheCreatedOneAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-hls-streams-create");
        AzuraCastStationHlsStreamCreateRequest body = new() { Name = "rw88_hls", Format = AzuraCastHlsStreamProfile.AacLowComplexity, Bitrate = 64 };

        AzuraCastStationHlsStream created = await recorded.Client.Station(1).HlsStreams.CreateAsync(body, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/hls_streams");
        Assert.Equal("{\"name\":\"rw88_hls\",\"format\":\"aac\",\"bitrate\":64}", sent.Body);
        Assert.Equal(7, created.Id);
        Assert.Equal("rw88_hls", created.Name);
    }

    [Fact]
    public async Task CreateWithoutANameIsAValidationExceptionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-hls-streams-create-validation");

        AzuraCastStationHlsStreamCreateRequest body = new();

        AzuraCastValidationException exception = await Assert.ThrowsAsync<AzuraCastValidationException>(async () => await recorded.Client.Station(1).HlsStreams.CreateAsync(body, TestContext.Current.CancellationToken));

        Assert.Equal("/api/station/1/hls_streams", exception.RequestPath);
    }

    [Fact]
    public async Task UpdateSendsOnlyTheChangedPropertiesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-hls-streams-update");
        AzuraCastStationHlsStreamUpdateRequest body = new() { Name = "rw88_hls_edited", Bitrate = 96 };

        await recorded.Client.Station(1).HlsStreams.UpdateAsync(7, body, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/hls_stream/7");
        Assert.Equal("{\"name\":\"rw88_hls_edited\",\"bitrate\":96}", sent.Body);
    }

    [Fact]
    public async Task DeleteDeletesTheHlsStreamAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-hls-streams-delete");

        await recorded.Client.Station(1).HlsStreams.DeleteAsync(7, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Delete, "/api/station/1/hls_stream/7");
    }

    [Fact]
    public async Task AMissingRecordIsANotFoundExceptionAsync()
    {
        CancellationToken token = TestContext.Current.CancellationToken;

        await CallAssert.RejectsMissingAsync("station-1-hls-stream-not-found", async client => await client.Station(1).HlsStreams.GetAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-hls-stream-99999-put-not-found", async client => await client.Station(1).HlsStreams.UpdateAsync(99999, new AzuraCastStationHlsStreamUpdateRequest(), token));
        await CallAssert.RejectsMissingAsync("station-1-hls-stream-99999-delete-not-found", async client => await client.Station(1).HlsStreams.DeleteAsync(99999, token));
    }

    [Fact]
    public async Task AKeyWithoutThePermissionIsAPermissionDeniedExceptionAsync()
        => await CallAssert.RejectsDeniedAsync("station-1-hls-streams-denied", static async client => await client.Station(1).HlsStreams.ListAsync(TestContext.Current.CancellationToken));

    [Fact]
    public async Task ABodyThatIsNullIsRejectedWithoutSendingAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationHlsStreamsApi area = recorded.Client.Station(1).HlsStreams;
        CancellationToken token = TestContext.Current.CancellationToken;

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await area.CreateAsync(NullArgument.Of<AzuraCastStationHlsStreamCreateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await area.UpdateAsync(7, NullArgument.Of<AzuraCastStationHlsStreamUpdateRequest>(), token));
    }
}
