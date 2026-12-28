namespace AzuraCast.Api;

/// <summary>
/// Makes clients: for a connection, for a resolver of connections, or for an instance registered by name.
/// </summary>
/// <remarks>
/// A client is cheap, so make one where it is needed.
/// Clients of a connection or a resolver share one HTTP pipeline, whose resilience state is kept per server.
/// They take the <see cref="AzuraCastSharedClientOptions"/> of the host at each call, and the options passed to the overload that makes them override those property by property.
/// The factory of the library can be used by several threads at once, and so can each client that it makes.
/// </remarks>
/// <seealso href="https://azuracast-dotnet.github.sellara.dev/guides/connect-to-an-installation.html">Connect to an AzuraCast installation</seealso>
public interface IAzuraCastClientFactory
{
    /// <summary>
    /// Makes a client that calls one connection.
    /// </summary>
    /// <param name="connection">The connection to call.</param>
    /// <returns>The client.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="connection"/> is <see langword="null"/>.</exception>
    public IAzuraCastClient Create(AzuraCastConnection connection);

    /// <summary>
    /// Makes a client that asks a resolver for the connection of each call.
    /// </summary>
    /// <param name="resolver">The resolver of the connections.</param>
    /// <returns>The client.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="resolver"/> is <see langword="null"/>.</exception>
    public IAzuraCastClient Create(IAzuraCastConnectionResolver resolver);

    /// <summary>
    /// Makes a client that calls one connection, with options of its own that override those of the host.
    /// </summary>
    /// <param name="connection">The connection to call.</param>
    /// <param name="options">The options of the client, which the factory copies and of which every property that is set overrides the one of the host.</param>
    /// <returns>The client.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="connection"/> or <paramref name="options"/> is <see langword="null"/>.</exception>
    public IAzuraCastClient Create(AzuraCastConnection connection, AzuraCastSharedClientOptions options);

    /// <summary>
    /// Makes a client that asks a resolver for the connection of each call, with options of its own that override those of the host.
    /// </summary>
    /// <param name="resolver">The resolver of the connections.</param>
    /// <param name="options">The options of the client, which the factory copies and of which every property that is set overrides the one of the host.</param>
    /// <returns>The client.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="resolver"/> or <paramref name="options"/> is <see langword="null"/>.</exception>
    public IAzuraCastClient Create(IAzuraCastConnectionResolver resolver, AzuraCastSharedClientOptions options);

    /// <summary>
    /// Makes a client of an instance registered with <see cref="AzuraCastServiceCollectionExtensions.AddAzuraCast(Microsoft.Extensions.DependencyInjection.IServiceCollection, string, System.Action{AzuraCastClientOptions}, System.Action{Microsoft.Extensions.DependencyInjection.IHttpClientBuilder}?)"/>.
    /// </summary>
    /// <param name="name">The name of the instance.</param>
    /// <returns>The client, which reads the options of the instance again when they change.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="name"/> is empty, white space or contains a colon.</exception>
    /// <exception cref="System.InvalidOperationException">No instance of that name is registered.</exception>
    public IAzuraCastClient Create(string name);
}
