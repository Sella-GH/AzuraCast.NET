using System;

using AzuraCast.Api.Http;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace AzuraCast.Api;

/// <summary>
/// Registers AzuraCast clients in a service collection: the factory for connections made at run time, and instances configured by name.
/// </summary>
/// <remarks>
/// The registration changes only the HTTP clients of the library, never a client of the host.
/// </remarks>
/// <seealso href="https://azuracast-dotnet.github.sellara.dev/guides/connect-to-an-installation.html">Connect to an AzuraCast installation</seealso>
public static class AzuraCastServiceCollectionExtensions
{
    /// <summary>
    /// Registers the <see cref="IAzuraCastClientFactory"/> and the HTTP pipeline that its clients of connections and resolvers share.
    /// </summary>
    /// <param name="services">The service collection of the host.</param>
    /// <param name="configureHttpClients">A change to the shared HTTP clients, such as a proxy or a handler, applied to the client for ordinary calls and to the client for uploads and downloads alike, or <see langword="null"/> for none.</param>
    /// <returns>The service collection, for chaining.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="services"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.InvalidOperationException"><paramref name="configureHttpClients"/> is not <see langword="null"/>, and the shared HTTP clients have a configuration already or belong to a factory that is not the one of the library.</exception>
    /// <remarks>
    /// An instance registers the factory when it is missing, so this call may come before or after the first instance.
    /// The shared HTTP clients take one configuration.
    /// </remarks>
    public static IServiceCollection AddAzuraCastClientFactory(this IServiceCollection services, Action<IHttpClientBuilder>? configureHttpClients = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        AzuraCastInstanceRegistry registry = AzuraCastInstanceRegistry.GetOrAdd(services);
        AzuraCastHttpClientBuilders? shared;
        if (IsFactoryRegistered(services))
        {
            shared = FindSharedBuilders(services);
        }
        else
        {
            shared = services.AddAzuraCastHttpClient(AzuraCastHttpClientNames.Shared);
            services.AddSingleton<IAzuraCastClientFactory, AzuraCastClientFactory>();
        }

        if (configureHttpClients is null)
            return services;

        if (shared is null)
            throw new InvalidOperationException("The registered IAzuraCastClientFactory is not the one of the library, so its HTTP clients are not configured here.");

        if (registry.SharedHttpClientsConfigured)
            throw new InvalidOperationException("The shared HTTP clients of the AzuraCast client factory are configured already.");

        configureHttpClients(shared.Client);
        configureHttpClients(shared.Transfer);
        registry.SharedHttpClientsConfigured = true;
        return services;
    }

    /// <summary>
    /// Registers the <see cref="IAzuraCastClientFactory"/> and the HTTP pipeline that its clients of connections and resolvers share, with the options of those clients.
    /// </summary>
    /// <param name="services">The service collection of the host.</param>
    /// <param name="configure">Sets the options of every client of a connection or a resolver, for each property that the options passed to the factory for that one client do not set, and runs without a wrapper, so a setter that refuses a value throws its own <see cref="System.ArgumentException"/> through the delegate.</param>
    /// <param name="configureHttpClients">A change to the shared HTTP clients, such as a proxy or a handler, applied to the client for ordinary calls and to the client for uploads and downloads alike, or <see langword="null"/> for none.</param>
    /// <returns>The service collection, for chaining.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="services"/> or <paramref name="configure"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.InvalidOperationException">The options of the shared clients are set already, the registered factory is not the one of the library, or <paramref name="configureHttpClients"/> is not <see langword="null"/> and the shared HTTP clients have a configuration already.</exception>
    /// <remarks>
    /// The options of the shared clients take one registration, with a delegate or a section, and the host checks them when it starts.
    /// </remarks>
    public static IServiceCollection AddAzuraCastClientFactory(this IServiceCollection services, Action<AzuraCastSharedClientOptions> configure, Action<IHttpClientBuilder>? configureHttpClients = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        return AddSharedOptions(services, configure, configuration: null, configureHttpClients);
    }

