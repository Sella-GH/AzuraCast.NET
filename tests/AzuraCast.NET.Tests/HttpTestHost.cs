using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Http;
using AzuraCast.Api.Logging;
using AzuraCast.Api.Operations;
using AzuraCast.Api.PublicApi;
using AzuraCast.Api.Stations.Media;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Time.Testing;

using Polly;

using Xunit;

namespace AzuraCast.NET.Tests;

/// <summary>
/// The clients of the library registered in a service collection of their own, with a fake primary handler or the real one, and a sender on top, and what the tests share around them: the answers, the check that a call runs out at its timeout and the common sends.
/// </summary>
internal sealed class HttpTestHost : IDisposable
{
    public const string ClientName = AzuraCastHttpClientNames.Shared;
    public const string Key = "FAKE-KEY-0001";
    public const string StatusAnswer = """{"online":true,"timestamp":1700000000}""";
    public const string DownloadPath = "/api/station/1/files/download";

    private readonly ServiceProvider _provider;

    public HttpTestHost(HttpMessageHandler? primaryHandler = null, Action<HttpStandardResilienceOptions>? configureResilience = null, TimeSpan? bodyTimeout = null, TimeProvider? timeProvider = null, TimeSpan? transferTimeout = null, Action<AzuraCastHttpClientBuilders>? configureBuilders = null, bool logSensitiveData = false, LogLevel minimumLevel = LogLevel.Information, int? uploadChunkSize = null)
    {
        ServiceCollection services = [];
        services.AddLogging(builder => builder.SetMinimumLevel(minimumLevel).AddFakeLogging());
        if (timeProvider is not null)
            services.AddSingleton(timeProvider);

        AzuraCastHttpClientBuilders builders = services.AddAzuraCastHttpClient(ClientName, baseAddress: null, configureResilience ?? FastRetries, transferTimeout);
        if (primaryHandler is not null)
        {
            builders.Client.ConfigurePrimaryHttpMessageHandler(() => primaryHandler);
            builders.Transfer.ConfigurePrimaryHttpMessageHandler(() => primaryHandler);
        }

        configureBuilders?.Invoke(builders);
        LogSensitiveData = logSensitiveData;

        _provider = services.BuildServiceProvider();
        Logs = _provider.GetFakeLogCollector();
        Sender = new AzuraCastHttpSender
        (
            _provider.GetRequiredService<IHttpClientFactory>(),
            ClientName,
            _provider.GetRequiredService<ILoggerFactory>().CreateLogger(AzuraCastLog.CategoryName),
            timeProvider ?? TimeProvider.System,
            () => bodyTimeout ?? AzuraCastHttpSender.DefaultBodyTimeout,
            () => transferTimeout ?? AzuraCastHttpClientRegistration.DefaultTransferTimeout,
            () => uploadChunkSize ?? AzuraCastHttpSender.DefaultUploadChunkSize,
            () => LogSensitiveData
        );
    }

    public AzuraCastHttpSender Sender { get; }
    public FakeLogCollector Logs { get; }

    /// <summary>
    /// Gets or sets the value that the sender reads for each message, so a test can switch the raw <c language="text">Trace</c> data on or off between calls.
    /// </summary>
    public bool LogSensitiveData { get; set; }

    public static AzuraCastConnection CreateConnection(string host = ResponseAnonymiser.Host, string? apiKey = Key, string path = "/")
        => new(new Uri($"https://{host}{path}"), apiKey);

    public static void FastRetries(HttpStandardResilienceOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        options.Retry.Delay = TimeSpan.FromMilliseconds(1);
        options.Retry.BackoffType = DelayBackoffType.Constant;
        options.Retry.UseJitter = false;
    }

    public static void BreakQuickly(HttpStandardResilienceOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        FastRetries(options);
        options.Retry.MaxRetryAttempts = 1;
        options.CircuitBreaker.MinimumThroughput = 2;
        options.CircuitBreaker.FailureRatio = 0.5;
        options.CircuitBreaker.BreakDuration = TimeSpan.FromMinutes(1);
    }

    /// <summary>
    /// Gives an answer whose headers arrive and whose JSON body never does.
    /// </summary>
    /// <param name="body">The body, for a test that waits for its first read, or <see langword="null"/> for a new one.</param>
    public static HttpResponseMessage CreateStalledAnswer(FakeHttpSlowStream? body = null)
    {
        HttpResponseMessage response = new(HttpStatusCode.OK) { Content = new StreamContent(body ?? new FakeHttpSlowStream(Timeout.InfiniteTimeSpan, [])) };
        response.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(MediaTypeNames.Application.Json);
        return response;
    }

