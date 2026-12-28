using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.PublicApi.NowPlaying;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AzuraCast.NET.Samples.NowPlaying;

/// <summary>
/// Logs one line for each update of the live feed until the host stops, and stops the host with the exit code 1 when the feed fails.
/// </summary>
[SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Created by the dependency injection container (2026-12-20).")]
internal sealed class WatchService([FromKeyedServices(WatchService.InstanceName)] IAzuraCastClient client, IOptions<WatchOptions> options, IHostApplicationLifetime lifetime, ILogger<WatchService> logger) : BackgroundService
{
    internal const string InstanceName = "sample";

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            IReadOnlyList<AzuraCastStationRef> stations = options.Value.ParseStations();
            logger.WatchStarted(stations.Count);

            await foreach (AzuraCastNowPlayingUpdate update in client.PublicApi.NowPlaying.WatchAsync(stations, stoppingToken))
            {
                logger.Updated(update.NowPlaying.Station.Shortcode, update.NowPlaying.NowPlaying?.Song.Text, update.Triggers);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            logger.WatchStopped();
        }
        catch (AzuraCastException exception)
        {
            logger.WatchFailed(exception.StatusCode, exception.ErrorType);
            Environment.ExitCode = 1;
            lifetime.StopApplication();
        }
    }
}
