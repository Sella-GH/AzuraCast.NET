using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;

using AzuraCast.Api;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// The setters of <see cref="AzuraCastClientOptions"/> refuse a value that one property decides alone, so the failure names the property where the value is assigned. The tests also show how a bound value surfaces.
/// </summary>
public sealed class RootOptionsGuardTests
{
    public static TheoryData<string, string> BadTimes { get; } = new()
    {
        { nameof(AzuraCastClientOptions.AttemptTimeout), "00:00:00" },
        { nameof(AzuraCastClientOptions.AttemptTimeout), "-00:00:05" },
        { nameof(AzuraCastClientOptions.AttemptTimeout), "01:00:01" },
        { nameof(AzuraCastClientOptions.TotalRequestTimeout), "00:00:00" },
        { nameof(AzuraCastClientOptions.TotalRequestTimeout), "01:00:01" },
        { nameof(AzuraCastClientOptions.BodyTimeout), "00:00:00" },
        { nameof(AzuraCastClientOptions.BodyTimeout), "01:00:01" },
        { nameof(AzuraCastClientOptions.TransferTimeout), "00:00:00" },
        { nameof(AzuraCastClientOptions.TransferTimeout), "1.00:00:01" }
    };

    public static TheoryData<string, string> EdgeTimes { get; } = new()
    {
        { nameof(AzuraCastClientOptions.AttemptTimeout), "00:00:01" },
        { nameof(AzuraCastClientOptions.AttemptTimeout), "01:00:00" },
        { nameof(AzuraCastClientOptions.TotalRequestTimeout), "00:00:01" },
        { nameof(AzuraCastClientOptions.TotalRequestTimeout), "01:00:00" },
        { nameof(AzuraCastClientOptions.BodyTimeout), "00:00:01" },
        { nameof(AzuraCastClientOptions.BodyTimeout), "01:00:00" },
        { nameof(AzuraCastClientOptions.TransferTimeout), "00:00:01" },
        { nameof(AzuraCastClientOptions.TransferTimeout), "1.00:00:00" }
    };

    [Theory]
    [MemberData(nameof(BadTimes))]
    public void ATimeoutOutsideItsRangeIsRefusedWhenItIsAssigned(string option, string value)
    {
        AzuraCastClientOptions options = new();
        TimeSpan before = GetTime(options, option);

        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => SetTime(options, option, TimeSpan.Parse(value, CultureInfo.InvariantCulture)));

