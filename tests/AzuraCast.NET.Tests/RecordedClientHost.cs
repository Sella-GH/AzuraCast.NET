using System;
using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.DependencyInjection;

namespace AzuraCast.NET.Tests;

/// <summary>
/// A named <see cref="HttpClient"/> from <see cref="IHttpClientFactory"/> whose primary handler serves recorded responses.
/// </summary>
internal sealed class RecordedClientHost : IDisposable
{
    private const string ClientName = "recorded";

    private readonly ServiceProvider _provider;

    public RecordedClientHost(IEnumerable<RecordedFixture> fixtures)
    {
        Handler = new RecordedResponseHandler(fixtures);

        ServiceCollection services = [];
        services.AddHttpClient(ClientName, static client => client.BaseAddress = RecordedAzuraCastClient.BaseAddress)
            .AddRecordedResponses(Handler);
        _provider = services.BuildServiceProvider();
        Client = _provider.GetRequiredService<IHttpClientFactory>().CreateClient(ClientName);
    }

    public RecordedResponseHandler Handler { get; }
    public HttpClient Client { get; }

    public static Uri RelativeUri(string path)
        => new(path, UriKind.Relative);

    public void Dispose()
    {
        Client.Dispose();
        _provider.Dispose();
        Handler.Dispose();
    }
}
