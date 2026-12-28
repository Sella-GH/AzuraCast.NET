using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;

using Polly.Timeout;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// The registration of the factory and of instances by name: keyed clients, the unkeyed client, configuration binding, and that the host's own clients stay as they are.
/// </summary>
public sealed class RootRegistrationTests
{
    private const string MainKey = "FAKE-KEY-MAIN";
    private const string BackupKey = "FAKE-KEY-BACKUP";

    [Fact]
    public async Task TwoInstancesWithTwoKeysForOneServerAreResolvedByKeyAsync()
    {
        using FakeHttpHandler mockServer = RootTestKit.CreateDirectoriesServer();
        Dictionary<string, string?> values = new(StringComparer.Ordinal)
        {
            ["AzuraCast:Main:BaseAddress"] = RootTestKit.Address,
            ["AzuraCast:Main:ApiKey"] = MainKey,
            ["AzuraCast:Backup:BaseAddress"] = RootTestKit.Address,
            ["AzuraCast:Backup:ApiKey"] = BackupKey
        };
        IConfigurationRoot configuration = RootTestKit.CreateConfiguration(values);
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("main", configuration.GetSection("AzuraCast:Main"), RootTestKit.Server(mockServer));
        services.AddAzuraCast("backup", configuration.GetSection("AzuraCast:Backup"), RootTestKit.Server(mockServer));
        await using ServiceProvider provider = services.BuildServiceProvider();

        IAzuraCastClient main = provider.GetRequiredKeyedService<IAzuraCastClient>("main");
        IAzuraCastClient backup = provider.GetRequiredKeyedService<IAzuraCastClient>("backup");
        await RootTestKit.SendDirectoriesAsync(main, 1, TestContext.Current.CancellationToken);
        await RootTestKit.SendDirectoriesAsync(backup, 1, TestContext.Current.CancellationToken);
        await RootTestKit.SendDirectoriesAsync(main, 2, TestContext.Current.CancellationToken);

        Assert.NotSame(main, backup);
        Assert.Same(main, provider.GetRequiredKeyedService<IAzuraCastClient>("main"));
        Assert.Collection
        (
            mockServer.Seen,
            static request => Assert.Equal(MainKey, request.Header(RecordedAzuraCastClient.KeyHeader)),
            static request => Assert.Equal(BackupKey, request.Header(RecordedAzuraCastClient.KeyHeader)),
            static request => Assert.Equal(MainKey, request.Header(RecordedAzuraCastClient.KeyHeader))
        );
        Assert.All(mockServer.Seen, static request => Assert.Equal(RootTestKit.Host, request.Uri.Host));
    }

