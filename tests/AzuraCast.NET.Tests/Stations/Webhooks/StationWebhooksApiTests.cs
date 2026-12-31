using System;
using System.Net.Http;
using System.Net.Mime;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Stations.Webhooks;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Stations.Webhooks;

/// <summary>
/// The webhook area sends the requests of its operations and reads the recorded answers, each webhook as the type that it has.
/// </summary>
public sealed class StationWebhooksApiTests
{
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
        const string Path = "/api/station/2/webhook/9";
        const string Webhook = """{"station_id":2,"name":"Future","type":"future_service","is_enabled":true,"triggers":["song_changed"],"config":{"key":"value"},"metadata":null,"id":9}""";
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", Path, MediaTypeNames.Application.Json, Webhook);

        AzuraCastStationWebhook webhook = await recorded.Client.Station(2).Webhooks.GetAsync(9, TestContext.Current.CancellationToken);

        Assert.Equal(typeof(AzuraCastStationWebhook), webhook.GetType());
        Assert.Equal(9, webhook.Id);
        Assert.Equal("Future", webhook.Name);
        Assert.Null(webhook.Metadata);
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
}
