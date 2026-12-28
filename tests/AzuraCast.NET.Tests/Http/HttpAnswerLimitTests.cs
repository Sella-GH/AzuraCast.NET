using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.PublicApi;
using AzuraCast.Api.Stations.Reports;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// <see cref="HttpClient.MaxResponseContentBufferSize"/> of the client bounds the answers that the library reads, and no download.
/// </summary>
public sealed class HttpAnswerLimitTests
{
    private const string Text = "a,b\n1,2\n";

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public async Task AJsonAnswerAsLongAsTheLimitIsReadAsync(bool hasLength, bool isTraced)
    {
        using FakeHttpHandler server = Serving(HttpStatusCode.OK, MediaTypeNames.Application.Json, HttpTestHost.StatusAnswer, hasLength);
        using HttpTestHost host = CreateHost(server, HttpTestHost.StatusAnswer.Length, isTraced);

        AzuraCastSystemStatus status = await host.GetStatusAsync();

        Assert.True(status.Online);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public async Task AJsonAnswerOverTheLimitIsRefusedAsync(bool hasLength, bool isTraced)
    {
        using FakeHttpHandler server = Serving(HttpStatusCode.OK, MediaTypeNames.Application.Json, HttpTestHost.StatusAnswer, hasLength);
        using HttpTestHost host = CreateHost(server, HttpTestHost.StatusAnswer.Length - 1, isTraced);

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(host.GetStatusAsync);

        AssertPassedTheLimit(exception, "/api/status");
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public async Task ATextAnswerAsLongAsTheLimitIsReadAsync(bool hasLength, bool isTraced)
    {
        using FakeHttpHandler server = Serving(HttpStatusCode.OK, MediaTypeNames.Text.Csv, Text, hasLength);
        using HttpTestHost host = CreateHost(server, Text.Length, isTraced);

        Assert.Equal(Text, await GetReportAsync(host));
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public async Task ATextAnswerOverTheLimitIsRefusedAsync(bool hasLength, bool isTraced)
    {
        using FakeHttpHandler server = Serving(HttpStatusCode.OK, MediaTypeNames.Text.Csv, Text, hasLength);
        using HttpTestHost host = CreateHost(server, Text.Length - 1, isTraced);

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await GetReportAsync(host));

        AssertPassedTheLimit(exception, "/api/station/1/reports/soundexchange");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AnErrorAnswerOverTheLimitKeepsTheExceptionOfItsStatusAsync(bool isTraced)
    {
        using FakeHttpHandler server = Serving(HttpStatusCode.NotFound, MediaTypeNames.Application.Json, """{"code":404,"type":"NotFoundException","message":"Gone.","success":false}""", hasLength: false);
        using HttpTestHost host = CreateHost(server, limit: 8, isTraced);

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(host.GetStatusAsync);

        Assert.Equal("GET /api/status answered 404.", exception.Message);
    }

    [Fact]
    public async Task ADownloadHasNoLimitAsync()
    {
        using FakeHttpHandler server = Serving(HttpStatusCode.OK, MediaTypeNames.Application.Octet, Text, hasLength: true);
        using HttpTestHost host = CreateHost(server, limit: 1, isTraced: true);

        await using AzuraCastDownload download = await host.DownloadAsync();
        using StreamReader reader = new(download.Stream, Encoding.UTF8);

        Assert.Equal(Text, await reader.ReadToEndAsync(TestContext.Current.CancellationToken));
    }

    private static FakeHttpHandler Serving(HttpStatusCode status, string contentType, string body, bool hasLength)
        => FakeHttpHandler.Answering(_ =>
        {
            HttpContent content = (hasLength)
                ? new StringContent(body)
                : new StreamContent(new FakeHttpForwardOnlyStream(new MemoryStream(Encoding.UTF8.GetBytes(body))));

            content.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
            return new HttpResponseMessage(status) { Content = content };
        });

    private static HttpTestHost CreateHost(HttpMessageHandler server, long limit, bool isTraced)
        => new
        (
            server,
            configureBuilders: builders =>
            {
                builders.Client.ConfigureHttpClient(client => client.MaxResponseContentBufferSize = limit);
                builders.Transfer.ConfigureHttpClient(client => client.MaxResponseContentBufferSize = limit);
            },
            logSensitiveData: isTraced,
            minimumLevel: (isTraced) ? LogLevel.Trace : LogLevel.Information
        );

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