    /// <summary>
    /// Registers the <see cref="IAzuraCastClientFactory"/> and the HTTP pipeline that its clients of connections and resolvers share, with the options of those clients bound from configuration.
    /// </summary>
    /// <param name="services">The service collection of the host.</param>
    /// <param name="configuration">The section that holds the options of every client of a connection or a resolver, where a value that a setter refuses fails as an <see cref="Microsoft.Extensions.Options.OptionsValidationException"/> that names the option and the path.</param>
    /// <param name="configureHttpClients">A change to the shared HTTP clients, such as a proxy or a handler, applied to the client for ordinary calls and to the client for uploads and downloads alike, or <see langword="null"/> for none.</param>
    /// <returns>The service collection, for chaining.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="services"/> or <paramref name="configuration"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.InvalidOperationException">The options of the shared clients are set already, the registered factory is not the one of the library, or <paramref name="configureHttpClients"/> is not <see langword="null"/> and the shared HTTP clients have a configuration already.</exception>
    /// <remarks>
    /// The options of the shared clients take one registration, with a delegate or a section, and the host checks them when it starts.
    /// A reloaded section applies to the next call of every client that takes the options of the host.
    /// </remarks>
    public static IServiceCollection AddAzuraCastClientFactory(this IServiceCollection services, IConfigurationSection configuration, Action<IHttpClientBuilder>? configureHttpClients = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        return AddSharedOptions(services, configure: null, configuration, configureHttpClients);
    }

    /// <summary>
    /// Registers an instance by name, with its options set in code, and a keyed <see cref="IAzuraCastClient"/> of that name.
    /// </summary>
    /// <param name="services">The service collection of the host.</param>
    /// <param name="name">The name of the instance, which is the key of its client and contains no colon.</param>
    /// <param name="configure">Sets the options of the instance, and runs without a wrapper, so a setter that refuses a value throws its own <see cref="System.ArgumentException"/> through the delegate.</param>
    /// <param name="configureHttpClients">A change to the HTTP clients of the instance, applied to the client for ordinary calls and to the client for uploads and downloads alike, or <see langword="null"/> for none.</param>
    /// <returns>The service collection, for chaining.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="services"/>, <paramref name="name"/> or <paramref name="configure"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="name"/> is empty, white space or contains a colon.</exception>
    /// <exception cref="System.InvalidOperationException">An instance of that name is registered already.</exception>
    public static IServiceCollection AddAzuraCast(this IServiceCollection services, string name, Action<AzuraCastClientOptions> configure, Action<IHttpClientBuilder>? configureHttpClients = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        AzuraCastInstanceName.ThrowIfInvalid(name);
        ArgumentNullException.ThrowIfNull(configure);

        return AddInstance(services, name, configure, configuration: null, configureHttpClients);
    }

    /// <summary>
    /// Registers an instance by name, with its options bound from configuration, and a keyed <see cref="IAzuraCastClient"/> of that name.
    /// </summary>
    /// <param name="services">The service collection of the host.</param>
    /// <param name="name">The name of the instance, which is the key of its client and contains no colon.</param>
    /// <param name="configuration">The section that holds the options of the instance, where a value that a setter refuses fails as an <see cref="Microsoft.Extensions.Options.OptionsValidationException"/> that names the instance, the option and the path.</param>
    /// <param name="configureHttpClients">A change to the HTTP clients of the instance, applied to the client for ordinary calls and to the client for uploads and downloads alike, or <see langword="null"/> for none.</param>
    /// <returns>The service collection, for chaining.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="services"/>, <paramref name="name"/> or <paramref name="configuration"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="name"/> is empty, white space or contains a colon.</exception>
    /// <exception cref="System.InvalidOperationException">An instance of that name is registered already.</exception>
    public static IServiceCollection AddAzuraCast(this IServiceCollection services, string name, IConfigurationSection configuration, Action<IHttpClientBuilder>? configureHttpClients = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        AzuraCastInstanceName.ThrowIfInvalid(name);
        ArgumentNullException.ThrowIfNull(configuration);

        return AddInstance
        (
            services,
            name,
            configure: null,
            configuration,
            configureHttpClients
        );
    }

