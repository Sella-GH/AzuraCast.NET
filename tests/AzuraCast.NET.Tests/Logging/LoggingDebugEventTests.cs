using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Logging;

/// <summary>
/// The Debug events of a request, and that nothing at Debug or above carries a key, a host, a query, a header or a body.
/// </summary>
public sealed class LoggingDebugEventTests
{
    [Fact]
    public async Task ARequestIsLoggedWithItsOperationMethodPathAndClientAsync()
    {
        using FakeHttpHandler stubServer = LoggingTestKit.AnsweringList();
        using HttpTestHost host = new(stubServer, minimumLevel: LogLevel.Debug);

        await LoggingTestKit.ListFilesAsync(host);

        FakeLogRecord starting = Assert.Single(LoggingTestKit.WithId(host.Logs, 2000));
        Assert.Equal("RequestStarting", starting.Id.Name);
        Assert.Equal(LogLevel.Debug, starting.Level);
        Assert.Equal("AzuraCast.Api.Http.AzuraCastHttpSender", starting.Category);
        Assert.Equal($"getStationFileList sends GET {LoggingTestKit.TraceDirectoryPath} on the client {HttpTestHost.ClientName}", starting.Message);
    }

    [Fact]
    public async Task AnAnswerIsLoggedWithItsStatusAndDurationAsync()
    {
        using FakeHttpHandler stubServer = LoggingTestKit.AnsweringList();
        using HttpTestHost host = new(stubServer, minimumLevel: LogLevel.Debug);

        await LoggingTestKit.ListFilesAsync(host);

        FakeLogRecord received = Assert.Single(LoggingTestKit.WithId(host.Logs, 2001));
        Assert.Equal("ResponseReceived", received.Id.Name);
        Assert.Equal(LogLevel.Debug, received.Level);
        Assert.StartsWith($"GET {LoggingTestKit.TraceDirectoryPath} answered 200 after ", received.Message, StringComparison.Ordinal);
        Assert.True(TimeSpan.TryParse(LoggingTestKit.State(received, "Duration"), CultureInfo.InvariantCulture, out _));
    }

