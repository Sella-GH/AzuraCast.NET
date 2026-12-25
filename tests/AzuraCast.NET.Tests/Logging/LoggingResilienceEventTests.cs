using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Public;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Time.Testing;

using Polly.CircuitBreaker;
using Polly.Timeout;

using Xunit;

namespace AzuraCast.NET.Tests.Logging;

/// <summary>
/// The Debug events 2200 to 2204 of the resilience pipelines and of the timers of the sender: what each carries, that a consumer's callback still runs, and that no cause holds the message of an exception.
/// </summary>
public sealed class LoggingResilienceEventTests
{
    private const string StatusPath = "/api/status";

    [Fact]
    public async Task ARetriedGetLogsTheNumberOfTheNextAttemptTheDelayAndTheStatusAsync()
    {
        int calls = 0;
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => (Interlocked.Increment(ref calls) is > 3)
            ? FakeHttpHandler.Json(HttpTestHost.StatusAnswer)
            : FakeHttpHandler.CreateUnavailable());

        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer);

        AzuraCastSystemStatus status = await host.GetStatusAsync();

        Assert.True(status.Online);
        IReadOnlyList<FakeLogRecord> retries = LoggingTestKit.WithId(host.Logs, 2200);
        Assert.Equal(3, retries.Count);
        string[] expectedAttempts = ["2", "3", "4"];
        for (int index = 0; index is < 3; index++)
        {
            FakeLogRecord retry = retries[index];
            Assert.Equal("RetryScheduled", retry.Id.Name);
            Assert.Equal(LogLevel.Debug, retry.Level);
            Assert.Equal("AzuraCast.Api", retry.Category);
            Assert.Equal(expectedAttempts[index], LoggingTestKit.State(retry, "Attempt"));
            Assert.Equal("503", LoggingTestKit.State(retry, "Cause"));
            Assert.Equal(StatusPath, LoggingTestKit.State(retry, "RequestPath"));
            Assert.Equal("GET", LoggingTestKit.State(retry, "Method"));
            Assert.Equal(TimeSpan.FromMilliseconds(1), TimeSpan.Parse(LoggingTestKit.State(retry, "Delay"), CultureInfo.InvariantCulture));
        }

        Assert.Equal($"GET {StatusPath} is retried in 00:00:00.0010000 as attempt 2 after 503", retries[0].Message);
    }

    [Fact]
    public async Task AnExceptionIsTheCauseByItsTypeNameAndNeverByItsMessageAsync()
    {
        int calls = 0;
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => (Interlocked.Increment(ref calls) is > 2)
            ? FakeHttpHandler.Json(HttpTestHost.StatusAnswer)
            : throw new HttpRequestException($"refused {LoggingTestKit.Host} {HttpTestHost.Key}"));

        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer);

        await host.GetStatusAsync();

        IReadOnlyList<FakeLogRecord> retries = LoggingTestKit.WithId(host.Logs, 2200);
        Assert.Equal(2, retries.Count);
        Assert.All(retries, static retry => Assert.Equal(nameof(HttpRequestException), LoggingTestKit.State(retry, "Cause")));
        Assert.True(LoggingTestKit.AssertNoRecordCarriesSensitiveData(host.Logs, libraryOnly: true) is > 0);
    }

    [Fact]
    public async Task AnAttemptThatRunsOutIsTheCauseOfTheRetryByTheTypeNameOfTheTimeoutAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.NeverAnswering();
        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer, static options =>
        {
            ConfigureShortAttempts(options);
            options.Retry.MaxRetryAttempts = 1;
        });

        await Record.ExceptionAsync(host.GetStatusAsync);

        FakeLogRecord retry = Assert.Single(LoggingTestKit.WithId(host.Logs, 2200));
        Assert.Equal(nameof(TimeoutRejectedException), LoggingTestKit.State(retry, "Cause"));
    }

    [Fact]
    public async Task AnExceptionOfAnUnknownKindIsTheCauseOfTheRetryAsTheBaseExceptionAsync()
    {
        int calls = 0;
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => (Interlocked.Increment(ref calls) is > 1)
            ? FakeHttpHandler.Json(HttpTestHost.StatusAnswer)
            : throw new IOException($"broken {LoggingTestKit.Host} {HttpTestHost.Key}"));

        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer, static options =>
        {
            HttpTestHost.FastRetries(options);
            options.Retry.ShouldHandle = static arguments => ValueTask.FromResult(arguments.Outcome.Exception is IOException);
        });

        await host.GetStatusAsync();

        FakeLogRecord retry = Assert.Single(LoggingTestKit.WithId(host.Logs, 2200));
        Assert.Equal(nameof(Exception), LoggingTestKit.State(retry, "Cause"));
        Assert.True(LoggingTestKit.AssertNoRecordCarriesSensitiveData(host.Logs, libraryOnly: true) is > 0);
    }

    [Fact]
    public async Task AConsumersOwnOnRetryStillRunsAsync()
    {
        int consumerCalls = 0;
        int calls = 0;
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => (Interlocked.Increment(ref calls) is > 2)
            ? FakeHttpHandler.Json(HttpTestHost.StatusAnswer)
            : FakeHttpHandler.Respond(HttpStatusCode.BadGateway, MediaTypeNames.Text.Plain, "down"));

        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer, options =>
        {
            HttpTestHost.FastRetries(options);
            options.Retry.OnRetry = _ =>
            {
                Interlocked.Increment(ref consumerCalls);
                return ValueTask.CompletedTask;
            };
        });

        await host.GetStatusAsync();

        Assert.Equal(2, consumerCalls);
        Assert.Equal(2, LoggingTestKit.WithId(host.Logs, 2200).Count);
    }

    [Fact]
    public async Task AnOnRetryThatTheConsumerSetsAfterTheRegistrationStillRunsAsync()
    {
        int consumerCalls = 0;
        int calls = 0;
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => (Interlocked.Increment(ref calls) is > 2)
            ? FakeHttpHandler.Json(HttpTestHost.StatusAnswer)
            : FakeHttpHandler.Respond(HttpStatusCode.BadGateway, MediaTypeNames.Text.Plain, "down"));

        void ConfigureAfterRegistration(AzuraCastHttpClientBuilders builders)
            => builders.Client.Services.Configure<HttpStandardResilienceOptions>(RootTestKit.PipelineName(builders.Client.Name), options => options.Retry.OnRetry = _ =>
            {
                Interlocked.Increment(ref consumerCalls);
                return ValueTask.CompletedTask;
            });

        using HttpTestHost host = new(stubServer, configureBuilders: ConfigureAfterRegistration, minimumLevel: LogLevel.Debug);

        await host.GetStatusAsync();

        Assert.Equal(2, consumerCalls);
        Assert.Equal(2, LoggingTestKit.WithId(host.Logs, 2200).Count);
    }

    [Fact]
    public async Task ARetriedDownloadOfTheTransferPipelineLogsTheRetryAsync()
    {
        FakeHttpTimerClock stubClock = new();
        int calls = 0;
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => (Interlocked.Increment(ref calls) is > 1)
            ? FakeHttpHandler.Respond(HttpStatusCode.OK, RecordedKit.AudioType, LoggingTestKit.AudioText)
            : FakeHttpHandler.CreateUnavailable());

        using HttpTestHost host = new(stubServer, timeProvider: stubClock, minimumLevel: LogLevel.Debug);

        Task<AzuraCastDownload> download = host.DownloadAsync();
        await PassRetryAsync(host, stubClock);
        await using AzuraCastDownload opened = await download;

        FakeLogRecord retry = Assert.Single(LoggingTestKit.WithId(host.Logs, 2200));
        Assert.Equal("2", LoggingTestKit.State(retry, "Attempt"));
        Assert.Equal("503", LoggingTestKit.State(retry, "Cause"));
        Assert.Equal(HttpTestHost.DownloadPath, LoggingTestKit.State(retry, "RequestPath"));
        Assert.InRange(TimeSpan.Parse(LoggingTestKit.State(retry, "Delay"), CultureInfo.InvariantCulture), TimeSpan.Zero, TimeSpan.FromSeconds(30));
    }

    [Fact]
    public async Task ATransferThatFailsWithAnExceptionLogsItsTypeNameAsync()
    {
        FakeHttpTimerClock stubClock = new();
        int calls = 0;
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => (Interlocked.Increment(ref calls) is > 1)
            ? FakeHttpHandler.Respond(HttpStatusCode.OK, RecordedKit.AudioType, LoggingTestKit.AudioText)
            : throw new HttpRequestException("refused"));

        using HttpTestHost host = new(stubServer, timeProvider: stubClock, minimumLevel: LogLevel.Debug);

        Task<AzuraCastDownload> download = host.DownloadAsync();
        await PassRetryAsync(host, stubClock);
        await using AzuraCastDownload opened = await download;

        FakeLogRecord retry = Assert.Single(LoggingTestKit.WithId(host.Logs, 2200));
        Assert.Equal(nameof(HttpRequestException), LoggingTestKit.State(retry, "Cause"));
    }

    [Fact]
    public async Task TheCircuitOpensHalfOpensAndClosesWithItsRequestAsync()
    {
        bool failing = true;
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => (Volatile.Read(ref failing))
            ? FakeHttpHandler.CreateUnavailable()
            : FakeHttpHandler.Json(HttpTestHost.StatusAnswer));

        FakeHttpTimerClock stubClock = new();
        using HttpTestHost host = new(stubServer, ConfigureBriefCircuit, timeProvider: stubClock, minimumLevel: LogLevel.Debug);

        await Record.ExceptionAsync(host.GetStatusAsync);
        await Record.ExceptionAsync(host.GetStatusAsync);
        FakeLogRecord opened = Assert.Single(LoggingTestKit.WithId(host.Logs, 2201));
        Assert.Empty(LoggingTestKit.WithId(host.Logs, 2202));
        Assert.Empty(LoggingTestKit.WithId(host.Logs, 2203));
        stubClock.Advance(TimeSpan.FromMilliseconds(800));
        Volatile.Write(ref failing, value: false);
        await host.GetStatusAsync();

        Assert.Equal("CircuitOpened", opened.Id.Name);
        Assert.Equal(LogLevel.Debug, opened.Level);
        Assert.Equal("00:00:00.5000000", LoggingTestKit.State(opened, "BreakDuration"));
        Assert.Equal("503", LoggingTestKit.State(opened, "Cause"));
        Assert.Equal($"The circuit opened for 00:00:00.5000000 after GET {StatusPath} failed with 503", opened.Message);
        FakeLogRecord half = Assert.Single(LoggingTestKit.WithId(host.Logs, 2202));
        Assert.Equal("CircuitHalfOpened", half.Id.Name);
        Assert.Equal($"The circuit is half open, so GET {StatusPath} tests it", half.Message);
        FakeLogRecord closed = Assert.Single(LoggingTestKit.WithId(host.Logs, 2203));
        Assert.Equal("CircuitClosed", closed.Id.Name);
        Assert.Equal($"The circuit closed after GET {StatusPath} succeeded", closed.Message);
        Assert.Single(LoggingTestKit.WithId(host.Logs, 2201));
    }

    [Fact]
    public async Task AConsumersOwnCircuitCallbacksStillRunAsync()
    {
        bool failing = true;
        ConcurrentQueue<string> states = new();
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => (Volatile.Read(ref failing))
            ? FakeHttpHandler.CreateUnavailable()
            : FakeHttpHandler.Json(HttpTestHost.StatusAnswer));

        void Configure(HttpStandardResilienceOptions options)
        {
            ConfigureBriefCircuit(options);
            options.CircuitBreaker.OnOpened = async _ => await AddAsync("opened");
            options.CircuitBreaker.OnHalfOpened = async _ => await AddAsync("half open");
            options.CircuitBreaker.OnClosed = async _ => await AddAsync("closed");
        }

        ValueTask AddAsync(string state)
        {
            states.Enqueue(state);
            return ValueTask.CompletedTask;
        }

        FakeHttpTimerClock stubClock = new();
        using HttpTestHost host = new(stubServer, Configure, timeProvider: stubClock, minimumLevel: LogLevel.Debug);

        await Record.ExceptionAsync(host.GetStatusAsync);
        Exception? refused = await Record.ExceptionAsync(host.GetStatusAsync);
        stubClock.Advance(TimeSpan.FromMilliseconds(800));
        Volatile.Write(ref failing, value: false);
        await host.GetStatusAsync();

        Assert.IsType<BrokenCircuitException>(Assert.IsType<AzuraCastTransportException>(refused).InnerException);
        Assert.Equal(["opened", "half open", "closed"], states, StringComparer.Ordinal);
        Assert.Single(LoggingTestKit.WithId(host.Logs, 2201));
    }

    [Fact]
    public async Task AnAttemptThatRunsOutLogsTheAttemptTimeoutAndThrowsATransportExceptionAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.NeverAnswering();
        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer, static options =>
        {
            ConfigureShortAttempts(options);
            options.Retry.MaxRetryAttempts = 1;
        });

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(host.GetStatusAsync);

        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
        IReadOnlyList<FakeLogRecord> timeouts = LoggingTestKit.WithId(host.Logs, 2204);
        Assert.Equal(2, timeouts.Count);
        Assert.All(timeouts, static timeout =>
        {
            Assert.Equal("TimeoutElapsed", timeout.Id.Name);
            Assert.Equal(LogLevel.Debug, timeout.Level);
            Assert.Equal("attempt timeout", LoggingTestKit.State(timeout, "TimeoutName"));
            Assert.Equal("00:00:00.1000000", LoggingTestKit.State(timeout, "Timeout"));
            Assert.Equal(StatusPath, LoggingTestKit.State(timeout, "RequestPath"));
        });
        Assert.Equal($"GET {StatusPath} ran out of the attempt timeout of 00:00:00.1000000", timeouts[0].Message);
    }

    [Fact]
    public async Task ARequestThatRunsOutOfItsTotalTimeLogsTheTotalRequestTimeoutAsync()
    {
        FakeTimeProvider stubClock = new(DateTimeOffset.UnixEpoch);
        TaskCompletionSource secondAttempt = new(TaskCreationOptions.RunContinuationsAsynchronously);
        int requests = 0;
        using FakeHttpHandler stubServer = new(async (_, cancellationToken) =>
        {
            // The second attempt then has 150 of its milliseconds left when the call has 100, so only the total time can run out.
            if (Interlocked.Increment(ref requests) is 1)
            {
                stubClock.Advance(TimeSpan.FromMilliseconds(100));
                return FakeHttpHandler.CreateUnavailable();
            }

            secondAttempt.SetResult();
            await Task.Delay(Timeout.InfiniteTimeSpan, stubClock, cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK);
        });
        using HttpTestHost host = new
        (
            stubServer,
            static options =>
            {
                options.Retry.Delay = TimeSpan.Zero;
                options.AttemptTimeout.Timeout = TimeSpan.FromMilliseconds(150);
                options.TotalRequestTimeout.Timeout = TimeSpan.FromMilliseconds(200);
            },
            timeProvider: stubClock,
            minimumLevel: LogLevel.Debug
        );

        Task<AzuraCastTransportException> failure = Assert.ThrowsAsync<AzuraCastTransportException>(host.GetStatusAsync);
        await Task.WhenAny(secondAttempt.Task, failure);
        stubClock.Advance(TimeSpan.FromMilliseconds(100));
        AzuraCastTransportException exception = await failure;

        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
        FakeLogRecord timeout = Assert.Single(LoggingTestKit.WithId(host.Logs, 2204));
        Assert.Equal("total request timeout", LoggingTestKit.State(timeout, "TimeoutName"));
        Assert.Equal("00:00:00.2000000", LoggingTestKit.State(timeout, "Timeout"));
    }

    [Fact]
    public async Task ABodyThatStallsLogsTheBodyTimeoutAndThrowsATransportExceptionAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => HttpTestHost.CreateStalledAnswer());
        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer, bodyTimeout: TimeSpan.FromMilliseconds(200));

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(host.GetStatusAsync);

        Assert.IsAssignableFrom<OperationCanceledException>(exception.InnerException);
        FakeLogRecord timeout = Assert.Single(LoggingTestKit.WithId(host.Logs, 2204));
        Assert.Equal("body timeout", LoggingTestKit.State(timeout, "TimeoutName"));
        Assert.Equal("00:00:00.2000000", LoggingTestKit.State(timeout, "Timeout"));
        Assert.Equal(StatusPath, LoggingTestKit.State(timeout, "RequestPath"));
    }

    [Fact]
    public async Task AnErrorBodyThatStallsLogsTheBodyTimeoutAndKeepsItsStatusAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ =>
        {
            HttpResponseMessage response = HttpTestHost.CreateStalledAnswer();
            response.StatusCode = HttpStatusCode.NotFound;
            return response;
        });
        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer, bodyTimeout: TimeSpan.FromMilliseconds(200));

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(host.GetStatusAsync);

        Assert.Equal(HttpStatusCode.NotFound, exception.StatusCode);
        FakeLogRecord timeout = Assert.Single(LoggingTestKit.WithId(host.Logs, 2204));
        Assert.Equal("body timeout", LoggingTestKit.State(timeout, "TimeoutName"));
    }

    [Fact]
    public async Task ACallersCancellationOfABodyLogsNoTimeoutAsync()
    {
        FakeHttpTimerClock stubClock = new();
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => HttpTestHost.CreateStalledAnswer());
        using HttpTestHost host = new(stubServer, bodyTimeout: TimeSpan.FromSeconds(1), timeProvider: stubClock, minimumLevel: LogLevel.Debug);
        using CancellationTokenSource source = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        Task call = host.GetStatusWithTokenAsync(source.Token);
        await stubClock.WaitForTimerAsync(TimeSpan.FromSeconds(1));

        // The body timer elapses right after the caller cancels, so both have fired when the read fails.
        await source.CancelAsync();
        stubClock.Advance(TimeSpan.FromSeconds(2));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await call);

        Assert.Empty(LoggingTestKit.WithId(host.Logs, 2204));
    }

    [Fact]
    public async Task ADownloadThatGetsNoHeadersLogsTheTransferTimeoutAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.NeverAnswering();
        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer, transferTimeout: TimeSpan.FromMilliseconds(300));

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(host.DownloadAsync);

        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
        FakeLogRecord timeout = Assert.Single(LoggingTestKit.WithId(host.Logs, 2204));
        Assert.Equal("transfer timeout", LoggingTestKit.State(timeout, "TimeoutName"));
        Assert.Equal("00:00:00.3000000", LoggingTestKit.State(timeout, "Timeout"));
        Assert.Equal(HttpTestHost.DownloadPath, LoggingTestKit.State(timeout, "RequestPath"));
    }

    [Fact]
    public async Task TheTransferTimerOfTheSenderLogsItsLimitAfterARedirectAsync()
    {
        FakeTimeProvider stubClock = new(DateTimeOffset.UnixEpoch);
        using FakeHttpHandler stubServer = new(async (request, cancellationToken) =>
        {
            stubClock.Advance(TimeSpan.FromSeconds(40));
            if (!string.Equals(request.Uri.AbsolutePath, HttpTestHost.DownloadPath, StringComparison.Ordinal))
            {
                await Task.Delay(Timeout.Infinite, cancellationToken);
                throw new InvalidOperationException("The cancelled wait cannot end.");
            }

            return FakeHttpHandler.Redirect(new Uri("/static/a.mp3", UriKind.Relative));
        });
        using HttpTestHost host = new(stubServer, timeProvider: stubClock, transferTimeout: TimeSpan.FromSeconds(60), minimumLevel: LogLevel.Debug);

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(host.DownloadAsync);

        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
        FakeLogRecord timeout = Assert.Single(LoggingTestKit.WithId(host.Logs, 2204));
        Assert.Equal("transfer timeout", LoggingTestKit.State(timeout, "TimeoutName"));
        Assert.Equal("00:01:00", LoggingTestKit.State(timeout, "Timeout"));
        Assert.Equal(HttpTestHost.DownloadPath, LoggingTestKit.State(timeout, "RequestPath"));
    }

    [Fact]
    public async Task AnEventStreamThatGetsNoHeadersLogsTheConnectTimeoutAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.NeverAnswering();
        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer);

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await LoggingTestKit.OpenEventStreamAsync(host, connectTimeout: TimeSpan.FromMilliseconds(200)));

        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
        FakeLogRecord timeout = Assert.Single(LoggingTestKit.WithId(host.Logs, 2204));
        Assert.Equal("connect timeout", LoggingTestKit.State(timeout, "TimeoutName"));
        Assert.Equal("00:00:00.2000000", LoggingTestKit.State(timeout, "Timeout"));
        Assert.Equal(FakeLiveFeedHandler.FeedPath, LoggingTestKit.State(timeout, "RequestPath"));
    }

    [Fact]
    public async Task NoResilienceRecordAtDebugOrAboveCarriesASecretAsync()
    {
        int calls = 0;
        using FakeHttpHandler stubServer = new(async (_, cancellationToken) =>
        {
            switch (Interlocked.Increment(ref calls))
            {
                case 1:
                    throw new HttpRequestException($"refused {LoggingTestKit.Host} {HttpTestHost.Key} {LoggingTestKit.QueryValue}");

                case 2:
                    return FakeHttpHandler.Respond(HttpStatusCode.ServiceUnavailable, MediaTypeNames.Text.Plain, $"{LoggingTestKit.BodyText} {HttpTestHost.Key}");

                case 3:
                    return FakeHttpHandler.Json(HttpTestHost.StatusAnswer);

                default:
                    await Task.Delay(Timeout.Infinite, cancellationToken);
                    return new HttpResponseMessage(HttpStatusCode.OK);
            }
        });
        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer, ConfigureShortAttempts, logSensitiveData: true);

        await host.GetStatusAsync();
        await Record.ExceptionAsync(host.GetStatusAsync);

        Assert.Equal(5, LoggingTestKit.WithId(host.Logs, 2200).Count);
        Assert.NotEmpty(LoggingTestKit.WithId(host.Logs, 2204));
        Assert.True(LoggingTestKit.AssertNoRecordCarriesSensitiveData(host.Logs, libraryOnly: true) is >= 6);
    }

    [Fact]
    public async Task AtInformationTheResilienceEventsAreNotLoggedAsync()
    {
        int calls = 0;
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => (Interlocked.Increment(ref calls) is > 2)
            ? FakeHttpHandler.Json(HttpTestHost.StatusAnswer)
            : FakeHttpHandler.CreateUnavailable());

        using HttpTestHost host = LoggingTestKit.CreateHost(stubServer, minimumLevel: LogLevel.Information);

        await host.GetStatusAsync();

        Assert.Empty(LoggingTestKit.OfLibrary(host.Logs));
    }

    private static async Task PassRetryAsync(HttpTestHost host, FakeHttpTimerClock clock)
        => clock.Advance(await clock.WaitForDelayAsync(() => LoggingTestKit.WithId(host.Logs, 2200).Select(static record => TimeSpan.Parse(LoggingTestKit.State(record, "Delay"), CultureInfo.InvariantCulture))));

    private static void ConfigureBriefCircuit(HttpStandardResilienceOptions options)
    {
        HttpTestHost.BreakQuickly(options);
        // No retry waits for a clock that only the test moves.
        options.Retry.Delay = TimeSpan.Zero;
        options.CircuitBreaker.BreakDuration = TimeSpan.FromMilliseconds(500);
    }

    private static void ConfigureShortAttempts(HttpStandardResilienceOptions options)
    {
        HttpTestHost.FastRetries(options);
        options.AttemptTimeout.Timeout = TimeSpan.FromMilliseconds(100);
        options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(30);
        options.Retry.MaxRetryAttempts = 3;
    }
}
