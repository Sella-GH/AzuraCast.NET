using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Stations.Reports;

using Microsoft.Extensions.DependencyInjection;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// <see cref="HttpClient.MaxResponseContentBufferSize"/> of the client bounds the answers that the library reads, and no download.
/// </summary>
public sealed class HttpAnswerLimitTests
{
    private const string Text = "a,b\n1,2\n";

    [Fact]
    public async Task ATextAnswerAsLongAsTheLimitIsReadAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Text.Csv, Text);
        using HttpTestHost host = new(stubServer, configureBuilders: static builders => builders.Client.ConfigureHttpClient(static client => client.MaxResponseContentBufferSize = Text.Length));

        Assert.Equal(Text, await GetReportAsync(host));
    }

    [Fact]
    public async Task ATextAnswerOverTheLimitIsRefusedAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Text.Csv, Text);
        using HttpTestHost host = new(stubServer, configureBuilders: static builders => builders.Client.ConfigureHttpClient(static client => client.MaxResponseContentBufferSize = Text.Length - 1));

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await GetReportAsync(host));

        AssertPassedTheLimit(exception, "/api/station/1/reports/soundexchange");
    }

    private static async Task<string> GetReportAsync(HttpTestHost host)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, string> request = new(StationsReportsOperations.GetStationSoundExchangeReport);
        request.With("station_id", 1);

        return await host.Sender.SendTextAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken);
    }

    private static void AssertPassedTheLimit(AzuraCastTransportException exception, string path)
    {
        Assert.Equal($"GET {path} got an answer that passes a limit of the HTTP client, such as MaxResponseContentBufferSize.", exception.Message);
        Assert.Equal(HttpRequestError.ConfigurationLimitExceeded, Assert.IsType<HttpRequestException>(exception.InnerException).HttpRequestError);
    }
}
