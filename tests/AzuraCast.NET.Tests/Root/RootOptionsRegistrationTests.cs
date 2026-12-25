using System;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;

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
    public async Task AValueThatASetterRefusesThrowsTheExceptionOfTheSetterAtStartAsync()
    {
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("main", static options => Break(options, "key with a space"));
        await using ServiceProvider provider = services.BuildServiceProvider();

        ArgumentException exception = await Assert.ThrowsAnyAsync<ArgumentException>(async () => await RootTestKit.ValidateOnStartAsync(provider));

        Assert.Equal(nameof(AzuraCastClientOptions.ApiKey), exception.ParamName);
        Assert.DoesNotContain(RootTestKit.BadKey, exception.Message, StringComparison.Ordinal);
        Assert.Contains(nameof(RootOptionsRegistrationTests), exception.StackTrace, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AValueThatASetterRefusesFailsEveryReadOfTheOptionsOfThatInstanceAsync()
    {
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("good", static options => RootTestKit.SetValid(options));
        services.AddAzuraCast("bad", static options => options.AttemptTimeout = TimeSpan.Zero);
        await using ServiceProvider provider = services.BuildServiceProvider();

        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => RootTestKit.GetOptions(provider, "bad"));

        Assert.Equal(nameof(AzuraCastClientOptions.AttemptTimeout), exception.ParamName);
        Assert.Equal(new Uri(RootTestKit.Address), RootTestKit.GetOptions(provider, "good").BaseAddress);
    }

    [Fact]
    public async Task AnArgumentExceptionOfTheDelegateItselfReachesTheCallerUnchangedAsync()
    {
        ArgumentException own = CreateFailure("The code of the delegate failed.");
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("main", _ => throw own);
        await using ServiceProvider provider = services.BuildServiceProvider();

        ArgumentException exception = Assert.Throws<ArgumentException>(() => RootTestKit.GetOptions(provider, "main"));

        Assert.Same(own, exception);
    }

    [Fact]
    public async Task AnInstanceWhoseDelegateIsRefusedStillFailsItsCallsAsAConnectionExceptionAsync()
    {
        using FakeHttpHandler mockServer = RootTestKit.CreateDirectoriesServer();
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("main", static options => options.AttemptTimeout = TimeSpan.Zero, RootTestKit.Server(mockServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClient client = provider.GetRequiredKeyedService<IAzuraCastClient>("main");

        AzuraCastConnectionException exception = await Assert.ThrowsAsync<AzuraCastConnectionException>(async () => await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken));

        Assert.IsType<ArgumentOutOfRangeException>(exception.InnerException);
        Assert.Empty(mockServer.Seen);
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

    [Fact]
    public async Task OnlyTheInstanceWithTheWrongOptionsIsNamedAsync()
    {
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("good", static options => RootTestKit.SetValid(options));
        services.AddAzuraCast("short", static options =>
        {
            RootTestKit.SetValid(options);
            options.AttemptTimeout = TimeSpan.FromSeconds(20);
            options.TotalRequestTimeout = TimeSpan.FromSeconds(10);
        });
        await using ServiceProvider provider = services.BuildServiceProvider();

        OptionsValidationException exception = await Assert.ThrowsAsync<OptionsValidationException>(async () => await RootTestKit.ValidateOnStartAsync(provider));

        Assert.Equal("short", exception.OptionsName);
        Assert.DoesNotContain("'good'", exception.Message, StringComparison.Ordinal);
    }

    private static ArgumentException CreateFailure(string value)
        => new(value, nameof(value));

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
