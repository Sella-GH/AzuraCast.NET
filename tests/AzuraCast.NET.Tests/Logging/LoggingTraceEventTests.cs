using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Stations.Media;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Logging;

/// <summary>
/// The Trace events 3000, 3001 and 3002: what they carry with the switch off, what they carry with it on, and when the trace handler touches nothing.
/// </summary>
public sealed class LoggingTraceEventTests
{
    private const string Echo = $"https://{LoggingTestKit.Host}/api/x?currentDirectory={LoggingTestKit.QueryValue}";

    [Fact]
    public async Task ARequestShowsTheMaskedPathTheMaskedKeyAndTheBodyAsTypeAndLengthWhileTheSwitchIsOffAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json("""{"id":1}"""));
        using HttpTestHost host = new(stubServer, minimumLevel: LogLevel.Trace);

        await LoggingTestKit.CreatePlaylistAsync(host);

        FakeLogRecord sending = Assert.Single(LoggingTestKit.WithId(host.Logs, 3000));
        Assert.Equal("RequestSending", sending.Id.Name);
        Assert.Equal(LogLevel.Trace, sending.Level);
        Assert.Equal("AzuraCast.Api.Http.AzuraCastTraceHandler", sending.Category);
        Assert.Equal("/api/station/1/playlists", LoggingTestKit.State(sending, "Url"));
        Assert.Contains("X-API-Key: ***", LoggingTestKit.State(sending, "Headers"), StringComparison.Ordinal);
        Assert.Equal("application/json; charset=utf-8, length unknown", LoggingTestKit.State(sending, "Body"));
        AssertNoRawData(sending);
    }

    [Fact]
    public async Task AQueryValueIsMaskedInTheUrlOfARequestWhileTheSwitchIsOffAsync()
    {
        using FakeHttpHandler stubServer = LoggingTestKit.AnsweringList();
        using HttpTestHost host = new(stubServer, minimumLevel: LogLevel.Trace);

        await LoggingTestKit.ListFilesAsync(host);

        FakeLogRecord sending = Assert.Single(LoggingTestKit.WithId(host.Logs, 3000));
        Assert.Equal($"{LoggingTestKit.TraceDirectoryPath}?currentDirectory=***&flushCache=***", LoggingTestKit.State(sending, "Url"));
        Assert.Equal("no body", LoggingTestKit.State(sending, "Body"));
        Assert.Equal(HttpMethod.Get.ToString(), LoggingTestKit.State(sending, "Method"));
        AssertNoRawData(sending);
    }

    [Fact]
    public async Task TheAnswerHeadersAreMaskedAndTheBodyIsTypeAndLengthWhileTheSwitchIsOffAsync()
    {
        using FakeHttpHandler stubServer = new(static (_, _) => Task.FromResult(CreateEchoingAnswer()));
        using HttpTestHost host = new(stubServer, minimumLevel: LogLevel.Trace);

        await LoggingTestKit.ListFilesAsync(host);

        FakeLogRecord headers = Assert.Single(LoggingTestKit.WithId(host.Logs, 3001));
        Assert.Equal("ResponseHeadersReceived", headers.Id.Name);
        Assert.Equal(LogLevel.Trace, headers.Level);
        Assert.Equal("200", LoggingTestKit.State(headers, "StatusCode"));
        Assert.Equal("1.1", LoggingTestKit.State(headers, "Version"));
        Assert.Equal($"{LoggingTestKit.TraceDirectoryPath}?currentDirectory=***&flushCache=***", LoggingTestKit.State(headers, "Url"));
        string lines = LoggingTestKit.State(headers, "Headers");
        Assert.Contains("Set-Cookie: ***", lines, StringComparison.Ordinal);
        Assert.Contains("Content-Type: application/json", lines, StringComparison.Ordinal);
        AssertNoRawData(headers);
        FakeLogRecord body = Assert.Single(LoggingTestKit.WithId(host.Logs, 3002));
        Assert.Equal("ResponseBodyReceived", body.Id.Name);
        Assert.Equal(LogLevel.Trace, body.Level);
        Assert.Equal("application/json, 2 bytes", LoggingTestKit.State(body, "Body"));
        AssertNoRawData(body);
    }

    [Fact]
    public async Task ARequestCarriesEverythingRawWhileTheSwitchIsOnAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static request =>
        {
            string body = (request.Method == HttpMethod.Post) ? """{"id":1}""" : "[]";

            return FakeHttpHandler.Json(body);
        });
        using HttpTestHost host = new(stubServer, logSensitiveData: true, minimumLevel: LogLevel.Trace);

        await LoggingTestKit.CreatePlaylistAsync(host);
        await LoggingTestKit.ListFilesAsync(host);

        IReadOnlyList<FakeLogRecord> sending = LoggingTestKit.WithId(host.Logs, 3000);
        Assert.Equal(2, sending.Count);
        Assert.Equal($"https://{LoggingTestKit.Host}/api/station/1/playlists", LoggingTestKit.State(sending[0], "Url"));
        Assert.Contains($"X-API-Key: {HttpTestHost.Key}", LoggingTestKit.State(sending[0], "Headers"), StringComparison.Ordinal);
        Assert.Equal(RecordedKit.PlaylistBody, LoggingTestKit.State(sending[0], "Body"));
        Assert.Equal($"https://{LoggingTestKit.Host}{LoggingTestKit.TraceDirectoryPath}?currentDirectory={LoggingTestKit.QueryValue}&flushCache=true", LoggingTestKit.State(sending[1], "Url"));
    }

    [Fact]
    public async Task TheAnswerCarriesItsHeadersAndWholeBodyWhileTheSwitchIsOnAsync()
    {
        using FakeHttpHandler stubServer = new(static (_, _) => Task.FromResult(CreateEchoingAnswer(body: $"[{LoggingTestKit.BodyText}]")));
        using HttpTestHost host = new(stubServer, logSensitiveData: true, minimumLevel: LogLevel.Trace);

        await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await LoggingTestKit.ListFilesAsync(host));

        FakeLogRecord headers = Assert.Single(LoggingTestKit.WithId(host.Logs, 3001));
        string lines = LoggingTestKit.State(headers, "Headers");
        Assert.Contains($"Set-Cookie: {LoggingTestKit.Cookie}", lines, StringComparison.Ordinal);
        Assert.Contains($"X-Echo: {Echo}", lines, StringComparison.Ordinal);
        Assert.StartsWith($"https://{LoggingTestKit.Host}{LoggingTestKit.TraceDirectoryPath}?", LoggingTestKit.State(headers, "Url"), StringComparison.Ordinal);
        FakeLogRecord body = Assert.Single(LoggingTestKit.WithId(host.Logs, 3002));
        Assert.Equal($"[{LoggingTestKit.BodyText}]", LoggingTestKit.State(body, "Body"));
    }

    [Fact]
    public async Task TheBodyOfAnErrorAnswerIsLoggedAndStillMappedAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.NotFound, MediaTypeNames.Application.Json, RecordedKit.NotFoundBody);
        using HttpTestHost host = new(stubServer, logSensitiveData: true, minimumLevel: LogLevel.Trace);

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await LoggingTestKit.ListFilesAsync(host));

        Assert.Contains("Gone.", exception.Message, StringComparison.Ordinal);
        FakeLogRecord body = Assert.Single(LoggingTestKit.WithId(host.Logs, 3002));
        Assert.Contains("\"Gone.\"", LoggingTestKit.State(body, "Body"), StringComparison.Ordinal);
        Assert.Equal("404", LoggingTestKit.State(body, "StatusCode"));
    }

    [Fact]
    public async Task TheBodyIsNeitherBufferedNorReadWhileTheSwitchIsOffAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => HttpTestHost.CreateStalledAnswer());
        using HttpTestHost host = new(stubServer, bodyTimeout: TimeSpan.FromMilliseconds(200), minimumLevel: LogLevel.Trace);

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(host.GetStatusAsync);

        Assert.IsType<OperationCanceledException>(exception.InnerException, exactMatch: false);
        FakeLogRecord body = Assert.Single(LoggingTestKit.WithId(host.Logs, 3002));
        Assert.Equal("application/json, length unknown", LoggingTestKit.State(body, "Body"));
    }

    [Fact]
    public async Task AKeyThatAnAnswerOrAConsumerHandlerCopiesNeverShowsWhileTheSwitchIsOffAsync()
    {
        using FakeHttpHandler stubServer = new(static (_, _) => Task.FromResult(CreateKeyEchoingAnswer()));
        using HttpTestHost host = new(stubServer, configureBuilders: static builders => builders.Client.AddHttpMessageHandler(static () => new FakeLoggingKeyCopyingHandler()), minimumLevel: LogLevel.Trace);

        await LoggingTestKit.ListFilesAsync(host);

        FakeLogRecord sending = Assert.Single(LoggingTestKit.WithId(host.Logs, 3000));
        Assert.Contains("X-Copy: ***", LoggingTestKit.State(sending, "Headers"), StringComparison.Ordinal);
        AssertNoRawData(sending);
        FakeLogRecord received = Assert.Single(LoggingTestKit.WithId(host.Logs, 3001));
        Assert.Contains("X-Echo: key=***", LoggingTestKit.State(received, "Headers"), StringComparison.Ordinal);
        AssertNoRawData(received);
    }

    [Fact]
    public async Task AnUploadIsNeverReadByTheTraceHandlerAndStillSendsAllItsBytesAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json(RecordedKit.StatusBody));
        using HttpTestHost host = new(mockServer, logSensitiveData: true, minimumLevel: LogLevel.Trace);
        await using MemoryStream file = new(Encoding.ASCII.GetBytes(LoggingTestKit.UploadText));
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> request = new(StationsMediaOperations.PostUploadFile);
        request.With("station_id", 1).WithFile("file", file, "a.mp3", RecordedKit.AudioType);

        AzuraCastStatus status = await host.Sender.SendStatusAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken);

        Assert.True(status.Success);
        HttpSeenRequest seen = Assert.Single(mockServer.Seen);
        Assert.Contains(LoggingTestKit.UploadText, Encoding.Latin1.GetString(seen.Body), StringComparison.Ordinal);
        FakeLogRecord sending = Assert.Single(LoggingTestKit.WithId(host.Logs, 3000));
        string body = LoggingTestKit.State(sending, "Body");
        Assert.StartsWith("multipart/form-data; boundary=", body, StringComparison.Ordinal);
        Assert.EndsWith(" bytes", body, StringComparison.Ordinal);
        Assert.DoesNotContain(LoggingTestKit.UploadText, body, StringComparison.Ordinal);
        Assert.DoesNotContain(LoggingTestKit.UploadText, LoggingTestKit.State(sending, "Headers"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheTraceHandlerPassesARequestOnWithoutTouchingItWhileTraceIsOffAsync()
    {
        FakeLogCollector logs = new();
        using FakeLoggerProvider provider = new(logs);
        using ILoggerFactory loggerFactory = LoggerFactory.Create(builder => builder.SetMinimumLevel(LogLevel.Debug).AddProvider(provider));
        using FakeLoggingThrowingContent stubContent = new();
        using HttpRequestMessage request = new(HttpMethod.Post, new Uri($"https://{LoggingTestKit.Host}/api/x?a=1")) { Content = stubContent };
        using AzuraCastTraceHandler handler = new(loggerFactory, TimeProvider.System) { InnerHandler = new FakeLoggingNoContentHandler() };
        using HttpMessageInvoker invoker = new(handler);

        using HttpResponseMessage response = await invoker.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(logs.GetSnapshot());
    }

    private static HttpResponseMessage CreateEchoingAnswer(string body = "[]")
    {
        HttpResponseMessage response = FakeHttpHandler.Json(body);
        response.Headers.TryAddWithoutValidation("Set-Cookie", LoggingTestKit.Cookie);
        response.Headers.TryAddWithoutValidation("X-Echo", Echo);
        return response;
    }

    private static HttpResponseMessage CreateKeyEchoingAnswer()
    {
        HttpResponseMessage response = FakeHttpHandler.Json("[]");
        response.Headers.TryAddWithoutValidation("X-Echo", $"key={HttpTestHost.Key}");
        return response;
    }

    private static void AssertNoRawData(FakeLogRecord record)
    {
        string text = $"{record.Message}\n{record.GetStructuredStateValue("Headers")}";
        Assert.DoesNotContain(HttpTestHost.Key, text, StringComparison.Ordinal);
        Assert.DoesNotContain(LoggingTestKit.Host, text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(LoggingTestKit.QueryValue, text, StringComparison.Ordinal);
        Assert.DoesNotContain(LoggingTestKit.BodyText, text, StringComparison.Ordinal);
        Assert.DoesNotContain(LoggingTestKit.CookieValue, text, StringComparison.Ordinal);
    }
}
