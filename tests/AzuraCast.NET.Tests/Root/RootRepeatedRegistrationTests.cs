using System;
using System.Collections.Generic;

using AzuraCast.Api;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// Every registration method that is called twice: the second call adds no service and changes no HTTP client a second time.
/// </summary>
public sealed class RootRepeatedRegistrationTests
{
    private const string Name = "main";

    /// <summary>
    /// The registrations that take one call, each with the options or the HTTP clients that it sets.
    /// </summary>
    public static TheoryData<string, Action<IServiceCollection, Action<IHttpClientBuilder>>> SingleRegistrations
        => new()
        {
            { "factory with HTTP clients", static (services, clients) => services.AddAzuraCastClientFactory(clients) },
            { "factory with options", static (services, clients) => services.AddAzuraCastClientFactory(static _ => { }, clients) },
            { "factory with a section", static (services, clients) => services.AddAzuraCastClientFactory(Section(), clients) },
            { "instance with options", static (services, clients) => services.AddAzuraCast(Name, static _ => { }, clients) },
            { "instance with a section", static (services, clients) => services.AddAzuraCast(Name, Section(), clients) }
        };

    [Fact]
    public void ASecondFactoryWithoutAChangeAddsNothing()
    {
        ServiceCollection services = [];
        services.AddAzuraCastClientFactory();
        ServiceDescriptor[] registered = [.. services];

        services.AddAzuraCastClientFactory();

        Assert.Equal(registered, services);
    }

    [Theory]
    [MemberData(nameof(SingleRegistrations))]
    public void ASecondRegistrationIsRefusedAndAddsNothing(string registration, Action<IServiceCollection, Action<IHttpClientBuilder>> register)
    {
        ArgumentException.ThrowIfNullOrEmpty(registration);
        ArgumentNullException.ThrowIfNull(register);

        ServiceCollection services = [];
        List<string> mockChanged = [];
        register(services, builder => mockChanged.Add(builder.Name));
        ServiceDescriptor[] registered = [.. services];
        string[] changed = [.. mockChanged];

        _ = Assert.Throws<InvalidOperationException>(() => register(services, builder => mockChanged.Add(builder.Name)));

        Assert.Equal(registered, services);
        Assert.Equal(2, changed.Length);
        Assert.Equal(changed, mockChanged, StringComparer.Ordinal);
    }

    private static IConfigurationSection Section()
    {
        Dictionary<string, string?> values = new(StringComparer.Ordinal) { ["AzuraCast:ApiKey"] = RootTestKit.Key };
        return RootTestKit.CreateConfiguration(values).GetSection("AzuraCast");
    }
}
