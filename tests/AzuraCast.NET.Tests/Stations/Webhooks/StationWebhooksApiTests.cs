using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Mime;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Stations.Webhooks;
using AzuraCast.NET.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Stations.Webhooks;

/// <summary>
/// The webhook area sends the requests of its operations and reads the recorded answers, each webhook as the type that it has.
/// </summary>
public sealed class StationWebhooksApiTests
{
    [Fact]
    public async Task ListReadsEachWebhookAsItsTypeAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-webhooks");

        IReadOnlyList<AzuraCastStationWebhook> webhooks = await recorded.Client.Station(1).Webhooks.ListAsync(cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/webhooks");
        AzuraCastStationWebhookGeneric webhook = Assert.IsType<AzuraCastStationWebhookGeneric>(Assert.Single(webhooks));
        Assert.Equal("probe receiver", webhook.Name);
        Assert.True(webhook.IsEnabled);
        Assert.Contains(AzuraCastWebhookTrigger.StationOffline, webhook.Triggers);
        AssertLastMessageSent(webhook);
    }

    [Fact]
    public async Task GetReadsOneWebhookAsItsTypeAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-webhook-1");

        AzuraCastStationWebhook webhook = await recorded.Client.Station(1).Webhooks.GetAsync(1, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/webhook/1");
        AzuraCastStationWebhookGeneric generic = Assert.IsType<AzuraCastStationWebhookGeneric>(webhook);
        Assert.Equal(1, generic.Id);
        Assert.Equal("http://azuracast.example:9000/hook", generic.Config?.WebhookUrl);
        Assert.Equal("5", generic.Config?.Timeout?.GetString());
        AssertLastMessageSent(generic);
    }

    [Fact]
    public async Task ListAndGetSkipATriggerThatTheLibraryDoesNotKnowAsync()
    {
        const string Webhook = """{"name":"Typo","type":"generic","is_enabled":true,"triggers":["song_changed","song_change","listener_lost"],"config":[],"metadata":[],"id":9}""";
        using RecordedAzuraCastClient recorded = new
        (
            [
                RecordedFixture.Create("GET", "/api/station/1/webhooks", 200, MediaTypeNames.Application.Json, $"[{Webhook}]"),
                RecordedFixture.Create("GET", "/api/station/1/webhook/9", 200, MediaTypeNames.Application.Json, Webhook)
            ]
        );
        IAzuraCastStationWebhooksApi webhooks = recorded.Client.Station(1).Webhooks;

        AzuraCastStationWebhook listed = Assert.Single(await webhooks.ListAsync(cancellationToken: TestContext.Current.CancellationToken));
        AzuraCastStationWebhook read = await webhooks.GetAsync(9, TestContext.Current.CancellationToken);

        Assert.Equal([AzuraCastWebhookTrigger.SongChanged, AzuraCastWebhookTrigger.ListenerLost], listed.Triggers);
        Assert.Equal([AzuraCastWebhookTrigger.SongChanged, AzuraCastWebhookTrigger.ListenerLost], read.Triggers);
    }

    [Fact]
    public async Task GetReadsNullTriggersAsAnEmptyListAsync()
    {
        const string Body = """{"name":"Quiet","type":"generic","is_enabled":true,"triggers":null,"config":[],"metadata":[],"id":9}""";
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", "/api/station/1/webhook/9", MediaTypeNames.Application.Json, Body);

        AzuraCastStationWebhook webhook = await recorded.Client.Station(1).Webhooks.GetAsync(9, TestContext.Current.CancellationToken);

        Assert.Empty(webhook.Triggers);
    }

    [Fact]
    public async Task GetOfAnUnknownWebhookTypeReadsTheCommonPropertiesAsync()
    {
        RecordedFixture fixture = RecordedFixture.Create
        (
            "GET",
            "/api/station/2/webhook/9",
            200,
            MediaTypeNames.Application.Json,
            "{\"station_id\":2,\"name\":\"Future\",\"type\":\"future_service\",\"is_enabled\":true,\"triggers\":[\"song_changed\"],\"config\":{\"key\":\"value\"},\"metadata\":null,\"id\":9}"
        );
        using RecordedAzuraCastClient recorded = new([fixture]);

        AzuraCastStationWebhook webhook = await recorded.Client.Station(2).Webhooks.GetAsync(9, TestContext.Current.CancellationToken);

        Assert.IsType<AzuraCastStationWebhook>(webhook);
        Assert.Equal(9, webhook.Id);
        Assert.Equal("Future", webhook.Name);
    }

    [Fact]
    public async Task CreateSendsTheTypeOfTheWebhookAndReturnsTheCreatedOneAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-webhooks-create");
        AzuraCastStationWebhookGenericCreateRequest body = new()
        {
            Name = "rw88-webhook",
            IsEnabled = false,
            Triggers = [AzuraCastWebhookTrigger.SongChanged],
            Config = new AzuraCastStationWebhookConfigGenericRequest() { WebhookUrl = "https://hooks.example/hook", Timeout = JsonElement.Parse("5") }
        };

