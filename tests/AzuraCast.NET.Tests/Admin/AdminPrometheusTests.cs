using System;
using System.Net.Http;
using System.Threading.Tasks;

using Xunit;

namespace AzuraCast.NET.Tests.Admin;

/// <summary>
/// The Prometheus operation on <see cref="AzuraCast.Api.Admin.IAzuraCastAdminApi"/>.
/// </summary>
public sealed class AdminPrometheusTests
{
    [Fact]
    public async Task GetPrometheusMetricsReturnsTheTextAndSendsTheKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("prometheus");

        string metrics = await recorded.Client.Admin.GetPrometheusMetricsAsync(TestContext.Current.CancellationToken);

        CallAssert.AssertSentKey(CallAssert.Sent(recorded, HttpMethod.Get, "/api/prometheus"));
        Assert.StartsWith("# HELP azuracast_active_stations", metrics, StringComparison.Ordinal);
    }
}
