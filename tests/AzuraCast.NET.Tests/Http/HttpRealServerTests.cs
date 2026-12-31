using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.PublicApi.Stations;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The primary handler of the library against a real server on the loopback address: redirects, decompression and connection reuse.
/// </summary>
public sealed class HttpRealServerTests
{
    private const string Key = "FAKE-KEY-REAL-0001";

    [Fact]
    public async Task ARedirectIsNotFollowedAndTheKeyNeverReachesTheOtherHostAsync()
    {
        using HttpLocalServer target = new(static _ => HttpLocalResponse.Json(RootTestKit.Directories));
        using HttpLocalServer origin = new(request => HttpLocalResponse.Redirect(new Uri(target.CreateAddress("localhost"), request.Uri.PathAndQuery)));
        using HttpTestHost host = new();
        AzuraCastConnection connection = new(origin.CreateAddress("127.0.0.1"), Key, allowInsecureHttp: true);

        AzuraCastApiException exception = await Assert.ThrowsAsync<AzuraCastApiException>(async () => await host.SendDirectoriesAsync(connection, 1));

        Assert.Equal(HttpStatusCode.Found, exception.StatusCode);
        Assert.Equal(Key, Assert.Single(origin.Seen).Header(RecordedAzuraCastClient.KeyHeader));
        Assert.Empty(target.Seen);
        Assert.Equal(0, target.Connections);
    }

    [Fact]
    public async Task AGzipAnswerIsDecompressedAsync()
    {
        HttpLocalResponse answer = await HttpLocalResponse.GzipAsync(RootTestKit.Directories, TestContext.Current.CancellationToken);
        using HttpLocalServer server = new(_ => answer);
        using HttpTestHost host = new();
        AzuraCastConnection connection = new(server.CreateAddress("127.0.0.1"), Key, allowInsecureHttp: true);

        await host.SendDirectoriesAsync(connection, 1);

        HttpSeenRequest request = Assert.Single(server.Seen);
        Assert.Contains("gzip", request.Header("Accept-Encoding") ?? string.Empty, StringComparison.Ordinal);
        Assert.Null(request.Header("Content-Encoding"));
    }

    [Fact]
    public async Task AnAnswerWhoseCompressionIsDamagedIsAFormatFailureAsync()
    {
        using HttpLocalServer server = new(static _ => CreateDamaged("br", 200));
        using HttpTestHost host = new();
        AzuraCastConnection connection = new(server.CreateAddress("127.0.0.1"), Key, allowInsecureHttp: true);

        AzuraCastResponseFormatException exception = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await host.SendDirectoriesAsync(connection, 1));

        Assert.EndsWith("answered 200 with a body that cannot be decompressed or decoded.", exception.Message, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, exception.StatusCode);
        Assert.NotNull(exception.InnerException);
    }

    [Fact]
    public async Task AnErrorAnswerWhoseCompressionIsDamagedKeepsTheExceptionOfItsStatusAsync()
    {
        using HttpLocalServer server = new(static _ => CreateDamaged("gzip", 404));
        using HttpTestHost host = new();
        AzuraCastConnection connection = new(server.CreateAddress("127.0.0.1"), Key, allowInsecureHttp: true);

        await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await host.SendDirectoriesAsync(connection, 1));
    }

    [Fact]
    public async Task ManyDifferentUrlsShareOneConnectionAndFewLoggerCategoriesAsync()
    {
        using HttpLocalServer server = new(static _ => HttpLocalResponse.Json("[]"));
        using HttpTestHost host = new();
        AzuraCastConnection connection = new(server.CreateAddress("127.0.0.1"), apiKey: null, allowInsecureHttp: true);

        List<IReadOnlyList<AzuraCastStationScheduleEntry>> answers = await GetSchedulesAsync(host, connection, 30);

        Assert.All(answers, Assert.Empty);
        Assert.Equal(30, server.Seen.Count);
        Assert.Equal(1, server.Connections);
        string[] categories = [.. host.Logs.GetSnapshot().Select(static record => record.Category ?? string.Empty).Distinct(StringComparer.Ordinal)];
        Assert.NotEmpty(categories);
        Assert.InRange(categories.Length, 1, 6);
        Assert.All(categories, static category => Assert.DoesNotContain("station", category, StringComparison.OrdinalIgnoreCase));
    }

    private static async Task<List<IReadOnlyList<AzuraCastStationScheduleEntry>>> GetSchedulesAsync(HttpTestHost host, AzuraCastConnection connection, int count)
    {
        List<IReadOnlyList<AzuraCastStationScheduleEntry>> answers = [];
        for (int index = 0; index < count; index++)
        {
            AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationScheduleEntry>> request = new(PublicApiStationsOperations.GetSchedule);
            request.With("station_id", index + 1).With("now", new DateTimeOffset(2026, 12, 11, 10, index, 0, TimeSpan.Zero));
            answers.Add(await host.Sender.SendAsync(connection, request, TestContext.Current.CancellationToken));
        }

        return answers;
    }

    private static HttpLocalResponse CreateDamaged(string encoding, int status)
    {
        Dictionary<string, string> headers = [with(StringComparer.Ordinal)];
        headers["Content-Encoding"] = encoding;
        return new HttpLocalResponse() { Status = status, Headers = headers, Body = Encoding.ASCII.GetBytes("This text is not compressed.") };
    }
}