        AzuraCastStationWebhook created = await recorded.Client.Station(1).Webhooks.CreateAsync(body, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/webhooks");
        Assert.Contains("\"type\":\"generic\"", sent.Body, StringComparison.Ordinal);
        Assert.Contains("\"webhook_url\":\"https://hooks.example/hook\"", sent.Body, StringComparison.Ordinal);
        Assert.IsType<AzuraCastStationWebhookGeneric>(created);
        Assert.Equal(2, created.Id);
    }

    [Fact]
    public async Task UpdateSendsTheTypeAndTheChangedPropertiesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-webhooks-update");
        AzuraCastStationWebhookGenericUpdateRequest body = new() { Name = "rw88-webhook edited", Triggers = [AzuraCastWebhookTrigger.SongChanged, AzuraCastWebhookTrigger.ListenerGained] };

        await recorded.Client.Station(1).Webhooks.UpdateAsync(2, body, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/webhook/2");
        Assert.Contains("\"type\":\"generic\"", sent.Body, StringComparison.Ordinal);
        Assert.Contains("\"name\":\"rw88-webhook edited\"", sent.Body, StringComparison.Ordinal);
        Assert.Contains("\"triggers\":[\"song_changed\",\"listener_gained\"]", sent.Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task DeleteDeletesTheWebhookAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-webhooks-delete");

        await recorded.Client.Station(1).Webhooks.DeleteAsync(3, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Delete, "/api/station/1/webhook/3");
    }

    [Fact]
    public async Task CloneReturnsTheCopyOfTheWebhookAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-webhooks-clone");

        AzuraCastStationWebhook copy = await recorded.Client.Station(1).Webhooks.CloneAsync(2, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/webhook/2/clone");
        Assert.Equal(3, copy.Id);
        Assert.Equal("rw88-webhook edited (Copy)", copy.Name);
        Assert.False(copy.IsEnabled);
    }

    [Fact]
    public async Task ToggleSwitchesTheWebhookAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-webhooks-toggle");

        await recorded.Client.Station(1).Webhooks.ToggleAsync(2, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/webhook/2/toggle");
    }

    [Fact]
    public async Task TestReturnsTheLocationOfTheLogAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-webhooks-test");

        AzuraCastTaskWithLog task = await recorded.Client.Station(1).Webhooks.TestAsync(2, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/webhook/2/test");
        Assert.Equal("/api/station/1/webhook/2/test-log/webhook_test_2_053e15ae.log", task.LogUrl);
    }

    [Fact]
    public async Task GetTestLogReadsTheLogOfTheDispatchFromTheSingularPathAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-webhooks-test-log");

        AzuraCastLogContents log = await recorded.Client.Station(1).Webhooks.GetTestLogAsync(2, "webhook_test_2_053e15ae.log", cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/webhook/2/test-log/webhook_test_2_053e15ae.log");
        Assert.Contains("Dispatching test web hook", log.Contents, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AMissingRecordIsANotFoundExceptionAsync()
    {
        CancellationToken token = TestContext.Current.CancellationToken;

        await CallAssert.RejectsMissingAsync("station-1-webhook-not-found", async client => await client.Station(1).Webhooks.GetAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-webhook-99999-put-not-found", async client => await client.Station(1).Webhooks.UpdateAsync(99999, new AzuraCastStationWebhookGenericUpdateRequest(), token));
        await CallAssert.RejectsMissingAsync("station-1-webhook-99999-delete-not-found", async client => await client.Station(1).Webhooks.DeleteAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-webhook-99999-clone-post-not-found", async client => await client.Station(1).Webhooks.CloneAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-webhook-99999-toggle-put-not-found", async client => await client.Station(1).Webhooks.ToggleAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-webhook-99999-test-put-not-found", async client => await client.Station(1).Webhooks.TestAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-webhook-99999-test-log-missing-log-get-not-found", async client => await client.Station(1).Webhooks.GetTestLogAsync(99999, "missing.log", cancellationToken: token));
    }

    [Fact]
    public async Task AKeyWithoutThePermissionIsAPermissionDeniedExceptionAsync()
        => await CallAssert.RejectsDeniedAsync("station-1-webhooks-denied", static async client => await client.Station(1).Webhooks.ListAsync(cancellationToken: TestContext.Current.CancellationToken));

    [Fact]
    public async Task ALogPathThatIsNullEmptyOrADotSegmentIsRejectedWithoutSendingAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationWebhooksApi webhooks = recorded.Client.Station(1).Webhooks;
        CancellationToken token = TestContext.Current.CancellationToken;

        await CallAssert.RejectsPathValueAsync(recorded, "logPath", async logPath => await webhooks.GetTestLogAsync(2, logPath, cancellationToken: token));
    }

    [Fact]
    public async Task ABodyThatIsNullIsRejectedWithoutSendingAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationWebhooksApi webhooks = recorded.Client.Station(1).Webhooks;
        CancellationToken token = TestContext.Current.CancellationToken;

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await webhooks.CreateAsync(NullArgument.Of<AzuraCastStationWebhookCreateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await webhooks.UpdateAsync(7, NullArgument.Of<AzuraCastStationWebhookUpdateRequest>(), token));
    }

    private static void AssertLastMessageSent(AzuraCastStationWebhook webhook)
    {
        Assert.NotNull(webhook.Metadata);
        Assert.True(webhook.Metadata.TryGetValue("last_message_sent", out JsonElement sent));
        Assert.True(sent.GetInt64() is > 0);
    }
}
