using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Account;
using AzuraCast.Api.Admin.Users;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.Stations;
using AzuraCast.Api.Stations.Media;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AzuraCast.NET.Samples.Console;

/// <summary>
/// Reads each area of the API once, stops the host when it is done and sets the exit code to 1 when a call fails, except a station or administration call that the key has no permission for.
/// </summary>
[SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Created by the dependency injection container (2026-12-13).")]
internal sealed class SampleService([FromKeyedServices(SampleService.InstanceName)] IAzuraCastClient client, IHostApplicationLifetime lifetime, ILogger<SampleService> logger) : BackgroundService
{
    /// <summary>
    /// The name under which the sample registers its AzuraCast instance.
    /// </summary>
    internal const string InstanceName = "sample";

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            IReadOnlyList<AzuraCastNowPlaying> nowPlaying = await client.PublicApi.NowPlaying.ListAsync(stoppingToken);
            logger.NowPlayingRead(nowPlaying.Count);
            foreach (AzuraCastNowPlaying entry in nowPlaying)
            {
                logger.StationNowPlaying(entry.Station.Id, entry.Station.Name, entry.Listeners.Current, entry.NowPlaying?.Song.Text);
            }

            AzuraCastAccountMe me = await client.Account.GetMeAsync(stoppingToken);
            logger.AccountRead(me.Id, me.Roles.Count);

            await ReadStationAsync(nowPlaying, stoppingToken);
            await ReadAdminAsync(stoppingToken);
        }
        catch (AzuraCastAuthenticationException exception)
        {
            logger.AuthenticationFailed(exception.StatusCode, exception.ErrorType);
            Environment.ExitCode = 1;
        }
        catch (AzuraCastException exception)
        {
            logger.CallFailed(exception.Method?.Method, exception.RequestPath, exception.StatusCode, exception.ErrorType);
            Environment.ExitCode = 1;
        }
        catch (IOException)
        {
            logger.DownloadBroke();
            Environment.ExitCode = 1;
        }
        catch (OperationCanceledException)
        {
            logger.Cancelled();
            Environment.ExitCode = 1;
        }
        finally
        {
            lifetime.StopApplication();
        }
    }

    private async Task ReadStationAsync(IReadOnlyList<AzuraCastNowPlaying> nowPlaying, CancellationToken cancellationToken)
    {
        if (nowPlaying.Count is 0)
        {
            logger.NoStations();
            return;
        }

        AzuraCastNowPlayingStation first = nowPlaying[0].Station;
        try
        {
            IAzuraCastStation station = client.Station(first.Id);
            AzuraCastStationProfile profile = await station.GetProfileAsync(cancellationToken);
            IReadOnlyList<AzuraCastStationMedia> media = await station.Media.ListAsync(cancellationToken: cancellationToken);
            logger.StationRead(profile.Station.Id, profile.Station.Name, profile.Schedule.Count, media.Count);
            if (media.Count is 0)
            {
                logger.NoMedia(first.Id);
                return;
            }

            await using AzuraCastDownload download = await station.Media.DownloadAsync(media[0].Id, cancellationToken);
            await download.Stream.CopyToAsync(Stream.Null, cancellationToken);
            logger.DownloadRead(download.ContentLength, download.ContentType);
        }
        catch (AzuraCastPermissionDeniedException exception)
        {
            logger.PermissionDenied("station", exception.StatusCode, exception.ErrorType);
        }
    }

    private async Task ReadAdminAsync(CancellationToken cancellationToken)
    {
        try
        {
            IReadOnlyList<AzuraCastAdminUserWithDetails> users = await client.Admin.Users.ListAsync(cancellationToken: cancellationToken);
            logger.AdminRead(users.Count);
        }
        catch (AzuraCastPermissionDeniedException exception)
        {
            logger.PermissionDenied("administration", exception.StatusCode, exception.ErrorType);
        }
    }
}