    /// <summary>
    /// Requires that a call runs until its timeout and ends there, after the test has waited for the timer of the timeout.
    /// </summary>
    /// <param name="call">The call.</param>
    /// <param name="clock">The clock of the call.</param>
    /// <param name="timeout">The timeout, which is longer than a second.</param>
    public static async Task AssertRunsOutAsync(Task call, FakeTimeProvider clock, TimeSpan timeout)
    {
        ArgumentNullException.ThrowIfNull(call);
        ArgumentNullException.ThrowIfNull(clock);

        TimeSpan last = TimeSpan.FromSeconds(1);
        clock.Advance(timeout - last);
        await AssertStillRunsAsync(call);
        clock.Advance(last);
        await call.WaitAsync(TimeSpan.FromMinutes(1), TimeProvider.System, TestContext.Current.CancellationToken);
    }

    /// <summary>
    /// Requires that a call has not ended, and gives one that ended too early a moment to show it.
    /// </summary>
    /// <param name="call">The call.</param>
    public static async Task AssertStillRunsAsync(Task call)
    {
        ArgumentNullException.ThrowIfNull(call);

        // Nothing signals that a call goes on waiting, so a short wait of real time lets one that ends too early show it.
        // A slow machine can hide such an end, but it cannot make a right call fail.
        await Task.WhenAny(call, Task.Delay(TimeSpan.FromMilliseconds(50), TimeProvider.System, TestContext.Current.CancellationToken));
        Assert.False(call.IsCompleted);
    }

    /// <summary>
    /// Sends the call that gets the system status through the sender, with the connection of <see cref="CreateConnection"/>.
    /// </summary>
    public async Task<AzuraCastSystemStatus> GetStatusAsync()
        => await GetStatusWithTokenAsync(TestContext.Current.CancellationToken);

    /// <summary>
    /// Sends the call that gets the system status through the sender, with the connection of <see cref="CreateConnection"/> and a token of the test.
    /// </summary>
    /// <param name="cancellationToken">The token that cancels the call.</param>
    public async Task<AzuraCastSystemStatus> GetStatusWithTokenAsync(CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSystemStatus> request = new(PublicApiOperations.GetStatus);
        return await Sender.SendAsync(CreateConnection(), request, cancellationToken);
    }

    /// <summary>
    /// Sends the download of the file <c language="text">a.mp3</c> of station 1 through the sender, with the connection of <see cref="CreateConnection"/>.
    /// </summary>
    public async Task<AzuraCastDownload> DownloadAsync()
        => await DownloadAsync(CreateConnection());

    /// <summary>
    /// Sends the download of the file <c language="text">a.mp3</c> of station 1 through the sender.
    /// </summary>
    /// <param name="connection">The connection that the call uses.</param>
    public async Task<AzuraCastDownload> DownloadAsync(AzuraCastConnection connection)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> request = new(StationsMediaOperations.GetStationFileDownload);
        request.With("station_id", 1).With("file", "a.mp3");
        return await Sender.SendDownloadAsync(connection, request, TestContext.Current.CancellationToken);
    }

    /// <summary>
    /// Sends the call that lists the directories of a station and requires that the answer holds no row.
    /// </summary>
    /// <param name="connection">The connection that the call uses.</param>
    /// <param name="station">The number of the station.</param>
    public async Task SendDirectoriesAsync(AzuraCastConnection connection, int station)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationFileDirectories> request = new(StationsMediaOperations.GetStationFileDirectories);
        request.With("station_id", station);

        AzuraCastStationFileDirectories directories = await Sender.SendAsync(connection, request, TestContext.Current.CancellationToken);

        Assert.Empty(directories.Rows);
    }

    /// <summary>
    /// Sends the call that lists the directories several times, one station after the other, and gives what each of the calls threw.
    /// </summary>
    /// <param name="connection">The connection that the calls use.</param>
    /// <param name="attempts">The number of calls.</param>
    /// <returns>The exception of each call, or <see langword="null"/> for a call that succeeded.</returns>
    public async Task<IReadOnlyList<Exception?>> RecordDirectoryFailuresAsync(AzuraCastConnection connection, int attempts)
    {
        List<Exception?> failures = [];
        for (int attempt = 0; attempt < attempts; attempt++)
        {
            failures.Add(await Record.ExceptionAsync(async () => await SendDirectoriesAsync(connection, attempt + 1)));
        }

        return failures;
    }

    public void Dispose()
        => _provider.Dispose();
}
