using System.Net.Http;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// A typed client that a consumer registers next to the library.
/// </summary>
#pragma warning disable CA1812 // The service provider creates it (2026-12-13).
internal sealed class HttpConsumerTypedClient(HttpClient client)
#pragma warning restore CA1812
{
    public HttpClient Client { get; } = client;
}
