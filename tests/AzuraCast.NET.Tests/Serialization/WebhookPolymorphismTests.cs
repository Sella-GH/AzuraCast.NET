using System;
using System.Text.Json;

using AzuraCast.Api.Serialization;
using AzuraCast.Api.Stations.Webhooks;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

public sealed class WebhookPolymorphismTests
{
    private const string Discord = """{"id":4,"name":"Announce","type":"discord","is_enabled":true,"triggers":["song_changed","listener_gained"],"config":{"webhook_url":"https://example.invalid/hook","rate_limit":10,"include_timestamp":true},"metadata":[]}""";

    [Fact]
    public void TheTypeSelectsTheDerivedRecordAndItsTypedConfig()
    {
        AzuraCastStationWebhook? webhook = JsonSerializer.Deserialize(Discord, AzuraCastJsonContext.Default.AzuraCastStationWebhook);

        AzuraCastStationWebhookDiscord discord = Assert.IsType<AzuraCastStationWebhookDiscord>(webhook);
        Assert.Equal(4, discord.Id);
        Assert.Equal("Announce", discord.Name);
        Assert.Equal([AzuraCastWebhookTrigger.SongChanged, AzuraCastWebhookTrigger.ListenerGained], discord.Triggers);
        Assert.Equal("https://example.invalid/hook", discord.Config?.WebhookUrl);
        Assert.Equal(10, discord.Config?.RateLimit?.GetInt64());
        Assert.True(discord.Config?.IncludeTimestamp);
    }

    [Theory]
    [InlineData("""{"id":4,"type":"matomo_analytics","config":{"site_id":"3","rate_limit":"60"}}""", JsonValueKind.String)]
    [InlineData("""{"id":4,"type":"matomo_analytics","config":{"site_id":3,"rate_limit":60}}""", JsonValueKind.Number)]
    public void ANumberThatWasSavedAsTextIsReadAsItIs(string json, JsonValueKind kind)
    {
        AzuraCastStationWebhook? webhook = JsonSerializer.Deserialize(json, AzuraCastJsonContext.Default.AzuraCastStationWebhook);

        AzuraCastStationWebhookMatomoAnalytics matomo = Assert.IsType<AzuraCastStationWebhookMatomoAnalytics>(webhook);
        Assert.Equal("3", matomo.Config?.SiteId?.ToString());
        Assert.Equal("60", matomo.Config?.RateLimit?.ToString());
        Assert.Equal(kind, matomo.Config?.SiteId?.ValueKind);
    }

    [Theory]
    [InlineData("""{"id":4,"type":"discord","config":[]}""")]
    [InlineData("""{"id":4,"type":"discord","config":null}""")]
    [InlineData("""{"id":4,"type":"discord"}""")]
    public void AnEmptyConfigIsNoConfigInADerivedWebhook(string json)
    {
        AzuraCastStationWebhook? webhook = JsonSerializer.Deserialize(json, AzuraCastJsonContext.Default.AzuraCastStationWebhook);

        AzuraCastStationWebhookDiscord discord = Assert.IsType<AzuraCastStationWebhookDiscord>(webhook);
        Assert.Null(discord.Config);
    }

    [Fact]
    public void ATextAndASwitchThatWereSavedInAnotherFormAreRead()
    {
        AzuraCastStationWebhookTelegram telegram = Assert.IsType<AzuraCastStationWebhookTelegram>(JsonSerializer.Deserialize("""{"id":4,"type":"telegram","config":{"chat_id":-100123}}""", AzuraCastJsonContext.Default.AzuraCastStationWebhook));
        AzuraCastStationWebhookRadioReg radioReg = Assert.IsType<AzuraCastStationWebhookRadioReg>(JsonSerializer.Deserialize("""{"id":5,"type":"radioreg","config":{"send_cover_art":"1"}}""", AzuraCastJsonContext.Default.AzuraCastStationWebhook));

        Assert.Equal("-100123", telegram.Config?.ChatId);
        Assert.True(radioReg.Config?.SendCoverArt);
    }

    [Fact]
    public void AWebhookWithoutAConfigOverrideIsAnEmptyDerivedRecord()
    {
        AzuraCastStationWebhook? webhook = JsonSerializer.Deserialize("""{"id":9,"type":"twitter","config":[]}""", AzuraCastJsonContext.Default.AzuraCastStationWebhook);

        Assert.IsType<AzuraCastStationWebhookTwitter>(webhook);
        Assert.Equal(9, webhook.Id);
    }

    [Fact]
    public void ATypeThatIsNotKnownIsReadAsTheBaseRecord()
    {
        AzuraCastStationWebhook? webhook = JsonSerializer.Deserialize("""{"id":5,"type":"carrier_pigeon","config":{"loft":"north"}}""", AzuraCastJsonContext.Default.AzuraCastStationWebhook);

        Assert.NotNull(webhook);
        Assert.Equal(typeof(AzuraCastStationWebhook), webhook.GetType());
        Assert.Equal("north", webhook.Config?.GetProperty("loft").GetString());
    }

    [Fact]
    public void TheConfigOfTheBaseStaysNullWhenTheDerivedRecordHasOne()
    {
        AzuraCastStationWebhook? webhook = JsonSerializer.Deserialize("""{"id":1,"type":"discord","config":{"webhook_url":"https://example.invalid/hook"}}""", AzuraCastJsonContext.Default.AzuraCastStationWebhook);

        AzuraCastStationWebhookDiscord discord = Assert.IsType<AzuraCastStationWebhookDiscord>(webhook);
        Assert.NotNull(discord.Config);
        Assert.Null(webhook.Config);
    }

    [Fact]
    public void ADerivedRecordIsWrittenWithItsConfigAndNoTypeOfItsOwn()
    {
        AzuraCastStationWebhook webhook = new AzuraCastStationWebhookDiscord() { Id = 4, Config = new() { WebhookUrl = "https://example.invalid/hook" } };

        string json = JsonSerializer.Serialize(webhook, AzuraCastJsonContext.Default.AzuraCastStationWebhook);

        Assert.StartsWith("""{"type":"discord","config":{"webhook_url":"https://example.invalid/hook",""", json, StringComparison.Ordinal);
        Assert.Contains("\"id\":4", json, StringComparison.Ordinal);
    }

    [Fact]
    public void ADerivedRequestWritesTheTypeAndOnlyTheSetProperties()
    {
        AzuraCastStationWebhookCreateRequest request = new AzuraCastStationWebhookDiscordCreateRequest()
        {
            Name = "Announce",
            Config = new() { WebhookUrl = "https://example.invalid/hook", RateLimit = JsonElement.Parse("10") }
        };

        string json = JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastStationWebhookCreateRequest);

        Assert.Equal("""{"type":"discord","config":{"webhook_url":"https://example.invalid/hook","rate_limit":10},"name":"Announce"}""", json);
    }

    [Fact]
    public void ADerivedRequestWithoutAConfigLeavesTheConfigOut()
    {
        AzuraCastStationWebhookCreateRequest request = new AzuraCastStationWebhookTwitterCreateRequest() { Name = "Tweets" };

        string json = JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastStationWebhookCreateRequest);

        Assert.Equal("""{"type":"twitter","name":"Tweets"}""", json);
    }

    [Fact]
    public void AConfigSetToNullIsWrittenAsNull()
    {
        AzuraCastStationWebhookUpdateRequest request = new AzuraCastStationWebhookDiscordUpdateRequest() { Config = null };

        string json = JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastStationWebhookUpdateRequest);

        Assert.Equal("""{"type":"discord","config":null}""", json);
    }
}
