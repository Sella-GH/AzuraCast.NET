using System;

using Microsoft.Extensions.DependencyInjection;

namespace AzuraCast.Api;

/// <summary>
/// Makes clients without a service collection, for scripts, tools and tests.
/// </summary>
/// <remarks>
/// Every client made here shares one HTTP pipeline for the lifetime of the process, as a shared <see cref="System.Net.Http.HttpClient"/> would.
/// The pipeline and its service provider are built on the first call, log nothing and are never disposed, because they live as long as the process.
/// A client takes the defaults of <see cref="AzuraCastSharedClientOptions"/>, or the options passed to the overload that makes it, whose <see cref="AzuraCastSharedClientOptions.LogSensitiveData"/> has no effect here because nothing is logged.
/// A host with a service collection uses <see cref="AzuraCastServiceCollectionExtensions"/> instead, which logs through the host and shares its pipeline with nothing else.
/// Every method can be called from several threads at once, and each client that it returns can be used by several threads at once.
/// </remarks>
/// <seealso href="https://azuracast-dotnet.github.sellara.dev/guides/connect-to-an-installation.html">Connect to an AzuraCast installation</seealso>
public static class AzuraCastClient
{
    private static readonly Lazy<IAzuraCastClientFactory> Factory = new(CreateFactory);

    /// <summary>
    /// Makes a client that calls one connection.
    /// </summary>
    /// <param name="connection">The connection to call.</param>
    /// <returns>The client.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="connection"/> is <see langword="null"/>.</exception>
    public static IAzuraCastClient Create(AzuraCastConnection connection)
        => Factory.Value.Create(connection);

    /// <summary>
    /// Makes a client that asks a resolver for the connection of each call.
    /// </summary>
    /// <param name="resolver">The resolver of the connections.</param>
    /// <returns>The client.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="resolver"/> is <see langword="null"/>.</exception>
    public static IAzuraCastClient Create(IAzuraCastConnectionResolver resolver)
        => Factory.Value.Create(resolver);

    /// <summary>
    /// Makes a client that calls one connection, with options of its own.
    /// </summary>
    /// <param name="connection">The connection to call.</param>
    /// <param name="options">The options of the client, which are copied.</param>
    /// <returns>The client.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="connection"/> or <paramref name="options"/> is <see langword="null"/>.</exception>
    public static IAzuraCastClient Create(AzuraCastConnection connection, AzuraCastSharedClientOptions options)
        => Factory.Value.Create(connection, options);

    /// <summary>
    /// Makes a client that asks a resolver for the connection of each call, with options of its own.
    /// </summary>
    /// <param name="resolver">The resolver of the connections.</param>
    /// <param name="options">The options of the client, which are copied.</param>
    /// <returns>The client.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="resolver"/> or <paramref name="options"/> is <see langword="null"/>.</exception>
    public static IAzuraCastClient Create(IAzuraCastConnectionResolver resolver, AzuraCastSharedClientOptions options)
        => Factory.Value.Create(resolver, options);

    private static IAzuraCastClientFactory CreateFactory()
    {
        ServiceCollection services = [];
        _ = services.AddAzuraCastClientFactory();
#pragma warning disable CA2000 // The provider lives as long as the process (2026-12-13).
#pragma warning disable RS0030 // A caller without a container has no provider to take, so the client builds one of its own on purpose (2026-12-25).
        ServiceProvider provider = services.BuildServiceProvider();
#pragma warning restore CA2000, RS0030
        return provider.GetRequiredService<IAzuraCastClientFactory>();
    }
}
