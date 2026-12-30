using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Logging;

/// <summary>
/// The Debug events 2300 and 2301 and the Trace event 3300: the decision about the key for each attempt, each redirect hop, and the masked or raw target.
/// </summary>
public sealed class LoggingKeyAndRedirectEventTests
{
    private const string WithKey = "with the API key";
    private const string RequestSendsNone = "without the API key, because the request sends none";
    private const string FirstTarget = "/static/a.mp3?token=" + LoggingTestKit.QueryValue;
    private const string SecondTarget = "/last";
    private const string KeyTarget = "/media/" + HttpTestHost.Key + "/a.mp3";

    [Fact]
    public async Task ARequestThatSendsTheKeyLogsTheDecisionForEachAttemptAsync()
    {
        int calls = 0;
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => (Interlocked.Increment(ref calls) is > 1)
            ? FakeHttpHandler.Json("[]")
            : FakeHttpHandler.CreateUnavailable());

        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer);

        await LoggingTestKit.ListFilesAsync(host);

        IReadOnlyList<FakeLogRecord> decisions = LoggingTestKit.WithId(host.Logs, 2300);
        Assert.Equal(2, decisions.Count);
        Assert.All(decisions, static decision =>
        {
            Assert.Equal("ApiKeyDecision", decision.Id.Name);
            Assert.Equal(LogLevel.Debug, decision.Level);
            Assert.Equal("AzuraCast.Api.Http.AzuraCastApiKeyHandler", decision.Category);
            Assert.Equal($"GET {LoggingTestKit.TraceDirectoryPath} goes {WithKey}", decision.Message);
        });
        Assert.Empty(LoggingTestKit.WithId(host.Logs, 1003));
    }

    [Fact]
    public async Task TheEventStreamLogsThatTheRequestSendsNoKeyAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Text.EventStream, "data: first\n\n");
        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer);

        await using AzuraCastDownload stream = await LoggingTestKit.OpenEventStreamAsync(host);

        FakeLogRecord decision = Assert.Single(LoggingTestKit.WithId(host.Logs, 2300));
        Assert.Equal($"GET {FakeLiveFeedHandler.FeedPath} goes {RequestSendsNone}", decision.Message);
    }

    [Fact]
    public async Task EachFollowedRedirectLogsItsHopAndTheDecisionWithoutAKeyAsync()
    {
        using FakeHttpHandler stubServer = RedirectingTwice();
        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer);

        await using AzuraCastDownload download = await host.DownloadAsync();

        IReadOnlyList<FakeLogRecord> hops = LoggingTestKit.WithId(host.Logs, 2301);
        Assert.Equal(2, hops.Count);
        Assert.Equal("RedirectFollowed", hops[0].Id.Name);
        Assert.Equal("AzuraCast.Api.Http.AzuraCastRedirectFollower", hops[0].Category);
        Assert.Equal(LogLevel.Debug, hops[0].Level);
        Assert.Equal($"GET {HttpTestHost.DownloadPath} answered 302, so hop 1 of at most 5 follows it without the API key", hops[0].Message);
        Assert.Equal("GET /static/a.mp3 answered 302, so hop 2 of at most 5 follows it without the API key", hops[1].Message);
        IReadOnlyList<FakeLogRecord> decisions = LoggingTestKit.WithId(host.Logs, 2300);
        Assert.Equal(3, decisions.Count);
        Assert.EndsWith(WithKey, decisions[0].Message, StringComparison.Ordinal);
        Assert.EndsWith(RequestSendsNone, decisions[1].Message, StringComparison.Ordinal);
        Assert.EndsWith(RequestSendsNone, decisions[2].Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheTargetOfAHopIsTheMaskedPathAndQueryWhileTheSwitchIsOffAsync()
    {
        using FakeHttpHandler stubServer = RedirectingTwice();
        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer, minimumLevel: LogLevel.Trace);

        await using AzuraCastDownload download = await host.DownloadAsync();

        IReadOnlyList<FakeLogRecord> targets = LoggingTestKit.WithId(host.Logs, 3300);
        Assert.Equal(2, targets.Count);
        Assert.Equal("RedirectTarget", targets[0].Id.Name);
        Assert.Equal(LogLevel.Trace, targets[0].Level);
        Assert.Equal($"Hop 1 of GET {HttpTestHost.DownloadPath} goes to /static/a.mp3?token=***", targets[0].Message);
        Assert.Equal("Hop 2 of GET /static/a.mp3 goes to /last", targets[1].Message);
        Assert.DoesNotContain(LoggingTestKit.QueryValue, targets[0].Message, StringComparison.Ordinal);
        Assert.DoesNotContain(LoggingTestKit.Host, targets[0].Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task TheTargetOfAHopIsTheAbsoluteUrlWhileTheSwitchIsOnAsync()
    {
        using FakeHttpHandler stubServer = RedirectingTwice();
        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer, logSensitiveData: true, minimumLevel: LogLevel.Trace);

        await using AzuraCastDownload download = await host.DownloadAsync();

        IReadOnlyList<FakeLogRecord> targets = LoggingTestKit.WithId(host.Logs, 3300);
        Assert.Equal(2, targets.Count);
        Assert.Equal($"Hop 1 of GET {HttpTestHost.DownloadPath} goes to https://{LoggingTestKit.Host}{FirstTarget}", targets[0].Message);
        Assert.Equal($"Hop 2 of GET /static/a.mp3 goes to https://{LoggingTestKit.Host}{SecondTarget}", targets[1].Message);
        Assert.All(LoggingTestKit.WithId(host.Logs, 2301), static hop => Assert.DoesNotContain(LoggingTestKit.Host, hop.Message, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task TheTargetOfAHopHidesTheKeyInItsPathWhileTheSwitchIsOffAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static request => (string.Equals(request.Uri.AbsolutePath, KeyTarget, StringComparison.Ordinal))
            ? FakeHttpHandler.Respond(HttpStatusCode.OK, RecordedKit.AudioType, LoggingTestKit.AudioText)
            : FakeHttpHandler.Redirect(new Uri($"https://{LoggingTestKit.Host}{KeyTarget}")));

        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer, minimumLevel: LogLevel.Trace);

        await using AzuraCastDownload download = await host.DownloadAsync();

        FakeLogRecord target = Assert.Single(LoggingTestKit.WithId(host.Logs, 3300));
        Assert.Equal($"Hop 1 of GET {HttpTestHost.DownloadPath} goes to /media/***/a.mp3", target.Message);
    }

    [Fact]
    public async Task ARedirectToAnotherOriginLogsTheWarningAndNoHopAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Redirect(new Uri("https://cdn.example/a.mp3")));
        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer);

        await Assert.ThrowsAnyAsync<AzuraCastApiException>(host.DownloadAsync);

        Assert.Equal("AzuraCast.Api.Http.AzuraCastRedirectFollower", Assert.Single(LoggingTestKit.WithId(host.Logs, 1004)).Category);
        Assert.Empty(LoggingTestKit.WithId(host.Logs, 2301));
        Assert.Empty(LoggingTestKit.WithId(host.Logs, 3300));
    }

    [Fact]
    public async Task NoRecordAtDebugOrAboveCarriesTheKeyTheHostOrTheQueryOfAHopAsync()
    {
        using FakeHttpHandler stubServer = RedirectingTwice();
        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer, logSensitiveData: true);

        await using AzuraCastDownload download = await host.DownloadAsync();

        Assert.True(LoggingTestKit.AssertNoRecordCarriesSensitiveData(host.Logs) is >= 8);
        Assert.All(host.Logs.GetSnapshot().Where(static record => record.Level is LogLevel.Debug && record.Id.Id is 2300 or 2301), static record => Assert.DoesNotContain('?', record.Message));
    }

    [Fact]
    public async Task AtInformationTheKeyAndRedirectEventsAreNotLoggedAsync()
    {
        using FakeHttpHandler stubServer = RedirectingTwice();
        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer, logSensitiveData: true, minimumLevel: LogLevel.Information);

        await using AzuraCastDownload download = await host.DownloadAsync();

        Assert.Empty(LoggingTestKit.OfLibrary(host.Logs));
    }

    private static FakeHttpHandler RedirectingTwice()
        => FakeHttpHandler.Answering(static request =>
        {
            if (string.Equals(request.Uri.AbsolutePath, SecondTarget, StringComparison.Ordinal))
                return FakeHttpHandler.Respond(HttpStatusCode.OK, RecordedKit.AudioType, LoggingTestKit.AudioText);

            Uri location = (string.Equals(request.Uri.AbsolutePath, HttpTestHost.DownloadPath, StringComparison.Ordinal))
                ? new Uri($"https://{LoggingTestKit.Host}{FirstTarget}")
                : new Uri($"https://{LoggingTestKit.Host}{SecondTarget}");

            return FakeHttpHandler.Redirect(location);
        });
}