        Assert.Equal(option, exception.ParamName);
        Assert.Equal(before, GetTime(options, option));
    }

    [Theory]
    [MemberData(nameof(EdgeTimes))]
    public void TheEdgesOfTheTimeoutRangesAreAccepted(string option, string value)
    {
        AzuraCastClientOptions options = new();
        TimeSpan time = TimeSpan.Parse(value, CultureInfo.InvariantCulture);

        SetTime(options, option, in time);

        Assert.Equal(time, GetTime(options, option));
    }

    [Fact]
    public void TheDefaultsAreInsideTheRanges()
    {
        AzuraCastClientOptions options = new();

        Assert.Equal(TimeSpan.FromSeconds(10), options.AttemptTimeout);
        Assert.Equal(TimeSpan.FromSeconds(30), options.TotalRequestTimeout);
        Assert.Equal(TimeSpan.FromSeconds(30), options.BodyTimeout);
        Assert.Equal(TimeSpan.FromMinutes(30), options.TransferTimeout);
        Assert.Equal(10 * 1024 * 1024, options.UploadChunkSize);
        Assert.Null(options.BaseAddress);
        Assert.Null(options.ApiKey);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData((64 * 1024) - 1)]
    [InlineData((100 * 1024 * 1024) + 1)]
    public void AChunkSizeOutsideItsRangeIsRefusedWhenItIsAssigned(int size)
    {
        AzuraCastClientOptions options = new();

        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => options.UploadChunkSize = size);

        Assert.Equal(nameof(AzuraCastClientOptions.UploadChunkSize), exception.ParamName);
        Assert.Equal(10 * 1024 * 1024, options.UploadChunkSize);
    }

    [Theory]
    [InlineData(64 * 1024)]
    [InlineData(100 * 1024 * 1024)]
    public void TheEdgesOfTheRangeOfTheChunkSizeAreAccepted(int size)
    {
        AzuraCastClientOptions options = new() { UploadChunkSize = size };

        Assert.Equal(size, options.UploadChunkSize);
    }

    [Fact]
    public async Task ABoundChunkSizeOutsideItsRangeNamesTheOptionAsync()
    {
        await using ServiceProvider provider = CreateProvider(nameof(AzuraCastClientOptions.UploadChunkSize), "1024");

        OptionsValidationException exception = Assert.Throws<OptionsValidationException>(() => RootTestKit.GetOptions(provider, "main"));

        AssertNames(exception, nameof(AzuraCastClientOptions.UploadChunkSize));
    }

    [Theory]
    [InlineData("/azuracast", UriKind.Relative)]
    [InlineData("ftp://radio.example/", UriKind.Absolute)]
    [InlineData("https://radio.example/?a=b", UriKind.Absolute)]
    [InlineData("https://radio.example/#top", UriKind.Absolute)]
    [InlineData("https://user@radio.example/", UriKind.Absolute)]
    [InlineData("https://[fe80::1%25eth0]/", UriKind.Absolute)]
    public void ABaseAddressThatNoConnectionAcceptsIsRefusedWhenItIsAssigned(string address, UriKind kind)
    {
        AzuraCastClientOptions options = new();

        ArgumentException exception = Assert.Throws<ArgumentException>(() => options.BaseAddress = new Uri(address, kind));

        Assert.Equal(nameof(AzuraCastClientOptions.BaseAddress), exception.ParamName);
        Assert.Null(options.BaseAddress);
    }

    [Fact]
    public void AnHttpAddressIsAssignedAndLeftToTheCheckOfTheOptions()
    {
        AzuraCastClientOptions options = new() { BaseAddress = new Uri("http://lan.example/") };

        Assert.Equal(new Uri("http://lan.example/"), options.BaseAddress);
        Assert.False(options.AllowInsecureHttp);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(RootTestKit.BadKey)]
    [InlineData("FAKE\tKEY")]
    [InlineData("FAKE-KÉY")]
    public void AKeyThatAHeaderCannotCarryIsRefusedWhenItIsAssignedAndTheMessageHoldsNoKey(string key)
    {
        AzuraCastClientOptions options = new();

        ArgumentException exception = Assert.Throws<ArgumentException>(() => options.ApiKey = key);

        Assert.Equal(nameof(AzuraCastClientOptions.ApiKey), exception.ParamName);
        Assert.DoesNotContain("FAKE", exception.Message, StringComparison.Ordinal);
        Assert.Null(options.ApiKey);
    }

    [Fact]
    public void NullClearsTheAddressAndTheKey()
    {
        AzuraCastClientOptions options = new();
        RootTestKit.SetValid(options);

        options.BaseAddress = null;
        options.ApiKey = null;

        Assert.Null(options.BaseAddress);
        Assert.Null(options.ApiKey);
    }

    [Theory]
    [MemberData(nameof(BadTimes))]
    public async Task ABadTimeoutBoundFromConfigurationFailsAtStartAndNamesTheInstanceAndThePathAsync(string option, string value)
    {
        await using ServiceProvider provider = CreateProvider(option, value);

        OptionsValidationException exception = await Assert.ThrowsAsync<OptionsValidationException>(async () => await RootTestKit.ValidateOnStartAsync(provider));

        AssertNames(exception, option);
        Assert.Contains($"'AzuraCast:Main:{option}'", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("ApiKey", RootTestKit.BadKey)]
    [InlineData("ApiKey", "")]
    [InlineData("BaseAddress", "/relative")]
    [InlineData("BaseAddress", "https://radio.example/?a=b")]
    [InlineData("AttemptTimeout", "not a time")]
    public async Task ABadValueBoundFromConfigurationFailsEveryReadOfThatInstanceAsync(string option, string value)
    {
        await using ServiceProvider provider = CreateProvider(option, value);

        OptionsValidationException exception = Assert.Throws<OptionsValidationException>(() => RootTestKit.GetOptions(provider, "main"));

        Assert.Equal("main", exception.OptionsName);
        Assert.Contains("'main'", exception.Message, StringComparison.Ordinal);
        Assert.Contains("AzuraCast:Main", exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(RootTestKit.BadKey, exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("(Parameter", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("BaseAddress")]
    [InlineData("baseAddress")]
    [InlineData("BASEADDRESS")]
    public async Task AnAddressThatTheBinderCannotConvertIsNotRepeatedAsync(string key)
    {
        await using ServiceProvider provider = CreateProvider(key, "https://user:fake-password@radio.example.test:99999/");

        OptionsValidationException exception = await Assert.ThrowsAsync<OptionsValidationException>(async () => await RootTestKit.ValidateOnStartAsync(provider));

        Assert.Equal($"The option {key} of the instance 'main' at 'AzuraCast:Main:{key}' is invalid: the value cannot be converted to the type of the option.", exception.Message);
        Assert.Null(exception.InnerException);
    }

    [Fact]
    public async Task OnlyTheInstanceWithTheBadBoundValueIsNamedAsync()
    {
        Dictionary<string, string?> values = new(StringComparer.Ordinal)
        {
            ["AzuraCast:Good:BaseAddress"] = RootTestKit.Address,
            ["AzuraCast:Bad:BaseAddress"] = RootTestKit.Address,
            ["AzuraCast:Bad:BodyTimeout"] = "00:00:00"
        };
        IConfigurationRoot configuration = RootTestKit.CreateConfiguration(values);
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("good", configuration.GetSection("AzuraCast:Good"));
        services.AddAzuraCast("bad", configuration.GetSection("AzuraCast:Bad"));
        await using ServiceProvider provider = services.BuildServiceProvider();

        OptionsValidationException exception = await Assert.ThrowsAsync<OptionsValidationException>(async () => await RootTestKit.ValidateOnStartAsync(provider));

        Assert.Equal("bad", exception.OptionsName);
        Assert.Contains("AzuraCast:Bad:BodyTimeout", exception.Message, StringComparison.Ordinal);
        Assert.Equal(new Uri(RootTestKit.Address), RootTestKit.GetOptions(provider, "good").BaseAddress);
    }

    [Fact]
    public async Task AValueThatIsFixedByAReloadMakesTheOptionsReadableAgainAsync()
    {
        Dictionary<string, string?> values = new(StringComparer.Ordinal)
        {
            ["AzuraCast:Main:BaseAddress"] = RootTestKit.Address,
            ["AzuraCast:Main:AttemptTimeout"] = "00:00:00"
        };
        IConfigurationRoot configuration = RootTestKit.CreateConfiguration(values);
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("main", configuration.GetSection("AzuraCast:Main"));
        await using ServiceProvider provider = services.BuildServiceProvider();
        _ = Assert.Throws<OptionsValidationException>(() => RootTestKit.GetOptions(provider, "main"));

        configuration["AzuraCast:Main:AttemptTimeout"] = "00:00:05";
        configuration.Reload();

        Assert.Equal(TimeSpan.FromSeconds(5), RootTestKit.GetOptions(provider, "main").AttemptTimeout);
    }

    private static ServiceProvider CreateProvider(string option, string value)
    {
        Dictionary<string, string?> values = new(StringComparer.OrdinalIgnoreCase)
        {
            [$"AzuraCast:Main:{option}"] = value
        };
        values.TryAdd("AzuraCast:Main:BaseAddress", RootTestKit.Address);

        IConfigurationRoot configuration = RootTestKit.CreateConfiguration(values);
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("main", configuration.GetSection("AzuraCast:Main"));
        return services.BuildServiceProvider();
    }

    private static void AssertNames(OptionsValidationException exception, string option)
    {
        Assert.Equal("main", exception.OptionsName);
        Assert.Contains("'main'", exception.Message, StringComparison.Ordinal);
        Assert.Contains(option, exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("(Parameter", exception.Message, StringComparison.Ordinal);
    }

    private static TimeSpan GetTime(AzuraCastClientOptions options, string option)
        => option switch
        {
            nameof(AzuraCastClientOptions.AttemptTimeout) => options.AttemptTimeout,
            nameof(AzuraCastClientOptions.TotalRequestTimeout) => options.TotalRequestTimeout,
            nameof(AzuraCastClientOptions.BodyTimeout) => options.BodyTimeout,
            nameof(AzuraCastClientOptions.TransferTimeout) => options.TransferTimeout,
            _ => throw new ArgumentOutOfRangeException(nameof(option), option, "No such option.")
        };

    private static void SetTime(AzuraCastClientOptions options, string option, in TimeSpan value)
    {
        switch (option)
        {
            case nameof(AzuraCastClientOptions.AttemptTimeout):
                options.AttemptTimeout = value;
                break;

            case nameof(AzuraCastClientOptions.TotalRequestTimeout):
                options.TotalRequestTimeout = value;
                break;

            case nameof(AzuraCastClientOptions.BodyTimeout):
                options.BodyTimeout = value;
                break;

            case nameof(AzuraCastClientOptions.TransferTimeout):
                options.TransferTimeout = value;
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(option), option, "No such option.");
        }
    }
}