    [Fact]
    public async Task ADownloadIsLoggedOnTheTransferClientAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, RecordedKit.AudioType, LoggingTestKit.AudioText);
        using HttpTestHost host = new(stubServer, minimumLevel: LogLevel.Debug);

        await using AzuraCastDownload download = await host.DownloadAsync();
        Assert.NotNull(download.Stream);

        FakeLogRecord starting = Assert.Single(LoggingTestKit.WithId(host.Logs, 2000));
        Assert.Equal("getStationFileDownload", LoggingTestKit.State(starting, "OperationId"));
        Assert.EndsWith(":transfer", LoggingTestKit.State(starting, "ClientName"), StringComparison.Ordinal);
        Assert.Single(LoggingTestKit.WithId(host.Logs, 2001));
    }

    [Fact]
    public async Task TheEventStreamIsNotLoggedAsARequestAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Text.EventStream, "data: first\n\n");
        using HttpTestHost host = new(stubServer, minimumLevel: LogLevel.Debug);

        await using AzuraCastDownload stream = await LoggingTestKit.OpenEventStreamAsync(host);
        Assert.NotNull(stream.Stream);

        Assert.Empty(LoggingTestKit.WithId(host.Logs, 2000));
    }

    [Fact]
    public async Task NoRecordAtDebugOrAboveCarriesAKeyAHostAQueryAHeaderOrABodyAsync()
    {
        int call = 0;
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => Interlocked.Increment(ref call) switch
        {
            1 => FakeHttpHandler.Json("[]"),
            2 => FakeHttpHandler.Respond(HttpStatusCode.NotFound, MediaTypeNames.Application.Json, RecordedKit.NotFoundBody),
            3 => FakeHttpHandler.Respond(HttpStatusCode.OK, MediaTypeNames.Text.Html, $"<html>{LoggingTestKit.BodyText} {HttpTestHost.Key}</html>"),
            _ => FakeHttpHandler.Json($$"""{"x":"{{LoggingTestKit.BodyText}}"}""")
        });
        using HttpTestHost host = new(stubServer, logSensitiveData: true, minimumLevel: LogLevel.Trace);

        await LoggingTestKit.ListFilesAsync(host);
        await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await LoggingTestKit.ListFilesAsync(host));
        await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await LoggingTestKit.ListFilesAsync(host));
        await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await LoggingTestKit.ListFilesAsync(host));

        Assert.Equal(4, LoggingTestKit.WithId(host.Logs, 2000).Count);
        Assert.Equal(4, LoggingTestKit.WithId(host.Logs, 2001).Count);
        Assert.Single(LoggingTestKit.WithId(host.Logs, 1000));
        Assert.Single(LoggingTestKit.WithId(host.Logs, 1001));
        Assert.Single(LoggingTestKit.WithId(host.Logs, 1002));
        int checkedRecords = LoggingTestKit.AssertNoRecordCarriesSensitiveData(host.Logs);

        Assert.True(checkedRecords is >= 11);
    }

    [Fact]
    public async Task NoRecordOfAnInstanceClientCarriesAKeyAHostOrAHeaderWhileTheSwitchIsOnAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        Dictionary<string, string?> values = new(StringComparer.Ordinal)
        {
            ["AzuraCast:BaseAddress"] = RootTestKit.Address,
            ["AzuraCast:ApiKey"] = RootTestKit.Key,
            ["AzuraCast:LogSensitiveData"] = "true"
        };
        IConfigurationRoot configuration = RootTestKit.CreateConfiguration(values);
        ServiceCollection services = RootTestKit.CreateServices(LogLevel.Trace);
        services.AddAzuraCast("main", configuration.GetSection("AzuraCast"), RootTestKit.Server(stubServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create("main");
        FakeLogCollector logs = provider.GetFakeLogCollector();

        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        configuration["AzuraCast:BodyTimeout"] = "00:00:20";
        configuration.Reload();
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);

        Assert.Equal(3, LoggingTestKit.WithId(logs, 2100).Count);
        Assert.Single(LoggingTestKit.WithId(logs, 2101));
        Assert.Single(LoggingTestKit.WithId(logs, 1006));
        Assert.Equal(3, LoggingTestKit.WithId(logs, 3000).Count);
        Assert.Contains(RootTestKit.Key, LoggingTestKit.State(LoggingTestKit.WithId(logs, 3000)[0], "Headers"), StringComparison.Ordinal);
        Assert.True(LoggingTestKit.AssertNoRecordCarriesSensitiveData(logs, key: RootTestKit.Key, host: RootTestKit.Host) is >= 10);
    }

    [Fact]
    public async Task NoRecordOfTheEventStreamCarriesAKeyAHostOrAHeaderWhileTheSwitchIsOnAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Text.EventStream, "data: first\n\n");
        using HttpTestHost host = new(stubServer, logSensitiveData: true, minimumLevel: LogLevel.Trace);

        await using AzuraCastDownload stream = await LoggingTestKit.OpenEventStreamAsync(host, $"?token={LoggingTestKit.QueryValue}");
        Assert.NotNull(stream.Stream);

        Assert.Contains(LoggingTestKit.Host, LoggingTestKit.State(Assert.Single(LoggingTestKit.WithId(host.Logs, 3000)), "Url"), StringComparison.Ordinal);
        Assert.True(LoggingTestKit.AssertNoRecordCarriesSensitiveData(host.Logs) is >= 1);
    }

    [Fact]
    public async Task AtInformationTheOutputIsOnlyTheWarningsAsync()
    {
        int call = 0;
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => Interlocked.Increment(ref call) switch
        {
            1 => FakeHttpHandler.Json("[]"),
            2 => FakeHttpHandler.Respond(HttpStatusCode.NotFound, MediaTypeNames.Application.Json, RecordedKit.NotFoundBody),
            _ => FakeHttpHandler.Respond(HttpStatusCode.OK, MediaTypeNames.Text.Html, "<html></html>")
        });
        using HttpTestHost host = new(stubServer, logSensitiveData: true, minimumLevel: LogLevel.Information);

        await LoggingTestKit.ListFilesAsync(host);
        Assert.Empty(LoggingTestKit.OfLibrary(host.Logs));
        await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await LoggingTestKit.ListFilesAsync(host));
        Assert.Empty(LoggingTestKit.OfLibrary(host.Logs));
        await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await LoggingTestKit.ListFilesAsync(host));

        FakeLogRecord record = Assert.Single(LoggingTestKit.OfLibrary(host.Logs));
        Assert.Equal(1001, record.Id.Id);
        Assert.Equal(LogLevel.Warning, record.Level);
    }
}
