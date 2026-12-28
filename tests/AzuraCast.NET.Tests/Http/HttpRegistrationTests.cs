using System;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.DependencyInjection;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The registration of the library's clients: what they carry, and that the host's other clients stay as they are.
/// </summary>
public sealed class HttpRegistrationTests
{
    [Fact]
    public async Task TheClientOfAnInstanceHasItsApiAddressAndTheSharedClientHasNoneAsync()
    {
        string main = AzuraCastHttpClientNames.ForInstance("main");
        ServiceCollection services = [];
        services.AddAzuraCastHttpClient(AzuraCastHttpClientNames.Shared);
        services.AddAzuraCastHttpClient(main, new Uri("https://radio.example/azuracast/"));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IHttpClientFactory factory = provider.GetRequiredService<IHttpClientFactory>();

        using HttpClient shared = factory.CreateClient(AzuraCastHttpClientNames.Shared);
        using HttpClient instance = factory.CreateClient(main);
        using HttpClient transfer = factory.CreateClient(AzuraCastHttpClientNames.ForTransfer(main));

        Assert.Null(shared.BaseAddress);
        Assert.Equal("https://radio.example/azuracast/api/", instance.BaseAddress?.AbsoluteUri);
        Assert.Equal(instance.BaseAddress, transfer.BaseAddress);
    }

    [Fact]
    public async Task EveryClientOfTheLibrarySendsNoCookieAndFollowsNoRedirectAsync()
    {
        string main = AzuraCastHttpClientNames.ForInstance("main");
        ServiceCollection services = [];
        services.AddAzuraCastHttpClient(AzuraCastHttpClientNames.Shared);
        services.AddAzuraCastHttpClient(main, new Uri(RootTestKit.Address));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IHttpMessageHandlerFactory factory = provider.GetRequiredService<IHttpMessageHandlerFactory>();
        string[] names =
        [
            AzuraCastHttpClientNames.Shared,
            AzuraCastHttpClientNames.ForTransfer(AzuraCastHttpClientNames.Shared),
            main,
            AzuraCastHttpClientNames.ForTransfer(main)
        ];

        Assert.All(names, name =>
        {
            SocketsHttpHandler primary = Assert.IsType<SocketsHttpHandler>(PrimaryHandlerOf(factory, name));
            Assert.False(primary.UseCookies);
            Assert.False(primary.AllowAutoRedirect);
        });
    }

    [Fact]
    public async Task EveryClientOfTheLibraryHasTheFixedUserAgentAndNoTimeoutAsync()
    {
        ServiceCollection services = [];
        services.AddAzuraCastHttpClient(AzuraCastHttpClientNames.Shared);
        await using ServiceProvider provider = services.BuildServiceProvider();
        IHttpClientFactory factory = provider.GetRequiredService<IHttpClientFactory>();

        Assert.All([AzuraCastHttpClientNames.Shared, AzuraCastHttpClientNames.ForTransfer(AzuraCastHttpClientNames.Shared)], name =>
        {
            using HttpClient client = factory.CreateClient(name);

            Assert.Equal(Timeout.InfiniteTimeSpan, client.Timeout);
            Assert.Equal("AzuraCast.NET", Assert.Single(client.DefaultRequestHeaders.UserAgent).Product?.Name);
        });
    }

    [Fact]
    public async Task AClientOrTypedClientOfTheHostNamedAzuraCastStaysUnchangedAsync()
    {
        using FakeHttpHandler mockConsumer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Text.Plain, "ok");
        await using ServiceProvider provider = CreateProviderBesideConsumerClients(mockConsumer);
        IHttpClientFactory factory = provider.GetRequiredService<IHttpClientFactory>();

        using HttpClient named = factory.CreateClient("AzuraCast");
        HttpConsumerTypedClient typed = provider.GetRequiredService<HttpConsumerTypedClient>();
        using HttpResponseMessage response = await named.GetAsync(new Uri("https://other.example/x"), TestContext.Current.CancellationToken);

        Assert.Equal(TimeSpan.FromSeconds(7), named.Timeout);
        Assert.Equal(TimeSpan.FromSeconds(7), typed.Client.Timeout);
        Assert.Empty(named.DefaultRequestHeaders.UserAgent);
        Assert.Null(named.BaseAddress);
        HttpSeenRequest request = Assert.Single(mockConsumer.Seen);
        Assert.Null(request.Header("User-Agent"));
        Assert.Null(request.Header(RecordedAzuraCastClient.KeyHeader));
        Assert.NotEqual("AzuraCast", AzuraCastHttpClientNames.Shared, StringComparer.Ordinal);
        Assert.NotEqual("AzuraCast", AzuraCastHttpClientNames.ForInstance("AzuraCast"), StringComparer.Ordinal);
    }

    [Fact]
    public void RegisteringTheSameNameTwiceThrowsAndNamesTheClient()
    {
        string main = AzuraCastHttpClientNames.ForInstance("main");
        ServiceCollection services = [];
        services.AddAzuraCastHttpClient(main, new Uri(RootTestKit.Address));

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => services.AddAzuraCastHttpClient(main, new Uri(RootTestKit.Address)));

        Assert.Contains(main, exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AnInstanceNameWithAColonIsRejected()
        => Assert.Throws<ArgumentException>(static () => AzuraCastHttpClientNames.ForInstance("main:transfer"));

    [Fact]
    public void ANonPositiveTransferTimeoutIsRejected()
    {
        ServiceCollection services = [];

        Assert.Throws<ArgumentOutOfRangeException>(() => services.AddAzuraCastHttpClient(AzuraCastHttpClientNames.Shared, transferTimeout: TimeSpan.Zero));
    }

    [Fact]
    public void ABaseAddressWithoutATrailingSlashIsRejected()
    {
        ServiceCollection services = [];

        Assert.Throws<ArgumentException>(() => services.AddAzuraCastHttpClient(AzuraCastHttpClientNames.ForInstance("main"), new Uri("https://radio.example/azuracast")));
    }

    private static HttpMessageHandler PrimaryHandlerOf(IHttpMessageHandlerFactory factory, string name)
    {
        HttpMessageHandler handler = factory.CreateHandler(name);
        while (handler is DelegatingHandler { InnerHandler: { } inner })
        {
            handler = inner;
        }

        return handler;
    }

    private static ServiceProvider CreateProviderBesideConsumerClients(FakeHttpHandler consumer)
    {
        ServiceCollection services = [];
        services.AddHttpClient("AzuraCast", static client => client.Timeout = TimeSpan.FromSeconds(7)).ConfigurePrimaryHttpMessageHandler(() => consumer);
        services.AddHttpClient<HttpConsumerTypedClient>("AzuraCast");
        services.AddAzuraCastHttpClient(AzuraCastHttpClientNames.Shared);
        services.AddAzuraCastHttpClient(AzuraCastHttpClientNames.ForInstance("AzuraCast"), new Uri(RootTestKit.Address));
        return services.BuildServiceProvider();
    }
}
