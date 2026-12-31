using System;
using System.Threading.Tasks;

using AzuraCast.Api;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// The check of the options when the host starts: every failure names the instance and the option, and no message holds a key.
/// </summary>
public sealed class RootOptionsRegistrationTests
{
    public static TheoryData<string, string> Failures { get; } = new()
    {
        { "missing address", nameof(AzuraCastClientOptions.BaseAddress) },
        { "http without the option", nameof(AzuraCastClientOptions.BaseAddress) },
        { "total shorter than attempt", nameof(AzuraCastClientOptions.TotalRequestTimeout) }
    };

    [Theory]
    [MemberData(nameof(Failures))]
    public async Task AnInvalidOptionFailsAtStartAndTheMessageNamesTheInstanceAndTheOptionAsync(string failure, string option)
    {
        ServiceCollection services = RootTestKit.CreateServices();
        string? key = null;
        services.AddAzuraCast("main", options =>
        {
            Break(options, failure);
            key = options.ApiKey;
        });
        await using ServiceProvider provider = services.BuildServiceProvider();

        OptionsValidationException exception = await Assert.ThrowsAsync<OptionsValidationException>(async () => await RootTestKit.ValidateOnStartAsync(provider));

        Assert.Equal("main", exception.OptionsName);
        Assert.Equal(typeof(AzuraCastClientOptions), exception.OptionsType);
        Assert.Contains("'main'", exception.Message, StringComparison.Ordinal);
        Assert.Contains(option, exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("(Parameter", exception.Message, StringComparison.Ordinal);
        Assert.NotNull(key);
        Assert.DoesNotContain(key, exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ValidOptionsPassTheCheckAtStartAsync()
    {
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("main", static options => RootTestKit.SetValid(options));
        services.AddAzuraCast("lan", static options =>
        {
            options.BaseAddress = new Uri("http://lan.example/");
            options.AllowInsecureHttp = true;
        });
        await using ServiceProvider provider = services.BuildServiceProvider();

        await RootTestKit.ValidateOnStartAsync(provider);

        Assert.Null(RootTestKit.GetOptions(provider, "lan").ApiKey);
    }

    private static void Break(AzuraCastClientOptions options, string failure)
    {
        RootTestKit.SetValid(options);
        switch (failure)
        {
            case "missing address":
                options.BaseAddress = null;
                break;

            case "http without the option":
                options.BaseAddress = new Uri("http://radio.example/");
                break;

            case "key with a space":
                options.ApiKey = RootTestKit.BadKey;
                break;

            case "total shorter than attempt":
                options.AttemptTimeout = TimeSpan.FromSeconds(20);
                options.TotalRequestTimeout = TimeSpan.FromSeconds(10);
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(failure), failure, "No such failure.");
        }
    }
}
