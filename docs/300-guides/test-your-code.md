---
title: Testing
type: guide
summary: Test code that calls AzuraCast without a server, with a fake of one area or with a fake answer behind the real client.
audience: [agent, human]
covers: [src/AzuraCast.NET/IAzuraCastClient.cs, src/AzuraCast.NET/Stations/Queue/IAzuraCastStationQueueApi.cs, src/AzuraCast.NET/AzuraCastServiceCollectionExtensions.cs]
last_reviewed: 2026-12-30
status: current
---

# Testing

You can test your code without an AzuraCast server.
Replace either the part of the client that your code uses, or the answers that the real client receives.

## Fake one area

Every area of the client is an interface, so let your class take the area it needs instead of the whole client:

```csharp
using AzuraCast.Api.Stations.Queue;

public sealed class QueueCounter(IAzuraCastStationQueueApi queue)
{
    public async Task<int> CountAsync(CancellationToken cancellationToken)
        => (await queue.ListAsync(cancellationToken: cancellationToken)).Count;
}
```

Your application passes `client.Station(1).Queue`, and your test passes a small fake:

```csharp
using AzuraCast.Api;
using AzuraCast.Api.Stations.Queue;

public sealed class FakeQueue : IAzuraCastStationQueueApi
{
    public Task<IReadOnlyList<AzuraCastStationQueueItem>> ListAsync(AzuraCastStationQueueListQuery? query = null, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<AzuraCastStationQueueItem>>([]);

    public Task<AzuraCastPage<AzuraCastStationQueueItem>> ListPageAsync(AzuraCastPageRequest page, AzuraCastStationQueueListQuery? query = null, CancellationToken cancellationToken = default)
        => throw new NotSupportedException();

    public Task DeleteAsync(long queueItemId, CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}
```

A mocking library works as well.
A new version of the library can add methods to an interface, and your own fake then needs them before it compiles again.
The [changelog](https://github.com/Sella-GH/AzuraCast.NET/blob/main/CHANGELOG.md) names each interface that gained one.

## Fake the answers

To test with the real client, replace the handler that sends the requests.
Your test then sees every request and decides what comes back, including an error:

```csharp
using System.Net;
using System.Text;

public sealed class FakeHandler(HttpStatusCode status, string json) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        HttpResponseMessage response = new(status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
            RequestMessage = request
        };

        return Task.FromResult(response);
    }
}
```

Register it in the test in place of the network:

```csharp
using System.Net;

using AzuraCast.Api;
using AzuraCast.Api.PublicApi;

ServiceCollection services = new();
services.AddAzuraCast(
    "test",
    options => options.BaseAddress = new Uri("https://azuracast.example/"),
    http => http.ConfigurePrimaryHttpMessageHandler(() => new FakeHandler(HttpStatusCode.OK, """{ "online": true, "timestamp": 1767052800 }""")));

await using ServiceProvider provider = services.BuildServiceProvider();
IAzuraCastClient fake = provider.GetRequiredService<IAzuraCastClient>();

AzuraCastSystemStatus status = await fake.PublicApi.GetStatusAsync(cancellationToken);
Console.WriteLine(status.Online);
```

This way also covers how your code handles [errors](handle-errors.md), because the library turns a status such as `404` into its exception.
Use it in tests only, because the real handler also turns off redirects and cookies.
