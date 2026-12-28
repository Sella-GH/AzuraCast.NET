using System;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.Api.PublicApi;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.PublicApi;

/// <summary>
/// The operations of <see cref="IAzuraCastPublicApi"/> itself.
/// </summary>
public sealed class PublicApiTests
{
    [Fact]
    public async Task GetStatusReadsTheStatusWithoutAKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("status");

        AzuraCastSystemStatus status = await recorded.Client.PublicApi.GetStatusAsync(TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Get, "/api/status");
        Assert.False(CallAssert.SentKey(sent));
        Assert.True(status.Online);
        Assert.True(status.Timestamp > DateTimeOffset.UnixEpoch);
    }

    [Fact]
    public async Task GetTimeReadsTheTimeWithoutAKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("time");

        AzuraCastTime time = await recorded.Client.PublicApi.GetTimeAsync(TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Get, "/api/time");
        Assert.False(CallAssert.SentKey(sent));
        Assert.True(time.Timestamp > DateTimeOffset.UnixEpoch);
        Assert.Equal(time.Timestamp.ToUnixTimeSeconds(), DateTimeOffset.Parse(time.UtcJson, CultureInfo.InvariantCulture).ToUnixTimeSeconds());
    }

    [Fact]
    public async Task GetOpenApiSpecReturnsTheYamlAsTextWithoutAKeyAsync()
    {
        const string Yaml = "openapi: 3.0.0\ninfo:\n  title: AzuraCast\n";
        using RecordedAzuraCastClient recorded = RecordedKit.Create([], RecordedFixture.Create("GET", "/api/openapi.yml", 200, "text/x-yaml;charset=utf-8", Yaml));

        string document = await recorded.Client.PublicApi.GetOpenApiSpecAsync(TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Get, "/api/openapi.yml");
        Assert.False(CallAssert.SentKey(sent));
        Assert.Equal(Yaml, document);
    }
}
