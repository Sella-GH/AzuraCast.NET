using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AzuraCast.NET.Samples.NowPlaying;

internal sealed class Program
{
    private Program()
    { }

    public static async Task Main()
    {
        HostApplicationBuilder builder = Host.CreateApplicationBuilder();
        ServiceProviderOptions validation = new()
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        };
        builder.ConfigureContainer(new DefaultServiceProviderFactory(validation));
        builder.Configuration.AddUserSecrets<Program>(optional: true);

        builder.Services.AddAzuraCast(WatchService.InstanceName, builder.Configuration.GetSection("AzuraCast"));

        builder.Services.AddOptions<WatchOptions>()
            .BindConfiguration(WatchOptions.SectionName)
            .Validate(static options => options.HasValidStations(), "The setting Watch:Stations is missing, empty or holds an entry that names no station: name the stations to watch by their IDs or short names, separated by commas.")
            .ValidateOnStart();
        builder.Services.AddHostedService<WatchService>();

        using IHost host = builder.Build();
        await host.RunAsync(CancellationToken.None);
    }
}
