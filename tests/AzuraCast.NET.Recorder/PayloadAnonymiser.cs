using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Logging;

namespace AzuraCast.NET.Recorder;

/// <summary>
/// Anonymises the raw bodies of webhook calls and writes each as a fixture.
/// </summary>
internal sealed class PayloadAnonymiser(ILogger logger)
{
    private const string PayloadPath = "/hook";
    private readonly ContextCollector _collector = new(logger);

    /// <summary>
    /// Anonymises the raw bodies of the webhook calls in a folder and writes each as a fixture of the call that AzuraCast sends to a receiver.
    /// </summary>
    /// <param name="baseUrl">The base URL of the server.</param>
    /// <param name="apiKey">The API key of the server, which goes only into the request header.</param>
    /// <param name="payloadDirectory">The folder with one file per raw body, named after the trigger.</param>
    /// <param name="outputDirectory">The folder for the fixture files.</param>
    /// <param name="cancellationToken">A token to cancel the work.</param>
    /// <returns>Zero when every body was written, otherwise a positive number.</returns>
    public async Task<int> AnonymiseAsync(Uri baseUrl, string apiKey, string payloadDirectory, string outputDirectory, CancellationToken cancellationToken)
    {
        string[] files = (Directory.Exists(payloadDirectory))
            ? [.. Directory.EnumerateFiles(payloadDirectory, "*.json").Order(StringComparer.Ordinal)]
            : [];

        if (files.Length is 0)
        {
            logger.InvalidOperation("payloads", "the folder holds no .json file");
            return 1;
        }

        using SocketsHttpHandler handler = new() { AllowAutoRedirect = false };
        using HttpClient client = new(handler, disposeHandler: false) { BaseAddress = baseUrl, Timeout = TimeSpan.FromSeconds(30) };

        if (await _collector.CollectAsync(client, baseUrl, apiKey, cancellationToken) is not { } context)
            return 1;

        Directory.CreateDirectory(outputDirectory);
        int failures = 0;
        foreach (string file in files)
        {
            string name = Path.GetFileNameWithoutExtension(file);
            if (!FixtureSanitiser.IsValidName(name))
            {
                logger.InvalidOperation(name, "the name may hold only letters, digits, - and _");
                failures++;
                continue;
            }

            Dictionary<string, int> counts = [with(StringComparer.Ordinal)];
            RecordedFixture fixture = new()
            {
                Method = "POST",
                Path = PayloadPath,
                Status = 200,
                ContentType = MediaTypeNames.Application.Json,
                Headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase),
                Body = FixtureSanitiser.Anonymise(await File.ReadAllTextAsync(file, cancellationToken), context, counts)
            };

            if (FixtureSanitiser.IsUnsafe(fixture, context))
            {
                logger.Unsafe(name);
                failures++;
                continue;
            }

            string fileName = name + ".json";
            await FixtureStore.WriteAsync(Path.Join(outputDirectory, fileName), fixture, cancellationToken);
            logger.Recorded(name, fixture.Status, fileName);
        }

        return failures;
    }
}
