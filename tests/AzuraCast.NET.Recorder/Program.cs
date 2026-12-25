using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AzuraCast.NET.Recorder;

internal static class Program
{
    private const string FixturesFolder = "tests/AzuraCast.NET.Tests/Fixtures";
    private const string DefaultList = "operations.json";
    private const string ListOption = "--list";
    private const string PayloadsOption = "--payloads";
    private const string WebhooksFolder = "tests/AzuraCast.NET.Tests/Fixtures/Webhooks";

    /// <summary>
    /// Records the operations of a list from a local AzuraCast into the fixtures of the test project, or sends the setup operations of the seed list.
    /// </summary>
    /// <param name="args">Optionally the folder for the fixture files, and --list with the file name of the list in place of operations.json, or --payloads with the folder of raw webhook bodies to anonymise. Without a folder the repository's fixture folder is used (its Webhooks folder with --payloads).</param>
    /// <returns>0 when every operation was recorded, otherwise 1.</returns>
    public static async Task<int> Main(string[] args)
    {
        ArgumentNullException.ThrowIfNull(args);

        // No arguments go to the host, so the key never stands on a command line.
        HostApplicationBuilder builder = Host.CreateApplicationBuilder();

        // The builder checks the container only in Development, and a service that is missing shall fail the start everywhere.
        ServiceProviderOptions containerChecks = new() { ValidateScopes = true, ValidateOnBuild = true };
        builder.ConfigureContainer(new DefaultServiceProviderFactory(containerChecks));
        builder.Configuration.AddUserSecrets(typeof(Program).Assembly, optional: true);
        using IHost host = builder.Build();

        ILogger<FixtureRecorder> logger = host.Services.GetRequiredService<ILogger<FixtureRecorder>>();
        IConfiguration configuration = host.Services.GetRequiredService<IConfiguration>();
        FixtureRecorder recorder = new(logger) { LimitedApiKey = configuration["AzuraCast:LimitedApiKey"] };

        string? apiKey = configuration["AzuraCast:ApiKey"];
        if (!Uri.TryCreate(configuration["AzuraCast:BaseUrl"], UriKind.Absolute, out Uri? baseUrl) || string.IsNullOrWhiteSpace(apiKey))
        {
            logger.MissingConfiguration();
            return 1;
        }

        if (!TryReadArguments(args, out string? folder, out string list, out string? payloads))
        {
            logger.InvalidArguments();
            return 1;
        }

        string defaultFolder = (payloads is null) ? FixturesFolder : WebhooksFolder;

        string? outputDirectory = (folder is not null) ? Path.GetFullPath(folder) : FindFixturesFolder(defaultFolder);

        if (outputDirectory is null)
        {
            logger.MissingRepositoryRoot();
            return 1;
        }

        int failures = (payloads is null)
            ? await recorder.RecordAsync(baseUrl, apiKey, Path.Join(AppContext.BaseDirectory, list), outputDirectory, CancellationToken.None)
            : await new PayloadAnonymiser(logger).AnonymiseAsync(baseUrl, apiKey, Path.GetFullPath(payloads), outputDirectory, CancellationToken.None);

        return (failures is 0) ? 0 : 1;
    }

    private static bool TryReadArguments(string[] args, out string? folder, out string list, out string? payloads)
    {
        folder = null;
        list = DefaultList;
        payloads = null;
        int index = 0;
        while (index < args.Length)
        {
            if (string.Equals(args[index], ListOption, StringComparison.Ordinal))
            {
                if (index + 1 >= args.Length || !IsFileName(args[index + 1]))
                    return false;

                list = args[index + 1];
                index += 2;
            }
            else if (string.Equals(args[index], PayloadsOption, StringComparison.Ordinal))
            {
                if (index + 1 >= args.Length || payloads is not null)
                    return false;

                payloads = args[index + 1];
                index += 2;
            }
            else if (folder is null)
            {
                folder = args[index];
                index++;
            }
            else
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsFileName(string value)
        => value.Length is > 0 && string.Equals(Path.GetFileName(value), value, StringComparison.Ordinal);

    private static string? FindFixturesFolder(string relativeFolder)
    {
        for (DirectoryInfo? directory = new(Directory.GetCurrentDirectory()); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Join(directory.FullName, "AzuraCast.NET.slnx")))
                return Path.Join(directory.FullName, relativeFolder);
        }

        return null;
    }
}
