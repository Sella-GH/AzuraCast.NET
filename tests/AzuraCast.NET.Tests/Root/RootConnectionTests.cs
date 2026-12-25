using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Operations;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Options;

using Polly.Timeout;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// The connection of each call through the public factory: servers and keys stay apart, the resolver is asked once per call, and its failures reach the caller in the tree of the library.
/// </summary>
public sealed class RootConnectionTests
{
    private const string FirstKey = "FAKE-KEY-FIRST";
    private const string SecondKey = "FAKE-KEY-SECOND";

    [Fact]
    public async Task ManyClientsInParallelToSeveralServersEachSeeOnlyTheirOwnKeyAsync()
    {
        Dictionary<string, string> keys = new(StringComparer.Ordinal)
        {
            ["a.example"] = "FAKE-KEY-A",
            ["b.example"] = "FAKE-KEY-B",
            ["c.example"] = "FAKE-KEY-C"
        };
        using FakeHttpHandler mockServer = RootTestKit.CreateDirectoriesServer();
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCastClientFactory(RootTestKit.Server(mockServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClientFactory factory = provider.GetRequiredService<IAzuraCastClientFactory>();

        await SendInParallelAsync(factory, keys, 40);

        Assert.All(mockServer.Seen, request => Assert.Equal(keys[request.Uri.Host], request.Header(RecordedAzuraCastClient.KeyHeader)));
        Assert.Equal(120, mockServer.Seen.Count);
        Assert.Equal(40, mockServer.Seen.Select(static request => request.Uri.AbsolutePath).Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public async Task AResolversChangedAnswerAppliesToTheNextCallAndIsAskedOncePerCallAsync()
    {
        using FakeHttpHandler mockServer = RootTestKit.CreateDirectoriesServer();
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCastClientFactory(RootTestKit.Server(mockServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        FakeRootRecordingResolver mockResolver = new(new AzuraCastConnection(new Uri("https://first.example/"), FirstKey));
        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create(mockResolver);

        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        mockResolver.Connection = new AzuraCastConnection(new Uri("https://second.example/"), SecondKey);
        await RootTestKit.SendDirectoriesAsync(client, "my_radio", TestContext.Current.CancellationToken);

        Assert.Equal(2, mockResolver.Contexts.Count);
        Assert.All(mockResolver.Contexts, static context => Assert.Equal(AzuraCastOperationScope.Station, context.Scope));
        Assert.Equal(1, mockResolver.Contexts[0].Station?.Id);
        Assert.Equal("my_radio", mockResolver.Contexts[1].Station?.ShortName);
        Assert.Collection
        (
            mockServer.Seen,
            static request =>
            {
                Assert.Equal("first.example", request.Uri.Host);
                Assert.Equal(FirstKey, request.Header(RecordedAzuraCastClient.KeyHeader));
            },
            static request =>
            {
                Assert.Equal("second.example", request.Uri.Host);
                Assert.Equal(SecondKey, request.Header(RecordedAzuraCastClient.KeyHeader));
                Assert.EndsWith("/station/my_radio/files/directories", request.Uri.AbsolutePath, StringComparison.Ordinal);
            }
        );
    }

    [Fact]
    public async Task TheRetriesOfOneCallReuseTheAnswerOfTheResolverAsync()
    {
        int attempts = 0;
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(_ => (Interlocked.Increment(ref attempts) is 1)
            ? FakeHttpHandler.CreateUnavailable()
            : FakeHttpHandler.Json(RootTestKit.Directories));

        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCastClientFactory(RootTestKit.Server(mockServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        FakeRootRecordingResolver mockResolver = new(new AzuraCastConnection(new Uri("https://first.example/"), FirstKey));
        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create(mockResolver);

        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);

        Assert.Equal(2, mockServer.Seen.Count);
        Assert.Single(mockResolver.Contexts);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AResolverThatThrowsIsWrappedWithItsExceptionAsTheInnerOneAsync(bool throwsDirectly)
    {
        using FakeHttpHandler mockServer = RootTestKit.CreateDirectoriesServer();
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCastClientFactory(RootTestKit.Server(mockServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        InvalidOperationException failure = new("The database is down.");
        IAzuraCastConnectionResolver stubResolver = (throwsDirectly)
            ? new FakeRootThrowingResolver(failure)
            : new FakeRootFailingResolver(failure);

        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create(stubResolver);

        AzuraCastConnectionException exception = await Assert.ThrowsAsync<AzuraCastConnectionException>(async () => await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken));

        Assert.Same(failure, exception.InnerException);
        Assert.Empty(mockServer.Seen);
    }

    [Fact]
    public async Task AResolverThatSuppliesNothingIsWrappedAsync()
    {
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCastClientFactory();
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create(new FakeRootFailingResolver(failure: null));

        AzuraCastConnectionException exception = await Assert.ThrowsAsync<AzuraCastConnectionException>(async () => await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken));

        Assert.IsType<InvalidOperationException>(exception.InnerException);
    }

    [Fact]
    public async Task TheCancellationOfTheCallerPassesThroughTheResolverUnwrappedAsync()
    {
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCastClientFactory();
        await using ServiceProvider provider = services.BuildServiceProvider();
        using CancellationTokenSource cancellation = new();
        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create(new FakeRootCancellingResolver(cancellation));

        OperationCanceledException exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await RootTestKit.SendDirectoriesAsync(client, 1, cancellation.Token));

        Assert.Equal(cancellation.Token, exception.CancellationToken);
    }

    [Fact]
    public async Task NoMessageLogRecordOrTextHoldsTheKeyAsync()
    {
        const string Key = "FAKE-KEY-SECRET-0123456789";
        using FakeHttpHandler mockServer = CreateServerThatFailsEveryStation();
        ServiceCollection services = RootTestKit.CreateServices(LogLevel.Trace);
        services.AddAzuraCastClientFactory(RootTestKit.Server(mockServer));
        services.AddAzuraCast("main", static options => RootTestKit.SetValid(options, key: Key), RootTestKit.Server(mockServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        AzuraCastConnection connection = new(new Uri(RootTestKit.Address), Key);
        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create(connection);
        IAzuraCastClient named = provider.GetRequiredKeyedService<IAzuraCastClient>("main");

        List<string> texts = [connection.ToString(), .. await FailOnEveryStationAsync([client, named])];
        IReadOnlyList<FakeLogRecord> records = provider.GetFakeLogCollector().GetSnapshot();
        texts.AddRange(records.SelectMany(TextsOf));

        Assert.NotEmpty(records);
        Assert.All(texts, static text => Assert.DoesNotContain(Key, text, StringComparison.Ordinal));
        Assert.All(mockServer.Seen, static request => Assert.Equal(Key, request.Header(RecordedAzuraCastClient.KeyHeader)));
    }

    [Fact]
    public async Task AnOptionsReloadAppliesToTheNextCallAsync()
    {
        using FakeHttpHandler mockServer = RootTestKit.CreateDirectoriesServer();
        Dictionary<string, string?> values = new(StringComparer.Ordinal)
        {
            ["AzuraCast:BaseAddress"] = "https://first.example/",
            ["AzuraCast:ApiKey"] = FirstKey
        };
        IConfigurationRoot configuration = RootTestKit.CreateConfiguration(values);
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("main", configuration.GetSection("AzuraCast"), RootTestKit.Server(mockServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClient client = provider.GetRequiredKeyedService<IAzuraCastClient>("main");

        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        configuration["AzuraCast:BaseAddress"] = "https://second.example/azuracast";
        configuration["AzuraCast:ApiKey"] = SecondKey;
        configuration.Reload();
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        configuration["AzuraCast:ApiKey"] = null;
        configuration.Reload();
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);

        Assert.Collection
        (
            mockServer.Seen,
            static request =>
            {
                Assert.Equal("first.example", request.Uri.Host);
                Assert.Equal(FirstKey, request.Header(RecordedAzuraCastClient.KeyHeader));
            },
            static request =>
            {
                Assert.Equal("second.example", request.Uri.Host);
                Assert.Equal("/azuracast/api/station/1/files/directories", request.Uri.AbsolutePath);
                Assert.Equal(SecondKey, request.Header(RecordedAzuraCastClient.KeyHeader));
            },
            static request =>
            {
                Assert.Equal("second.example", request.Uri.Host);
                Assert.Null(request.Header(RecordedAzuraCastClient.KeyHeader));
            }
        );
    }

    [Fact]
    public async Task AReloadThatMakesTheOptionsInvalidFailsTheNextCallInTheTreeOfTheLibraryAsync()
    {
        using FakeHttpHandler mockServer = RootTestKit.CreateDirectoriesServer();
        Dictionary<string, string?> values = new(StringComparer.Ordinal)
        {
            ["AzuraCast:BaseAddress"] = "https://first.example/",
            ["AzuraCast:ApiKey"] = FirstKey
        };
        IConfigurationRoot configuration = RootTestKit.CreateConfiguration(values);
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("main", configuration.GetSection("AzuraCast"), RootTestKit.Server(mockServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClient client = provider.GetRequiredKeyedService<IAzuraCastClient>("main");
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);

        configuration["AzuraCast:ApiKey"] = RootTestKit.BadKey;
        Exception? reloadFailure = Record.Exception(configuration.Reload);
        AzuraCastConnectionException exception = await Assert.ThrowsAsync<AzuraCastConnectionException>(async () => await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken));

        Assert.Null(reloadFailure);
        Assert.IsType<OptionsValidationException>(exception.InnerException);
        Assert.DoesNotContain(RootTestKit.BadKey, exception.ToString(), StringComparison.Ordinal);
        Assert.Single(mockServer.Seen);
    }

    [Fact]
    public async Task TheTransferTimeoutOfTheOptionsEndsADownloadAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.NeverAnswering();
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast
        (
            "main",
            static options =>
            {
                RootTestKit.SetValid(options);
                options.TransferTimeout = TimeSpan.FromSeconds(1);
            },
            RootTestKit.Server(stubServer)
        );
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClient client = provider.GetRequiredKeyedService<IAzuraCastClient>("main");

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await RootTestKit.SendDownloadAsync(client, TestContext.Current.CancellationToken));

        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
    }

    private static FakeHttpHandler CreateServerThatFailsEveryStation()
        => FakeHttpHandler.Answering(static request => request.Uri.AbsolutePath switch
        {
            "/api/station/1/files/directories" => FakeHttpHandler.Respond(HttpStatusCode.NotFound, MediaTypeNames.Application.Json, RecordedKit.NotFoundBody),
            "/api/station/2/files/directories" => FakeHttpHandler.Respond(HttpStatusCode.BadGateway, MediaTypeNames.Text.Html, "<html>bad gateway</html>"),
            "/api/station/3/files/directories" => FakeHttpHandler.Json("not json"),
            _ => throw new HttpRequestException("The connection was refused.")
        });

    private static async Task SendInParallelAsync(IAzuraCastClientFactory factory, Dictionary<string, string> keys, int rounds)
    {
        List<Task> calls = [];
        for (int round = 1; round <= rounds; round++)
        {
            foreach (KeyValuePair<string, string> entry in keys)
            {
                IAzuraCastClient client = factory.Create(new AzuraCastConnection(new Uri($"https://{entry.Key}/"), entry.Value));
                calls.Add(RootTestKit.SendDirectoriesAsync(client, round, TestContext.Current.CancellationToken));
            }
        }

        await Task.WhenAll(calls);
    }

    private static async Task<List<string>> FailOnEveryStationAsync(IEnumerable<IAzuraCastClient> clients)
    {
        List<string> texts = [];
        foreach (IAzuraCastClient client in clients)
        {
            for (int station = 1; station is <= 4; station++)
            {
                Exception? failure = await Record.ExceptionAsync(async () => await RootTestKit.SendDirectoriesAsync(client, station, TestContext.Current.CancellationToken));
                AzuraCastException exception = Assert.IsType<AzuraCastException>(failure, exactMatch: false);
                texts.Add(exception.ToString());
                texts.Add(exception.Message);
            }
        }

        return texts;
    }

    private static List<string> TextsOf(FakeLogRecord record)
    {
        List<string> texts = [record.Message, record.Exception?.ToString() ?? string.Empty];
        foreach (KeyValuePair<string, string?> pair in record.StructuredState ?? [])
        {
            texts.Add($"{record.Category}|{pair.Key}={pair.Value}");
        }

        return texts;
    }
}