    [Fact]
    public async Task TheOptionsAreBoundFromAConfigurationSectionAsync()
    {
        Dictionary<string, string?> values = new(StringComparer.Ordinal)
        {
            ["AzuraCast:Main:BaseAddress"] = "http://radio.example/azuracast",
            ["AzuraCast:Main:ApiKey"] = MainKey,
            ["AzuraCast:Main:AllowInsecureHttp"] = "true",
            ["AzuraCast:Main:AttemptTimeout"] = "00:00:01",
            ["AzuraCast:Main:TotalRequestTimeout"] = "00:00:20",
            ["AzuraCast:Main:BodyTimeout"] = "00:00:15",
            ["AzuraCast:Main:TransferTimeout"] = "00:10:00",
            ["AzuraCast:Main:UploadChunkSize"] = "1048576"
        };
        using FakeHttpHandler mockServer = FakeHttpHandler.NeverAnswering();
        await using ServiceProvider provider = CreateProviderFromSection(values, mockServer);

        AzuraCastClientOptions options = RootTestKit.GetOptions(provider, "main");
        string name = AzuraCastHttpClientNames.ForInstance("main");
        HttpStandardResilienceOptions resilience = provider.GetRequiredService<IOptionsMonitor<HttpStandardResilienceOptions>>().Get(RootTestKit.PipelineName(name));
        using HttpClient client = provider.GetRequiredService<IHttpClientFactory>().CreateClient(name);

        Assert.Equal("http://radio.example/azuracast", options.BaseAddress?.OriginalString);
        Assert.Equal(MainKey, options.ApiKey);
        Assert.True(options.AllowInsecureHttp);
        Assert.Equal(TimeSpan.FromSeconds(1), options.AttemptTimeout);
        Assert.Equal(TimeSpan.FromSeconds(20), options.TotalRequestTimeout);
        Assert.Equal(TimeSpan.FromSeconds(15), options.BodyTimeout);
        Assert.Equal(TimeSpan.FromMinutes(10), options.TransferTimeout);
        Assert.Equal(1_048_576, options.UploadChunkSize);
        Assert.Equal(TimeSpan.FromSeconds(1), resilience.AttemptTimeout.Timeout);
        Assert.Equal(TimeSpan.FromSeconds(20), resilience.TotalRequestTimeout.Timeout);
        Assert.Equal("http://radio.example/azuracast/api/", client.BaseAddress?.AbsoluteUri);

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await RootTestKit.SendDirectoriesAsync(provider.GetRequiredKeyedService<IAzuraCastClient>("main"), 1, TestContext.Current.CancellationToken));

        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
        Assert.Equal(2, mockServer.Seen.Count);
    }

    [Fact]
    public async Task TheTimeoutsSetInCodeReachThePipelineAsync()
    {
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("main", static options =>
        {
            RootTestKit.SetValid(options);
            options.AttemptTimeout = TimeSpan.FromSeconds(3);
            options.TotalRequestTimeout = TimeSpan.FromSeconds(9);
        });
        await using ServiceProvider provider = services.BuildServiceProvider();

        HttpStandardResilienceOptions resilience = provider.GetRequiredService<IOptionsMonitor<HttpStandardResilienceOptions>>().Get(RootTestKit.PipelineName(AzuraCastHttpClientNames.ForInstance("main")));

        Assert.Equal(TimeSpan.FromSeconds(3), resilience.AttemptTimeout.Timeout);
        Assert.Equal(TimeSpan.FromSeconds(9), resilience.TotalRequestTimeout.Timeout);
        Assert.True(resilience.CircuitBreaker.SamplingDuration >= TimeSpan.FromSeconds(6));
    }

    [Fact]
    public async Task AnUnrelatedClientAndTheDefaultClientAreUnchangedAsync()
    {
        using FakeHttpHandler mockUnrelated = FakeHttpHandler.Answering(static _ => FakeHttpHandler.CreateUnavailable());
        using FakeHttpHandler mockServer = RootTestKit.CreateDirectoriesServer();
        ServiceCollection services = [];
        services.AddHttpClient("unrelated").ConfigurePrimaryHttpMessageHandler(() => mockUnrelated);
        services.AddAzuraCast("main", static options => RootTestKit.SetValid(options), RootTestKit.Server(mockServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IHttpClientFactory factory = provider.GetRequiredService<IHttpClientFactory>();

        using HttpClient defaultClient = factory.CreateClient();
        using HttpClient other = factory.CreateClient("unrelated");
        using HttpResponseMessage response = await other.GetAsync(new Uri("https://other.example/x"), TestContext.Current.CancellationToken);

        Assert.All([defaultClient, other], static client =>
        {
            Assert.Equal(TimeSpan.FromSeconds(100), client.Timeout);
            Assert.Empty(client.DefaultRequestHeaders.UserAgent);
            Assert.Null(client.BaseAddress);
        });

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        HttpSeenRequest request = Assert.Single(mockUnrelated.Seen);
        Assert.Null(request.Header("User-Agent"));
        Assert.Null(request.Header(RecordedAzuraCastClient.KeyHeader));
        Assert.Empty(mockServer.Seen);
    }

    [Fact]
    public async Task TheUnkeyedClientIsThereWithOneInstanceAndGoneWithTwoAsync()
    {
        ServiceCollection one = RootTestKit.CreateServices();
        one.AddAzuraCast("main", static options => RootTestKit.SetValid(options));
        ServiceCollection two = RootTestKit.CreateServices();
        two.AddAzuraCast("main", static options => RootTestKit.SetValid(options));
        two.AddAzuraCast("backup", static options => RootTestKit.SetValid(options, "backup.example"));
        await using ServiceProvider withOne = one.BuildServiceProvider();
        await using ServiceProvider withTwo = two.BuildServiceProvider();

        IAzuraCastClient? only = withOne.GetService<IAzuraCastClient>();

        Assert.NotNull(only);
        Assert.Same(withOne.GetRequiredKeyedService<IAzuraCastClient>("main"), only);
        Assert.Null(withTwo.GetService<IAzuraCastClient>());
        Assert.NotNull(withTwo.GetKeyedService<IAzuraCastClient>("main"));
        Assert.NotNull(withTwo.GetKeyedService<IAzuraCastClient>("backup"));
    }

    [Fact]
    public void ASecondRegistrationOfANameFailsAndNamesTheInstance()
    {
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("main", static options => RootTestKit.SetValid(options));

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => services.AddAzuraCast("main", static options => RootTestKit.SetValid(options)));

        Assert.Contains("'main'", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ANameWithoutTextOrWithAColonIsRejected()
    {
        ServiceCollection services = RootTestKit.CreateServices();

        Assert.Equal("name", Assert.Throws<ArgumentException>(() => services.AddAzuraCast(" ", static options => RootTestKit.SetValid(options))).ParamName);
        Assert.Equal("name", Assert.Throws<ArgumentException>(() => services.AddAzuraCast("a:b", static options => RootTestKit.SetValid(options))).ParamName);
        Assert.Throws<ArgumentNullException>(() => services.AddAzuraCast("main", NullArgument.Of<Action<AzuraCastClientOptions>>()));
        Assert.Throws<ArgumentNullException>(() => services.AddAzuraCast("main", NullArgument.Of<IConfigurationSection>()));
        Assert.Throws<ArgumentNullException>(static () => NullArgument.Of<ServiceCollection>().AddAzuraCastClientFactory());
    }

    [Fact]
    public void TheFactoryIsRegisteredOnceAndALaterCallWithoutAnActionChangesNothing()
    {
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCastClientFactory();
        int count = services.Count;

        services.AddAzuraCastClientFactory();
        Assert.Equal(count, services.Count);

        services.AddAzuraCast("main", static options => RootTestKit.SetValid(options));

        Assert.Single(services, static descriptor => descriptor.ServiceType == typeof(IAzuraCastClientFactory));
        Assert.True(services.Count > count);
    }

    [Fact]
    public void ConfiguringTheSharedHttpClientsBeforeTheFirstInstanceAllowsOneConfigurationOnly()
    {
        List<string?> shared = [];
        ServiceCollection services = RootTestKit.CreateServices();

        services.AddAzuraCastClientFactory(builder => shared.Add(builder.Name));
        services.AddAzuraCast("main", static options => RootTestKit.SetValid(options));
        services.AddAzuraCastClientFactory();
        Assert.Throws<InvalidOperationException>(() => services.AddAzuraCastClientFactory(builder => shared.Add(builder.Name)));

        Assert.Equal([AzuraCastHttpClientNames.Shared, AzuraCastHttpClientNames.ForTransfer(AzuraCastHttpClientNames.Shared)], shared);
    }

    [Fact]
    public void ConfiguringTheSharedHttpClientsAfterTheFirstInstanceAppliesToTheClientsOfTheImplicitRegistration()
    {
        List<string?> shared = [];
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("main", static options => RootTestKit.SetValid(options));

        services.AddAzuraCastClientFactory(builder => shared.Add(builder.Name));
        Assert.Throws<InvalidOperationException>(() => services.AddAzuraCastClientFactory(builder => shared.Add(builder.Name)));

        Assert.Equal([AzuraCastHttpClientNames.Shared, AzuraCastHttpClientNames.ForTransfer(AzuraCastHttpClientNames.Shared)], shared);
    }

    [Fact]
    public async Task TheLaterConfigurationOfTheSharedHttpClientsReachesTheCallsOfTheFactoryAsync()
    {
        using FakeHttpHandler mockServer = RootTestKit.CreateDirectoriesServer();
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("main", static options => RootTestKit.SetValid(options));
        services.AddAzuraCastClientFactory(RootTestKit.Server(mockServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create(new AzuraCastConnection(new Uri("https://shared.example/"), RootTestKit.Key));

        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);

        Assert.Equal("shared.example", Assert.Single(mockServer.Seen).Uri.Host);
    }

    [Fact]
    public async Task AKeyedFactoryOfTheConsumerDoesNotReplaceTheDefaultFactoryAsync()
    {
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddKeyedSingleton<IAzuraCastClientFactory>("consumer", new FakeRootUnsupportedFactory());
        services.AddAzuraCast("main", static options => RootTestKit.SetValid(options));
        await using ServiceProvider provider = services.BuildServiceProvider();

        Assert.IsNotType<FakeRootUnsupportedFactory>(provider.GetRequiredService<IAzuraCastClientFactory>());
        Assert.NotNull(provider.GetRequiredKeyedService<IAzuraCastClient>("main"));
        Assert.IsType<FakeRootUnsupportedFactory>(provider.GetRequiredKeyedService<IAzuraCastClientFactory>("consumer"));
    }

    [Fact]
    public async Task AFactoryOfTheConsumerIsKeptAndTheOptionsAreStillCheckedAtStartAsync()
    {
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddSingleton<IAzuraCastClientFactory>(new FakeRootUnsupportedFactory());
        services.AddAzuraCast("main", static options => options.ApiKey = RootTestKit.Key);
        await using ServiceProvider provider = services.BuildServiceProvider();

        OptionsValidationException exception = await Assert.ThrowsAsync<OptionsValidationException>(async () => await RootTestKit.ValidateOnStartAsync(provider));

        Assert.Equal("main", exception.OptionsName);
        Assert.IsType<FakeRootUnsupportedFactory>(provider.GetRequiredService<IAzuraCastClientFactory>());
        Assert.Throws<InvalidOperationException>(() => services.AddAzuraCastClientFactory(static _ => { }));
    }

    [Fact]
    public void TheConfigurationOfTheHttpClientsReachesBothClientsOfEveryRegistration()
    {
        List<string?> shared = [];
        List<string?> instance = [];
        ServiceCollection services = RootTestKit.CreateServices();

        services.AddAzuraCastClientFactory(builder => shared.Add(builder.Name));
        services.AddAzuraCast("main", static options => RootTestKit.SetValid(options), builder => instance.Add(builder.Name));

        Assert.Equal([AzuraCastHttpClientNames.Shared, AzuraCastHttpClientNames.ForTransfer(AzuraCastHttpClientNames.Shared)], shared);
        string name = AzuraCastHttpClientNames.ForInstance("main");
        Assert.Equal([name, AzuraCastHttpClientNames.ForTransfer(name)], instance);
    }

    [Fact]
    public async Task ANameThatWasNeverRegisteredCannotBeCreatedAsync()
    {
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("main", static options => RootTestKit.SetValid(options));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClientFactory factory = provider.GetRequiredService<IAzuraCastClientFactory>();

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => factory.Create("other"));

        Assert.Contains("'other'", exception.Message, StringComparison.Ordinal);
        Assert.NotNull(factory.Create("main"));
        Assert.Equal("name", Assert.Throws<ArgumentException>(() => factory.Create(" ")).ParamName);
        Assert.Equal("name", Assert.Throws<ArgumentException>(() => factory.Create("a:b")).ParamName);
        Assert.Throws<ArgumentNullException>(() => factory.Create(NullArgument.Of<string>()));
        Assert.Throws<ArgumentNullException>(() => factory.Create(NullArgument.Of<AzuraCastConnection>()));
        Assert.Throws<ArgumentNullException>(() => factory.Create(NullArgument.Of<IAzuraCastConnectionResolver>()));
    }

    [Fact]
    public async Task AnInstanceAddedAfterTheProviderWasBuiltIsNotKnownToItsFactoryAsync()
    {
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("a", static options => RootTestKit.SetValid(options));
        await using ServiceProvider first = services.BuildServiceProvider();
        services.AddAzuraCast("b", static options => RootTestKit.SetValid(options));
        await using ServiceProvider second = services.BuildServiceProvider();
        IAzuraCastClientFactory factory = first.GetRequiredService<IAzuraCastClientFactory>();

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => factory.Create("b"));

        Assert.Contains("'b'", exception.Message, StringComparison.Ordinal);
        Assert.NotNull(factory.Create("a"));
        Assert.NotNull(second.GetRequiredService<IAzuraCastClientFactory>().Create("b"));
    }

    [Fact]
    public async Task AClockThatTheHostRegistersAfterTheLibraryReachesTheBodyTimeoutAsync()
    {
        FakeHttpTimerClock mockClock = new();
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => HttpTestHost.CreateStalledAnswer());
        await using ServiceProvider provider = CreateProviderWithALateClock(stubServer, mockClock);
        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create(new AzuraCastConnection(new Uri("https://shared.example/"), RootTestKit.Key));

        Task<Exception?> failure = Record.ExceptionAsync(async () => await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken)).AsTask();
        TimeSpan bodyTimeout = TimeSpan.FromSeconds(30);
        // The total time of the request has the same default, and its timer comes first.
        await mockClock.WaitForTimerAsync(bodyTimeout);
        await mockClock.WaitForTimerAsync(bodyTimeout);
        await HttpTestHost.AssertRunsOutAsync(failure, mockClock, bodyTimeout);

        Assert.IsType<AzuraCastTransportException>(await failure);
    }

    private static ServiceProvider CreateProviderFromSection(Dictionary<string, string?> values, FakeHttpHandler server)
    {
        IConfigurationRoot configuration = RootTestKit.CreateConfiguration(values);
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("main", configuration.GetSection("AzuraCast:Main"), RootTestKit.Server(server, static options =>
        {
            HttpTestHost.FastRetries(options);
            options.Retry.MaxRetryAttempts = 1;
        }));
        return services.BuildServiceProvider();
    }

    private static ServiceProvider CreateProviderWithALateClock(FakeHttpHandler server, TimeProvider clock)
    {
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCastClientFactory(RootTestKit.Server(server));
        services.AddSingleton(clock);
        return services.BuildServiceProvider();
    }
}