    private static IServiceCollection AddInstance(IServiceCollection services, string name, Action<AzuraCastClientOptions>? configure, IConfigurationSection? configuration, Action<IHttpClientBuilder>? configureHttpClients)
    {
        _ = services.AddAzuraCastClientFactory();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<AzuraCastClientOptions>, AzuraCastClientOptionsValidator>());
        AzuraCastInstanceRegistry.GetOrAdd(services).Add(services, name);

        OptionsBuilder<AzuraCastClientOptions> options = services.AddOptions<AzuraCastClientOptions>(name);
        if (configure is not null)
            _ = options.Configure(configure);

        if (configuration is not null)
        {
            _ = options.Configure(instance => AzuraCastOptionFailure.Bind(name, configuration, instance));
            _ = services.AddSingleton<IOptionsChangeTokenSource<AzuraCastClientOptions>>(new AzuraCastConfigurationChangeTokenSource<AzuraCastClientOptions>(name, configuration));
        }

        options.ValidateOnStart();

        AzuraCastHttpClientBuilders builders = services.AddAzuraCastInstanceHttpClient(name);
        if (configureHttpClients is not null)
        {
            configureHttpClients(builders.Client);
            configureHttpClients(builders.Transfer);
        }

        return services;
    }

    private static IServiceCollection AddSharedOptions(IServiceCollection services, Action<AzuraCastSharedClientOptions>? configure, IConfigurationSection? configuration, Action<IHttpClientBuilder>? configureHttpClients)
    {
        AzuraCastInstanceRegistry registry = AzuraCastInstanceRegistry.GetOrAdd(services);
        if (registry.SharedOptionsConfigured)
            throw new InvalidOperationException("The options of the shared clients of the AzuraCast client factory are set already.");

        _ = services.AddAzuraCastClientFactory(configureHttpClients);
        if (FindSharedBuilders(services) is null)
            throw new InvalidOperationException("The registered IAzuraCastClientFactory is not the one of the library, so it does not read the options of its clients.");

        OptionsBuilder<AzuraCastSharedClientOptions> options = services.AddOptions<AzuraCastSharedClientOptions>();
        if (configure is not null)
            _ = options.Configure(configure);

        if (configuration is not null)
        {
            _ = options.Configure(shared => AzuraCastOptionFailure.Bind(configuration, shared));
            _ = services.AddSingleton<IOptionsChangeTokenSource<AzuraCastSharedClientOptions>>(new AzuraCastConfigurationChangeTokenSource<AzuraCastSharedClientOptions>(Options.DefaultName, configuration));
        }

        options.ValidateOnStart();
        registry.SharedOptionsConfigured = true;
        return services;
    }

    private static bool IsFactoryRegistered(IServiceCollection services)
    {
        foreach (ServiceDescriptor descriptor in services)
        {
            if (!descriptor.IsKeyedService && descriptor.ServiceType == typeof(IAzuraCastClientFactory))
                return true;
        }

        return false;
    }

    private static AzuraCastHttpClientBuilders? FindSharedBuilders(IServiceCollection services)
    {
        foreach (ServiceDescriptor descriptor in services)
        {
            if (descriptor.IsKeyedService && descriptor.ServiceType == typeof(AzuraCastHttpClientBuilders) && string.Equals(descriptor.ServiceKey as string, AzuraCastHttpClientNames.Shared, StringComparison.Ordinal))
                return descriptor.KeyedImplementationInstance as AzuraCastHttpClientBuilders;
        }

        return null;
    }
}
