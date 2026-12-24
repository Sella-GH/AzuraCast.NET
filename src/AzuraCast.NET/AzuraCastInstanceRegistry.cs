using System;
using System.Collections.Generic;

using Microsoft.Extensions.DependencyInjection;

namespace AzuraCast.Api;

/// <summary>
/// Knows, while a service collection is built, the instances that were registered by name and whether the shared HTTP clients have their configuration.
/// </summary>
/// <remarks>
/// Registers the keyed clients of the instances, and keeps the unkeyed client while exactly one instance exists.
/// </remarks>
internal sealed class AzuraCastInstanceRegistry
{
    private readonly HashSet<string> _names = [with(StringComparer.Ordinal)];
    private ServiceDescriptor? _unkeyedClient;

    /// <summary>
    /// Gets or sets a value that tells whether the caller of the registration configured the shared HTTP clients.
    /// </summary>
    public bool SharedHttpClientsConfigured { get; set; }

    /// <summary>
    /// Gets or sets a value that tells whether the caller of the registration set the options of the shared clients.
    /// </summary>
    public bool SharedOptionsConfigured { get; set; }

    /// <summary>
    /// Gets the registry of a service collection, and adds a new one when it has none.
    /// </summary>
    /// <param name="services">The service collection of the host.</param>
    /// <returns>The registry, which no run-time service depends on.</returns>
    public static AzuraCastInstanceRegistry GetOrAdd(IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        foreach (ServiceDescriptor descriptor in services)
        {
            if (descriptor.ServiceType == typeof(AzuraCastInstanceRegistry) && descriptor.ImplementationInstance is AzuraCastInstanceRegistry existing)
                return existing;
        }

        AzuraCastInstanceRegistry registry = new();
        services.AddSingleton(registry);
        return registry;
    }

    /// <summary>
    /// Registers an instance: its keyed client, and the unkeyed client while it is the only instance.
    /// </summary>
    /// <param name="services">The service collection of the host.</param>
    /// <param name="name">The name of the instance, which is the key of its client.</param>
    /// <exception cref="System.InvalidOperationException">An instance of that name is registered already.</exception>
    public void Add(IServiceCollection services, string name)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (!_names.Add(name))
            throw new InvalidOperationException($"The AzuraCast instance '{name}' is registered already.");

        services.AddKeyedSingleton<IAzuraCastClient>(name, (serviceProvider, _) => serviceProvider.GetRequiredService<IAzuraCastClientFactory>().Create(name));
        if (_names.Count is 1)
        {
            _unkeyedClient = ServiceDescriptor.Singleton<IAzuraCastClient>(serviceProvider => serviceProvider.GetRequiredKeyedService<IAzuraCastClient>(name));
            services.Add(_unkeyedClient);
        }
        else if (_unkeyedClient is not null)
        {
            services.Remove(_unkeyedClient);
            _unkeyedClient = null;
        }
    }
}
