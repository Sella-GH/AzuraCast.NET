using System;

using AzuraCast.Api;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// A factory of a consumer, which creates no client.
/// </summary>
internal sealed class FakeRootUnsupportedFactory : IAzuraCastClientFactory
{
    public IAzuraCastClient Create(AzuraCastConnection connection)
        => throw new NotSupportedException();

    public IAzuraCastClient Create(IAzuraCastConnectionResolver resolver)
        => throw new NotSupportedException();

    public IAzuraCastClient Create(AzuraCastConnection connection, AzuraCastSharedClientOptions options)
        => throw new NotSupportedException();

    public IAzuraCastClient Create(IAzuraCastConnectionResolver resolver, AzuraCastSharedClientOptions options)
        => throw new NotSupportedException();

    public IAzuraCastClient Create(string name)
        => throw new NotSupportedException();
}
